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
| Repositorio por agregado | `Persistence/` del módulo | Solo cuando cargar el agregado completo tiene reglas (un pago con sus abonos, para revertirlo o cambiar el pagador). Se justifica en el plan de la HU |
| Consulta reutilizable | `Persistence/` del módulo | Si varios slices repiten una consulta, se extrae como extensión de `IQueryable` (`ChargesWithBalance()`), no como repositorio |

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

Contraste (HU-05.04): revertir un pago exige cargarlo con todos sus abonos, así que ahí sí hay un repositorio del agregado (`IPaymentRepository.GetWithAllocations`) y la regla vive en la entidad (`payment.Reverse(reason, now)`).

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
- Comentarios: explican el porqué, no el qué. Sin código comentado. Un `TODO` siempre lleva el código de su HU (`// TODO HU-04.05: …`).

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

**Métodos y códigos:** GET 200; POST 201 + `Location` (crea) o 200/202 (acción); PUT/PATCH 200; DELETE 204.

**Respuestas:** recurso directo sin envoltorio; listas `{ items, page, pageSize, totalCount, totalPages }`; `?page&pageSize` (máx. 100; excepción: `GET /me/tenants` devuelve una lista simple, porque una persona pertenece a pocas academias), filtros con coma, `?sort=-campo`, `?search=`.

**JSON:** propiedades camelCase; enums `SnakeCaseUpper`; ids uuid; fechas ISO 8601 (`2026-12-05`, `2026-12-04T00:10:00Z`); dinero número + `currency`; `null` explícito; booleanos `is/has/can`.

**Headers:** `Authorization: Bearer`; `Idempotency-Key` (obligatorio en `POST /payments`); `If-Match`/`ETag` (concurrencia con `xmin`); `X-Request-Id`; `Retry-After`.

**Errores:** Problem Details (RFC 9457), `application/problem+json`, con `type`, `title`, `status`, `detail` (español), `instance`, `code` (MAYÚSCULAS), `traceId`, `errors` (validación). Recurso de otra academia → 404. Los 500 sin detalles internos.

**Catálogo inicial de códigos:** VALIDATION_ERROR (400), UNAUTHENTICATED (401), INSUFFICIENT_ROLE (403), TENANT_SUSPENDED (403), EMAIL_NOT_CONFIRMED (403), INVITATION_EMAIL_MISMATCH (403), PLAN_FEATURE_DISABLED (403), RESOURCE_NOT_FOUND (404), METHOD_NOT_ALLOWED (405), CHARGE_ALREADY_PAID (409), ALLOCATION_EXCEEDS_BALANCE (409), PAYER_NOT_LINKED (409), PAYMENT_ALREADY_INVOICED (409), SLUG_TAKEN (409), ALREADY_MEMBER (409), MEMBER_DISABLED (409), LAST_OWNER (409), DOCUMENT_ALREADY_EXISTS (409), GUARDIAN_NOT_LINKED (409), GUARDIAN_ALREADY_LINKED (409), GUARDIAN_IS_PRIMARY (409), GUARDIAN_HAS_CONSENTS (409), PERSON_MUST_BE_ADULT (409), PLAYER_HAS_CONSENTS (409), GUARDIAN_IN_USE (409), PERSON_HAS_OTHER_ROLE (409), CONSENT_ALREADY_EXISTS (409), NO_PENDING_INVITATION (409), JERSEY_NUMBER_TAKEN (409), VENUE_NAME_TAKEN (409), VENUE_IN_USE (409), SCHEDULE_TEMPLATE_IN_USE (409), INVITATION_EXPIRED (410), SCHEDULE_OVERLAP (422), CONCURRENCY_CONFLICT (412), PLAN_LIMIT_REACHED (422), RATE_LIMITED (429), INTERNAL_ERROR (500), EMAIL_NOT_SENT (503).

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
- **Llamadas a la API:** solo a través de `packages/api-client` (generado). Nunca tipos escritos a mano.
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
| Expo | SDK 57 (React Native 0.86, React 19) | Framework recomendado por el equipo de React Native; New Architecture obligatoria desde el SDK 55 |
| Navegación | Expo Router | Rutas por archivo; desde el SDK 56 es independiente de React Navigation (no importar `@react-navigation/*`) |
| Componentes | gluestack-ui v5 | Componentes copiados al proyecto (`src/shared/ui/`), accesibles |
| Estilos | NativeWind v5 (Tailwind CSS v4) | Mismo enfoque que la web: utilidades y colores del tema, nunca colores fijos |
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
- **Marca blanca:** al elegir la academia se aplica su color primario a los tokens del tema.
- **Diseño:** pensado para usar con una mano en la cancha: acciones principales al alcance del pulgar, pocos campos por paso, teclado numérico en montos, barra inferior (Inicio · Buscar · Cobros · Academia), oculta en formularios (ADR 0031).
- **Variables `EXPO_PUBLIC_*`:** solo valores públicos (URL de la API, URL y *anon key* de Supabase). Nunca secretos: quedan dentro de la app.
- **Comprobantes:** foto con la cámara o la galería (Expo SDK), subida mediante la API (`IFileStorage` arma la ruta con el tenant).
- **Enlaces profundos:** `invite/[token]` abre la aceptación de invitación desde el correo o WhatsApp.

**Ciclo de trabajo**
1. Desarrollo: `npx expo start` en Windows; la app en el celular (Expo Go al inicio, *development build* después).
2. Piloto: build *preview* en la nube → TestFlight (iPhone) y prueba interna (Android).
3. Correcciones del piloto: Expo Update (sin nueva revisión de las tiendas, solo para cambios de JavaScript).
4. Publicación: Expo Submit a las tiendas (Apple USD 99/año; Google USD 25 una vez).
