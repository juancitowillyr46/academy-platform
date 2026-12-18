# 6. Convenciones

## 6.1 Código .NET

- Enums en PascalCase; conversor `UpperSnakeEnumConverter<T>` (diccionarios precalculados) aplicado a todos los enums en un bucle; nunca guardar el número.
- Test que compara cada enum con su `check`.
- Sin repositorios sobre EF; sin mediador obligatorio; mapeos manuales (o Mapperly).
- Reglas de negocio devuelven `Result` con `Error(Code, Title, Detail, Status)`; no excepciones.
- Nombres en la base: `snake_case` (`EFCore.NamingConventions`). Fechas en UTC (`timestamptz`).
- Configuración: `appsettings.json` sin secretos; User Secrets en local; variables de entorno (`Seccion__Clave`) en Dokploy; patrón Options.

### Diseño

**Principio:** lo más simple que cumpla los criterios y las barreras. Una abstracción nueva necesita una razón concreta de esta tabla; nada "por si acaso". Clean Code y SOLID se aplican a través de estas reglas, no como capas extra (ADR 0001).

| Patrón | Dónde | Regla |
|---|---|---|
| Monolito modular | `Modules/<Módulo>/` | Cada módulo es dueño de sus tablas ([3.2](architecture.md#32-módulos)) y habla con otros solo por `*.Contracts` |
| Vertical slice | `Modules/<Módulo>/Features/<CasoDeUso>/` | Un caso de uso = una carpeta con todo lo suyo (ver anatomía abajo) |
| Puertos y adaptadores | `Shared.Contracts` + `Providers.*` o `Adapters/` del módulo | Solo para los servicios de la sección [3.3](architecture.md#33-servicios-internos-puertos) |
| Result | Handlers y dominio | Errores de negocio esperados → `Result` con `Error(Code, Title, Detail, Status)`. Excepciones solo para lo inesperado |
| Entidad con comportamiento | `Domain/` | Las invariantes de una entidad viven en sus métodos (`charge.Void(reason)`), no sueltas en los handlers |
| Servicio de dominio | `Domain/` | Solo si la regla involucra varias entidades y no pertenece a ninguna (repartir un pago entre cobros) |
| Contrato entre módulos | `<Módulo>.Contracts` | Interfaz o evento que otro módulo necesita (Tenancy pide a Platform la suscripción de prueba). Eventos asíncronos por el outbox |
| Options | Configuración | Una clase por sección, validada al arrancar (`ValidateOnStart`) |
| Repositorio por agregado | `Persistence/` del módulo | Solo cuando cargar el agregado completo tiene reglas; si basta con el `DbContext`, no se crea (revertir un pago no lo usa, ver el contraste abajo). Se justifica en el plan de la HU |
| Consulta reutilizable | `Persistence/` del módulo | Si varios slices repiten una consulta, se extrae como extensión de `IQueryable` (`ChargesWithBalance()`), no como repositorio |
| Transacción con reintento | `SerializableTransaction` en `Shared.Infrastructure` | Toda escritura que pueda chocar con otra petición. Reintenta hasta 12 veces y confirma solo si el `Result` es un éxito. Un `23505` con significado propio (documento repetido) se traduce a su error al guardar, dentro del trabajo |

**Lo que no usamos:** repositorios genéricos (`IRepository<T>`) ni un repositorio por tabla (el `DbContext` ya es la unidad de trabajo y cada slice hace su propia consulta) · mediador obligatorio (el endpoint llama al handler) · AutoMapper (mapeos manuales o Mapperly) · proyectos Application/Domain/Infrastructure por módulo (Clean estricta) · herencia de más de un nivel en el dominio · clases genéricas `Helper` o `Utils`.

**Anatomía de un slice** (ejemplo: HU-01.08)

```
Modules/Tenancy/Features/RegisterTenant/
├── RegisterTenantEndpoint.cs    → ruta, filtro de validación, llama al handler, Result → HTTP (ToProblem)
├── RegisterTenantRequest.cs     → record de entrada (nunca con tenantId)
├── RegisterTenantResponse.cs    → record de salida
├── RegisterTenantValidator.cs   → FluentValidation: forma de los datos
└── RegisterTenantHandler.cs     → reglas de negocio y persistencia; devuelve Result<RegisterTenantResponse>
```

Cada módulo expone `Map<Módulo>Endpoints()`; el host de la API solo los registra y aplica los filtros globales (B3, errores).

**Validación (FluentValidation)**
- **Forma** (obligatorio, longitud, formato, rangos): en el validador del slice. Un filtro de endpoint común la ejecuta antes del handler y responde 400 `VALIDATION_ERROR` con `errors` por campo (camelCase).
- **Reglas que necesitan la base o el estado** (ya existe, límite alcanzado, en uso): en el handler, con `Result` y su `code` (409, 422…).
- Todo texto libre lleva `WithoutControlCharacters()` (`Shared.Infrastructure`): rechaza el nulo, que PostgreSQL no guarda, y los saltos de línea.
- Validadores registrados por módulo (escaneo del ensamblado); mensajes en español.

**Ejemplo de referencia** (HU-03.05, crear un lugar; esbozo: los nombres de la infraestructura se fijan en EP-00)

```csharp
// Modules/Groups/Features/CreateVenue/
public sealed record CreateVenueRequest(string Name, string? Address, string? City, string? MapsUrl, string? Notes);
public sealed record CreateVenueResponse(Guid Id, string Name, string? Address, string? City, bool IsActive);

public sealed class CreateVenueValidator : AbstractValidator<CreateVenueRequest>
{
    public CreateVenueValidator() => RuleFor(x => x.Name).NotEmpty().MaximumLength(100);   // solo forma
}

public sealed class CreateVenueHandler(AppDbContext db)            // sin repositorio: el DbContext basta
{
    public async Task<Result<CreateVenueResponse>> Handle(CreateVenueRequest request, CancellationToken ct)
    {
        // El filtro Tenant ya limita a la academia de la ruta: nunca filtrar por TenantId a mano.
        if (await db.Set<Venue>().AnyAsync(v => v.Name.ToLower() == request.Name.ToLower(), ct))
            return GroupsErrors.VenueNameTaken;                         // 409 VENUE_NAME_TAKEN

        var venue = Venue.Create(request.Name, request.Address, request.City, request.MapsUrl, request.Notes);
        db.Add(venue);
        await db.SaveChangesAsync(ct);                                   // el interceptor pone TenantId, auditoría
        return new CreateVenueResponse(venue.Id, venue.Name, venue.Address, venue.City, venue.IsActive);
    }
}

internal static class CreateVenueEndpoint
{
    public static void Map(RouteGroupBuilder tenant) =>                // grupo /api/v1/tenants/{tenantId} (B3 → 404)
        tenant.MapPost("/venues", async (CreateVenueRequest request, CreateVenueHandler handler, CancellationToken ct) =>
            (await handler.Handle(request, ct)).ToCreated(v => $"venues/{v.Id}"))  // éxito → 201; error → Problem Details
        .RequireTenantRole(TenantRole.Owner, TenantRole.Admin)
        .WithValidation<CreateVenueRequest>();
}
```

Contraste (HU-05.04): revertir un pago cambia el pago y el estado de sus cobros, pero tampoco usa repositorio: el handler consulta con el `DbContext` dentro de una transacción serializable y el cambio del pago vive en la entidad (`payment.Reverse(...)`).

### Commits y PR

**Conventional Commits, en inglés** (mensajes, cuerpo y títulos de PR):

```
<tipo>(<ámbito>): <descripción en inglés, imperativo, minúsculas> (HU-NN.MM)
```

| Tipo | Cuándo |
|---|---|
| `feat` | Funcionalidad nueva |
| `fix` | Corrección |
| `test` | Solo pruebas |
| `refactor` | Cambio interno sin cambiar el comportamiento |
| `docs` | Documentación, specs, OpenSpec |
| `ci` · `build` · `chore` | Workflows, paquetes, herramientas |

- **Ámbito:** el módulo o el área (`api`, `auth`, `tenancy`, `db`, `openspec`, `docs`, `ci`).
- **Código de la historia al final** cuando aplica: `feat(auth): validate Supabase JWT with JWKS (HU-00.03)`.
- **Título del PR:** con el mismo formato, porque al fusionar con *squash* GitHub lo usa como mensaje del commit en `main`. El título en español de la historia va en la descripción del PR.
- Cuerpo opcional, en inglés, para explicar el porqué.

### Estilo

Lo verifican las herramientas, no la revisión manual:
- `Directory.Build.props`: `Nullable` activado, `TreatWarningsAsErrors`, `AnalysisLevel` `latest-recommended`, `EnforceCodeStyleInBuild`.
- `.editorconfig` en la raíz con las reglas de C# como `warning`. CI ejecuta `dotnet format --verify-no-changes`.
- C#: espacios de nombres por archivo; clases `sealed` por defecto; `record` para peticiones, respuestas y DTOs de contratos; constructores primarios para inyectar dependencias; `CancellationToken` de punta a punta; nunca `async void`.
- Nombres: casos de uso con verbo + objeto, igual que el título de la HU (`RegisterTenant`, `VoidCharge`); interfaces con `I`; campos privados `_camelCase`.
- Métodos cortos con un solo nivel de abstracción. Si un handler crece, sus reglas se mueven a la entidad o a métodos privados con nombre.
- Comentarios, mensajes de scripts y errores técnicos: en inglés. Los mensajes para el usuario: en español.
- Comentarios: el código se explica solo (decisión del PO, 2026-12-17). Antes de escribir un comentario se extrae un método, se nombra la condición o se nombra la constante; también en concurrencia, seguridad y reglas de negocio. Solo queda el que cuenta algo externo que ningún nombre puede decir (un límite de Supabase, una clave foránea que agrega la migración). Los `<summary>` de los tipos que publica Scalar se conservan, en una línea; en lo interno no se usan para repetir el nombre. Sin códigos HU ni código comentado. Un `TODO` siempre lleva el código de su HU (`// TODO HU-04.05: …`).

### Código terminado en la primera entrega

El código se escribe en su forma final desde la primera entrega; no se deja para refactorizar después (decisión del PO, 2026-12-13). Aplica a la API, al móvil y a la web. Antes de abrir el PR se revisa el diff contra esta lista, igual que contra los 8 puntos de aislamiento:
- **Base de datos:** cada handler va a la base las veces necesarias y no más; sin consultas repetidas, sin cargar entidades o columnas que no usa y sin N+1.
- **Una regla, un lugar:** un filtro, una condición o un cálculo no se copia entre slices o pantallas; se extrae según la tabla de Diseño (por ejemplo, una consulta reutilizable).
- **Legible:** nombres que dicen qué hace el código; métodos cortos con un solo nivel de abstracción; sin condicionales duplicados ni comentarios que repitan lo que se lee.
- **Sin sobrar:** ninguna abstracción fuera de las de la tabla de Diseño, nada "por si acaso" y sin código muerto.

## 6.2 API REST

**Rutas**

| Ámbito | Patrón |
|---|---|
| Academia | `/api/v1/tenants/{tenantId}/<recurso>` |
| Usuario | `/api/v1/me`, `/api/v1/me/tenants`, `/api/v1/invitations/{token}/accept` |
| Plataforma | `/api/v1/platform/...` |
| Pública | `/api/v1/public/branding?host=...` |

- Plural, minúsculas, kebab-case. Acciones de negocio como sub-recurso con verbo: `POST .../payments/{id}/reverse`.
- `tenantId` solo desde la ruta; se ignora en el body.

**Versionado.** La versión va en la ruta (`/api/v1`). Los cambios compatibles se hacen dentro de v1; un cambio que rompa a un cliente ya instalado sale como v2 **solo en las rutas afectadas**, y la v1 se mantiene hasta que ningún cliente en uso la llame.

| Compatible, sigue en v1 | Rompe, requiere v2 |
|---|---|
| Ruta nueva | Quitar o renombrar una ruta o un campo |
| Campo nuevo en una respuesta | Cambiar el tipo o el significado de un campo |
| Campo nuevo opcional en una petición | Volver obligatorio algo que era opcional |
| Filtro nuevo opcional | Cambiar un código HTTP o un `code` de error que el cliente usa |
| Corregir el contrato sin cambiar lo que viaja | Endurecer una validación que rechace peticiones antes válidas |

- Un valor nuevo en un enumerado solo es compatible si las aplicaciones toleran un valor que no conocen.
- Un fallo de seguridad o de aislamiento entre academias se corrige en v1 aunque rompa a un cliente.
- Mientras no haya academias reales se puede romper v1 si la API y las aplicaciones se actualizan a la vez, diciéndolo en el PR.

**Métodos y códigos:** GET 200; POST 201 + `Location` (crea) o 200/202 (acción); PUT/PATCH 200; DELETE 204.

**Respuestas:** recurso directo sin envoltorio; listas `{ items, page, pageSize, totalCount, totalPages }`; `?page&pageSize` (máx. 100; excepción: `GET /me/tenants` devuelve una lista simple, porque una persona pertenece a pocas academias), filtros con coma, `?sort=-campo`, `?search=`.

**JSON:** propiedades camelCase; enums `SnakeCaseUpper`; ids uuid; fechas ISO 8601 (`2026-12-05`, `2026-12-04T00:10:00Z`); dinero número + `currency`; `null` explícito; booleanos `is/has/can`; los números van como número: `"5"` en lugar de `5` responde 400 (`JsonNumberHandling.Strict`).

**Headers:** `Authorization: Bearer`; `Idempotency-Key` (obligatorio en `POST /payments`, de 1 a 100 caracteres: la misma llave con la misma petición devuelve el mismo pago, con otra petición responde 409 `IDEMPOTENCY_KEY_REUSED`; se guarda en `payments`, HU-05.01); `If-Match`/`ETag` (concurrencia con `xmin`); `X-Request-Id`; `Retry-After`.

**Errores:** Problem Details (RFC 9457), `application/problem+json`, con `type`, `title`, `status`, `detail` (español), `instance`, `code` (MAYÚSCULAS), `traceId`, `errors` (validación). El contrato documenta todas las respuestas de error con un único esquema, `ApiProblem`, que incluye `code`, `traceId` y `errors`. Recurso de otra academia → 404. Los 500 sin detalles internos.

**Catálogo inicial de códigos:** VALIDATION_ERROR (400), UNAUTHENTICATED (401), INSUFFICIENT_ROLE (403), TENANT_SUSPENDED (403), EMAIL_NOT_CONFIRMED (403), INVITATION_EMAIL_MISMATCH (403), PLAN_FEATURE_DISABLED (403), RESOURCE_NOT_FOUND (404), METHOD_NOT_ALLOWED (405), CHARGE_ALREADY_PAID (409), ALLOCATION_EXCEEDS_BALANCE (409), PAYER_NOT_LINKED (409), IDEMPOTENCY_KEY_REUSED (409), PAYMENT_ALREADY_REVERSED (409), LEGAL_PROFILE_REQUIRED (409), PAYMENT_ALREADY_INVOICED (409), SLUG_TAKEN (409), ALREADY_MEMBER (409), ACCOUNT_EXISTS (409), MEMBER_DISABLED (409), LAST_OWNER (409), DOCUMENT_ALREADY_EXISTS (409), GUARDIAN_NOT_LINKED (409), GUARDIAN_ALREADY_LINKED (409), GUARDIAN_PHONE_REQUIRED (409), GUARDIAN_PHONE_ALREADY_EXISTS (409), GUARDIAN_IS_PRIMARY (409), GUARDIAN_HAS_CONSENTS (409), PERSON_MUST_BE_ADULT (409), PLAYER_HAS_CONSENTS (409), GUARDIAN_IN_USE (409), PERSON_HAS_OTHER_ROLE (409), CONSENT_ALREADY_EXISTS (409), NO_PENDING_INVITATION (409), INVITATION_NOT_PENDING (409), JERSEY_NUMBER_TAKEN (409), VENUE_NAME_TAKEN (409), VENUE_IN_USE (409), CONCEPT_IN_USE (409), SCHEDULE_TEMPLATE_IN_USE (409), PLAYER_IN_USE (409), PLAYER_ALREADY_ENROLLED (409), PLAYER_NOT_ACTIVE (409), PACKAGE_NOT_AVAILABLE (409), ENROLLMENT_HAS_CHARGES (409), ENROLLMENT_WITHOUT_CHARGES (409), CHARGE_HAS_PAYMENTS (409), INVITATION_EXPIRED (410), SCHEDULE_OVERLAP (422), CONCURRENCY_CONFLICT (412), PLAN_LIMIT_REACHED (422), RATE_LIMITED (429), INTERNAL_ERROR (500), EMAIL_NOT_SENT (503).

`DOCUMENT_ALREADY_EXISTS`: en inscripción, detalle «Existe un jugador con ese documento.»; al corregir una persona, «Ya hay otra persona con ese documento.» (HU-02.25). El código se conserva.

`GUARDIAN_PHONE_ALREADY_EXISTS`: título «Celular repetido», detalle «Ese celular ya es de otro acudiente.», sin identificar a la persona. En inscripción va en `errors["guardian.phone"]` (`player.phone` con `SELF`); al vincular o corregir, en `errors["phone"]` (HU-02.24).

**Pruebas manuales:** Scalar (solo en Development) con esquema Bearer; token desde `POST /auth/v1/token?grant_type=password` de Supabase local; endpoint `/dev/me`.

**Contratos**
- El contrato de la API es el OpenAPI que genera el código (Minimal APIs); no se escribe YAML a mano.
- Se versiona en `apps/api/openapi/v1.json`. Una prueba de integración (`OpenApiContractTests`, dentro de `build-test`) compara el documento que genera la API con ese archivo y falla si no coincide: todo cambio de contrato se ve en el diff del PR. Para regenerarlo: `UPDATE_OPENAPI=1 dotnet test apps/api/AcademyPlatform.slnx --filter OpenApiContract` y commitear el archivo.
- `/openapi/v1.json` y `/scalar` existen solo en Development (en Production responden 404).
- Cada historia entrega su contrato (endpoint, petición, respuesta, errores) y cada épica tiene su mapa de endpoints (ver [7.1](backlog/README.md#71-cómo-se-trabaja-el-backlog)).
- Los clientes del móvil y de la web (`packages/api-client`) se generan desde ese archivo.
- Un cambio que rompe un contrato entregado se anota en *Impacto en arquitectura* de la historia.

**Borrado**
- `DELETE` solo existe en catálogos y personas, donde hace borrado lógico, y en relaciones puras (como un vínculo de acudiente), donde borra de verdad y queda en `audit_logs` → 204. Un recurso borrado responde 404.
- Un catálogo en uso no se borra → 409 `*_IN_USE`; se desactiva con `PATCH { isActive: false }`.
- Lo financiero no tiene `DELETE`: se anula (`/void`, `/reverse`).

## 6.3 Estrategia de pruebas

Ver [testing.md](testing.md).

## 6.4 Convenciones del frontend (Angular)

- **Componentes de interfaz:** PrimeNG en modo con estilos (*styled*), con un preset propio basado en Aura.
- **Maquetación:** Tailwind CSS (grillas, espacios, responsive) + plugin oficial `tailwindcss-primeui`, que expone los colores del tema como clases (`bg-primary`, `text-surface-500`). Orden de capas CSS configurado para que Tailwind y PrimeNG no compitan.
- **Marca blanca:** al cargar la academia se aplica su `primary_color` al tema en tiempo de ejecución; lo toman los componentes de PrimeNG y las clases de Tailwind.
- **Rutas:** las pantallas de una academia van bajo `/t/:tenantId/...`, con un guard que verifica la membresía (la API igual la valida en cada petición).
- **Llamadas a la API:** un servicio propio en `shared/http/` sobre `HttpClient`, con las rutas y tipos generados de `packages/api-client` (ADR 0036). Nunca tipos escritos a mano.
- **Errores:** un interceptor único lee el Problem Details; el mensaje al usuario sale del `code` (catálogo en `packages/domain`); los `errors` de validación se marcan en los campos del formulario; 401 → login.
- **Formato:** dinero en pesos colombianos; fechas en la zona horaria de la academia.
- **Estructura: `features/` + `shared/`.**
  - `features/<nombre>/` contiene todo lo de una funcionalidad: `pages/` (pantallas enrutadas), `components/` (piezas propias), `data/` (servicios que usan `packages/api-client` y el estado de la feature) y `<nombre>.routes.ts`.
  - `shared/` contiene lo transversal: sesión, contexto de academia, interceptores, errores, layout, componentes de UI y pipes.
  - Reglas: una feature no importa otra feature; las features importan de `shared/`; `shared/` nunca importa de `features/`. Si dos features necesitan lo mismo, se mueve a `shared/`. Se verifica con una regla de lint de límites de importación.
- **Pruebas:** mínimas, según la [sección 6.3](testing.md#63-estrategia-de-pruebas) (unitarias de lógica con Vitest y 2 flujos E2E con Playwright).

**Versiones y licencias**

| Pieza | Versión | Licencia / soporte |
|---|---|---|
| Angular | 22 | Soporte activo hasta junio de 2027; LTS hasta junio de 2028. Angular pasó a un ciclo anual (la 23 se espera hacia junio de 2027) |
| PrimeNG | 22 | Licencia PrimeUI **Community**: gratis, renovación anual confirmando elegibilidad, máximo 4 desarrolladores; uso comercial y SaaS permitidos. Organizaciones: menos de 5 desarrolladores, menos de 10 empleados, menos de USD 1 M de ingresos anuales. Si se deja de calificar → licencia comercial |
| Tailwind CSS | 4 | MIT |
| tailwindcss-primeui | Última compatible | MIT |
| @supabase/supabase-js | Última | MIT |

**Llave de licencia de PrimeNG (repositorio público)**
- La llave puede quedar dentro del bundle compilado, pero **no puede publicarse en el repositorio**.
- Se guarda como secreto (`PRIMEUI_LICENSE_KEY`): en local, en un archivo `.env` ignorado por git; en CI, como secreto de GitHub Actions; en el servidor de despliegue, como variable de entorno del build.
- El build la inyecta; si falta (por ejemplo, en PRs de terceros sin acceso a secretos), la app compila pero puede mostrar un aviso de licencia. Esto no debe romper el pipeline.
- Recordatorio anual de renovación (ver pendientes).

**Especificaciones técnicas de Angular**

| Tema | Especificación |
|---|---|
| Detección de cambios | Sin zone.js (*zoneless*, el modo por defecto desde la 21); signals + `ChangeDetectionStrategy.OnPush` |
| Componentes | Standalone; control de flujo `@if` / `@for` / `@switch` |
| Estado | Signals (`signal`, `computed`) en la carpeta `data/` de cada feature |
| Formularios | Formularios reactivos. Signal Forms: evaluar, sin usarlas en flujos críticos (pagos) hasta que sean estables |
| HTTP | `HttpClient` con interceptores funcionales en `shared/http/` |
| Rutas | Carga diferida por feature (`loadChildren`); guards funcionales; `withComponentInputBinding()` |
| Pruebas unitarias | Vitest (runner por defecto desde la 21) |
| Animaciones | CSS nativas (el paquete de animaciones de Angular está obsoleto; PrimeNG ya usa animaciones CSS) |
| Build | `@angular/build` (esbuild + Vite) |
| Lint | ESLint + regla de límites de importación |

**Configuración de PrimeNG**

```ts
// app.config.ts
providePrimeNG({
  theme: {
    preset: AcademiasPreset,                 // shared/ui/theme/academias-preset.ts (sobre Aura)
    options: {
      darkModeSelector: '.app-dark',         // igual a la variante dark de Tailwind
      cssLayer: { name: 'primeng', order: 'theme, base, primeng' }
    }
  }
})
```

- Modo con estilos; preset propio sobre Aura; color primario actualizado en tiempo de ejecución por la marca blanca.
- Componentes de uso repetido envueltos en `shared/ui/` (tabla paginada, monto COP, etiqueta de estado).

**Configuración de Tailwind CSS v4**

```json
// apps/web/.postcssrc.json
{ "plugins": { "@tailwindcss/postcss": {} } }
```

```css
/* apps/web/src/styles.css */
@import "tailwindcss";
@import "tailwindcss-primeui";

@custom-variant dark (&:where(.app-dark, .app-dark *));

@source "./app";   /* en el monorepo, limitar el escaneo para no inflar el CSS */
```

- Sin `tailwind.config.js` (la configuración de la v4 es en CSS).
- Tailwind solo para maquetar; colores siempre del tema (`bg-primary`, `text-surface-500`, `text-muted-color`), nunca fijos (`bg-green-700`), para que la marca blanca funcione en toda la pantalla.

**Supabase en la web:** `@supabase/supabase-js` en `shared/auth/`; URL y *anon key* (públicas) desde `environments/`; nunca la llave `service_role`.

## 6.5 Convenciones del móvil (Expo · React Native)

**Versiones**

| Pieza | Versión / elección | Nota |
|---|---|---|
| Expo | SDK 58 (React Native 0.88, React 19.3) | Framework recomendado por el equipo de React Native; New Architecture obligatoria desde el SDK 55 |
| Navegación | Expo Router | Rutas por archivo; desde el SDK 56 es independiente de React Navigation (no importar `@react-navigation/*`) |
| Componentes | gluestack-ui v5 | Componentes copiados al proyecto (`src/shared/ui/`), accesibles |
| Estilos | NativeWind v5 (Tailwind CSS v4) | Mismo enfoque que la web: utilidades y colores del tema, nunca colores fijos. Versión candidata fijada (ADR 0032): `nativewind` 5.0.0-rc.2, `react-native-css` 4.0.0-rc.1, `lightningcss` 1.30.1 |
| Datos del servidor | TanStack Query | Caché, recarga, reintentos. Los datos del servidor **no** se copian a Zustand |
| Estado de la app | Zustand (global) · `useState` (local) | Academia activa, preferencias |
| Formularios | React Hook Form + Zod | Validación tipada; errores de la API mapeados a los campos |
| Almacenamiento seguro | Expo SecureStore | Sesión de Supabase y academia activa |
| Autenticación | `@supabase/supabase-js` con SecureStore | Renovación automática del token |
| Builds y distribución | Expo Services (Build, Submit, Update; antes "EAS") | Compila iOS en la nube desde Windows |
| Pruebas | Jest (`jest-expo`) · Maestro | Mínimas ([6.3](testing.md#63-estrategia-de-pruebas)) |

**Reglas**
- **Rutas delgadas:** cada archivo de `app/` solo monta la pantalla de su feature; la lógica vive en `src/features/`.
- **Estructura `features/` + `shared/`** con las mismas reglas que la web: una feature no importa otra; `shared/` no importa features. Verificado con lint.
- **Academia activa** en `shared/tenant` (Zustand + SecureStore), no en la ruta. `shared/api` arma `/api/v1/tenants/{tenantId}/...` en cada llamada.
- **API** solo a través de `packages/api-client`; errores por `code` con los mensajes de `packages/domain`.
- **Marca blanca:** hasta HU-08.01 toda academia usa el azul de PlayerTech `#1D4ED8`, en la app y en la página de invitación, aunque tenga un color guardado (decisión del Product Owner, 2026-12-06, HU-01.11). Con HU-08.01, al elegir la academia se aplicará su color primario a los tokens del tema, elegido entre los colores probados del sistema de diseño.
- **Estilo visual:** flat, según el sistema de diseño de abajo.
- **Diseño:** pensado para usar con una mano en la cancha: acciones principales al alcance del pulgar, pocos campos por paso, teclado numérico en montos, barra inferior (Inicio · Buscar · Cobros · Academia), oculta en formularios (ADR 0031). Lo que aún no tiene API no se muestra, ni con datos de prueba: la pestaña Cobros y el recaudo del inicio aparecen con EP-05; los bocetos son la referencia.
- **Variables `EXPO_PUBLIC_*`:** solo valores públicos (URL de la API, URL y *anon key* de Supabase). Nunca secretos: quedan dentro de la app.
- **Comprobantes:** foto con la cámara o la galería (Expo SDK), subida mediante la API (`IFileStorage` arma la ruta con el tenant).
- **Enlaces profundos:** `invite/[token]` abre la aceptación de invitación desde el correo o WhatsApp.

**Sistema de diseño**

Base para todas las pantallas; se afina en cada historia. Estilo flat: fondo liso, sin sombras, sin degradados y sin bloques oscuros; los bloques importantes se separan con un relleno gris, no con bordes. Las pantallas usan solo estos tokens (HU-10.01), nunca colores ni tamaños escritos a mano.

*Colores*

| Token | Uso | Claro | Oscuro |
|---|---|---|---|
| `background` | Fondo de pantalla | `#FFFFFF` | `#121614` |
| `surface` | Bloques, campos, botones neutros, barra inferior | `#F1F3F2` | `#1D2320` |
| `text` | Texto principal | `#17201B` | `#E9EDEB` |
| `text-muted` | Texto secundario y etiquetas | `#5B625E` | `#A2ACA7` |
| `neutral` | Barras de gráficos y separadores | `#CDD3CF` | `#3A443F` |
| `primary` | Azul de PlayerTech (color de la academia desde HU-08.01): botón principal, enlaces, pestaña activa | tabla siguiente | tabla siguiente |
| `on-primary` | Texto sobre `primary` | `#FFFFFF` | `#0E1411` |
| `primary-soft` | Botón secundario, pestaña activa, "Activo" | `primary` al 13 % sobre `background` | `primary` al 22 % sobre `background` |
| `danger` / `danger-soft` | Solo lo vencido o lo que se debe; acciones de borrar o anular | `#B42318` / `#FCEBE9` | `#FF8A7A` / `#3A1C18` |
| `warning` / `warning-soft` | Solo avisos | `#6B4500` / `#FFF3DA` | `#F5C26B` / `#33270F` |

| Color de la academia (HU-08.01) | Claro | Oscuro |
|---|---|---|
| Azul (por defecto, PlayerTech) | `#1D4ED8` | `#8AB0FF` |
| Verde | `#1E6B45` | `#5CC98F` |
| Turquesa | `#0E7490` | `#5CC6DB` |
| Morado | `#6D28D9` | `#B69CFF` |

Contraste calculado (WCAG): todos los pares de texto de las dos tablas superan 4,5:1 en claro y en oscuro (texto principal 16,7:1 y 15,5:1; el más bajo, turquesa con texto blanco, 5,4:1). "Pagada" e "Inactivo" van en gris, no en verde: el color se reserva para lo que pide atención.

*Tipografía* (Public Sans; números tabulares en montos y documentos)

| Estilo | Tamaño / peso | Uso |
|---|---|---|
| Título de pantalla | 26 / 800 | Nombre del jugador, título de formulario |
| Monto destacado | 34 / 800 | Recaudo, total pendiente |
| Título de sección | 16 / 700 | "Datos del jugador", "Acudientes" |
| Texto | 15–16 / 400 (600 en nombres) | Filas, campos, botones de texto |
| Botón | 16–17 / 700 | Botones principal y secundario |
| Secundario | 13 / 400 | Etiquetas de campo, detalles de fila |
| Pestaña | 12 / 500 (700 activa) | Barra inferior; nada más pequeño que 12 |

La app respeta el tamaño de letra del celular; las pantallas deben seguir legibles con la letra al 130 %.

*Espacios, radios y toque*
- Escala de espacios: 4, 8, 12, 16, 20, 24, 32. Margen lateral de pantalla 20; relleno de bloque 16; entre bloques 12; entre secciones 16–20.
- Radios: 14 (botones, campos, avisos), 18 (bloques), pastilla completa (etiquetas de estado y pestaña activa).
- Área de toque mínima 44 × 44; botón principal de 52 de alto. Acciones principales abajo, al alcance del pulgar.
- Íconos de línea de 2 px: 24 en la barra inferior, 20 en filas. Un ícono sin texto lleva su etiqueta para el lector de pantalla.
- Textos sin suponer el género de la persona: roles "Administrador(a) principal" (el owner: describe lo que hace, no la propiedad del negocio), "Administrador(a)", "Staff" y "Solo consulta"; ningún texto dice "dueño" (2026-12-06). La fecha de nacimiento se lee como en la tarjeta de identidad ("12-ABR-2016"); en los campos y en todas las demás fechas, DD/MM/AAAA. El documento numérico lleva puntos de miles solo donde se consulta, nunca en un campo; el celular se muestra y se escribe como "300 5550101" (2026-12-07).
- La app le habla al usuario de tú (segunda persona del singular: "Tu academia", "Te invitaron") y de las demás personas en tercera ("No podrá entrar"). Es lo habitual en apps de consumo en Colombia y da textos más cortos; nunca se mezcla con usted. Un documento formal (recibo) va impersonal (2026-12-06).

*Componentes*

| Componente | Tamaño | Estados y reglas |
|---|---|---|
| Botón principal | Alto 52, radio 14, `primary` + `on-primary` | Uno por pantalla. Presionado: 8 % más oscuro. Deshabilitado: 40 % de opacidad. Cargando: indicador y verbo en curso ("Guardando…"), no se puede tocar dos veces. Al editar algo que ya existe dice siempre "Guardar cambios" (el título ya dice qué se edita); al crear, enviar o con una consecuencia dice lo que pasa ("Agregar a Carlos", "Enviar invitación", "Registrar pago de $ 100.000") |
| Botón secundario | Alto 46–52, radio 14, `primary-soft` con texto `primary` | Dentro de un bloque gris, fondo `background` con texto `text` |
| Botón de texto | Alto mínimo 44, texto `primary` 15 / 700 | "Agregar", "Ver todo" |
| Botón de peligro | Como el secundario, en `danger-soft` / `danger` | Borrar, anular, revertir. Siempre con confirmación |
| Campo de texto | Alto 52, radio 14, relleno `surface`, sin borde | Etiqueta arriba (13), nunca solo el texto de ejemplo. Todo campo de texto o de lista lleva un texto de ejemplo que dice cómo escribir el dato, nunca un dato inventado; fechas en minúscula, dd/mm/aaaa (HU-02.24). Enfocado: borde 2 `primary`. Error: borde 2 `danger` y el mensaje debajo con ícono, diciendo cómo corregirlo. Deshabilitado: 50 % de opacidad. Montos con teclado numérico y "$" fijo. Celular y teléfono con "+57" fijo y la bandera de Colombia, sin escribir el código, agrupado como "300 5550101". Los obligatorios llevan " *" en la etiqueta y el formulario dice una vez, bajo el título, "Completa los datos marcados con *."; ninguna etiqueta dice "(opcional)", y un opcional con valor se valida igual que uno obligatorio (HU-02.19). El buscador ocupa todo el ancho, con "×" para borrar el texto y sin "Cancelar" |
| Documento | De una persona: el tipo (su sigla) y el número en la misma fila; con NIT, el número y el DV | El tipo abre la hoja de opciones, con el nombre del documento y su sigla como detalle |
| Campo de fecha | Como el campo de texto; muestra dd/mm/aaaa | Al tocarlo abre el calendario nativo del sistema (`@react-native-community/datetimepicker`), nunca se escribe a mano. Sin fechas futuras cuando no aplican (nacimiento). Para todas las fechas de la app (HU-02.16) |
| Lista de opciones | Campo de una línea con "▾", como el campo de texto | Al tocarlo abre una hoja desde abajo (boceto 11b): título del campo, una fila por opción con su detalle y marca en la elegida; se cierra al elegir. Con más de 10 opciones, la hoja trae un buscador arriba (municipio). La misma hoja en todos los formularios: tipo de documento, parentesco, estado, régimen, municipio (HU-02.19) |
| Selector de opciones | Pastillas de alto 48; tarjetas cuando cada opción necesita una explicación | Elegida: `primary-soft`, borde 2 `primary` y marca de verificación. Pastillas solo para la autorización de datos ("Firmó en papel", "Por WhatsApp"); tarjetas para el rol al invitar (HU-02.19) |
| Interruptor | Nativo del sistema, encendido en `primary` | "Recibe avisos" |
| Título de sección | Solo texto, sin ícono, en toda la app | Texto 16 / 700; acción opcional a la derecha (botón de texto). En la ficha, cada sección de datos tiene "Editar" y sus datos van en una columna, etiqueta arriba y valor abajo; la etiqueta del documento es el nombre de su tipo; un dato sin valor dice "Sin registrar" en `text-muted`, nunca queda vacío (HU-02.19) |
| Bloque | `surface`, radio 18, relleno 16 | Solo para lo importante: máximo dos por pantalla |
| Fila de lista | Alto mínimo 56 | Nombre 16 / 600 y detalle 13. La fila de un jugador lleva a la izquierda un círculo de 40 en `primary-soft` con sus iniciales (la foto, cuando exista). Si abre un detalle, toda la fila se toca. Acciones de llamar, WhatsApp o correo en círculos de 34 (44 de toque) sobre `surface`, en filas y fichas. Sin botones de acción en la fila: si tiene acciones, muestra "›" y al tocarla se abre su hoja de acciones. Una lista de personas lleva encabezados por inicial solo si hay dos o más iniciales distintas; la etiqueta de estado de un jugador sale solo si no está activo. Las listas de opciones (pestaña Academia) van en blanco con una línea `surface` bajo cada fila, como las demás listas |
| Hoja de acciones | Hoja que sube desde abajo, como la confirmación | Arriba, de quién son las acciones; cada acción con su consecuencia en una línea (en `danger` si quita o deshabilita) y "Cerrar". Lo que no se puede deshacer pide confirmación. El mismo componente para la ficha ("⋯"), los acudientes, los miembros y las invitaciones |
| Etiqueta de estado | Alto 22, pastilla, 12–13 / 700 | Activo: `primary-soft` / `primary`. Vencida: `danger-soft` / `danger`. Pagada, Inactivo: `surface` / `text-muted`. Por vencer: solo texto `text-muted` |
| Aviso | Alto mínimo 52, radio 14, `warning-soft` + ícono | Dice qué pasa y lleva a resolverlo ("3 cobros vencidos · Ver") |
| Nota informativa | Texto 13 `text-muted` después del ícono de información 16 | Explica cómo funciona algo ("Estos datos los configura la plataforma.", "Toca a alguien para ver qué puedes hacer."). La ayuda que va justo debajo de un campo no lleva ícono. Varias notas seguidas van como párrafos bajo un solo ícono (HU-02.19) |
| Avatar | 40 en listas, 56 en ficha | Iniciales en `primary` sobre `primary-soft` |
| Encabezado | Alto 44–48 | Volver (44 × 44) a la izquierda, acción a la derecha |
| Barra inferior | Alto 64 más la zona segura, fondo `surface` | Activa: pastilla 56 × 30 `primary-soft`, ícono `primary`, texto 12 / 700. Oculta en formularios (ADR 0031) |
| Gráfico de barras | Barras `neutral`, el mes actual en `primary` | Etiquetas 12; un texto para el lector con todos los valores |
| Confirmación | Hoja que sube desde abajo | Título, consecuencia en una frase y dos botones: "Cancelar" y la acción (en peligro si borra o anula) |
| Mensaje breve | Arriba del contenido, radio 14, `primary-soft` con texto `primary`, 4 s | Sale después de cada acción que cambia algo y dice qué pasó, con el mismo verbo ("Invitación enviada", "Se deshabilitó a Diego", "Datos legales guardados") (2026-12-06) |
| Cargando | Bloques `surface` con la forma del contenido | Nunca una pantalla en blanco |
| Error de pantalla | Ícono, qué pasó y botón "Reintentar" | Sin conexión o falla del servidor; mensajes de `packages/domain` |
| Vacío | Bloque `surface`, radio 18, ícono en círculo `primary-soft` de 48 y mensaje 15 `text-muted`, centrados | En toda lista o sección sin elementos (boceto 24b). Botón solo si resuelve algo y no está ya a la vista ("Borrar búsqueda"). Un dato suelto vacío no lleva bloque: "Sin registrar". Este bloque no cuenta para el máximo de dos por pantalla (2026-12-07) |

*Modo oscuro*
- Sigue la apariencia del celular; en el MVP no hay un ajuste propio en la app.
- Mismos componentes y tamaños: solo cambian los tokens de la columna "Oscuro". `primary` usa su versión clara con texto oscuro (`on-primary`).
- Sin negro puro (`#121614`) para que no canse la vista; el logo y las fotos no se invierten.

**Ciclo de trabajo**
1. Desarrollo: `npx expo start` en Windows; la app en el celular (Expo Go al inicio, *development build* después).
2. Piloto: build *preview* en la nube → TestFlight (iPhone) y prueba interna (Android).
3. Correcciones del piloto: Expo Update (sin nueva revisión de las tiendas, solo para cambios de JavaScript).
4. Publicación: Expo Submit a las tiendas (Apple USD 99/año; Google USD 25 una vez).
