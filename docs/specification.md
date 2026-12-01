# Academy Platform — Especificación, épicas e historias

> Documento de trabajo que consolida lo definido en las sesiones de análisis (noviembre 2026).
> Vive en el repositorio como `docs/specification.md` y es la única fuente de verdad (ver **sección 8**).
>
> Estado: borrador v0.12 · Última actualización: 2026-11-30
>
> v0.2: diagrama del modelo, diccionario de datos con ejemplos, historias E0-01 a E0-07 detalladas.
> v0.3: estrategia de pruebas (6.3); criterios de E0-01 a E0-07 marcados por tipo de verificación y con nombre de test; repositorio público.
> v0.4: monorepo (ADR 0016), PrimeNG + Tailwind (ADR 0017), estructura del proyecto (3.4), convenciones del frontend (6.4), habilitadores E0-W, E1 de punta a punta.
> v0.5: solución `.slnx`; web organizada en `features/` + `shared/`.
> v0.6: Angular 22 + PrimeNG 22 (licencia Community) + Tailwind CSS v4 (ADR 0018); especificaciones técnicas del frontend en 6.4.
> v0.7: pruebas mínimas de la web (6.3).
> v0.8: app móvil con Expo en el MVP (ADR 0019, 0020); reparto móvil/web (3.5); diagramas de componentes (3.6); convenciones del móvil (6.5); habilitadores E0-M; pruebas mínimas del móvil; nuevo orden del MVP (API + móvil primero, web después del piloto).
> v0.9: lugares de entrenamiento y plantillas de horario (`venues`, `schedule_templates`, `schedule_template_slots`); regla tenant / sucursal / lugar (ADR 0021); HU-3.5 a 3.8; modelo de 33 tablas.
> v0.10: backlog con formato estándar (épica: descripción, criterios, contrato, estado, prioridad, esfuerzo; HU: descripción, criterios, contrato, notas, impactos); contrato como entregable de cada HU con OpenAPI versionado; orden de trabajo del backend; piloto en VPS Hostinger + Dokploy (ADR 0022), contratada al llegar a E0-08.
> v0.11: auditoría (`created_by`, `updated_by` y historial automático en `audit_logs`), borrado lógico (`deleted_at`, `deleted_by`) en catálogos y personas, separación estado de negocio / `is_active` / borrado (5.2, ADR 0023); HU-E0-10.
> v0.12: nombre técnico `academy-platform` / `AcademyPlatform` (ADR 0024); el documento vive como `docs/specification.md`; sin archivos de documentación separados.

---

## Índice

1. Contexto y alcance
2. Decisiones de arquitectura (resumen de ADR)
3. Arquitectura de la solución
4. Multi-tenancy y seguridad
5. Modelo de datos
6. Convenciones (datos, código y API)
7. Épicas e historias de usuario
8. Ubicación en el repositorio
9. Pendientes y preguntas abiertas

---

## 1. Contexto y alcance

**Producto:** plataforma SaaS multi-tenant para academias deportivas (inicialmente de fútbol) enfocada en **inscripciones, mensualidades, pagos y facturación electrónica**.

**Estrategia de validación:** servicio primero (cobros a mano y ayuda con facturación) y software cuando el proceso se repita. Unas 5 horas por semana.

**Usuarios:**

| Usuario | Descripción |
|---|---|
| Owner de academia | Dueño de la academia (tenant). Configura, cobra y decide |
| Admin | Gestiona todo dentro de la academia |
| Staff | Entrenador o recepción: registra jugadores y pagos |
| Viewer | Solo lectura |
| Acudiente | Paga y recibe recordatorios (sin acceso a la app en el MVP) |
| Administrador de plataforma | Tú: crea academias, planes y suscripciones |

**Fuera del alcance por ahora:** asistencia y sesiones de entrenamiento (los horarios ya quedan definidos con plantillas; las sesiones y sus excepciones llegan con la asistencia), sucursales dentro de una academia (`branches`, ver ADR 0021), reporte de progreso, pasarela de pagos real, API oficial de WhatsApp, portal o app para acudientes, web de administración para las academias (llega después del piloto; mientras tanto la administración la hace el operador).

**Interfaces (ver 3.5):** app **móvil** (React Native con Expo) para la operación diaria en la cancha, en el MVP; **web** (Angular) para la administración, después del piloto. Durante el piloto, el operador de la plataforma administra con Scalar.

---

## 2. Decisiones de arquitectura (resumen de ADR)

Las decisiones viven en esta tabla (no hay archivos ADR separados). Una decisión nueva agrega una fila; una que cambia, se marca como reemplazada por la nueva.

| ADR | Decisión | Motivo principal | Alternativas descartadas |
|---|---|---|---|
| 0001 | Monolito modular; hexagonal (puertos y adaptadores) para servicios internos; vertical slices para casos de uso; un proyecto por módulo | Orden sin la ceremonia de Clean estricta; 1 persona, 5 h/semana | Microservicios, Clean Architecture estricta, monolito sin módulos |
| 0002 | Multi-tenant con base de datos compartida y `tenant_id` en todas las tablas del tenant | Lo más simple y barato para validar | Esquema o base por tenant |
| 0003 | .NET 10 + PostgreSQL (Supabase) + EF Core (Npgsql) | Stack estándar y maduro | SQL Server |
| 0004 | Supabase Auth en lugar de ASP.NET Core Identity | Evita construir registro, verificación, reset y login social | Identity, Better Auth |
| 0005 | Supabase es un servicio externo: aislado en `Providers.Supabase`, ningún módulo lo referencia | Portabilidad | Usar el SDK de Supabase en los módulos |
| 0006 | Barreras multi-tenant B1 a B5; RLS con políticas como segunda capa; vistas con `security_invoker = true` | Defensa en profundidad | Solo filtro en la aplicación |
| 0007 | Usuarios globales (`auth.users`) + membresías por tenant (`tenant_members`); un usuario puede estar en varias academias | Restricción de Supabase (un correo = un usuario) y casos reales | Usuario por tenant |
| 0008 | Personas unificadas **por tenant** (`people` + tablas de rol); nunca compartidas entre academias | Aislamiento y responsabilidad legal (la academia es responsable del dato) | Personas globales |
| 0009 | Enums en C# (PascalCase); en la base como `text` + `check` con valores en MAYÚSCULAS_CON_GUION_BAJO; códigos en inglés | Legibilidad, facilidad de cambio; respaldo en guías de Google (AIP-126), Protobuf | Enum nativo de PostgreSQL, minúsculas |
| 0010 | Tenant en la ruta de la API: `/api/v1/tenants/{tenantId}/...`; subdominio solo para el frontend | Usuarios en varias academias, logs, pruebas en Scalar | Header `X-Tenant-Id`, claim en el JWT |
| 0011 | Errores con Problem Details (RFC 9457) + extensiones `code`, `traceId`, `errors` | Estándar | Formato propio |
| 0012 | Conceptos de cobro configurables + paquetes de inscripción; precios copiados al inscribir (histórico) | Flexibilidad y trazabilidad financiera | Planes fijos |
| 0013 | Pagos flexibles: cualquier acudiente vinculado puede pagar; parciales; el OWNER cambia el pagador si no hay factura vigente | Realidad de las academias | Solo acudiente principal |
| 0014 | Marca blanca por subdominio comodín (`*.tuapp.com`); dominio propio en planes superiores | Sin configuración por academia | Subdominio manual |
| 0015 | Proceso de desarrollo: épicas e historias ligeras + plan mode de Claude Code + tests como criterio de aceptación + ADR. SDD (OpenSpec) opcional más adelante | Ni vibe coding ni especificación rígida | Spec Kit desde el inicio |
| 0016 | Monorepo: API, móvil (React Native) y web (Angular) en un solo repositorio público; una historia = un PR de punta a punta | Entregas completas por historia, contrato compartido (cliente generado) | Repositorios separados |
| 0017 | Interfaz con PrimeNG (modo con estilos, preset propio sobre Aura) + Tailwind CSS para maquetar + `tailwindcss-primeui` | PrimeNG da componentes; Tailwind (recomendado por PrimeTek en lugar de PrimeFlex) da utilidades; marca blanca con design tokens | PrimeFlex, modo sin estilos |
| 0018 | Angular 22 + PrimeNG 22 con licencia PrimeUI Community (gratis, llave anual, máx. 4 desarrolladores; uso comercial y SaaS permitidos). La llave se inyecta en el build desde secretos, nunca en el repositorio público | Angular 21 pierde todo soporte en mayo de 2027; Angular 22 tiene soporte hasta junio de 2028 | Angular 21 + PrimeNG 21 (MIT, migración obligatoria a mitad del piloto) |
| 0019 | Móvil con Expo (SDK 57, React Native, New Architecture) + Expo Router + gluestack-ui v5 + NativeWind v5 (Tailwind v4) + TanStack Query + Zustand + SecureStore; builds y distribución con Expo Services | Framework recomendado por el equipo de React Native; compila iOS en la nube desde Windows; mismo enfoque de estilos (Tailwind) que la web | React Native sin framework, React Native Paper, Capacitor |
| 0020 | Reparto y orden de las interfaces: móvil = operación diaria (staff); web = administración. MVP con API + móvil; durante el piloto el operador administra con Scalar; la web de administración llega después del piloto | La necesidad principal de las academias es el celular; con 5 h/semana, un frente de interfaz a la vez | Web y móvil en paralelo; solo web responsive |
| 0021 | **Tenant = quien factura (un negocio, un NIT); sucursal = sede del mismo negocio; lugar = cancha.** MVP: solo lugares (`venues`) y plantillas de horario. Sucursales con operación independiente se manejan como tenants separados; `branches` dentro del tenant solo si un cliente necesita vista consolidada o comparte acudientes | El caso real (un club que entrena en dos canchas según el día) se resuelve sin sucursales; el aislamiento entre tenants ya está construido; agregar `branches` después es una migración simple | Sucursales desde el MVP; un tenant por cancha; capa "organización" sobre varios tenants (rompe el aislamiento) |
| 0022 | Piloto en VPS Hostinger con Dokploy; se contrata al llegar a E0-08 | Hangfire necesita un proceso siempre encendido (descarta servicios que se apagan sin tráfico); datos reales de menores no deben correr en un PC personal; Dokploy simplifica HTTPS, variables y despliegue | Render (gratis o Starter), Azure App Service F1, Google Cloud Run, PC + Cloudflare Tunnel |
| 0023 | Auditoría en dos niveles (columnas `created_by`/`updated_by` + historial automático en `audit_logs` por interceptor) y borrado lógico solo en catálogos y personas; lo financiero y legal nunca se borra; sin columna `status` genérica | Saber quién hizo qué sin decidir caso por caso; filtros con nombre de EF Core 10 permiten apagar el de borrado sin apagar el del tenant; quitar `DELETE` a `app_api` impide borrados físicos por error | Auditoría solo en acciones puntuales; borrado lógico en todas las tablas; `status` genérico en todas |
| 0024 | Nombre técnico `academy-platform` (repositorio) y `AcademyPlatform` (solución y namespaces), separado del nombre comercial | El código no cambia si cambia la marca; nombres comunes del fútbol en inglés ya están usados por otras apps | `AcademiasSaaS`, `PlayerTech`, nombre comercial en el código |

---

## 3. Arquitectura de la solución

### 3.1 Componentes y despliegue

| Componente | Tecnología | Despliegue |
|---|---|---|
| API REST | .NET 10, Minimal APIs, EF Core | VPS Hostinger con Dokploy (Traefik + HTTPS), en la región de Supabase; se contrata al llegar a E0-08. En desarrollo, local |
| Servicio interno (Worker) | .NET 10, Hangfire | Al inicio, dentro de la API (Hangfire) |
| Base de datos | PostgreSQL en Supabase (nube) | Supabase; plan Pro cuando haya pilotos |
| Autenticación | Supabase Auth (JWT) | Supabase |
| Archivos | Supabase Storage | Supabase |
| Móvil (MVP) | Expo SDK 57 (React Native) + gluestack-ui v5 + NativeWind v5 (mismo repositorio) | Piloto: TestFlight (iOS) y prueba interna (Android) con Expo Build/Submit; correcciones con Expo Update. Después, tiendas |
| Web (después del piloto) | Angular 22 + PrimeNG 22 + Tailwind CSS v4 (mismo repositorio) | Contenedor en Dokploy (nginx) |

Entorno local: .NET 10 SDK en Windows (`dotnet watch`) + Supabase local en Docker Desktop (`supabase start`: Postgres 54322, API/Auth 54321, Studio 54323, Mailpit 54324).

### 3.2 Módulos

| Módulo | Tablas | Responsabilidad |
|---|---|---|
| Tenancy | tenants, tenant_members, tenant_invitations, tenant_branding, tenant_legal_profiles, profiles | Academias, miembros, invitaciones, marca blanca. Barrera B3 |
| Platform | platform_admins, platform_plans, tenant_subscriptions, platform_payments | Planes, suscripciones, límites y funciones por plan |
| People | people, guardians, players, player_positions, guardian_links, person_health, data_consents | Personas, roles, autorizaciones de datos |
| Groups | groups, group_assignments, venues, schedule_templates, schedule_template_slots | Categorías, grupos, camisetas, lugares de entrenamiento y horarios |
| Billing | billing_concepts, enrollment_packages, package_items, enrollments, enrollment_items, charges, payments, payment_allocations | Inscripciones, cobros, pagos, saldos |
| Invoicing | invoices | Facturación electrónica con proveedor |
| Notifications | (por definir) | Recordatorios y correos |
| Audit | audit_logs | Auditoría transversal |

Reglas: cada módulo es dueño de sus tablas; comunicación por `*.Contracts` (interfaces, DTOs, eventos); ningún módulo referencia el núcleo de otro ni `Providers.Supabase`. Verificado con tests de arquitectura.

### 3.3 Servicios internos (puertos)

| Puerto | Adaptador inicial | Futuro |
|---|---|---|
| `IEmailSender` | Resend o Brevo; Mailpit en local | Otro proveedor |
| `IFileStorage` (ruta con `tenant_id` armada por el adaptador) | Supabase Storage | S3 |
| `IWhatsAppNotifier` | Enlaces `wa.me` | API de WhatsApp Business |
| `IInvoiceProvider` (módulo Invoicing) | Falso | Factus, Alegra o Dataico |
| `IPdfGenerator` | QuestPDF | — |
| `ISecretStore` | Supabase Vault | — |
| `ICurrentUser` | Lee el claim `sub` del JWT de Supabase | Otro proveedor de identidad |
| `IClock` | Reloj del sistema | Reloj fijo en tests |

### 3.4 Estructura del proyecto (monorepo)

Un solo repositorio público con la API, la app móvil y la web. Cada historia se entrega en **un solo PR** que incluye la API y su interfaz (móvil o web).

```
academy-platform/
├── CLAUDE.md                        → reglas generales para Claude Code (corto)
├── README.md                        → qué es, cómo levantar todo en local
├── .editorconfig  .gitignore  .gitattributes
├── package.json                     → workspaces JS/TS (web y packages; mobile después)
├── pnpm-workspace.yaml
├── docker-compose.yml               → API + Web para probar las imágenes en local
│
├── .github/
│   ├── workflows/
│   │   ├── api.yml                  → build + tests de la API (si cambia apps/api/** o database/**)
│   │   ├── mobile.yml               → typecheck + lint + tests del móvil (si cambia apps/mobile/** o packages/**)
│   │   ├── web.yml                  → build + tests de la web (si cambia apps/web/** o packages/**)
│   │   ├── e2e.yml                  → E2E de la API (y de la web, cuando exista) con Supabase local
│   │   └── security.yml             → gitleaks (siempre)
│   └── pull_request_template.md     → historia (HU-x.y) + lista de criterios [M] + impactos aplicados
│
├── .claude/
│   ├── commands/                    → comandos propios (por ejemplo /nueva-historia)
│   └── agents/                      → subagentes (por ejemplo, revisor de aislamiento multi-tenant)
│
├── docs/
│   ├── specification.md             → este documento (única fuente de verdad)
│   └── diagrams/                    → modelo_datos, componentes_movil, componentes_web (.png / .svg)
│
├── database/                        → SQL versionado que no genera EF
│   ├── policies/                    → 001_helpers.sql (is_member, has_role), 010_core.sql, …
│   ├── views/                       → v_charge_balances.sql, …
│   ├── functions/                   → create_tenant.sql, …
│   └── seed/                        → seed_local.sql (solo datos ficticios)
│
├── supabase/
│   └── config.toml                  → Supabase local
│
├── apps/
│   ├── api/                         → .NET 10
│   │   ├── CLAUDE.md                → reglas propias de la API (módulos, barreras, enums, errores)
│   │   ├── AcademyPlatform.slnx     → solución en formato SLNX (por defecto en .NET 10)
│   │   ├── Directory.Build.props
│   │   ├── Directory.Packages.props
│   │   ├── openapi/v1.json          → contrato generado desde el código (CI verifica que esté al día)
│   │   ├── src/
│   │   │   ├── Hosts/
│   │   │   │   ├── AcademyPlatform.Api/        → endpoints, filtros (B3), OpenAPI/Scalar, Dockerfile
│   │   │   │   └── AcademyPlatform.Worker/     → jobs (Hangfire); al inicio, dentro de la API
│   │   │   ├── Shared/
│   │   │   │   ├── AcademyPlatform.Shared.Kernel/          → TenantEntity, ITenantContext, Result, IClock
│   │   │   │   ├── AcademyPlatform.Shared.Contracts/       → puertos: IEmailSender, IFileStorage, ICurrentUser, …
│   │   │   │   └── AcademyPlatform.Shared.Infrastructure/  → AppDbContext, interceptores, conversor de enums, outbox
│   │   │   ├── Providers/
│   │   │   │   └── AcademyPlatform.Providers.Supabase/     → JWT, RLS, Storage, Vault, Send Email Hook
│   │   │   └── Modules/
│   │   │       ├── Tenancy/      (Tenancy.Contracts + Tenancy: Domain/, Features/, Infrastructure/)
│   │   │       ├── Platform/
│   │   │       ├── People/
│   │   │       ├── Groups/
│   │   │       ├── Billing/
│   │   │       ├── Invoicing/    (incluye Ports/IInvoiceProvider y Adapters/)
│   │   │       ├── Notifications/
│   │   │       └── Audit/
│   │   └── tests/
│   │       ├── AcademyPlatform.UnitTests/
│   │       ├── AcademyPlatform.Architecture.Tests/
│   │       ├── AcademyPlatform.Integration.Tests/     → Testcontainers (supabase/postgres)
│   │       └── AcademyPlatform.E2E.Tests/             → requiere `supabase start`
│   │
│   ├── web/                         → Angular 22 + PrimeNG 22 + Tailwind CSS v4 (features + shared) — después del piloto
│   │   ├── CLAUDE.md                → reglas propias de la web (estructura, PrimeNG/Tailwind, errores)
│   │   ├── angular.json
│   │   ├── package.json
│   │   ├── Dockerfile               → build estático servido por nginx
│   │   ├── nginx.conf
│   │   ├── .postcssrc.json          → plugin @tailwindcss/postcss (Tailwind v4, sin tailwind.config.js)
│   │   ├── e2e/                     → Playwright (flujos críticos, más adelante)
│   │   └── src/
│   │       ├── styles.css           → @import tailwindcss + tailwindcss-primeui, variante dark, @source
│   │       ├── environments/        → URL de la API, URL y anon key de Supabase (públicas)
│   │       └── app/
│   │           ├── app.config.ts    → providePrimeNG (preset propio sobre Aura), router, HTTP, interceptores
│   │           ├── app.routes.ts    → rutas raíz: carga diferida de cada feature
│   │           │
│   │           ├── features/        → una carpeta por funcionalidad (rutas con carga diferida)
│   │           │   ├── auth/              login, registro, aceptar invitación
│   │           │   ├── tenant-selection/  selector de academia, pantalla "sin academia"
│   │           │   ├── tenancy/           miembros, invitaciones, datos legales, marca
│   │           │   ├── people/            jugadores, acudientes, autorizaciones
│   │           │   ├── groups/            grupos, lugares, plantillas de horario
│   │           │   ├── billing/           conceptos, paquetes, inscripciones, cobros
│   │           │   ├── payments/          pagos, estado de cuenta
│   │           │   ├── invoicing/
│   │           │   └── platform/          panel del administrador de plataforma
│   │           │
│   │           └── shared/          → lo transversal, usado por varias features
│   │               ├── auth/              sesión de Supabase, guard de autenticación
│   │               ├── tenant/            contexto de academia (/t/:tenantId), guard, marca en tiempo de ejecución
│   │               ├── http/              interceptores: token, Problem Details, 401
│   │               ├── errors/            code → mensaje en español; validación → campos del formulario
│   │               ├── layout/            shell: menú, encabezado con academia y rol
│   │               ├── ui/                componentes reutilizables sobre PrimeNG (tabla paginada, montos, estados)
│   │               └── pipes/             pesos COP, fechas en la hora de la academia
│   │
│   └── mobile/                      → Expo SDK 57 · React Native · gluestack-ui v5 + NativeWind v5
│       ├── CLAUDE.md                → reglas propias del móvil (Expo Router, features/shared, estado, estilos)
│       ├── app.config.ts            → nombre, íconos, esquema de enlaces, variables EXPO_PUBLIC_*
│       ├── eas.json                 → perfiles de build: development, preview (piloto), production
│       ├── package.json
│       ├── metro.config.js          → NativeWind + workspace de pnpm
│       ├── global.css               → Tailwind CSS v4 (NativeWind v5)
│       ├── e2e/                     → flujos de Maestro
│       │
│       ├── app/                     → RUTAS (Expo Router): delgadas, solo montan la pantalla de la feature
│       │   ├── _layout.tsx          → proveedores: TanStack Query, tema (gluestack), sesión
│       │   ├── (auth)/              → login.tsx · register.tsx · invite/[token].tsx
│       │   ├── select-tenant.tsx    → selector de academia / "sin academia"
│       │   └── (app)/               → requiere sesión y academia (guard en _layout)
│       │       └── (tabs)/          → barra inferior
│       │           ├── index.tsx            → Inicio (indicadores, accesos rápidos)
│       │           ├── players/             → index (buscar) · [playerId] (ficha) · new (inscribir)
│       │           ├── payments/new.tsx     → Registrar pago (con comprobante)
│       │           └── more/                → cobro suelto · recordatorios · cuenta
│       │
│       └── src/
│           ├── features/            → auth · tenant-selection · home · players · payments
│           │                          charges · account-statement · reminders
│           │                          (cada una: screens/ · components/ · api.ts · hooks/)
│           └── shared/
│               ├── auth/            → cliente Supabase + SecureStore, sesión, renovación
│               ├── tenant/          → academia activa (Zustand + SecureStore), marca
│               ├── api/             → TanStack Query + packages/api-client (token + tenantId)
│               ├── errors/          → code → mensaje (packages/domain)
│               ├── ui/              → componentes gluestack-ui v5 (copiados y ajustados)
│               ├── theme/           → tokens; color primario de la academia
│               └── utils/           → pesos COP, fechas en la hora de la academia
│
└── packages/                        → TypeScript compartido entre web y mobile
    ├── api-client/                  → GENERADO desde el OpenAPI de la API (no se edita a mano)
    └── domain/                      → enums, códigos de error y sus mensajes, formateo de dinero y fechas
```

**Reglas del monorepo**
- La API se maneja con su solución `apps/api/AcademyPlatform.slnx` (dotnet); el móvil, la web y los paquetes, con pnpm. No se mezclan herramientas.
- El móvil y la web comparten `packages/api-client` y `packages/domain`; no comparten componentes visuales.
- La solución vive en `apps/api` (no en la raíz) porque solo describe proyectos .NET, y así `Directory.Build.props` y `Directory.Packages.props` aplican únicamente a ese árbol.
- `packages/api-client` se regenera cuando cambia el OpenAPI; CI verifica que esté al día.
- Un `CLAUDE.md` en la raíz (reglas generales) y uno corto en `apps/api`, `apps/mobile` y `apps/web`. Claude Code carga el de la carpeta donde trabaja.
- Cada workflow de CI corre solo si cambian sus carpetas.

### 3.5 Reparto de funcionalidades: móvil y web

- **Móvil (React Native):** la operación diaria en la cancha (STAFF, y el owner cuando está en el campo). MVP.
- **Web (Angular):** la administración completa (configuración, correcciones, reportes, facturación, panel de plataforma). Después del piloto.
- **Durante el piloto:** lo que es solo web lo hace el operador de la plataforma con Scalar.

| Área | Funcionalidad | HU | Móvil | Web | Durante el piloto |
|---|---|---|---|---|---|
| Acceso | Login, registro, cierre de sesión | E0-M03 / E0-W03 | ✅ | ✅ | Móvil |
| | Selector de academia / "sin academia" | 1.2 | ✅ | ✅ | Móvil |
| | Aceptar invitación (enlace) | 1.4 | ✅ | ✅ | Móvil |
| | Crear academia | 1.1 | — | ✅ (plataforma) | Operador (Scalar) |
| | Invitar, deshabilitar miembros | 1.3, 1.5 | — | ✅ | Operador |
| | Datos legales de la academia | 1.7 | — | ✅ | Operador |
| Personas | Registrar jugador con acudiente principal | 2.1 | ✅ Rápido (datos mínimos) | ✅ Completo | Móvil |
| | Autorización de datos | 2.2 | ✅ Al registrar | ✅ | Móvil |
| | Vincular acudiente adicional, cambiar principal | 2.3, 2.4 | — | ✅ | Operador |
| | Buscar jugador | 2.8 | ✅ Búsqueda | ✅ Tabla con filtros | Móvil |
| | Ficha del jugador | — | ✅ Resumida (acudientes, qué debe) | ✅ Completa | Móvil |
| | Posiciones, salud | 2.5, 2.6 | — | ✅ | Post-MVP |
| Grupos | Crear y gestionar grupos, camisetas | 3.1–3.3 | — | ✅ | Operador (crear) / Post-MVP |
| | Lugares de entrenamiento | 3.5 | — | ✅ | Operador (Scalar) |
| | Plantillas de horario y asignación a grupos | 3.6, 3.7 | — | ✅ | Operador (Scalar) |
| | Horario en la ficha del grupo y del jugador | 3.6 | ✅ "Mar y jue · La Villa · 3:30–5:30 p. m." | ✅ | Móvil |
| | Quién entrena hoy (+ mapa del lugar) | 3.8 | ✅ En el inicio | ✅ | Post-MVP |
| Cobros | Conceptos y paquetes | 4.1, 4.2 | — | ✅ | Operador |
| | Inscribir con paquete | 4.3 | ✅ | ✅ | Móvil |
| | Inscribir con conceptos sueltos | 4.3 | — | ✅ | Operador |
| | Cobro suelto (uniforme, torneo) | 4.4 | ✅ | ✅ | Móvil |
| | Anular cobro | 4.6 | — | ✅ | Operador |
| Pagos | **Registrar pago con abonos** (y comprobante) | 5.1 | ✅ **Principal** | ✅ | Móvil |
| | Cobros pendientes | 5.2 | ✅ | ✅ | Móvil |
| | Estado de cuenta del acudiente | 5.3 | ✅ Resumido + compartir | ✅ Completo | Móvil |
| | Revertir pago, cambiar pagador | 5.4, 5.5 | — | ✅ | Operador |
| | Cartera por antigüedad | 5.6 | — | ✅ | Post-MVP (el operador envía un CSV si se pide) |
| | Recaudo del mes | 5.7 | ✅ Indicador | ✅ | Móvil |
| Facturación | Configurar proveedor | 6.1 | — | ✅ | Operador |
| | Emisión automática | 6.2 | (worker) | (worker) | Automática |
| | Estado de la factura de un pago | 6.2 | ✅ | ✅ | Móvil |
| | Reintentar facturas | 6.3 | — | ✅ | Operador (panel de Hangfire) |
| | PDF de la factura | 6.4 | ✅ Compartir | ✅ Descargar | Móvil |
| Notificaciones | Recordatorio por WhatsApp (`wa.me`) | 7.1 | ✅ **Principal** | ✅ | Móvil |
| Inicio | Panel | — | ✅ Simple (recaudo hoy/mes, cuántos deben) | ✅ Completo | Móvil |
| Marca | Configurar / aplicar marca blanca | 8.x | Aplicar | Configurar y aplicar | Post-MVP |
| Plataforma | Planes y suscripciones | 9.x | — | ✅ | Operador |

**Pantallas del móvil en el MVP (10):** login y registro · selector de academia · inicio · buscar jugador · ficha resumida · inscribir (datos mínimos + autorización + paquete) · **registrar pago** · cobro suelto · estado de cuenta resumido · recordatorio por WhatsApp.

### 3.6 Diagramas de componentes

Versiones completas: `docs/diagrams/componentes_movil.png` / `.svg` y `docs/diagrams/componentes_web.png` / `.svg`.

![Componentes del móvil](diagrams/componentes_movil.png)

![Componentes de la web](diagrams/componentes_web.png)

Versión resumida (Mermaid):

```mermaid
flowchart LR
  subgraph Movil["apps/mobile · Expo"]
    MR["app/ · Expo Router<br/>(auth) · select-tenant · (app)/(tabs)"] --> MF["src/features/*<br/>players · payments · charges · …"]
    MF --> MS["src/shared/*<br/>auth · tenant · api · errors · ui · theme"]
  end
  subgraph Web["apps/web · Angular 22"]
    WR["app.routes.ts<br/>/t/:tenantId/..."] --> WF["features/*<br/>tenancy · people · billing · …"]
    WF --> WS["shared/*<br/>auth · tenant · http · errors · layout · ui"]
  end
  subgraph Pkg["packages/"]
    AC["api-client<br/>(generado desde OpenAPI)"]
    DM["domain<br/>(enums · errores · formato)"]
  end
  MS --> AC
  MS --> DM
  WS --> AC
  WS --> DM
  MS --> GS["gluestack-ui v5 + NativeWind v5"]
  WS --> PN["PrimeNG 22 + Tailwind v4"]
  AC --> API["API .NET 10"]
  MS --> SA["Supabase Auth"]
  WS --> SA
```

---

## 4. Multi-tenancy y seguridad

### 4.1 Barreras

| Barrera | Pregunta | Implementación |
|---|---|---|
| B1 Acceso a la base | ¿Quién puede hablar con la base? | RLS activo en todas las tablas; contraseña de Postgres solo en la API |
| B2 Autenticación | ¿Quién eres? | `JwtBearer` valida firma (JWKS), emisor, audiencia, expiración. `MapInboundClaims = false` |
| B3 Contexto del tenant | ¿A qué academia entras y tienes derecho? | Filtro en el grupo de rutas `/tenants/{tenantId}`: membresía activa + tenant activo → `ITenantContext`. Si no: 404 |
| B4 Filtro en la aplicación | ¿Cada consulta respeta el tenant? | Filtro global de EF Core para toda `ITenantEntity` + interceptor de `SaveChanges` (asigna y protege `TenantId`) |
| B5 Políticas en la base | Si la aplicación falla, ¿la base protege? | Políticas RLS con `is_member` / `has_role`; interceptor de conexión fija `request.jwt.claims`, `app.tenant_id` y `set role authenticated` |

Principios: una sola puerta; identidad y tenant desde el servidor; una sola fuente del tenant por request; fallar cerrado; seguro por defecto; defensa en profundidad; probarlo con tests de aislamiento.

Puntos de fuga a vigilar: archivos (carpeta por tenant), caché (clave con tenant), tareas del worker (tenant explícito por tarea), `IgnoreQueryFilters()` y SQL crudo, reportes, logs, vistas sin `security_invoker`, vistas materializadas.

### 4.2 Requisitos de conexión

- La API se conecta con un rol propio (`app_api`, `noinherit`, `grant authenticated`), nunca con `postgres`.
- Conexión directa o pooler en *session mode* (no *transaction mode*).
- Migraciones con un usuario distinto al de ejecución.

### 4.3 Usuarios, tenants y membresías

- Un correo = un usuario en `auth.users`. El acceso a cada academia es una fila en `tenant_members`.
- **Apertura de academia:** el owner se registra (o inicia sesión) → `create_tenant(nombre, slug)` crea el tenant y la membresía OWNER.
- **Invitación:** owner o admin invita (correo + rol) → el invitado inicia sesión o se registra → acepta (token válido, no vencido, no usado, correo coincide) → se crea la membresía. La invitación nunca crea usuarios en Auth.
- **Login:** una membresía → entra directo; varias → selector; ninguna → pantalla sin academia o invitaciones pendientes.
- **Quitar acceso:** membresía `DISABLED`; la cuenta no se toca.
- **Administrador de plataforma:** definido por `platform_admins` (nunca por "no tener tenant"). El primero se inserta directamente en la base. Opera sobre los tenants, no dentro de ellos; para soporte usa una membresía explícita.

### 4.4 Protección de datos (Colombia)

> No es asesoría legal; validar con un especialista antes de manejar datos reales.

- Ley 1581 de 2012 y Decreto 1377 de 2013 (compilado en el Decreto 1074 de 2015).
- **La academia es responsable** del tratamiento; **la plataforma es encargada**. Se requiere contrato de transmisión (se registra la versión aceptada en `tenant_legal_profiles.dpa_accepted_version`).
- **Menores:** autorización del representante legal, interés superior del menor, mínimo necesario. Registro en `data_consents`.
- **Datos sensibles (salud):** opcionales, autorización propia, no condicionar la inscripción. Tabla `person_health` con acceso solo OWNER y ADMIN.
- **Imágenes de menores:** autorización con propósito `IMAGES`.
- **Servidores en el exterior:** Supabase actúa como encargado; Estados Unidos figura en la lista de países con nivel adecuado de la SIC.
- **RNBD:** obligatorio solo con activos ≥ 100.000 UVT (probablemente no aplica).
- Seguir el Proyecto de Ley Estatutaria 282 de 2026 Cámara (reforma de la Ley 1581).

### 4.5 Marca blanca y subdominios

- Configuración única: DNS `*.tuapp.com` → VPS; certificado comodín en Traefik (validación DNS).
- Cada academia funciona automáticamente con su slug: `los-pumas.tuapp.com`.
- El frontend lee el subdominio → `GET /api/v1/public/branding?host=...` → aplica logo y colores → login → verifica membresía.
- El subdominio no da permisos.
- Dominio propio (plan superior): CNAME de la academia + verificación + certificado.
- Slugs reservados: `www`, `api`, `app`, `admin`, `platform`, `mail`, `static`.
- Correos de Auth con marca: *Send Email Hook* de Supabase.

---

## 5. Modelo de datos

### 5.1 Diagrama del modelo

Versión completa con todos los campos: `docs/diagrams/modelo_datos.png` y `modelo_datos.svg` (33 tablas, 47 relaciones).

![Modelo de datos](diagrams/modelo_datos.png)

Versión resumida (claves y relaciones), que GitHub dibuja directamente desde este archivo:

```mermaid
erDiagram
  AUTH_USERS ||--o| PROFILES : "tiene"
  AUTH_USERS ||--o{ TENANT_MEMBERS : "pertenece"
  AUTH_USERS ||--o| PLATFORM_ADMINS : "administra"
  AUTH_USERS ||--o{ PEOPLE : "enlaza"
  TENANTS ||--o{ TENANT_MEMBERS : "tiene"
  TENANTS ||--o{ TENANT_INVITATIONS : "emite"
  TENANTS ||--o{ AUDIT_LOGS : "registra"
  TENANTS ||--o| TENANT_BRANDING : "marca"
  TENANTS ||--o| TENANT_LEGAL_PROFILES : "datos legales"
  TENANTS ||--o{ TENANT_SUBSCRIPTIONS : "suscribe"
  PLATFORM_PLANS ||--o{ TENANT_SUBSCRIPTIONS : "plan"
  TENANT_SUBSCRIPTIONS ||--o{ PLATFORM_PAYMENTS : "pagos"
  PEOPLE ||--o| GUARDIANS : "rol acudiente"
  PEOPLE ||--o| PLAYERS : "rol jugador"
  PEOPLE ||--o| PERSON_HEALTH : "salud"
  PEOPLE ||--o{ DATA_CONSENTS : "autoriza / es titular"
  DATA_CONSENTS ||--o{ PERSON_HEALTH : "respalda"
  PEOPLE ||--o{ TENANT_MEMBERS : "ficha del miembro"
  PLAYERS ||--o{ PLAYER_POSITIONS : "posiciones"
  GUARDIANS ||--o{ GUARDIAN_LINKS : "vincula"
  PLAYERS ||--o{ GUARDIAN_LINKS : "vinculado"
  TENANT_MEMBERS ||--o{ GROUPS : "entrena"
  SCHEDULE_TEMPLATES ||--o{ GROUPS : "horario"
  SCHEDULE_TEMPLATES ||--o{ SCHEDULE_TEMPLATE_SLOTS : "franjas"
  VENUES ||--o{ SCHEDULE_TEMPLATE_SLOTS : "lugar"
  GROUPS ||--o{ GROUP_ASSIGNMENTS : "integra"
  PLAYERS ||--o{ GROUP_ASSIGNMENTS : "asignado"
  ENROLLMENT_PACKAGES ||--o{ PACKAGE_ITEMS : "incluye"
  BILLING_CONCEPTS ||--o{ PACKAGE_ITEMS : "concepto"
  PLAYERS ||--o{ ENROLLMENTS : "inscrito"
  ENROLLMENT_PACKAGES ||--o{ ENROLLMENTS : "origen"
  ENROLLMENTS ||--o{ ENROLLMENT_ITEMS : "recurrentes"
  BILLING_CONCEPTS ||--o{ ENROLLMENT_ITEMS : "concepto"
  ENROLLMENT_ITEMS ||--o{ CHARGES : "genera"
  BILLING_CONCEPTS ||--o{ CHARGES : "concepto"
  PLAYERS ||--o{ CHARGES : "de"
  GUARDIANS ||--o{ CHARGES : "responsable"
  GUARDIANS ||--o{ PAYMENTS : "paga"
  TENANT_MEMBERS ||--o{ PAYMENTS : "registra"
  PAYMENTS ||--o{ PAYMENT_ALLOCATIONS : "se reparte"
  CHARGES ||--o{ PAYMENT_ALLOCATIONS : "se cubre"
  PAYMENTS ||--o| INVOICES : "se factura"
```

Todas las tablas de Personas, Grupos y Cobros tienen además `tenant_id` → `tenants` (no dibujado).

### 5.2 Convenciones de tablas

- `id uuid` (v7 generado en la API); `tenant_id` obligatorio en tablas del tenant; `created_at` y `updated_at` en todas.
- FK compuestas `(tenant_id, …)` hacia las tablas padre (índice único `(tenant_id, id)` en cada padre).
- Dinero `numeric(12,2)`. Listas cerradas: `text` + `check`, MAYÚSCULAS.
- **Auditoría:** `created_by` y `updated_by` (→ `auth.users`) en todas las tablas, junto a `created_at` y `updated_at`; las llena el interceptor de `SaveChanges` desde `ICurrentUser` (vacías cuando actúa el worker). El mismo interceptor escribe en `audit_logs` cada alta, cambio y borrado de las tablas del tenant, con los campos modificados.
- **Tres conceptos distintos, sin columna `status` genérica:**

| Concepto | Pregunta | Columna | Ejemplo |
|---|---|---|---|
| Estado de negocio | ¿En qué etapa de su ciclo está? | `status` propio, con sus valores | Cobro `PARTIAL`, jugador `GRADUATED` |
| Activo / inactivo | ¿Se puede usar para cosas nuevas? Sigue visible en lo histórico | `is_active` | Concepto "Uniforme 2026" inactivo |
| Borrado | ¿Existe para la operación? Desaparece de las listas | `deleted_at`, `deleted_by` | Paquete creado por error |

- **Cómo se elimina cada tipo de dato:**

| Tipo | Cómo | Tablas |
|---|---|---|
| Financiero | Nunca se borra: se anula con estado y motivo (`VOID`, `REVERSED`) | `charges`, `payments`, `payment_allocations`, `invoices`, `enrollments`, `enrollment_items` |
| Legal o historial | Nunca se borra: se revoca o se cierra con fecha | `data_consents`, `audit_logs`, `tenant_invitations`, `schedule_template_slots`, `group_assignments` |
| Accesos | Se deshabilita (`DISABLED`) | `tenant_members` |
| Catálogos y configuración | **Borrado lógico** | `billing_concepts`, `enrollment_packages`, `venues`, `schedule_templates`, `groups` |
| Personas | **Borrado lógico** si se registró por error y no tiene cobros; **anonimización** (`anonymized_at`) ante una solicitud legal, porque el borrado lógico no cumple una solicitud de supresión | `people`, `guardians`, `players` |
| Relaciones puras | Borrado físico, registrado en `audit_logs` | `guardian_links`, `package_items`, `player_positions` |

- **Borrado lógico en EF Core 10:** filtro con nombre (`SoftDelete`), separado del filtro del tenant (`Tenant`). Para ver borrados se apaga solo `SoftDelete`; el filtro `Tenant` nunca se apaga fuera de la membresía. Un `Remove()` se convierte en `deleted_at`/`deleted_by` en el interceptor.
- **Barrera en la base:** `app_api` no tiene permiso `DELETE` en las tablas con borrado lógico ni en las financieras y legales.
- Normalizado hasta FNBC, salvo excepciones conscientes: `tenant_id` repetido, montos y responsables históricos en `charges`, `charges.status`, campos jsonb (`settings`, `attributes`, `limits`, `features`).

### 5.3 Tablas por zona

**Núcleo:** `profiles`, `tenants`, `tenant_members`, `tenant_invitations`, `audit_logs`, `tenant_branding`, `tenant_legal_profiles`.

**Plataforma:** `platform_admins`, `platform_plans`, `tenant_subscriptions`, `platform_payments`.

**Personas:** `people`, `guardians`, `players`, `player_positions`, `guardian_links`, `person_health`, `data_consents`.

**Grupos:** `groups`, `group_assignments`, `venues`, `schedule_templates`, `schedule_template_slots`.

**Cobros:** `billing_concepts`, `enrollment_packages`, `package_items`, `enrollments`, `enrollment_items`, `charges`, `payments`, `payment_allocations`, `invoices`.

### 5.4 Diccionario de datos

**Columnas comunes** (no se repiten en cada tabla):

| Campo | Tipo | Reglas | Dónde |
|---|---|---|---|
| id | uuid | PK, generado en la API (`Guid.CreateVersion7()`) | Todas, salvo las 1 a 1 y las de clave compuesta |
| tenant_id | uuid | Obligatorio, FK → tenants; parte de las FK compuestas | Todas las tablas del tenant |
| created_at | timestamptz | Obligatorio, default now() | Todas |
| updated_at | timestamptz | Obligatorio, default now(); se actualiza en cada cambio | Todas las editables |
| created_by | uuid | Nulo = sistema (worker); FK → auth.users (set null) | Todas, salvo `audit_logs` |
| updated_by | uuid | Nulo = sistema; FK → auth.users (set null) | Todas las editables |
| deleted_at | timestamptz | Nulo = vigente | Tablas con borrado lógico (5.2) |
| deleted_by | uuid | FK → auth.users (set null) | Tablas con borrado lógico (5.2) |

**Datos de ejemplo usados en todo el diccionario** (uuid abreviados; el prefijo indica la tabla):

| Prefijo | Tabla | Prefijo | Tabla |
|---|---|---|---|
| `1000…` | auth.users | `9000…` | people |
| `2000…` | tenants | `a000…` | data_consents |
| `3000…` | tenant_members | `b000…` / `b100…` | groups / group_assignments |
| — | — | `b200…` / `b300…` / `b400…` | venues / schedule_templates / schedule_template_slots |
| `4000…` | tenant_invitations | `c000…` / `c100…` / `c200…` | payments / payment_allocations / invoices |
| `5000…` | audit_logs | `d000…` / `d100…` | billing_concepts / enrollment_packages |
| `6000…` / `7000…` / `8000…` | platform_plans / tenant_subscriptions / platform_payments | `e000…` / `e100…` / `f000…` | enrollments / enrollment_items / charges |

Escenario: **Academia Los Pumas** (`2000…0001`). Ana Restrepo es la owner; Diego Martínez, entrenador (staff). **María Gómez** (`9000…0001`) es la acudiente principal de **Juan** (`9000…0002`) y **Sofía** (`9000…0003`); **Andrés Pérez** (`9000…0004`), el papá, es acudiente secundario.

#### Supabase Auth

**`auth.users`** (de Supabase; no se modifica)

| Campo | Tipo | Descripción | Ejemplo |
|---|---|---|---|
| id | uuid | Id del usuario; claim `sub` del JWT; `auth.uid()` | `1000…0001` |
| email | text | Correo de login (único en el proyecto) | `ana.owner@test.com` |
| encrypted_password | text | Hash bcrypt | `$2a$10$Xk3…` |
| email_confirmed_at | timestamptz | Confirmación del correo | `2026-10-29 09:15-05` |

#### Núcleo

**`profiles`** — datos del usuario de la app (1 a 1 con auth.users)

| Campo | Tipo | Nulo | Reglas | Descripción | Ejemplo |
|---|---|---|---|---|---|
| id | uuid | No | PK, FK → auth.users | Mismo id del usuario | `1000…0001` |
| full_name | text | No | — | Nombre completo | `Ana Restrepo` |
| phone | text | Sí | Formato internacional | Celular | `+573001110001` |
| avatar_path | text | Sí | Ruta en Storage | Foto de perfil | `avatars/1000…0001.jpg` |
| last_tenant_id | uuid | Sí | FK → tenants | Última academia usada | `2000…0001` |

**`tenants`** — cada negocio cliente

| Campo | Tipo | Nulo | Reglas | Descripción | Ejemplo |
|---|---|---|---|---|---|
| name | text | No | — | Nombre comercial | `Academia Los Pumas` |
| slug | text | No | Único; `^[a-z0-9]+(-[a-z0-9]+)*$`; no reservado | Subdominio | `los-pumas` |
| business_type | text | No | ACADEMY, GYM, DAYCARE, OTHER | Tipo de negocio | `ACADEMY` |
| status | text | No | ACTIVE, SUSPENDED | Estado | `ACTIVE` |
| suspended_reason | text | Sí | — | Motivo de suspensión | `null` |
| timezone | text | No | Default `America/Bogota` | Zona horaria (IANA) | `America/Bogota` |
| currency | text | No | Default `COP` | Moneda ISO 4217 | `COP` |
| settings | jsonb | No | Default `{}` | Etiquetas y preferencias | `{"labels":{"player":"Alumno","guardian":"Acudiente"}}` |

**`tenant_members`** — membresía usuario–academia (barrera B3)

| Campo | Tipo | Nulo | Reglas | Descripción | Ejemplo |
|---|---|---|---|---|---|
| tenant_id | uuid | No | FK → tenants | Academia | `2000…0001` |
| user_id | uuid | No | FK → auth.users; único `(tenant_id, user_id)` | Usuario | `1000…0003` (Diego) |
| person_id | uuid | Sí | FK compuesta → people | Ficha de la persona en la academia | `9000…0010` |
| role | text | No | OWNER, ADMIN, STAFF, VIEWER | Rol | `STAFF` |
| status | text | No | ACTIVE, DISABLED | Estado | `ACTIVE` |
| joined_at | timestamptz | No | — | Ingreso | `2026-11-02 16:40-05` |

**`tenant_invitations`**

| Campo | Tipo | Nulo | Reglas | Descripción | Ejemplo |
|---|---|---|---|---|---|
| tenant_id | uuid | No | FK → tenants | Academia | `2000…0001` |
| email | text | No | En minúsculas | Invitado | `nuevo.entrenador@test.com` |
| role | text | No | ADMIN, STAFF, VIEWER | Rol al aceptar | `STAFF` |
| token_hash | text | No | Único; SHA-256 | Hash del token enviado | `9f2c…e81b` |
| invited_by | uuid | Sí | FK → auth.users | Quién invitó | `1000…0001` (Ana) |
| expires_at | timestamptz | No | — | Vencimiento | `2026-12-04 23:59-05` |
| accepted_at | timestamptz | Sí | — | Vacío = pendiente | `null` |
| revoked_at | timestamptz | Sí | — | Cancelada | `null` |

**`audit_logs`** — historial inmutable (sin updated_at); lo escribe el interceptor en cada alta, cambio y borrado

| Campo | Tipo | Nulo | Reglas | Descripción | Ejemplo |
|---|---|---|---|---|---|
| tenant_id | uuid | No | FK → tenants | Academia | `2000…0001` |
| user_id | uuid | Sí | FK → auth.users (set null); vacío = sistema | Quién | `1000…0001` (Ana) |
| actor_type | text | No | USER, SYSTEM | Tipo de actor | `USER` |
| action | text | No | CREATE, UPDATE, DELETE, RESTORE, LOGIN, INVITE | Acción | `UPDATE` |
| entity | text | No | Nombre de tabla (minúsculas) | Tabla afectada | `payments` |
| entity_id | uuid | Sí | — | Fila afectada | `c000…0015` |
| changes | jsonb | Sí | — | Antes y después | `{"before":{"payer_guardian_id":"9000…0004"},"after":{"payer_guardian_id":"9000…0001"}}` |
| request_id | text | Sí | — | Correlación con logs | `0HN7…:00000003` |

**`tenant_branding`** — marca blanca (1 a 1 con tenants)

| Campo | Tipo | Nulo | Reglas | Descripción | Ejemplo |
|---|---|---|---|---|---|
| tenant_id | uuid | No | PK, FK → tenants | Academia | `2000…0001` |
| display_name | text | No | — | Nombre visible | `Academia Los Pumas FC` |
| logo_path | text | Sí | Ruta en Storage | Logo | `branding/2000…0001/logo.png` |
| icon_path | text | Sí | Ruta en Storage | Ícono / favicon | `branding/2000…0001/icon.png` |
| primary_color | text | Sí | `#RRGGBB` | Color principal | `#0B5D1E` |
| secondary_color | text | Sí | `#RRGGBB` | Color secundario | `#F2C200` |
| custom_domain | text | Sí | Único | Dominio propio | `app.lospumas.co` |
| custom_domain_verified_at | timestamptz | Sí | — | Verificación del CNAME | `null` |
| email_sender_name | text | Sí | — | Remitente | `Academia Los Pumas` |
| reply_to_email | text | Sí | — | Responder a | `contacto@lospumas.co` |
| whatsapp_number | text | Sí | Formato internacional | WhatsApp de la academia | `+573101234567` |
| receipt_footer | text | Sí | — | Pie de recibos | `Gracias por confiar en nosotros` |

**`tenant_legal_profiles`** — emisor de facturas y responsable de datos (1 a 1 con tenants)

| Campo | Tipo | Nulo | Reglas | Descripción | Ejemplo |
|---|---|---|---|---|---|
| tenant_id | uuid | No | PK, FK → tenants | Academia | `2000…0001` |
| legal_name | text | No | — | Razón social | `Club Deportivo Los Pumas` |
| tax_id_type | text | No | NIT, CC | Tipo de identificación | `NIT` |
| tax_id | text | No | — | Número | `901234567` |
| tax_id_dv | text | Sí | — | Dígito de verificación | `8` |
| tax_regime | text | No | VAT_RESPONSIBLE, NOT_VAT_RESPONSIBLE, SIMPLE_REGIME | Régimen | `NOT_VAT_RESPONSIBLE` |
| address | text | No | — | Dirección | `Cra 10 # 20-30` |
| city_code | text | No | Código DANE | Municipio | `66001` (Pereira) |
| phone | text | Sí | — | Teléfono | `+573101234567` |
| email | text | No | — | Correo de facturación | `facturacion@lospumas.co` |
| data_policy_version | text | Sí | — | Versión de su política de datos | `1.0` |
| dpa_accepted_version | text | Sí | — | Contrato de transmisión aceptado | `2026-11` |
| dpa_accepted_at | timestamptz | Sí | — | Aceptación | `2026-11-15 10:00-05` |
| invoicing_provider | text | Sí | ALEGRA, FACTUS, DATAICO | Proveedor | `FACTUS` |
| invoicing_credentials_ref | text | Sí | Referencia a Vault, nunca la llave | Credenciales | `vault:factus_2000_0001` |

#### Plataforma

**`platform_admins`**

| Campo | Tipo | Nulo | Reglas | Descripción | Ejemplo |
|---|---|---|---|---|---|
| user_id | uuid | No | PK, FK → auth.users | Administrador de plataforma | `1000…0010` |

**`platform_plans`**

| Campo | Tipo | Nulo | Reglas | Descripción | Ejemplo |
|---|---|---|---|---|---|
| code | text | No | Único; FREE, BASIC, PRO (o PILOT) | Código | `BASIC` |
| name | text | No | — | Nombre | `Básico` |
| price_monthly | numeric(12,2) | No | ≥ 0 | Precio | `59900.00` |
| limits | jsonb | No | Default `{}` | Límites | `{"max_players":50,"max_members":3}` |
| features | jsonb | No | Default `{}` | Funciones | `{"invoicing":true,"white_label":true,"custom_domain":false}` |
| is_public | boolean | No | Default true | Visible en precios | `true` |
| is_active | boolean | No | Default true | Contratable | `true` |

**`tenant_subscriptions`**

| Campo | Tipo | Nulo | Reglas | Descripción | Ejemplo |
|---|---|---|---|---|---|
| tenant_id | uuid | No | FK → tenants; una vigente por tenant | Academia | `2000…0001` |
| plan_id | uuid | No | FK → platform_plans | Plan | `6000…0002` |
| status | text | No | TRIALING, ACTIVE, PAST_DUE, CANCELED | Estado | `ACTIVE` |
| price_override | numeric(12,2) | Sí | — | Precio especial | `29950.00` |
| trial_ends_at | timestamptz | Sí | — | Fin de prueba | `null` |
| current_period_start | date | No | — | Inicio del periodo | `2026-12-01` |
| current_period_end | date | No | — | Fin del periodo | `2026-12-31` |
| canceled_at | timestamptz | Sí | — | Cancelación | `null` |
| notes | text | Sí | — | Notas | `Piloto 50% primeros 3 meses` |

**`platform_payments`**

| Campo | Tipo | Nulo | Reglas | Descripción | Ejemplo |
|---|---|---|---|---|---|
| subscription_id | uuid | No | FK → tenant_subscriptions | Suscripción | `7000…0001` |
| amount | numeric(12,2) | No | > 0 | Monto | `29950.00` |
| period | text | No | `YYYY-MM` | Periodo | `2026-12` |
| method | text | No | CASH, TRANSFER, NEQUI, DAVIPLATA, CARD | Medio | `NEQUI` |
| reference | text | Sí | — | Referencia | `M1234567` |
| paid_at | timestamptz | No | — | Fecha de pago | `2026-12-02 18:30-05` |
| registered_by | uuid | No | FK → auth.users | Quién lo registró | `1000…0010` |

#### Personas

**`people`** — todas las personas de la academia

| Campo | Tipo | Nulo | Reglas | Descripción | Ejemplo |
|---|---|---|---|---|---|
| first_name | text | No | — | Nombres | `Juan` |
| last_name | text | No | — | Apellidos | `Pérez Gómez` |
| birth_date | date | Sí | Obligatorio para jugadores (API) | Nacimiento | `2016-05-14` |
| document_type | text | Sí | CC, TI, RC, CE, PA | Tipo de documento | `TI` |
| document_number | text | Sí | Único `(tenant_id, document_type, document_number)` | Número | `1088123456` |
| phone | text | Sí | — | Celular (en menores, normalmente vacío) | `null` |
| email | text | Sí | — | Correo | `null` |
| user_id | uuid | Sí | FK → auth.users | Cuenta, si tiene | `null` |
| anonymized_at | timestamptz | Sí | — | Anonimización a solicitud | `null` |

**`guardians`** — rol de acudiente (1 a 1 con people)

| Campo | Tipo | Nulo | Reglas | Descripción | Ejemplo |
|---|---|---|---|---|---|
| person_id | uuid | No | PK, FK compuesta → people | Persona | `9000…0001` (María) |
| invoice_name | text | Sí | Vacío = nombre de people | Facturar a otro nombre | `null` |
| invoice_document_type | text | Sí | CC, NIT, CE | Documento de facturación | `null` |
| invoice_document_number | text | Sí | — | Número | `null` |
| invoice_email | text | Sí | Obligatorio para facturar | Correo de facturas | `maria.gomez@mail.com` |
| address | text | Sí | — | Dirección | `Calle 5 # 8-12` |
| city_code | text | Sí | Código DANE | Municipio | `66001` |
| notify_channel | text | No | WHATSAPP, EMAIL | Canal de avisos | `WHATSAPP` |

**`players`** — rol de jugador (1 a 1 con people)

| Campo | Tipo | Nulo | Reglas | Descripción | Ejemplo |
|---|---|---|---|---|---|
| person_id | uuid | No | PK, FK compuesta → people | Persona | `9000…0002` (Juan) |
| dominant_foot | text | Sí | RIGHT, LEFT, BOTH | Pie dominante | `LEFT` |
| status | text | No | ACTIVE, INACTIVE, GRADUATED | Estado | `ACTIVE` |
| joined_at | date | No | — | Ingreso como jugador | `2027-01-10` |
| attributes | jsonb | No | Default `{}` | Extras de la academia | `{"talla_uniforme":"M"}` |

**`player_positions`** — PK `(player_id, position)`

| Campo | Tipo | Nulo | Reglas | Descripción | Ejemplo |
|---|---|---|---|---|---|
| player_id | uuid | No | PK, FK compuesta → players | Jugador | `9000…0002` |
| position | text | No | PK; GOALKEEPER, DEFENDER, MIDFIELDER, FORWARD | Posición | `MIDFIELDER` |
| is_primary | boolean | No | Una principal por jugador (único parcial) | Principal | `true` |

Juan: `MIDFIELDER` (principal) y `FORWARD` (secundaria).

**`guardian_links`** — PK `(guardian_id, player_id)`

| Campo | Tipo | Nulo | Reglas | Descripción | Ejemplo |
|---|---|---|---|---|---|
| guardian_id | uuid | No | PK, FK compuesta → guardians | Acudiente | `9000…0001` (María) |
| player_id | uuid | No | PK, FK compuesta → players | Jugador | `9000…0002` (Juan) |
| relationship | text | No | MOTHER, FATHER, GRANDPARENT, UNCLE_AUNT, SELF, OTHER | Parentesco | `MOTHER` |
| is_primary | boolean | No | Un principal por jugador (único parcial) | Responsable de la cuenta | `true` |
| receives_notifications | boolean | No | Default true | Recibe avisos | `true` |
| is_emergency_contact | boolean | No | Default false | Contacto de emergencia | `true` |

Juan tiene dos filas: María (`MOTHER`, principal) y Andrés (`FATHER`, secundario).

**`person_health`** — datos sensibles (1 a 1 con people; RLS solo OWNER y ADMIN)

| Campo | Tipo | Nulo | Reglas | Descripción | Ejemplo |
|---|---|---|---|---|---|
| person_id | uuid | No | PK, FK compuesta → people | Persona | `9000…0002` |
| health_insurer | text | Sí | — | EPS | `Sura EPS` |
| allergies | text | Sí | — | Alergias | `Penicilina` |
| medical_conditions | text | Sí | — | Condiciones | `Asma leve` |
| emergency_notes | text | Sí | — | Indicaciones | `Usa inhalador; está en su maleta` |
| consent_id | uuid | No | FK → data_consents (propósito HEALTH) | Autorización que respalda | `a000…0002` |

**`data_consents`** — autorizaciones (no se borran; se revocan)

| Campo | Tipo | Nulo | Reglas | Descripción | Ejemplo |
|---|---|---|---|---|---|
| subject_person_id | uuid | No | FK compuesta → people | Titular de los datos | `9000…0002` (Juan) |
| granted_by_person_id | uuid | No | FK compuesta → people | Quién autoriza | `9000…0001` (María) |
| purpose | text | No | GENERAL, HEALTH, IMAGES | Propósito | `HEALTH` |
| policy_version | text | No | — | Versión del texto | `1.0` |
| channel | text | No | APP, PAPER, WHATSAPP | Medio | `APP` |
| evidence_path | text | Sí | Ruta en Storage | Soporte escaneado | `null` |
| granted_at | timestamptz | No | — | Otorgada | `2027-01-10 09:00-05` |
| revoked_at | timestamptz | Sí | — | Revocada | `null` |

#### Grupos

**`groups`**

| Campo | Tipo | Nulo | Reglas | Descripción | Ejemplo |
|---|---|---|---|---|---|
| name | text | No | — | Nombre | `Sub-10 A` |
| category | text | No | Texto libre | Categoría | `Sub-10` |
| birth_year_from | smallint | Sí | — | Año de nacimiento desde | `2016` |
| birth_year_to | smallint | Sí | ≥ birth_year_from | Hasta | `2017` |
| schedule_template_id | uuid | Sí | FK compuesta → schedule_templates; al crear, la plantilla por defecto; vacío = sin horario fijo | Horario | `b300…0001` (Horario estándar) |
| coach_member_id | uuid | Sí | FK compuesta → tenant_members | Entrenador | `3000…0003` (Diego) |
| capacity | smallint | Sí | > 0 | Cupo | `25` |
| is_active | boolean | No | Default true | Activo | `true` |

**`group_assignments`**

| Campo | Tipo | Nulo | Reglas | Descripción | Ejemplo |
|---|---|---|---|---|---|
| group_id | uuid | No | FK compuesta → groups | Grupo | `b000…0001` |
| player_id | uuid | No | FK compuesta → players; único vigente por grupo | Jugador | `9000…0002` |
| jersey_number | smallint | Sí | 1 a 99; único vigente por grupo | Camiseta | `10` |
| start_date | date | No | — | Desde | `2027-01-10` |
| end_date | date | Sí | Vacío = vigente | Hasta | `null` |

**`venues`** — lugares de entrenamiento (canchas)

| Campo | Tipo | Nulo | Reglas | Descripción | Ejemplo |
|---|---|---|---|---|---|
| name | text | No | Único por tenant entre no borrados (sin distinguir mayúsculas) | Nombre | `La Villa` |
| address | text | Sí | — | Dirección | `Villa Olímpica, Cra 12 # 30-15` |
| city | text | Sí | — | Ciudad | `Pereira` |
| maps_url | text | Sí | URL | Enlace para llegar | `https://maps.app.goo.gl/…` |
| notes | text | Sí | — | Indicaciones | `Entrada por la puerta 3` |
| is_active | boolean | No | Default true; no se desactiva con franjas vigentes | Activo | `true` |

Ejemplo: `b200…0001` La Villa · `b200…0002` Ukumari.

**`schedule_templates`** — plantillas de horario (el "horario estándar" y sus variantes)

| Campo | Tipo | Nulo | Reglas | Descripción | Ejemplo |
|---|---|---|---|---|---|
| name | text | No | Único por tenant entre no borrados | Nombre | `Horario estándar` |
| is_default | boolean | No | Solo una por tenant (único parcial) | La que toman los grupos nuevos | `true` |
| is_active | boolean | No | No se desactiva si la usa algún grupo activo | Activa | `true` |

Ejemplo: `b300…0001` Horario estándar (por defecto) · `b300…0002` Juvenil · `b300…0003` Porteros.

**`schedule_template_slots`** — franjas semanales de una plantilla

| Campo | Tipo | Nulo | Reglas | Descripción | Ejemplo |
|---|---|---|---|---|---|
| template_id | uuid | No | FK compuesta → schedule_templates | Plantilla | `b300…0001` |
| weekday | smallint | No | 1 = lunes … 7 = domingo (ISO 8601) | Día | `2` (martes) |
| venue_id | uuid | No | FK compuesta → venues | Lugar | `b200…0001` (La Villa) |
| start_time | time | No | Hora local de la academia (`tenants.timezone`) | Inicio | `15:30` |
| end_time | time | No | > start_time | Fin | `17:30` |
| area | text | Sí | — | Cancha o zona dentro del lugar | `Cancha 2` |
| valid_from | date | No | — | Vigente desde | `2027-01-10` |
| valid_to | date | Sí | Vacío = vigente; ≥ valid_from | Vigente hasta | `null` |

Ejemplo (Horario estándar, todos los grupos formativos):

| Día | Hora | Lugar | Grupos que la usan |
|---|---|---|---|
| Martes y jueves | 3:30–5:30 p. m. | La Villa | Sub-8, Sub-10, Sub-12 |
| Miércoles y viernes | 3:00–5:00 p. m. | Ukumari | Sub-8, Sub-10, Sub-12 |

La plantilla "Juvenil" (lunes y miércoles 6:00–8:00 p. m., Ukumari) la usan Sub-15 y Sub-17. Cambiar el estándar ("desde el 1 de febrero los jueves son en Ukumari") cierra la franja actual (`valid_to = 2027-01-31`) y crea la nueva (`valid_from = 2027-02-01`): un solo cambio para todos los grupos que la usan.

#### Cobros

**`billing_concepts`**

| Campo | Tipo | Nulo | Reglas | Descripción | Ejemplo |
|---|---|---|---|---|---|
| code | text | No | Único por tenant entre no borrados; MAYÚSCULAS | Código | `MONTHLY_SUB10` |
| name | text | No | — | Nombre | `Mensualidad Sub-10` |
| category | text | No | MONTHLY_FEE, ENROLLMENT_FEE, UNIFORM, TOURNAMENT, OTHER | Categoría (reportes) | `MONTHLY_FEE` |
| billing_period | text | No | MONTHLY, ONCE | Periodicidad | `MONTHLY` |
| default_price | numeric(12,2) | No | ≥ 0 | Precio de lista | `80000.00` |
| is_active | boolean | No | Default true | Activo | `true` |

Otros conceptos de Los Pumas: `ENROLLMENT_2027` (ENROLLMENT_FEE, ONCE, 50.000) y `UNIFORM_KIT` (UNIFORM, ONCE, 120.000).

**`enrollment_packages`**

| Campo | Tipo | Nulo | Reglas | Descripción | Ejemplo |
|---|---|---|---|---|---|
| name | text | No | — | Nombre | `Promo enero 2027` |
| description | text | Sí | — | Descripción | `Primeros 3 meses con 25% de descuento` |
| valid_from | date | Sí | — | Vigente desde | `2027-01-01` |
| valid_to | date | Sí | ≥ valid_from | Hasta | `2027-01-31` |
| is_active | boolean | No | Default true | Activo | `true` |

**`package_items`** — PK `(package_id, concept_id)`

| Campo | Tipo | Nulo | Reglas | Descripción | Ejemplo |
|---|---|---|---|---|---|
| package_id | uuid | No | PK, FK compuesta → enrollment_packages | Paquete | `d100…0002` (Promo enero) |
| concept_id | uuid | No | PK, FK compuesta → billing_concepts | Concepto | `d000…0001` (Mensualidad) |
| price | numeric(12,2) | Sí | ≥ 0; vacío = precio de lista | Precio en el paquete | `60000.00` |
| promo_months | smallint | Sí | > 0; solo conceptos MONTHLY | Meses con precio especial | `3` |
| quantity | smallint | No | Default 1; > 0 | Cantidad | `1` |

**`enrollments`**

| Campo | Tipo | Nulo | Reglas | Descripción | Ejemplo |
|---|---|---|---|---|---|
| player_id | uuid | No | FK compuesta → players | Jugador | `9000…0002` |
| package_id | uuid | Sí | FK compuesta → enrollment_packages | Paquete de origen | `d100…0002` |
| billing_day | smallint | No | 1 a 28 | Día de cobro | `5` |
| start_date | date | No | — | Inicio | `2027-01-10` |
| end_date | date | Sí | — | Fin | `null` |
| status | text | No | ACTIVE, PAUSED, ENDED | Estado | `ACTIVE` |

**`enrollment_items`** — conceptos recurrentes de la inscripción

| Campo | Tipo | Nulo | Reglas | Descripción | Ejemplo |
|---|---|---|---|---|---|
| enrollment_id | uuid | No | FK compuesta → enrollments | Inscripción | `e000…0001` |
| concept_id | uuid | No | FK compuesta → billing_concepts (MONTHLY) | Concepto | `d000…0001` |
| price | numeric(12,2) | No | ≥ 0; copiado del paquete | Precio pactado | `60000.00` |
| regular_price | numeric(12,2) | Sí | — | Precio después de la promoción | `80000.00` |
| promo_until_period | text | Sí | `YYYY-MM` | Último periodo con promoción | `2027-03` |
| discount_reason | text | Sí | Obligatorio si difiere del precio de lista | Motivo | `Promo enero 2027` |
| start_period | text | No | `YYYY-MM` | Primer periodo | `2027-01` |
| end_period | text | Sí | `YYYY-MM` | Último periodo | `null` |

**`charges`** — lo que se debe

| Campo | Tipo | Nulo | Reglas | Descripción | Ejemplo |
|---|---|---|---|---|---|
| enrollment_item_id | uuid | Sí | FK compuesta → enrollment_items; único `(enrollment_item_id, period)` | Origen recurrente | `e100…0001` |
| player_id | uuid | Sí | FK compuesta → players | Jugador | `9000…0002` |
| concept_id | uuid | No | FK compuesta → billing_concepts | Concepto | `d000…0001` |
| responsible_guardian_id | uuid | No | FK compuesta → guardians; principal al generar (histórico) | Responsable | `9000…0001` (María) |
| description | text | No | — | Descripción | `Mensualidad Sub-10 enero 2027` |
| period | text | Sí | `YYYY-MM`; vacío en únicos | Periodo | `2027-01` |
| amount | numeric(12,2) | No | ≥ 0; histórico | Monto | `60000.00` |
| due_date | date | No | — | Vencimiento | `2027-01-05` |
| status | text | No | PENDING, PARTIAL, PAID, VOID | Estado ("vencido" se calcula) | `PENDING` |
| void_reason | text | Sí | Obligatorio si VOID | Motivo de anulación | `null` |

Ejemplo de cobro suelto: Uniforme completo de Juan, sin `enrollment_item_id`, $120.000, vence `2027-02-15`, `PENDING`.

**`payments`** — lo que se pagó

| Campo | Tipo | Nulo | Reglas | Descripción | Ejemplo |
|---|---|---|---|---|---|
| payer_guardian_id | uuid | No | FK compuesta → guardians; vinculado a los jugadores de los cobros | Quién paga | `9000…0004` (Andrés) |
| amount | numeric(12,2) | No | > 0 | Monto | `100000.00` |
| method | text | No | CASH, TRANSFER, NEQUI, DAVIPLATA, CARD | Medio | `NEQUI` |
| reference | text | Sí | — | Referencia | `M98765432` |
| receipt_path | text | Sí | Ruta en Storage | Comprobante | `receipts/2000…0001/c000…0015.jpg` |
| paid_at | timestamptz | No | — | Fecha | `2027-01-12 19:10-05` |
| registered_by_member_id | uuid | No | FK compuesta → tenant_members | Quién registró | `3000…0003` (Diego) |
| status | text | No | CONFIRMED, REVERSED | Estado | `CONFIRMED` |
| notes | text | Sí | — | Notas | `Lo entregó la abuela en efectivo` |

**`payment_allocations`** — reparto del pago

| Campo | Tipo | Nulo | Reglas | Descripción | Ejemplo |
|---|---|---|---|---|---|
| payment_id | uuid | No | FK compuesta → payments | Pago | `c000…0015` |
| charge_id | uuid | No | FK compuesta → charges | Cobro | `f000…0040` |
| amount | numeric(12,2) | No | > 0; Σ ≤ pago; Σ ≤ saldo del cobro | Monto aplicado | `60000.00` |

El pago de $100.000 de Andrés: $60.000 a la mensualidad de enero de Juan (queda PAID) y $40.000 al uniforme (queda PARTIAL, saldo $80.000).

**`invoices`**

| Campo | Tipo | Nulo | Reglas | Descripción | Ejemplo |
|---|---|---|---|---|---|
| payment_id | uuid | No | Único; FK compuesta → payments | Pago facturado | `c000…0015` |
| provider | text | No | ALEGRA, FACTUS, DATAICO | Proveedor | `FACTUS` |
| external_id | text | Sí | — | Id en el proveedor | `INV-77812` |
| number | text | Sí | — | Número | `FE-1024` |
| cufe | text | Sí | — | Código único DIAN | `a1b2c3…` |
| status | text | No | PENDING, ISSUED, REJECTED | Estado | `ISSUED` |
| pdf_path | text | Sí | Ruta en Storage | PDF | `invoices/2000…0001/FE-1024.pdf` |
| error_message | text | Sí | — | Error del proveedor | `null` |
| issued_at | timestamptz | Sí | — | Emisión | `2027-01-12 19:15-05` |

### 5.5 Reglas de integridad clave

| Regla | Implementación |
|---|---|
| Un usuario, una membresía por tenant | Único `(tenant_id, user_id)` |
| Una suscripción vigente por tenant | Único parcial `tenant_id where status <> 'CANCELED'` |
| Un acudiente principal por jugador | Único parcial `guardian_links (player_id) where is_primary` |
| Una posición principal por jugador | Único parcial `player_positions (player_id) where is_primary` |
| Número de camiseta único por grupo (vigentes) | Único parcial `(group_id, jersey_number) where end_date is null` |
| Jugador una vez por grupo (vigente) | Único parcial `(group_id, player_id) where end_date is null` |
| Una plantilla de horario por defecto por tenant | Único parcial `schedule_templates (tenant_id) where is_default` |
| Franjas de una plantilla sin cruces el mismo día | Restricción de exclusión (`btree_gist`): `template_id =`, `weekday =`, rango de horas `&&`, rango de vigencia `&&` |
| Lugar con franjas vigentes no se desactiva | API (409 `VENUE_IN_USE`) |
| Plantilla usada por grupos activos no se desactiva | API (409 `SCHEDULE_TEMPLATE_IN_USE`) |
| Una mensualidad por concepto recurrente y periodo | Único `(enrollment_item_id, period)` |
| Persona sin duplicar por documento | Único parcial `(tenant_id, document_type, document_number) where document_number is not null and deleted_at is null` |
| Únicos de catálogos ignoran los borrados | Todo único en tablas con borrado lógico es parcial `where deleted_at is null` (nombre del lugar, código del concepto, nombre de la plantilla) |
| Sin borrado físico accidental | `revoke delete` a `app_api` en tablas con borrado lógico, financieras y legales |
| Catálogo en uso no se borra | API: concepto con cobros, lugar o plantilla con franjas, grupo con asignaciones → 409 `*_IN_USE`; se desactiva (`is_active = false`) |
| Datos de salud con autorización | `person_health.consent_id` obligatorio |
| Factura única por pago | Único `invoices.payment_id` |
| Cambio de pagador bloqueado con factura vigente | Trigger en `payments` (factura `PENDING` o `ISSUED`) |
| Asignaciones ≤ pago y ≤ saldo del cobro | API o trigger |

### 5.6 Valores de listas cerradas

| Campo | Valores |
|---|---|
| tenants.business_type | ACADEMY, GYM, DAYCARE, OTHER |
| tenants.status | ACTIVE, SUSPENDED |
| tenant_members.role | OWNER, ADMIN, STAFF, VIEWER |
| tenant_members.status | ACTIVE, DISABLED |
| tenant_invitations.role | ADMIN, STAFF, VIEWER |
| audit_logs.action | CREATE, UPDATE, DELETE, RESTORE, LOGIN, INVITE |
| audit_logs.actor_type | USER, SYSTEM |
| tenant_legal_profiles.tax_id_type | NIT, CC |
| tenant_legal_profiles.tax_regime | VAT_RESPONSIBLE, NOT_VAT_RESPONSIBLE, SIMPLE_REGIME |
| invoicing_provider / invoices.provider | ALEGRA, FACTUS, DATAICO |
| platform_plans.code | FREE, BASIC, PRO |
| tenant_subscriptions.status | TRIALING, ACTIVE, PAST_DUE, CANCELED |
| method (pagos) | CASH, TRANSFER, NEQUI, DAVIPLATA, CARD |
| people.document_type | CC, TI, RC, CE, PA |
| guardians.invoice_document_type | CC, NIT, CE |
| guardians.notify_channel | WHATSAPP, EMAIL |
| players.dominant_foot | RIGHT, LEFT, BOTH |
| players.status | ACTIVE, INACTIVE, GRADUATED |
| player_positions.position | GOALKEEPER, DEFENDER, MIDFIELDER, FORWARD |
| guardian_links.relationship | MOTHER, FATHER, GRANDPARENT, UNCLE_AUNT, SELF, OTHER |
| data_consents.purpose | GENERAL, HEALTH, IMAGES |
| data_consents.channel | APP, PAPER, WHATSAPP |
| billing_concepts.category | MONTHLY_FEE, ENROLLMENT_FEE, UNIFORM, TOURNAMENT, OTHER |
| billing_concepts.billing_period | MONTHLY, ONCE |
| enrollments.status | ACTIVE, PAUSED, ENDED |
| charges.status | PENDING, PARTIAL, PAID, VOID ("vencido" se calcula) |
| payments.status | CONFIRMED, REVERSED |
| invoices.status | PENDING, ISSUED, REJECTED |

En minúsculas a propósito: `audit_logs.entity`, `tenants.timezone`, `tenants.slug`, `groups.category`.

Números, no texto: `schedule_template_slots.weekday` (1 = lunes … 7 = domingo, ISO 8601).

### 5.7 Vistas

- `v_charge_balances` (`security_invoker = true`): monto, abonado, saldo, `is_overdue`.
- `v_account_statements`: estado de cuenta por acudiente (por definir).
- "Quién entrena un día" no es vista: es una consulta parametrizada por fecha (día de la semana y vigencia en la zona horaria de la academia).
- Reglas: siempre `security_invoker`; siempre con `tenant_id`; mapeadas en EF como entidades sin clave que implementan `ITenantEntity`; creadas en migraciones.

---

## 6. Convenciones

### 6.1 Código .NET

- Enums en PascalCase; conversor `UpperSnakeEnumConverter<T>` (diccionarios precalculados) aplicado a todos los enums en un bucle; nunca guardar el número.
- Test que compara cada enum con su `check`.
- Sin repositorios sobre EF; sin mediador obligatorio; mapeos manuales (o Mapperly).
- Reglas de negocio devuelven `Result` con `Error(Code, Title, Detail, Status)`; no excepciones.
- Nombres en la base: `snake_case` (`EFCore.NamingConventions`). Fechas en UTC (`timestamptz`).
- Configuración: `appsettings.json` sin secretos; User Secrets en local; variables de entorno (`Seccion__Clave`) en Dokploy; patrón Options.

### 6.2 API REST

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

**Respuestas:** recurso directo sin envoltorio; listas `{ items, page, pageSize, totalCount, totalPages }`; `?page&pageSize` (máx. 100), filtros con coma, `?sort=-campo`, `?search=`.

**JSON:** propiedades camelCase; enums `SnakeCaseUpper`; ids uuid; fechas ISO 8601 (`2026-12-05`, `2026-12-04T00:10:00Z`); dinero número + `currency`; `null` explícito; booleanos `is/has/can`.

**Headers:** `Authorization: Bearer`; `Idempotency-Key` (obligatorio en `POST /payments`); `If-Match`/`ETag` (concurrencia con `xmin`); `X-Request-Id`; `Retry-After`.

**Errores:** Problem Details (RFC 9457), `application/problem+json`, con `type`, `title`, `status`, `detail` (español), `instance`, `code` (MAYÚSCULAS), `traceId`, `errors` (validación). Recurso de otra academia → 404. Los 500 sin detalles internos.

**Catálogo inicial de códigos:** VALIDATION_ERROR (400), UNAUTHENTICATED (401), INSUFFICIENT_ROLE (403), TENANT_SUSPENDED (403), PLAN_FEATURE_DISABLED (403), RESOURCE_NOT_FOUND (404), CHARGE_ALREADY_PAID (409), ALLOCATION_EXCEEDS_BALANCE (409), PAYER_NOT_LINKED (409), PAYMENT_ALREADY_INVOICED (409), JERSEY_NUMBER_TAKEN (409), VENUE_NAME_TAKEN (409), VENUE_IN_USE (409), SCHEDULE_TEMPLATE_IN_USE (409), SCHEDULE_OVERLAP (422), CONCURRENCY_CONFLICT (412), PLAN_LIMIT_REACHED (422), RATE_LIMITED (429), INTERNAL_ERROR (500).

**Pruebas manuales:** Scalar (solo en Development) con esquema Bearer; token desde `POST /auth/v1/token?grant_type=password` de Supabase local; endpoint `/dev/me`.

**Contratos**
- El contrato de la API es el OpenAPI que genera el código (Minimal APIs); no se escribe YAML a mano.
- Se versiona en `apps/api/openapi/v1.json`. CI lo regenera y falla si no coincide: todo cambio de contrato se ve en el diff del PR.
- Cada historia entrega su contrato (endpoint, petición, respuesta, errores) y cada épica tiene su mapa de endpoints (ver 7.1).
- Los clientes del móvil y de la web (`packages/api-client`) se generan desde ese archivo.
- Un cambio que rompe un contrato entregado se anota en *Impacto en arquitectura* de la historia.

**Borrado**
- `DELETE` solo existe en catálogos y personas, y hace borrado lógico → 204. Un recurso borrado responde 404.
- Un catálogo en uso no se borra → 409 `*_IN_USE`; se desactiva con `PATCH { isActive: false }`.
- Lo financiero no tiene `DELETE`: se anula (`/void`, `/reverse`).

### 6.3 Estrategia de pruebas

**Principio:** solo lo que puede romperse en silencio merece un test automatizado. Cada criterio de aceptación se marca según cómo se verifica.

| Marca | Tipo | Qué prueba | Base de datos |
|---|---|---|---|
| `[Unit]` | Unitaria | Una pieza aislada (conversor, interceptor, regla) | Ninguna |
| `[Arq]` | Arquitectura | Reglas de dependencias entre proyectos (NetArchTest) | Ninguna |
| `[Int]` | Integración | La API en memoria (`WebApplicationFactory`) con su configuración real, contra PostgreSQL real | PostgreSQL de prueba (Testcontainers) |
| `[E2E]` | Punta a punta | Lo que requiere los servicios de Supabase (Auth real, API REST con *anon key*) | Supabase local completo (`supabase start`) |
| `[V]` | Verificación ejecutable | Build, migraciones, escáner de secretos en CI | — |
| `[M]` | Revisión manual | Archivos, documentación, configuración inicial; una vez, en el PR | — |

**Base de datos de prueba**
- **Testcontainers** levanta un contenedor con la imagen `supabase/postgres` (incluye el esquema `auth` y los roles `authenticated` y `anon`), una vez por corrida.
- Sobre él se aplican: migraciones de EF Core → SQL de `database/` (funciones, políticas, vistas) → rol `app_api` → seed.
- Cada test crea sus propios datos con uuid nuevos (o usa el seed) para no depender de otros tests. Si hace falta limpiar entre tests: Respawn.
- **No se usan** EF Core InMemory ni SQLite (no tienen RLS, `check` ni el SQL real), ni la base de Supabase en la nube.

**Tokens en las pruebas**
- Integración: la API de prueba acepta tokens firmados con una llave de prueba; los tests generan tokens válidos, vencidos, alterados o de otro emisor. RLS funciona igual porque el interceptor usa el `sub` del usuario autenticado.
- E2E: tokens reales emitidos por Supabase Auth local.

**Proyectos**

```
tests/
├── AcademyPlatform.UnitTests/            → sin Docker
├── AcademyPlatform.Architecture.Tests/   → sin Docker
├── AcademyPlatform.Integration.Tests/    → Testcontainers (supabase/postgres)
└── AcademyPlatform.E2E.Tests/            → requiere `supabase start`
```

Nombres de test que se leen como criterios: `MiembroDeshabilitado_RecibeNotFound`, `Rls_BlocksCrossTenantRead_WhenQueryFilterIsBypassed`.

**Comandos**

| Comando | Qué corre | Cuándo |
|---|---|---|
| `dotnet test --filter Category!=E2E` | Unit, arquitectura e integración | Siempre y en cada PR |
| `dotnet test --filter Category=E2E` | E2E | Antes de desplegar o en un paso aparte de CI |

**Pruebas del móvil (mínimas)**

Misma regla que la web: solo la lógica que puede romperse en silencio. Los criterios de aceptación los cubre la API; el cliente generado actúa como prueba de contrato.

| Tipo | Herramienta | Alcance | Cantidad |
|---|---|---|---|
| Unitarias | Jest (`jest-expo`) + React Native Testing Library | Redirecciones de sesión y academia, cliente de API (token + tenantId), traducción de errores, 401. Después, solo lógica de dinero (reparto de un pago) | 7 en E0-M |
| De componente | — | No se hacen por defecto | 0 |
| E2E | Maestro | Solo los flujos que no pueden fallar en el piloto | 2 |

Flujos E2E del móvil:
1. **Humo de acceso:** login → selector de academia → inicio.
2. **Pago parcial:** registrar un pago aplicado a un cobro y ver el saldo actualizado.

Se ejecutan en un emulador contra la API y Supabase local; en CI, más adelante (requieren un emulador en el runner). Durante el piloto, antes de cada build de *preview*.

**Pruebas de la web:** se activan cuando se construya la web (después del piloto), con la política de abajo.

**Pruebas de la web (mínimas)**

Regla: en la web solo se prueba la lógica que puede romperse en silencio. Los criterios de aceptación ya los cubren los tests de la API, y el cliente generado desde el OpenAPI actúa como prueba de contrato (si la API cambia, la web no compila).

| Tipo | Herramienta | Alcance | Cantidad |
|---|---|---|---|
| Unitarias | Vitest | Guards, interceptores, traducción de errores. Fuera de E0-W, solo lógica de dinero (por ejemplo, el reparto de un pago) | 7 en E0-W; después, solo si la historia trae lógica de cálculo |
| De componente | — | No se hacen por defecto | 0 |
| E2E de interfaz | Playwright | Solo los flujos que no pueden fallar en el piloto | 2 |

Flujos E2E:
1. **Humo de acceso:** login → selector de academia → panel.
2. **Pago parcial:** registrar un pago aplicado a un cobro y ver el saldo actualizado en el estado de cuenta.

No se prueban: maquetado, clases de Tailwind, apariencia de PrimeNG, pantallas de solo lectura.

Organización: unitarias junto al archivo (`*.spec.ts`), HTTP simulado con `HttpTestingController`, `await fixture.whenStable()` (app sin zone.js). E2E en `apps/web/e2e/`, con selectores `data-testid` o por rol, sobre el seed de Supabase local. Unitarias en `web.yml`; E2E de Playwright en `e2e.yml`, junto con las E2E de la API.

**Integración continua (GitHub Actions)**
- El repositorio es **público**: los runners estándar de GitHub son gratis e ilimitados en repositorios públicos.
- `api.yml` (si cambia `apps/api/**` o `database/**`): build → unit + arquitectura + integración (runner `ubuntu-latest`, con Docker para Testcontainers).
- `mobile.yml` (si cambia `apps/mobile/**` o `packages/**`): typecheck, lint (incluye límites de importación), tests unitarios, verificación del cliente generado.
- `web.yml` (si cambia `apps/web/**` o `packages/**`; cuando exista la web): build, lint, tests unitarios.
- `security.yml` (siempre): gitleaks.
- `e2e.yml` al fusionar a `main` o a mano: instala la CLI de Supabase, `supabase start`, seed, E2E.
- Caché de paquetes NuGet; `concurrency` para cancelar ejecuciones viejas; filtro de rutas para no correr tests si solo cambian `docs/**` o `*.md`.

**Consideraciones por ser un repositorio público**
- Ningún secreto en el código, el historial ni los workflows: gitleaks en CI y revisión en cada PR.
- La llave `service_role`, las credenciales de facturación y la llave de licencia de PrimeNG nunca se escriben en el repositorio (solo variables de entorno, Vault o secretos de GitHub).
- El seed y los ejemplos usan solo datos ficticios (`@test.com`, documentos inventados).
- No usar runners propios (self-hosted) en el repositorio público: un PR externo podría ejecutar código en esa máquina.
- Los workflows que corren con PRs de terceros no deben tener acceso a secretos (`pull_request`, no `pull_request_target`).
- Licencia del repositorio: definir cuál (o dejarlo sin licencia si no se quiere permitir su reutilización).

### 6.4 Convenciones del frontend (Angular)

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
- **Pruebas:** mínimas, según la sección 6.3 (unitarias de lógica con Vitest y 2 flujos E2E con Playwright).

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

### 6.5 Convenciones del móvil (Expo · React Native)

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
| Pruebas | Jest (`jest-expo`) · Maestro | Mínimas (6.3) |

**Reglas**
- **Rutas delgadas:** cada archivo de `app/` solo monta la pantalla de su feature; la lógica vive en `src/features/`.
- **Estructura `features/` + `shared/`** con las mismas reglas que la web: una feature no importa otra; `shared/` no importa features. Verificado con lint.
- **Academia activa** en `shared/tenant` (Zustand + SecureStore), no en la ruta. `shared/api` arma `/api/v1/tenants/{tenantId}/...` en cada llamada.
- **API** solo a través de `packages/api-client`; errores por `code` con los mensajes de `packages/domain`.
- **Marca blanca:** al elegir la academia se aplica su color primario a los tokens del tema.
- **Diseño:** pensado para usar con una mano en la cancha: acciones principales al alcance del pulgar, pocos campos por paso, teclado numérico en montos, barra inferior (Inicio · Jugadores · Pagos · Más).
- **Variables `EXPO_PUBLIC_*`:** solo valores públicos (URL de la API, URL y *anon key* de Supabase). Nunca secretos: quedan dentro de la app.
- **Comprobantes:** foto con la cámara o la galería (Expo SDK), subida mediante la API (`IFileStorage` arma la ruta con el tenant).
- **Enlaces profundos:** `invite/[token]` abre la aceptación de invitación desde el correo o WhatsApp.

**Ciclo de trabajo**
1. Desarrollo: `npx expo start` en Windows; la app en el celular (Expo Go al inicio, *development build* después).
2. Piloto: build *preview* en la nube → TestFlight (iPhone) y prueba interna (Android).
3. Correcciones del piloto: Expo Update (sin nueva revisión de las tiendas, solo para cambios de JavaScript).
4. Publicación: Expo Submit a las tiendas (Apple USD 99/año; Google USD 25 una vez).

---

## 7. Épicas e historias de usuario

### 7.1 Cómo se trabaja el backlog

Todo el backlog vive en este documento (no hay archivos aparte por épica). Al terminar una historia, su PR actualiza aquí su **Estado**.

**Formato de la épica**

| Campo | Contenido |
|---|---|
| Descripción | Objetivo en una frase + **Incluye** / **No incluye** |
| Criterios de aceptación | De 2 a 4 condiciones verificables que la dan por terminada |
| Contrato de la épica | Mapa de endpoints (método, ruta, propósito). Se revisa al empezar la épica para que las rutas, nombres y paginación sean coherentes entre sí |
| Estado | Pendiente · En curso · Hecha |
| Prioridad | MVP · Post-MVP · Futuro |
| Esfuerzo | Suma de los tamaños de sus historias |

**Formato de la historia (HU)**

| Campo | Contenido |
|---|---|
| Encabezado | `HU-x.y Título` (verbo + objeto) · Prioridad · Tamaño · Depende de · Estado |
| Descripción | *Como… quiero… para…* en una línea. En las historias técnicas (E0), solo el objetivo |
| Criterios de aceptación | De 2 a 5, en *Dado / Cuando / Entonces*, cada uno con su marca de verificación |
| Contrato | Endpoint, petición, respuesta y errores. **Es parte del entregable** |
| Notas técnicas | Tablas, reglas, detalles de implementación que no son del contrato |
| Impacto en arquitectura | Solo si agrega un módulo, un puerto o una tabla, cambia una barrera o pide un ADR. Si no, "—" |
| Impacto en documentación | Qué se actualiza en este documento (diccionario, ADR, convenciones, `CLAUDE.md`). Si no, "—" |

**Tamaño:** **S** = una sesión de trabajo · **M** = 2 o 3 sesiones · **L** = se divide antes de empezar. Los tamaños de este documento son una primera estimación.

**Prioridad:** **MVP** = necesario para el piloto · **Post-MVP** = después del piloto · **Futuro** = cuando se pida. Las historias Post-MVP y Futuro están *por refinar*: tienen solo descripción y criterios iniciales.

**Marcas de verificación** (ver 6.3):

| Marca | Significado |
|---|---|
| `[Unit]` | Test unitario |
| `[Arq]` | Test de arquitectura |
| `[Int]` | Test de integración (API en memoria + PostgreSQL en Testcontainers) |
| `[E2E]` | Test punta a punta contra Supabase local |
| `[V]` | Verificación en CI (build, migración, escáner, contrato) |
| `[M]` | Revisión manual en el PR |

**Contratos: por historia, con mapa por épica**
- **Al empezar una épica** se revisa su *Contrato de la épica*: la lista de endpoints. Así las rutas y los nombres son coherentes antes de escribir código.
- **Cada historia entrega su contrato completo**: petición, respuesta, códigos de estado y errores. El contrato se escribe al refinar la historia y se confirma en el PR.
- **El contrato vivo es el OpenAPI generado por la API.** Se guarda en el repositorio (`apps/api/openapi/v1.json`); CI lo regenera y falla si el archivo no coincide con el código. Así cada cambio de contrato aparece en el diff del PR y no hay un YAML escrito a mano que mantener.
- Un cambio que rompe un contrato ya entregado (renombrar o quitar un campo) requiere anotarlo en *Impacto en arquitectura*.

**Lista para empezar (todas las historias):** tiene criterios y contrato; sus dependencias están Hechas; sus tablas están en el diccionario (5.4).

**Terminada (todas las historias):** los tests marcados existen y pasan; CI en verde (incluida la verificación del OpenAPI); criterios `[M]` revisados en el PR; contrato visible en Scalar con sus errores; impactos aplicados en este documento; Estado actualizado a Hecha.

### 7.2 Resumen y orden de trabajo (backend)

| Orden | Épica | Nombre | Prioridad | Historias MVP | Esfuerzo MVP | Estado |
|---|---|---|---|---|---|---|
| 1 | E0 | Fundaciones técnicas (API) | MVP | E0-01 a E0-07, E0-10 | 8 M | Pendiente |
| 2 | E1 | Academias, miembros y acceso | MVP | 1.1, 1.2, 1.3, 1.4, 1.5, 1.7 | 3 S + 3 M | Pendiente |
| 3 | E2 | Personas: jugadores y acudientes | MVP | 2.1, 2.2, 2.8, 2.3, 2.4 | 4 S + 1 M | Pendiente |
| 4 | E4 | Conceptos e inscripciones | MVP | 4.1, 4.2, 4.3, 4.4, 4.6, 4.5 | 3 S + 3 M | Pendiente |
| 5 | E5 | Pagos y estado de cuenta | MVP | 5.1, 5.2, 5.3, 5.4, 5.5 | 3 S + 2 M | Pendiente |
| 6 | E7 | Notificaciones | MVP | 7.1 | 1 S | Pendiente |
| 7 | E3 | Grupos y horarios | MVP (parcial) | 3.5, 3.6, 3.1, 3.7 | 3 S + 1 M | Pendiente |
| 8 | E6 | Facturación electrónica | MVP | 6.1, 6.2, 6.3, 6.4 | 2 S + 2 M | Pendiente |
| 9 | E0 (cierre) | Aislamiento completo y despliegue del piloto | MVP | E0-09, E0-08 | 2 M | Pendiente |
| — | E0-M | Fundaciones del móvil | MVP | E0-M01 a E0-M06 | — | Pendiente (empieza después de E1) |
| — | E0-W | Fundaciones de la web | Post-MVP | E0-W01 a E0-W06 | — | Pendiente (después del piloto) |
| — | E8 | Marca blanca | Post-MVP | — | — | Pendiente |
| — | E9 | Planes y suscripciones | Post-MVP | — (en el piloto: plan "Piloto" por seed) | — | Pendiente |

**Por qué este orden:** todo depende del tenant y las membresías (E1); un cobro necesita jugador y acudiente (E2 antes de E4); el dinero es lo que más valora la academia (E4 y E5 antes de E3); la facturación depende de los pagos y de trámites externos (resolución DIAN, credenciales del proveedor) que avanzan en paralelo. La prueba "academia A no ve a la academia B" se agrega en cada épica; E0-09 solo la completa y revisa al final.

**Despliegue:** el piloto corre en una VPS de Hostinger con Dokploy (ADR 0022). Se contrata y configura en el cierre (orden 9), no antes.

---

### E0 — Fundaciones técnicas (API)

**Estado:** Pendiente · **Prioridad:** MVP · **Esfuerzo:** 8 M (+ E0-08, E0-09)

**Descripción**
Dejar lista la base técnica, segura y verificable, para construir las funcionalidades.
- **Incluye:** solución modular, base de datos local con seed, autenticación, contexto del tenant, RLS, convenciones, Scalar, auditoría y borrado lógico, suite de aislamiento.
- **No incluye:** worker separado. El despliegue (E0-08) se hace después de E6.

**Criterios de aceptación**
- Un token de Supabase local permite llamar a un endpoint protegido desde Scalar.
- Las cinco barreras (B1 a B5) tienen al menos una prueba automática que pasa.
- CI ejecuta build, pruebas, escáner de secretos y verificación del OpenAPI en cada PR.
- Todo cambio queda con quién y cuándo (`created_by`, `updated_by`, `audit_logs`), y nada se borra físicamente por error.

**Contrato de la épica**

| Método | Ruta | Propósito |
|---|---|---|
| GET | `/health/db` | Estado de la base de datos |
| GET | `/dev/me` | Claims del token (solo Development) |
| GET | `/openapi/v1.json` · `/scalar` | Documentación (no en Production) |

| HU | Título | Prioridad | Tamaño | Depende de | Estado |
|---|---|---|---|---|---|
| E0-01 | Repositorio y solución con estructura modular | MVP | M | — | Pendiente |
| E0-02 | Base de datos local, núcleo del modelo y seed | MVP | M | E0-01 | Pendiente |
| E0-03 | Autenticación con Supabase (B2) | MVP | M | E0-02 | Pendiente |
| E0-04 | Contexto del tenant y filtro global (B3, B4) | MVP | M | E0-03 | Pendiente |
| E0-05 | Seguridad en la base: RLS (B1, B5) | MVP | M | E0-04 | Pendiente |
| E0-06 | Convenciones transversales de datos y API | MVP | M | E0-01 | Pendiente |
| E0-07 | Documentación interactiva y contrato versionado | MVP | M | E0-06 | Pendiente |
| E0-10 | Auditoría y borrado lógico | MVP | M | E0-05, E0-06 | Pendiente |
| E0-08 | Despliegue del piloto en VPS Hostinger + Dokploy | MVP | M | E6 | Pendiente |
| E0-09 | Suite de aislamiento completa | MVP | M | E6 | Pendiente |

#### HU-E0-01 Repositorio y solución con estructura modular
MVP · M · Depende de: — · Pendiente

**Descripción:** crear la solución .NET 10 con la estructura de módulos y sus reglas de dependencia, para que el código crezca ordenado desde el primer commit.

**Criterios de aceptación**
1. `[V]` Dado el repositorio clonado, cuando ejecuto `dotnet build`, entonces compila sin errores ni advertencias (`TreatWarningsAsErrors`).
2. `[Arq]` Dadas las reglas de dependencia (ningún módulo referencia el núcleo de otro ni `Providers.Supabase`; `Shared.Kernel` no referencia a nadie; solo los hosts referencian todo), cuando un cambio viola una, entonces el test falla indicando la dependencia prohibida.
3. `[M]` Existen los proyectos de la sección 3.4, `Directory.Packages.props`, `Directory.Build.props`, `CLAUDE.md`, `.editorconfig`, `README.md` y `docs/specification.md` (este documento).
4. `[V]` CI (`api.yml`) ejecuta build y pruebas en cada PR.

**Contrato:** —
**Notas técnicas:** solución `apps/api/AcademyPlatform.slnx`; .NET 10, nullable activado.
**Impacto en arquitectura:** crea la estructura de la sección 3.4.
**Impacto en documentación:** —

#### HU-E0-02 Base de datos local, núcleo del modelo y seed
MVP · M · Depende de: E0-01 · Pendiente

**Descripción:** tener Supabase local funcionando, la API conectada con un rol propio y datos ficticios de desarrollo, para desarrollar y probar sin tocar datos reales.

**Criterios de aceptación**
1. `[V]` Dada la migración inicial, cuando se aplica en CI sobre el contenedor de pruebas, entonces crea las tablas del núcleo con `snake_case`, `id uuid`, `created_at`, `updated_at`, `check` en MAYÚSCULAS e índices únicos.
2. `[Int]` Dado el rol `app_api` (`noinherit`, `grant authenticated`, sin `bypassrls`), cuando la API se conecta, entonces lo hace con ese rol y no puede saltarse RLS.
3. `[Int]` Dada la base disponible, cuando llamo `GET /health/db`, entonces responde 200.
4. `[V]` Dado el seed de desarrollo, cuando se carga, entonces incluye: Los Pumas con su owner y un entrenador, un miembro deshabilitado, un usuario sin academia, un usuario en dos academias y un tenant suspendido. Crece con cada épica.
5. `[V]` Dado el repositorio, cuando corre gitleaks en CI, entonces no hay secretos (la conexión vive en User Secrets).

**Contrato:** `GET /health/db` → 200 `{ status: "Healthy" }` · 503 si la base no responde.
**Notas técnicas:** `supabase start` (Postgres 54322, Auth 54321, Studio 54323, Mailpit 54324); migraciones con un usuario distinto al de ejecución; pooler en *session mode* con `Maximum Pool Size` limitado. El seed usa solo datos ficticios.
**Impacto en arquitectura:** —
**Impacto en documentación:** —

#### HU-E0-03 Autenticación con Supabase (barrera B2)
MVP · M · Depende de: E0-02 · Pendiente

**Descripción:** aceptar solo tokens válidos de Supabase, para que nadie pueda hacerse pasar por otro usuario.

**Criterios de aceptación**
1. `[Int]` Dado un endpoint protegido, cuando llamo sin token, con el token alterado, vencido o de otro emisor, entonces responde 401 `UNAUTHENTICATED`.
2. `[E2E]` Dado un token real de Supabase Auth local, cuando llamo `GET /dev/me`, entonces devuelve `sub`, `role`, `aud`, `iss`, `exp`.
3. `[Int]` Dado el entorno Production, cuando pido `/dev/me`, entonces responde 404.
4. `[M]` `ICurrentUser` es la única forma en que los módulos conocen al usuario; la configuración JWT vive en `Providers.Supabase`.

**Contrato:** `GET /dev/me` → 200 `{ sub, role, aud, iss, exp }` · 401 `UNAUTHENTICATED`.
**Notas técnicas:** `JwtBearer` valida firma, emisor, audiencia y expiración; `MapInboundClaims = false`.
**Impacto en arquitectura:** —
**Impacto en documentación:** —

#### HU-E0-04 Contexto del tenant y filtro global (barreras B3 y B4)
MVP · M · Depende de: E0-03 · Pendiente

**Descripción:** que cada petición trabaje solo con la academia validada, para que ningún usuario vea ni modifique datos de otra.

**Criterios de aceptación**
1. `[Int]` Dado un `tenantId` en la ruta: miembro ACTIVE de tenant ACTIVE → continúa; no miembro, miembro DISABLED o tenant inexistente → 404 `RESOURCE_NOT_FOUND` (indistinguibles); tenant SUSPENDED → 403 `TENANT_SUSPENDED`.
2. `[Int]` Dadas dos academias con datos, cuando un miembro de A lista o pide por id un registro de B, entonces solo recibe filas de A y 404 para B.
3. `[Int]` Dado un request manipulado con un campo `tenantId` de otra academia, cuando creo un registro, entonces el campo se ignora y el registro queda en la academia de la ruta.
4. `[Unit]` Dado el interceptor de `SaveChanges`, cuando se crea una entidad, entonces asigna `TenantId` desde `ITenantContext`; si `TenantId` cambia al modificar, lanza error.

**Contrato:** regla para todos los endpoints de academia: `/api/v1/tenants/{tenantId}/...`; los requests no tienen `tenantId`.
**Notas técnicas:** `IgnoreQueryFilters()` solo en el filtro de membresía.
**Impacto en arquitectura:** —
**Impacto en documentación:** —

#### HU-E0-05 Seguridad en la base: RLS (barreras B1 y B5)
MVP · M · Depende de: E0-04 · Pendiente

**Descripción:** que la base de datos proteja los datos aunque la aplicación falle, para tener defensa en profundidad.

**Criterios de aceptación**
1. `[Int]` Dadas las tablas de `public`, cuando consulto `pg_tables.rowsecurity`, entonces todas tienen RLS activo.
2. `[E2E]` Dada la *anon key* pública, cuando llamo `GET /rest/v1/tenants`, entonces no devuelve filas.
3. `[Int]` Dado un miembro de A, cuando una consulta usa `IgnoreQueryFilters()` para leer datos de B, entonces Postgres no devuelve filas. **Prueba más importante de la épica.**
4. `[Int]` Dado un STAFF, cuando intenta un `delete` reservado a OWNER o ADMIN, entonces no se borra ninguna fila.
5. `[Int]` Dados dos requests seguidos de usuarios distintos sobre el mismo pool, entonces no comparten usuario ni tenant.

**Contrato:** —
**Notas técnicas:** `is_member` y `has_role` con `security definer`, `stable`, `set search_path = public`, `(select auth.uid())` y `app.tenant_id`; políticas por operación con `with check`; todo en `database/` y aplicado con migraciones.
**Impacto en arquitectura:** —
**Impacto en documentación:** —

#### HU-E0-06 Convenciones transversales de datos y API
MVP · M · Depende de: E0-01 · Pendiente

**Descripción:** aplicar las convenciones de forma automática, para que todas las funcionalidades respondan igual sin repetir código.

**Criterios de aceptación**
1. `[Unit]` Dado `UpperSnakeEnumConverter<T>`, cuando convierte, entonces funciona en ambos sentidos (`PastDue` ↔ `PAST_DUE`), con enums opcionales, y un valor desconocido da un error claro.
2. `[Int]` Dado cada enum, entonces sus valores coinciden con el `check` de su columna.
3. `[Int]` Dado un error (datos inválidos, ruta inexistente, método no permitido, excepción), entonces la respuesta es Problem Details con `code` y `traceId`, sin stack trace ni SQL.
4. `[Int]` Dada una respuesta, entonces el JSON usa camelCase, enums en MAYÚSCULAS, fechas ISO 8601 e ids como texto.
5. `[Unit]` Dada una sección de configuración obligatoria faltante, cuando arranca la API, entonces falla indicando cuál.

**Contrato:** formato común de errores (Problem Details, 6.2) y de listas paginadas (`items`, `page`, `pageSize`, `totalCount`, `totalPages`; `pageSize` máximo 100).
**Notas técnicas:** un único método `ToProblem` traduce `Result` → Problem Details.
**Impacto en arquitectura:** —
**Impacto en documentación:** —

#### HU-E0-07 Documentación interactiva y contrato versionado
MVP · M · Depende de: E0-06 · Pendiente

**Descripción:** probar la API desde Scalar con un token de Supabase y tener el contrato OpenAPI versionado, para verificar endpoints y revisar cada cambio de contrato en el PR.

**Criterios de aceptación**
1. `[Int]` Dado Production, cuando pido `/scalar` o `/openapi/v1.json`, entonces responde 404.
2. `[Int]` Dado el documento OpenAPI, entonces declara el esquema Bearer, lo aplica a los endpoints protegidos y muestra `tenantId` en las rutas de academia.
3. `[V]` Dado un cambio de endpoint sin regenerar `apps/api/openapi/v1.json`, cuando corre CI, entonces falla indicando que el contrato cambió.
4. `[M]` En Development, un token pegado en Scalar se envía como `Authorization: Bearer …`; los errores documentados usan Problem Details.

**Contrato:** `GET /openapi/v1.json` · `GET /scalar` (solo Development).
**Notas técnicas:** el OpenAPI se genera desde el código (Minimal APIs); no se escribe a mano.
**Impacto en arquitectura:** —
**Impacto en documentación:** 6.2 (contrato versionado).

#### HU-E0-10 Auditoría y borrado lógico
MVP · M · Depende de: E0-05, E0-06 · Pendiente

**Descripción:** registrar automáticamente quién crea, modifica y borra cada registro, y aplicar el borrado lógico de forma uniforme, para tener trazabilidad sin código repetido en cada funcionalidad.

**Criterios de aceptación**
1. `[Int]` Dado un usuario que crea y luego modifica un registro, entonces `created_by`, `updated_by`, `created_at` y `updated_at` quedan con su usuario y la hora, sin que el código de la funcionalidad los asigne.
2. `[Int]` Dado un alta, un cambio o un borrado en una tabla del tenant, entonces `audit_logs` registra la acción, la tabla, el id y los campos antes y después; cuando actúa el worker, `actor_type = SYSTEM`.
3. `[Int]` Dado un `Remove()` sobre una entidad con borrado lógico, entonces se guardan `deleted_at` y `deleted_by`, la fila sigue en la base y deja de aparecer en listas y búsquedas por id (404).
4. `[Int]` Dada una consulta que apaga solo el filtro `SoftDelete`, entonces ve los borrados de su academia y nunca los de otra (el filtro `Tenant` sigue activo).
5. `[Int]` Dado un `DELETE` físico ejecutado con `app_api` sobre una tabla con borrado lógico, financiera o legal, entonces Postgres lo rechaza.

**Contrato:** regla para todos los endpoints `DELETE` de catálogos: 204 y borrado lógico; el recurso borrado responde 404; en uso → 409 `*_IN_USE`.
**Notas técnicas:** interfaces `IAuditable` y `ISoftDeletable`; filtros con nombre de EF Core 10 (`Tenant`, `SoftDelete`); `revoke delete` en la migración; índices únicos parciales `where deleted_at is null`.
**Impacto en arquitectura:** ADR 0023; cambia el interceptor de E0-04 (ahora también audita) y las migraciones de todas las tablas.
**Impacto en documentación:** 5.2, 5.4 (columnas comunes), 5.5.

**Pruebas de E0-01 a E0-07 y E0-10:** 3 `[Unit]` · 1 `[Arq]` · 21 `[Int]` · 2 `[E2E]` = 27.

#### HU-E0-08 Despliegue del piloto
MVP · M · Depende de: E6 · Pendiente — *por refinar*

**Descripción:** publicar la API en una VPS de Hostinger con Dokploy, siempre encendida (Hangfire corre los jobs) y en la región de Supabase, con HTTPS y variables de entorno, para que la app móvil la use en el piloto. La VPS se contrata al llegar a esta historia.

#### HU-E0-09 Suite de aislamiento completa
MVP · M · Depende de: E6 · Pendiente

**Descripción:** confirmar que ningún módulo deja ver ni modificar datos de otra academia, antes del piloto.

**Criterios de aceptación**
1. `[Int]` Dadas dos academias con datos en todos los módulos, cuando un miembro de A intenta leer, crear, modificar o anular datos de B en cada endpoint, entonces recibe 404 y nada cambia.
2. `[M]` Cada endpoint del OpenAPI con `tenantId` tiene al menos un caso en la suite.

**Contrato:** —
**Impacto en arquitectura:** —
**Impacto en documentación:** —

---

### E1 — Academias, miembros y acceso

**Estado:** Pendiente · **Prioridad:** MVP · **Esfuerzo:** 3 S + 3 M

**Descripción**
Que una academia exista con su owner y sume a su equipo de forma segura.
- **Incluye:** crear academia, ver mis academias, invitar, aceptar, deshabilitar o reactivar, datos legales.
- **No incluye:** revocar invitaciones (Post-MVP), marca blanca (E8), planes (E9).

**Criterios de aceptación**
- El operador crea Los Pumas desde Scalar con su owner.
- El owner invita a un entrenador; el entrenador acepta y solo ve Los Pumas.
- Un miembro deshabilitado recibe 404 al intentar entrar.

**Contrato de la épica**

| Método | Ruta | HU |
|---|---|---|
| POST | `/api/v1/platform/tenants` | 1.1 |
| GET | `/api/v1/me/tenants` | 1.2 |
| GET · POST | `/api/v1/tenants/{tenantId}/invitations` | 1.3 |
| POST | `/api/v1/invitations/{token}/accept` | 1.4 |
| GET | `/api/v1/tenants/{tenantId}/members` | 1.5 |
| PATCH | `/api/v1/tenants/{tenantId}/members/{memberId}` | 1.5 |
| GET · PUT | `/api/v1/tenants/{tenantId}/legal-profile` | 1.7 |

| HU | Título | Prioridad | Tamaño | Depende de | Estado |
|---|---|---|---|---|---|
| 1.1 | Crear academia con su owner | MVP | M | E0 | Pendiente |
| 1.2 | Ver mis academias | MVP | S | 1.1 | Pendiente |
| 1.3 | Invitar a un miembro | MVP | M | 1.1 | Pendiente |
| 1.4 | Aceptar una invitación | MVP | M | 1.3 | Pendiente |
| 1.5 | Deshabilitar o reactivar un miembro | MVP | S | 1.4 | Pendiente |
| 1.7 | Gestionar datos legales | MVP | S | 1.1 | Pendiente |
| 1.6 | Revocar una invitación | Post-MVP | S | 1.3 | Pendiente |

#### HU-1.1 Crear academia con su owner
MVP · M · Depende de: E0 · Pendiente

**Descripción:** como administrador de plataforma, quiero crear una academia con su owner, para que pueda empezar a usar la plataforma.

**Criterios de aceptación**
1. `[Int]` Dado un administrador de plataforma, cuando crea una academia con nombre y slug válidos y el correo de un usuario existente, entonces se crean el tenant y la membresía OWNER en una sola operación → 201.
2. `[Int]` Dado un correo sin cuenta, cuando crea la academia, entonces se crea el tenant y una invitación con rol OWNER (solo la plataforma puede invitar como OWNER).
3. `[Int]` Dado un slug reservado, usado o con formato inválido, entonces responde 400 `VALIDATION_ERROR`.
4. `[Int]` Dado un usuario que no es administrador de plataforma, entonces responde 403 `INSUFFICIENT_ROLE`.

**Contrato**
- `POST /api/v1/platform/tenants` → 201 + `Location`
- Petición: `{ name, slug, businessType, ownerEmail }`
- Respuesta: `{ id, name, slug, businessType, status, ownerMemberId | ownerInvitationId }`
- Errores: 400 `VALIDATION_ERROR` · 403 `INSUFFICIENT_ROLE`

**Notas técnicas:** tablas `tenants`, `tenant_members`, `tenant_invitations`, `platform_admins`. Slug en minúsculas, números y guiones. Queda en `audit_logs`.
**Impacto en arquitectura:** —
**Impacto en documentación:** —

#### HU-1.2 Ver mis academias
MVP · S · Depende de: 1.1 · Pendiente

**Descripción:** como usuario, quiero ver las academias a las que pertenezco, para entrar a la que necesito.

**Criterios de aceptación**
1. `[Int]` Dado un usuario en dos academias, cuando consulta, entonces recibe ambas con su rol.
2. `[Int]` Dada una membresía DISABLED o un tenant SUSPENDED, entonces esa academia no aparece.
3. `[Int]` Dado un usuario sin membresías, entonces recibe una lista vacía (la app muestra "sin academia").

**Contrato**
- `GET /api/v1/me/tenants` → 200
- Respuesta: `[{ tenantId, name, slug, role, branding: { displayName, primaryColor, logoUrl } }]`
- Errores: 401 `UNAUTHENTICATED`

**Notas técnicas:** no lleva `tenantId` en la ruta; es la única consulta que cruza tenants y solo devuelve las membresías del propio usuario.
**Impacto en arquitectura:** —
**Impacto en documentación:** —

#### HU-1.3 Invitar a un miembro
MVP · M · Depende de: 1.1 · Pendiente

**Descripción:** como owner o admin, quiero invitar a una persona por correo con un rol, para que se una a mi academia.

**Criterios de aceptación**
1. `[Int]` Dado un owner, cuando invita con un correo y el rol STAFF, entonces se crea la invitación con vencimiento y se envía el correo → 201.
2. `[Int]` Dado un STAFF o VIEWER, cuando intenta invitar, entonces responde 403 `INSUFFICIENT_ROLE`.
3. `[Unit]` Dado el rol OWNER en la petición, entonces responde 400 `VALIDATION_ERROR`.
4. `[Int]` Dado un correo que ya es miembro activo, entonces responde 409 `ALREADY_MEMBER`.

**Contrato**
- `POST /api/v1/tenants/{tenantId}/invitations` → 201
- Petición: `{ email, role }` (`ADMIN`, `STAFF`, `VIEWER`)
- Respuesta: `{ id, email, role, expiresAt }`
- `GET /api/v1/tenants/{tenantId}/invitations?status=PENDING` → 200, lista paginada
- Errores: 400 `VALIDATION_ERROR` · 403 `INSUFFICIENT_ROLE` · 409 `ALREADY_MEMBER`

**Notas técnicas:** se guarda solo el hash (SHA-256) del token; el correo sale por `IEmailSender` (Mailpit en local).
**Impacto en arquitectura:** primer uso del puerto `IEmailSender`.
**Impacto en documentación:** catálogo de errores (6.2): `ALREADY_MEMBER`.

#### HU-1.4 Aceptar una invitación
MVP · M · Depende de: 1.3 · Pendiente

**Descripción:** como invitado, quiero aceptar la invitación, para tener acceso a la academia.

**Criterios de aceptación**
1. `[Int]` Dado un usuario con sesión, token válido y correo coincidente, cuando acepta, entonces se crea la membresía y se marca `accepted_at` → 200.
2. `[Int]` Dado un token vencido, revocado o ya usado, entonces responde 410 `INVITATION_EXPIRED`.
3. `[Int]` Dado un correo distinto al de la invitación, entonces responde 403 `INVITATION_EMAIL_MISMATCH`.
4. `[Int]` Dado un usuario que ya pertenece a otra academia, cuando acepta, entonces conserva sus otras membresías.

**Contrato**
- `POST /api/v1/invitations/{token}/accept` → 200
- Respuesta: `{ tenantId, name, role }`
- Errores: 401 `UNAUTHENTICATED` · 403 `INVITATION_EMAIL_MISMATCH` · 410 `INVITATION_EXPIRED`

**Notas técnicas:** no lleva `tenantId` en la ruta; el tenant sale de la invitación.
**Impacto en arquitectura:** —
**Impacto en documentación:** catálogo de errores (6.2): `INVITATION_EXPIRED`, `INVITATION_EMAIL_MISMATCH`.

#### HU-1.5 Deshabilitar o reactivar un miembro
MVP · S · Depende de: 1.4 · Pendiente

**Descripción:** como owner, quiero quitarle o devolverle el acceso a un miembro, para controlar quién ve la academia.

**Criterios de aceptación**
1. `[Int]` Dado un owner, cuando cambia un miembro a DISABLED, entonces ese miembro recibe 404 al entrar a la academia; su cuenta de Auth no se toca.
2. `[Int]` Dado un owner que intenta deshabilitarse a sí mismo (único OWNER), entonces responde 409 `LAST_OWNER`.
3. `[Int]` Dado el cambio, entonces queda en `audit_logs`.

**Contrato**
- `GET /api/v1/tenants/{tenantId}/members` → 200, lista paginada `{ id, fullName, email, role, status, joinedAt }`
- `PATCH /api/v1/tenants/{tenantId}/members/{memberId}` → 200
- Petición: `{ status }` (`ACTIVE`, `DISABLED`)
- Errores: 403 `INSUFFICIENT_ROLE` · 404 · 409 `LAST_OWNER`

**Impacto en arquitectura:** —
**Impacto en documentación:** catálogo de errores (6.2): `LAST_OWNER`.

#### HU-1.7 Gestionar datos legales de la academia
MVP · S · Depende de: 1.1 · Pendiente

**Descripción:** como owner, quiero registrar los datos legales de mi academia, para poder emitir facturas y cumplir la protección de datos.

**Criterios de aceptación**
1. `[Int]` Dado un owner, cuando guarda razón social, tipo y número de identificación, régimen, dirección, municipio (DANE) y correo, entonces quedan guardados → 200.
2. `[Int]` Dado un dato obligatorio faltante, entonces responde 400 `VALIDATION_ERROR` con el campo.
3. `[Int]` Dada la aceptación del contrato de transmisión, entonces se guardan su versión y fecha.

**Contrato**
- `GET · PUT /api/v1/tenants/{tenantId}/legal-profile` → 200
- Petición: `{ legalName, taxIdType, taxId, taxIdDv, taxRegime, address, cityCode, phone, email, dpaAcceptedVersion }`
- Errores: 400 `VALIDATION_ERROR` · 403 `INSUFFICIENT_ROLE`

**Notas técnicas:** tabla `tenant_legal_profiles` (1 a 1). Las credenciales de facturación no van aquí (HU-6.1).
**Impacto en arquitectura:** —
**Impacto en documentación:** —

#### HU-1.6 Revocar una invitación
Post-MVP · S · Depende de: 1.3 · Pendiente — *por refinar*

**Descripción:** como owner o admin, quiero cancelar una invitación pendiente, para que el enlace deje de servir.

---

### E2 — Personas: jugadores y acudientes

**Estado:** Pendiente · **Prioridad:** MVP · **Esfuerzo:** 4 S + 1 M

**Descripción**
Registrar jugadores y sus acudientes cumpliendo la protección de datos de menores.
- **Incluye:** registrar jugador con acudiente principal, autorización de datos, buscar, acudiente adicional, cambiar el principal.
- **No incluye:** posiciones, salud, anonimización (Post-MVP).

**Criterios de aceptación**
- Juan y Sofía quedan registrados con María como acudiente principal y Andrés como secundario.
- Cada menor tiene su autorización GENERAL registrada.
- Un acudiente no se duplica si ya existe en la academia con el mismo documento.

**Contrato de la épica**

| Método | Ruta | HU |
|---|---|---|
| POST | `/api/v1/tenants/{tenantId}/players` | 2.1 |
| GET | `/api/v1/tenants/{tenantId}/players` · `/players/{playerId}` | 2.8 |
| POST | `/api/v1/tenants/{tenantId}/consents` | 2.2 |
| POST | `/api/v1/tenants/{tenantId}/players/{playerId}/guardians` | 2.3 |
| PATCH | `/api/v1/tenants/{tenantId}/players/{playerId}/guardians/{guardianId}` | 2.4 |

| HU | Título | Prioridad | Tamaño | Depende de | Estado |
|---|---|---|---|---|---|
| 2.1 | Registrar jugador con su acudiente principal | MVP | M | E1 | Pendiente |
| 2.2 | Registrar la autorización de datos | MVP | S | 2.1 | Pendiente |
| 2.8 | Buscar y ver jugadores | MVP | S | 2.1 | Pendiente |
| 2.3 | Vincular un acudiente adicional | MVP | S | 2.1 | Pendiente |
| 2.4 | Cambiar el acudiente principal | MVP | S | 2.3 | Pendiente |
| 2.5 | Registrar posiciones y pie dominante | Post-MVP | S | 2.1 | Pendiente |
| 2.6 | Registrar datos de salud | Post-MVP | M | 2.2 | Pendiente |
| 2.7 | Anonimizar una persona a solicitud | Post-MVP | M | 2.1 | Pendiente |

#### HU-2.1 Registrar jugador con su acudiente principal
MVP · M · Depende de: E1 · Pendiente

**Descripción:** como admin o staff, quiero registrar un jugador junto con su acudiente principal, para poder inscribirlo y cobrarle.

**Criterios de aceptación**
1. `[Int]` Dado un jugador con fecha de nacimiento y un acudiente nuevo, cuando registro, entonces se crean las dos personas, sus roles y el vínculo principal → 201.
2. `[Int]` Dado un acudiente que ya existe en la academia (mismo tipo y número de documento), entonces se reutiliza y no se duplica.
3. `[Unit]` Dado un jugador sin fecha de nacimiento, entonces responde 400 `VALIDATION_ERROR`.
4. `[Int]` Dado un jugador adulto, cuando se registra como su propio acudiente (`SELF`), entonces se crea una sola persona con ambos roles.

**Contrato**
- `POST /api/v1/tenants/{tenantId}/players` → 201 + `Location`
- Petición: `{ player: { firstName, lastName, birthDate, documentType, documentNumber }, guardian: { existingGuardianId | firstName, lastName, documentType, documentNumber, phone, email }, relationship }`
- Respuesta: `{ playerId, guardianId, relationship, isPrimary: true }`
- Errores: 400 `VALIDATION_ERROR` · 409 `DOCUMENT_ALREADY_EXISTS` (jugador ya registrado)

**Notas técnicas:** tablas `people`, `players`, `guardians`, `guardian_links`. Todo en una transacción.
**Impacto en arquitectura:** —
**Impacto en documentación:** catálogo de errores (6.2): `DOCUMENT_ALREADY_EXISTS`.

#### HU-2.2 Registrar la autorización de datos
MVP · S · Depende de: 2.1 · Pendiente

**Descripción:** como admin o staff, quiero registrar la autorización del acudiente para tratar los datos del menor, para cumplir la ley.

**Criterios de aceptación**
1. `[Int]` Dado un acudiente vinculado al jugador, cuando registra la autorización GENERAL, entonces se guardan quién autoriza, sobre quién, propósito, versión del texto, canal y fecha → 201.
2. `[Int]` Dado un acudiente no vinculado al jugador, entonces responde 409 `GUARDIAN_NOT_LINKED`.
3. `[Int]` Dada una revocación, entonces se registra `revoked_at`; el registro no se borra.

**Contrato**
- `POST /api/v1/tenants/{tenantId}/consents` → 201
- Petición: `{ subjectPersonId, grantedByPersonId, purpose, policyVersion, channel }`
- `POST /api/v1/tenants/{tenantId}/consents/{consentId}/revoke` → 200
- Errores: 400 `VALIDATION_ERROR` · 409 `GUARDIAN_NOT_LINKED`

**Notas técnicas:** tabla `data_consents`. El móvil la registra en el mismo flujo del registro rápido (dos llamadas).
**Impacto en arquitectura:** —
**Impacto en documentación:** catálogo de errores (6.2): `GUARDIAN_NOT_LINKED`.

#### HU-2.8 Buscar y ver jugadores
MVP · S · Depende de: 2.1 · Pendiente

**Descripción:** como miembro, quiero buscar un jugador y ver su ficha resumida, para encontrarlo rápido en la cancha.

**Criterios de aceptación**
1. `[Int]` Dada una búsqueda por nombre o documento (sin distinguir mayúsculas ni tildes), entonces devuelve la lista paginada.
2. `[Int]` Dado un filtro por estado, entonces solo devuelve jugadores en ese estado.
3. `[Int]` Dada la ficha de un jugador, entonces incluye sus acudientes (principal primero) y su saldo pendiente.

**Contrato**
- `GET /api/v1/tenants/{tenantId}/players?search=&status=&page=&pageSize=` → 200, lista paginada `{ id, fullName, birthDate, status, primaryGuardianName }`
- `GET /api/v1/tenants/{tenantId}/players/{playerId}` → 200 `{ id, fullName, birthDate, documentType, documentNumber, status, guardians: [{ id, fullName, phone, relationship, isPrimary }], balance: { pending, overdue } }`
- Errores: 404

**Notas técnicas:** `balance` usa `v_charge_balances`; hasta E5 devuelve 0.
**Impacto en arquitectura:** —
**Impacto en documentación:** —

#### HU-2.3 Vincular un acudiente adicional
MVP · S · Depende de: 2.1 · Pendiente

**Descripción:** como admin, quiero agregar un segundo acudiente a un jugador, para que también pueda pagar y recibir avisos.

**Criterios de aceptación**
1. `[Int]` Dado un jugador con acudiente principal, cuando vinculo otro, entonces queda con `isPrimary = false` → 201.
2. `[Int]` Dado un acudiente ya vinculado al mismo jugador, entonces responde 409 `GUARDIAN_ALREADY_LINKED`.

**Contrato**
- `POST /api/v1/tenants/{tenantId}/players/{playerId}/guardians` → 201
- Petición: `{ existingGuardianId | firstName, lastName, documentType, documentNumber, phone, email, relationship, receivesNotifications }`
- Errores: 400 `VALIDATION_ERROR` · 409 `GUARDIAN_ALREADY_LINKED`

**Impacto en arquitectura:** —
**Impacto en documentación:** catálogo de errores (6.2): `GUARDIAN_ALREADY_LINKED`.

#### HU-2.4 Cambiar el acudiente principal
MVP · S · Depende de: 2.3 · Pendiente

**Descripción:** como admin, quiero cambiar quién es el acudiente principal, para que los nuevos cobros salgan a su nombre.

**Criterios de aceptación**
1. `[Int]` Dado un acudiente secundario, cuando lo marco como principal, entonces el anterior pasa a secundario en la misma operación (siempre hay un solo principal).
2. `[Int]` Dados cobros pendientes, entonces conservan su responsable anterior; los nuevos cobros usan el nuevo principal.

**Contrato**
- `PATCH /api/v1/tenants/{tenantId}/players/{playerId}/guardians/{guardianId}` → 200
- Petición: `{ isPrimary: true }` (también `relationship`, `receivesNotifications`)
- Errores: 404

**Impacto en arquitectura:** —
**Impacto en documentación:** —

#### HU-2.5 Registrar posiciones y pie dominante
Post-MVP · S · Depende de: 2.1 · Pendiente — *por refinar*

**Descripción:** como entrenador, quiero registrar posiciones y pie dominante, para conocer el perfil del jugador. Una posición principal y varias secundarias; pie RIGHT, LEFT o BOTH.

#### HU-2.6 Registrar datos de salud
Post-MVP · M · Depende de: 2.2 · Pendiente — *por refinar*

**Descripción:** como admin, quiero registrar datos de salud con autorización HEALTH, para atender emergencias. Visibles solo para OWNER y ADMIN.

#### HU-2.7 Anonimizar una persona a solicitud
Post-MVP · M · Depende de: 2.1 · Pendiente — *por refinar*

**Descripción:** como owner, quiero anonimizar a una persona que lo solicita, para cumplir la ley sin perder la historia contable (`anonymized_at` en lugar de borrar).

---

### E3 — Grupos y horarios

**Estado:** Pendiente · **Prioridad:** MVP (parcial) · **Esfuerzo MVP:** 3 S + 1 M

**Descripción**
Organizar la academia en grupos con su lugar y horario de entrenamiento.
- **Incluye (MVP):** lugares, plantillas de horario, crear grupo, asignar plantilla.
- **No incluye:** asignar jugadores con camiseta y cambiar de grupo (Post-MVP), sesiones y asistencia (Futuro), sucursales (ADR 0021).

**Criterios de aceptación**
- Los Pumas tiene La Villa y Ukumari, el "Horario estándar" y la plantilla "Juvenil".
- Cada grupo muestra su horario semanal con lugar.
- Cambiar el estándar desde una fecha cambia el horario de todos los grupos que lo usan, sin perder la historia.

**Contrato de la épica**

| Método | Ruta | HU |
|---|---|---|
| GET · POST | `/api/v1/tenants/{tenantId}/venues` | 3.5 |
| PATCH · DELETE | `/api/v1/tenants/{tenantId}/venues/{venueId}` | 3.5 |
| GET · POST | `/api/v1/tenants/{tenantId}/schedule-templates` | 3.6 |
| PATCH · DELETE | `/api/v1/tenants/{tenantId}/schedule-templates/{templateId}` | 3.6 |
| PUT | `/api/v1/tenants/{tenantId}/schedule-templates/{templateId}/slots` | 3.6 |
| POST | `/api/v1/tenants/{tenantId}/schedule-templates/{templateId}/duplicate` | 3.6 |
| GET · POST | `/api/v1/tenants/{tenantId}/groups` | 3.1 |
| PATCH · DELETE | `/api/v1/tenants/{tenantId}/groups/{groupId}` | 3.1, 3.7 |
| GET | `/api/v1/tenants/{tenantId}/schedule?date=` | 3.8 |

| HU | Título | Prioridad | Tamaño | Depende de | Estado |
|---|---|---|---|---|---|
| 3.5 | Gestionar lugares de entrenamiento | MVP | S | E1 | Pendiente |
| 3.6 | Definir el horario estándar y otras plantillas | MVP | M | 3.5 | Pendiente |
| 3.1 | Crear grupo | MVP | S | 3.6 | Pendiente |
| 3.7 | Asignar la plantilla a un grupo | MVP | S | 3.1 | Pendiente |
| 3.2 | Asignar jugador a un grupo con número de camiseta | Post-MVP | S | 3.1, E2 | Pendiente |
| 3.3 | Cambiar de grupo | Post-MVP | S | 3.2 | Pendiente |
| 3.8 | Ver quién entrena hoy | Post-MVP | S | 3.7 | Pendiente |
| 3.4 | Sesiones de entrenamiento y excepciones | Futuro | — | 3.7 | Pendiente |

#### HU-3.5 Gestionar lugares de entrenamiento
MVP · S · Depende de: E1 · Pendiente

**Descripción:** como owner o admin, quiero registrar las canchas donde entrenamos, para usarlas en los horarios.

**Criterios de aceptación**
1. `[Int]` Dado un lugar nuevo con nombre, cuando lo creo, entonces queda activo → 201.
2. `[Int]` Dado un nombre repetido en la academia (sin distinguir mayúsculas), entonces responde 409 `VENUE_NAME_TAKEN`.
3. `[Int]` Dado un lugar con franjas vigentes, cuando lo desactivo, entonces responde 409 `VENUE_IN_USE`.

**Contrato**
- `POST /api/v1/tenants/{tenantId}/venues` → 201 · `GET` → 200 (lista con `isActive`)
- `PATCH /api/v1/tenants/{tenantId}/venues/{venueId}` → 200 · `DELETE` → 204 (borrado lógico; con franjas → 409 `VENUE_IN_USE`)
- Petición: `{ name, address, city, mapsUrl, notes, isActive }`
- Errores: 400 `VALIDATION_ERROR` · 409 `VENUE_NAME_TAKEN` · 409 `VENUE_IN_USE`

**Notas técnicas:** tabla `venues`, con borrado lógico. Un lugar con franjas (vigentes o históricas) no se borra: se desactiva.
**Impacto en arquitectura:** primera tabla nueva del módulo Groups (migración).
**Impacto en documentación:** —

#### HU-3.6 Definir el horario estándar y otras plantillas
MVP · M · Depende de: 3.5 · Pendiente

**Descripción:** como owner o admin, quiero definir el horario estándar de la academia y variantes para las categorías que entrenan distinto, para no cargar el horario grupo por grupo.

**Criterios de aceptación**
1. `[Int]` Dada una plantilla, cuando envío su semana (día, hora de inicio y fin, lugar, zona), entonces quedan sus franjas vigentes → 200.
2. `[Int]` Dado un cambio con `validFrom`, entonces las franjas que cambian se cierran el día anterior y se crean las nuevas; las demás no se tocan.
3. `[Int]` Dadas dos franjas de la misma plantilla que se cruzan el mismo día, entonces responde 422 `SCHEDULE_OVERLAP` (y la base de datos lo impide).
4. `[Int]` Dada una plantilla marcada por defecto, entonces la anterior pierde la marca en la misma operación.
5. `[Int]` Dada una plantilla duplicada, entonces la copia tiene las mismas franjas vigentes y no es la de por defecto.

**Contrato**
- `POST /api/v1/tenants/{tenantId}/schedule-templates` → 201 · `GET` → 200 (con sus franjas vigentes y cuántos grupos la usan)
- Petición: `{ name, isDefault }`
- `PUT /api/v1/tenants/{tenantId}/schedule-templates/{templateId}/slots` → 200
- Petición: `{ validFrom?, slots: [{ weekday, startTime, endTime, venueId, area }] }`
- `POST /api/v1/tenants/{tenantId}/schedule-templates/{templateId}/duplicate` → 201, petición `{ name }`
- `PATCH /api/v1/tenants/{tenantId}/schedule-templates/{templateId}` → 200, petición `{ name, isDefault, isActive }` · `DELETE` → 204 (usada por grupos → 409 `SCHEDULE_TEMPLATE_IN_USE`)
- Errores: 400 `VALIDATION_ERROR` · 409 `SCHEDULE_TEMPLATE_IN_USE` · 422 `SCHEDULE_OVERLAP`

**Notas técnicas:** tablas `schedule_templates`, `schedule_template_slots`; restricción de exclusión con `btree_gist`; horas locales de la academia. Dos plantillas en el mismo lugar y hora: se permite.
**Impacto en arquitectura:** requiere la extensión `btree_gist` en la migración.
**Impacto en documentación:** —

#### HU-3.1 Crear grupo
MVP · S · Depende de: 3.6 · Pendiente

**Descripción:** como admin, quiero crear grupos por categoría, para organizar a los jugadores.

**Criterios de aceptación**
1. `[Int]` Dado un grupo con nombre y categoría, cuando lo creo sin indicar plantilla, entonces toma la plantilla por defecto → 201.
2. `[Int]` Dado un entrenador que no es miembro activo de la academia, entonces responde 404.
3. `[Unit]` Dado un rango de años con `birthYearTo` menor que `birthYearFrom`, entonces responde 400 `VALIDATION_ERROR`.

**Contrato**
- `POST /api/v1/tenants/{tenantId}/groups` → 201 · `GET` → 200 (con el horario vigente resumido)
- Petición: `{ name, category, birthYearFrom, birthYearTo, coachMemberId, capacity, scheduleTemplateId? }`
- Respuesta: `{ id, name, category, coach, capacity, schedule: [{ weekday, startTime, endTime, venueName, area }] }`
- Errores: 400 `VALIDATION_ERROR` · 404

**Impacto en arquitectura:** —
**Impacto en documentación:** —

#### HU-3.7 Asignar la plantilla a un grupo
MVP · S · Depende de: 3.1 · Pendiente

**Descripción:** como admin, quiero cambiar la plantilla de horario de un grupo, para las categorías que entrenan distinto.

**Criterios de aceptación**
1. `[Int]` Dada otra plantilla activa, cuando la asigno, entonces el grupo muestra su horario → 200.
2. `[Int]` Dado `scheduleTemplateId` vacío, entonces el grupo queda sin horario fijo.
3. `[Int]` Dada una plantilla inactiva o de otra academia, entonces responde 404.

**Contrato**
- `PATCH /api/v1/tenants/{tenantId}/groups/{groupId}` → 200
- Petición: `{ scheduleTemplateId }` (también los demás campos del grupo)
- Errores: 404

**Impacto en arquitectura:** —
**Impacto en documentación:** —

#### HU-3.2 Asignar jugador a un grupo con número de camiseta
Post-MVP · S · Depende de: 3.1, E2 · Pendiente — *por refinar*

**Descripción:** como admin, quiero asignar jugadores a un grupo con su número, para armar el plantel. Número único entre los vigentes (409 `JERSEY_NUMBER_TAKEN`); un jugador una vez por grupo vigente.

#### HU-3.3 Cambiar de grupo
Post-MVP · S · Depende de: 3.2 · Pendiente — *por refinar*

**Descripción:** como admin, quiero mover a un jugador de grupo conservando el historial (se cierra la asignación anterior con `end_date`).

#### HU-3.8 Ver quién entrena hoy
Post-MVP · S · Depende de: 3.7 · Pendiente — *por refinar*

**Descripción:** como entrenador, quiero ver qué grupos entrenan un día, a qué hora y dónde, para organizarme. `GET /api/v1/tenants/{tenantId}/schedule?date=&venueId=`, según las franjas vigentes ese día en la hora de la academia.

#### HU-3.4 Sesiones de entrenamiento y excepciones
Futuro · — · Depende de: 3.7 · Pendiente — *por refinar*

**Descripción:** generar las sesiones de cada día a partir de las franjas vigentes, con excepciones (lluvia, cambio de cancha de un día) sin tocar la plantilla. Llega con la asistencia.

---

### E4 — Conceptos e inscripciones

**Estado:** Pendiente · **Prioridad:** MVP · **Esfuerzo:** 3 S + 3 M

**Descripción**
Que la academia defina lo que cobra e inscriba jugadores generando sus cobros.
- **Incluye:** conceptos, paquetes, inscripción, cobro suelto, anulación, mensualidades automáticas.
- **No incluye:** pausar o finalizar inscripciones, descuentos por hermanos o becas (Post-MVP).

**Criterios de aceptación**
- Juan se inscribe con "Promo enero 2027" y quedan su inscripción, su matrícula y su uniforme como cobros.
- Las mensualidades se generan solas cada periodo, con el precio promocional y luego el regular, sin duplicarse.
- Un cobro anulado no se borra y queda con su motivo.

**Contrato de la épica**

| Método | Ruta | HU |
|---|---|---|
| GET · POST | `/api/v1/tenants/{tenantId}/billing-concepts` | 4.1 |
| PATCH · DELETE | `/api/v1/tenants/{tenantId}/billing-concepts/{conceptId}` | 4.1 |
| GET · POST | `/api/v1/tenants/{tenantId}/enrollment-packages` | 4.2 |
| PATCH · DELETE | `/api/v1/tenants/{tenantId}/enrollment-packages/{packageId}` | 4.2 |
| POST | `/api/v1/tenants/{tenantId}/enrollments` | 4.3 |
| POST | `/api/v1/tenants/{tenantId}/charges` | 4.4 |
| POST | `/api/v1/tenants/{tenantId}/charges/{chargeId}/void` | 4.6 |
| (job) | Generación de mensualidades (Hangfire) | 4.5 |

| HU | Título | Prioridad | Tamaño | Depende de | Estado |
|---|---|---|---|---|---|
| 4.1 | Configurar conceptos de cobro | MVP | S | E1 | Pendiente |
| 4.2 | Crear paquetes de inscripción | MVP | S | 4.1 | Pendiente |
| 4.3 | Inscribir jugador con paquete o conceptos sueltos | MVP | M | 4.2, E2 | Pendiente |
| 4.4 | Agregar un cobro suelto | MVP | S | 4.1, E2 | Pendiente |
| 4.6 | Anular un cobro | MVP | S | 4.4 | Pendiente |
| 4.5 | Generar las mensualidades del periodo | MVP | M | 4.3 | Pendiente |
| 4.7 | Pausar o finalizar una inscripción | Post-MVP | S | 4.5 | Pendiente |
| 4.8 | Descuento por hermanos o beca | Post-MVP | S | 4.3 | Pendiente |

#### HU-4.1 Configurar conceptos de cobro
MVP · S · Depende de: E1 · Pendiente

**Descripción:** como owner o admin, quiero definir los conceptos que cobro, para usarlos en inscripciones y cobros.

**Criterios de aceptación**
1. `[Int]` Dado un concepto con código, nombre, categoría, periodicidad y precio, cuando lo creo, entonces queda activo → 201.
2. `[Int]` Dado un código repetido en la academia, entonces responde 409 `CONCEPT_CODE_TAKEN`.
3. `[Int]` Dado un concepto con cobros, cuando intento borrarlo, entonces responde 409 `CONCEPT_IN_USE`; se puede desactivar.

**Contrato**
- `POST /api/v1/tenants/{tenantId}/billing-concepts` → 201 · `GET` → 200
- `PATCH /api/v1/tenants/{tenantId}/billing-concepts/{conceptId}` → 200 · `DELETE` → 204 (con cobros → 409 `CONCEPT_IN_USE`)
- Petición: `{ code, name, category, billingPeriod, defaultPrice, isActive }`
- Errores: 400 `VALIDATION_ERROR` · 409 `CONCEPT_CODE_TAKEN`

**Notas técnicas:** tabla `billing_concepts`; código en MAYÚSCULAS.
**Impacto en arquitectura:** —
**Impacto en documentación:** catálogo de errores (6.2): `CONCEPT_CODE_TAKEN`, `CONCEPT_IN_USE`.

#### HU-4.2 Crear paquetes de inscripción
MVP · S · Depende de: 4.1 · Pendiente

**Descripción:** como owner o admin, quiero agrupar conceptos en paquetes con precios promocionales opcionales, para inscribir más rápido.

**Criterios de aceptación**
1. `[Int]` Dado un paquete con ítems (precio opcional; vacío = precio de lista), cuando lo creo, entonces queda activo → 201.
2. `[Unit]` Dado `promoMonths` en un concepto ONCE, entonces responde 400 `VALIDATION_ERROR`.
3. `[Int]` Dada una vigencia vencida, entonces el paquete no aparece como disponible para inscribir.

**Contrato**
- `POST /api/v1/tenants/{tenantId}/enrollment-packages` → 201 · `GET ?available=true` → 200
- Petición: `{ name, description, validFrom, validTo, items: [{ conceptId, price, promoMonths, quantity }] }`
- `PATCH .../enrollment-packages/{packageId}` → 200 · `DELETE` → 204 (borrado lógico; las inscripciones ya hechas conservan sus precios)
- Errores: 400 `VALIDATION_ERROR`

**Impacto en arquitectura:** —
**Impacto en documentación:** —

#### HU-4.3 Inscribir jugador con paquete o conceptos sueltos
MVP · M · Depende de: 4.2, E2 · Pendiente

**Descripción:** como admin o staff, quiero inscribir a un jugador, para que se le generen sus cobros.

**Criterios de aceptación**
1. `[Int]` Dado un paquete, cuando inscribo, entonces los conceptos mensuales quedan como ítems recurrentes (con precio promocional, precio regular y último periodo de promoción) y los únicos como cobros PENDING inmediatos, a nombre del acudiente principal → 201.
2. `[Int]` Dado un concepto en $0, entonces su cobro queda PAID automáticamente.
3. `[Int]` Dada la inscripción, entonces el primer mes se cobra completo.
4. `[Int]` Dado un cambio posterior en el paquete, entonces la inscripción conserva los precios copiados.
5. `[Int]` Dados conceptos elegidos uno por uno (sin paquete), entonces se generan igual.

**Contrato**
- `POST /api/v1/tenants/{tenantId}/enrollments` → 201
- Petición: `{ playerId, packageId? , items?: [{ conceptId, price? }], billingDay, startDate }`
- Respuesta: `{ id, status, recurringItems: [...], charges: [{ id, description, amount, dueDate, status }] }`
- Errores: 400 `VALIDATION_ERROR` · 404 · 409 `PLAYER_ALREADY_ENROLLED`

**Notas técnicas:** tablas `enrollments`, `enrollment_items`, `charges`. Con E9: 422 `PLAN_LIMIT_REACHED`.
**Impacto en arquitectura:** —
**Impacto en documentación:** catálogo de errores (6.2): `PLAYER_ALREADY_ENROLLED`.

#### HU-4.4 Agregar un cobro suelto
MVP · S · Depende de: 4.1, E2 · Pendiente

**Descripción:** como admin o staff, quiero cobrar un concepto fuera de la inscripción (uniforme, torneo), para registrar lo que el jugador debe.

**Criterios de aceptación**
1. `[Int]` Dado un jugador y un concepto, cuando creo el cobro, entonces queda PENDING con monto, vencimiento y el acudiente principal como responsable → 201.
2. `[Int]` Dado un monto vacío, entonces usa el precio de lista del concepto.

**Contrato**
- `POST /api/v1/tenants/{tenantId}/charges` → 201
- Petición: `{ playerId, conceptId, amount?, dueDate, description? }`
- Respuesta: `{ id, description, amount, dueDate, status, responsibleGuardianId }`
- Errores: 400 `VALIDATION_ERROR` · 404

**Impacto en arquitectura:** —
**Impacto en documentación:** —

#### HU-4.6 Anular un cobro
MVP · S · Depende de: 4.4 · Pendiente

**Descripción:** como owner o admin, quiero anular un cobro mal creado, para que deje de aparecer como deuda.

**Criterios de aceptación**
1. `[Int]` Dado un cobro sin abonos y un motivo, cuando lo anulo, entonces queda VOID con su motivo; no se borra.
2. `[Int]` Dado un cobro con abonos, entonces responde 409 `CHARGE_HAS_PAYMENTS`.
3. `[Int]` Dado un STAFF, entonces responde 403 `INSUFFICIENT_ROLE`.

**Contrato**
- `POST /api/v1/tenants/{tenantId}/charges/{chargeId}/void` → 200
- Petición: `{ reason }`
- Errores: 400 `VALIDATION_ERROR` · 403 `INSUFFICIENT_ROLE` · 409 `CHARGE_HAS_PAYMENTS`

**Impacto en arquitectura:** —
**Impacto en documentación:** catálogo de errores (6.2): `CHARGE_HAS_PAYMENTS`.

#### HU-4.5 Generar las mensualidades del periodo
MVP · M · Depende de: 4.3 · Pendiente

**Descripción:** como academia, quiero que las mensualidades se generen solas, para no crearlas a mano.

**Criterios de aceptación**
1. `[Int]` Dado un ítem recurrente activo, cuando corre el job del periodo, entonces se crea un cobro por ítem y periodo; si corre dos veces, no se duplica.
2. `[Int]` Dado un ítem con promoción, entonces hasta `promo_until_period` usa el precio promocional y después el regular.
3. `[Int]` Dadas dos academias, entonces el job procesa cada una con su tenant fijado y no mezcla datos.

**Contrato:** sin endpoint público. Job recurrente de Hangfire (dentro de la API); en Development, disparable desde el panel de Hangfire.
**Notas técnicas:** idempotencia por el único `(enrollment_item_id, period)`; responsable = acudiente principal al generar.
**Impacto en arquitectura:** primer job de Hangfire; define cómo un proceso sin usuario fija el tenant para RLS (decisión pendiente en la sección 9).
**Impacto en documentación:** ADR sobre la ejecución de jobs con RLS.

#### HU-4.7 Pausar o finalizar una inscripción
Post-MVP · S · Depende de: 4.5 · Pendiente — *por refinar*

**Descripción:** como admin, quiero pausar o finalizar una inscripción, para que no se generen mensualidades mientras esté PAUSED o ENDED.

#### HU-4.8 Descuento por hermanos o beca
Post-MVP · S · Depende de: 4.3 · Pendiente — *por refinar*

**Descripción:** como owner, quiero un precio especial en un ítem con motivo obligatorio, para manejar hermanos y becas.

---

### E5 — Pagos y estado de cuenta

**Estado:** Pendiente · **Prioridad:** MVP · **Esfuerzo:** 3 S + 2 M

**Descripción**
Registrar los pagos tal como ocurren (parciales, por cualquier acudiente vinculado) y saber quién debe.
- **Incluye:** pago con abonos, cobros pendientes, estado de cuenta, revertir pago, cambiar pagador.
- **No incluye:** cartera por antigüedad y recaudo del mes (Post-MVP), pasarela de pagos.

**Criterios de aceptación**
- El pago de $100.000 de Andrés cubre la mensualidad de enero de Juan (PAID) y abona $40.000 al uniforme (PARTIAL, saldo $80.000).
- El estado de cuenta de María muestra lo de Juan y Sofía con total adeudado y vencido.
- Un pago revertido devuelve el saldo a sus cobros.

**Contrato de la épica**

| Método | Ruta | HU |
|---|---|---|
| POST | `/api/v1/tenants/{tenantId}/payments` | 5.1 |
| GET | `/api/v1/tenants/{tenantId}/payments/{paymentId}` | 5.1 |
| GET | `/api/v1/tenants/{tenantId}/charges` | 5.2 |
| GET | `/api/v1/tenants/{tenantId}/guardians/{guardianId}/account-statement` | 5.3 |
| POST | `/api/v1/tenants/{tenantId}/payments/{paymentId}/reverse` | 5.4 |
| PATCH | `/api/v1/tenants/{tenantId}/payments/{paymentId}/payer` | 5.5 |

| HU | Título | Prioridad | Tamaño | Depende de | Estado |
|---|---|---|---|---|---|
| 5.1 | Registrar pago con abonos a uno o varios cobros | MVP | M | E4 | Pendiente |
| 5.2 | Consultar cobros pendientes | MVP | S | 5.1 | Pendiente |
| 5.3 | Estado de cuenta del acudiente | MVP | M | 5.2 | Pendiente |
| 5.4 | Revertir un pago | MVP | S | 5.1 | Pendiente |
| 5.5 | Cambiar el pagador de un pago | MVP | S | 5.1 | Pendiente |
| 5.6 | Cartera por antigüedad | Post-MVP | S | 5.3 | Pendiente |
| 5.7 | Recaudo del mes | Post-MVP | S | 5.1 | Pendiente |

#### HU-5.1 Registrar pago con abonos a uno o varios cobros
MVP · M · Depende de: E4 · Pendiente

**Descripción:** como admin o staff, quiero registrar un pago y aplicarlo a uno o varios cobros, para que el estado de cuenta quede al día aunque paguen por partes.

**Criterios de aceptación**
1. `[Int]` Dado un cobro de $120.000, cuando aplico $60.000, entonces queda PARTIAL con saldo de $60.000; dado otro cobro cubierto completo, queda PAID → 201.
2. `[Int]` Dado un acudiente principal o secundario vinculado al jugador de cada cobro, entonces puede pagar; si no está vinculado, 409 `PAYER_NOT_LINKED`.
3. `[Int]` Dado un abono mayor al saldo o la suma de abonos mayor al pago, entonces 409 `ALLOCATION_EXCEEDS_BALANCE`; dado un cobro PAID o VOID, 409 `CHARGE_ALREADY_PAID`.
4. `[Int]` Dado el mismo `Idempotency-Key` dos veces, entonces se crea un solo pago y la segunda respuesta es igual a la primera.
5. `[Unit]` Dado el reparto de un pago, entonces el estado de cada cobro se calcula bien (PENDING, PARTIAL, PAID).

**Contrato**
- `POST /api/v1/tenants/{tenantId}/payments` → 201 · encabezado obligatorio `Idempotency-Key`
- Petición: `{ payerGuardianId, amount, method, reference, paidAt, notes, allocations: [{ chargeId, amount }] }`
- Respuesta: `{ id, amount, method, status, allocations: [{ chargeId, amount, chargeStatus, chargeBalance }], invoiceStatus }`
- `GET /api/v1/tenants/{tenantId}/payments/{paymentId}` → 200
- Errores: 400 `VALIDATION_ERROR` · 409 `PAYER_NOT_LINKED` · 409 `ALLOCATION_EXCEEDS_BALANCE` · 409 `CHARGE_ALREADY_PAID`

**Notas técnicas:** tablas `payments`, `payment_allocations`, `charges`; todo en una transacción. El comprobante (foto) se sube en una segunda llamada cuando exista `IFileStorage` en el móvil. Si quien entrega el dinero no es el pagador, va en `notes`.
**Impacto en arquitectura:** primer uso de `Idempotency-Key` (tabla o caché de llaves).
**Impacto en documentación:** —

#### HU-5.2 Consultar cobros pendientes
MVP · S · Depende de: 5.1 · Pendiente

**Descripción:** como miembro, quiero ver los cobros pendientes de un jugador o un acudiente, para saber qué cobrar.

**Criterios de aceptación**
1. `[Int]` Dado un filtro por jugador o por acudiente responsable, entonces devuelve sus cobros con monto, abonado y saldo.
2. `[Int]` Dado un cobro con vencimiento pasado y saldo, entonces aparece con `isOverdue = true`.

**Contrato**
- `GET /api/v1/tenants/{tenantId}/charges?playerId=&guardianId=&status=&overdue=&page=` → 200, lista paginada `{ id, description, period, amount, paid, balance, dueDate, status, isOverdue }`
- Errores: 400 `VALIDATION_ERROR`

**Notas técnicas:** vista `v_charge_balances`; vencido calculado con la fecha de la academia.
**Impacto en arquitectura:** —
**Impacto en documentación:** —

#### HU-5.3 Estado de cuenta del acudiente
MVP · M · Depende de: 5.2 · Pendiente

**Descripción:** como admin o staff, quiero ver el estado de cuenta de un acudiente, para saber cuánto debe y de qué, y compartirlo.

**Criterios de aceptación**
1. `[Int]` Dado un acudiente con dos jugadores, entonces el estado de cuenta incluye los cobros de ambos con monto, abonado y saldo.
2. `[Int]` Entonces incluye total adeudado y total vencido, y los últimos pagos.

**Contrato**
- `GET /api/v1/tenants/{tenantId}/guardians/{guardianId}/account-statement` → 200
- Respuesta: `{ guardian: { id, fullName }, totals: { pending, overdue }, players: [{ playerId, fullName, charges: [...] }], recentPayments: [...] }`
- Errores: 404

**Notas técnicas:** define la vista `v_account_statements` (pendiente en 5.7).
**Impacto en arquitectura:** —
**Impacto en documentación:** 5.7 (definición de `v_account_statements`).

#### HU-5.4 Revertir un pago
MVP · S · Depende de: 5.1 · Pendiente

**Descripción:** como owner o admin, quiero revertir un pago mal registrado, para que los cobros recuperen su saldo.

**Criterios de aceptación**
1. `[Int]` Dado un pago CONFIRMED y un motivo, cuando lo revierto, entonces queda REVERSED y sus cobros recuperan el saldo.
2. `[Int]` Dado un pago con factura ISSUED, entonces responde 409 `PAYMENT_ALREADY_INVOICED` (requeriría nota crédito).
3. `[Int]` Dado un STAFF, entonces responde 403 `INSUFFICIENT_ROLE`.

**Contrato**
- `POST /api/v1/tenants/{tenantId}/payments/{paymentId}/reverse` → 200
- Petición: `{ reason }`
- Errores: 403 `INSUFFICIENT_ROLE` · 409 `PAYMENT_ALREADY_INVOICED`

**Impacto en arquitectura:** —
**Impacto en documentación:** —

#### HU-5.5 Cambiar el pagador de un pago
MVP · S · Depende de: 5.1 · Pendiente

**Descripción:** como owner, quiero corregir quién hizo el pago, para que la factura salga a nombre correcto.

**Criterios de aceptación**
1. `[Int]` Dado un pago sin factura (o con factura REJECTED) y un acudiente vinculado a los jugadores de los cobros, cuando cambio el pagador, entonces se guarda y queda en `audit_logs` (anterior y nuevo).
2. `[Int]` Dada una factura PENDING o ISSUED, entonces responde 409 `PAYMENT_ALREADY_INVOICED` (también lo impide el trigger).
3. `[Int]` Dado un ADMIN o STAFF, entonces responde 403 `INSUFFICIENT_ROLE`.

**Contrato**
- `PATCH /api/v1/tenants/{tenantId}/payments/{paymentId}/payer` → 200
- Petición: `{ payerGuardianId }`
- Errores: 403 `INSUFFICIENT_ROLE` · 409 `PAYER_NOT_LINKED` · 409 `PAYMENT_ALREADY_INVOICED`

**Impacto en arquitectura:** —
**Impacto en documentación:** —

#### HU-5.6 Cartera por antigüedad
Post-MVP · S · Depende de: 5.3 · Pendiente — *por refinar*

**Descripción:** como owner, quiero ver la cartera agrupada por antigüedad (al día, 1–30, 31–60, más de 60 días), para priorizar los cobros.

#### HU-5.7 Recaudo del mes
Post-MVP · S · Depende de: 5.1 · Pendiente — *por refinar*

**Descripción:** como owner, quiero ver el recaudo por concepto y medio de pago, para conocer los ingresos.

---

### E7 — Notificaciones

**Estado:** Pendiente · **Prioridad:** MVP (enlaces `wa.me`) · **Esfuerzo:** 1 S

**Descripción**
Recordar los pagos sin integraciones costosas.
- **Incluye:** recordatorio por WhatsApp con enlace `wa.me`.
- **No incluye:** lista diaria, recibo por correo (Post-MVP), API oficial de WhatsApp (Futuro).

**Criterios de aceptación**
- Desde el estado de cuenta de María se obtiene un enlace que abre WhatsApp con el detalle de lo pendiente.

**Contrato de la épica**

| Método | Ruta | HU |
|---|---|---|
| GET | `/api/v1/tenants/{tenantId}/guardians/{guardianId}/reminder` | 7.1 |

| HU | Título | Prioridad | Tamaño | Depende de | Estado |
|---|---|---|---|---|---|
| 7.1 | Generar recordatorio por WhatsApp | MVP | S | 5.3 | Pendiente |
| 7.2 | Lista diaria de recordatorios | Post-MVP | S | 7.1 | Pendiente |
| 7.3 | Recibo por correo | Post-MVP | M | E5 | Pendiente |
| 7.4 | API oficial de WhatsApp | Futuro | — | 7.1 | Pendiente |

#### HU-7.1 Generar recordatorio por WhatsApp
MVP · S · Depende de: 5.3 · Pendiente

**Descripción:** como admin o staff, quiero un enlace que abra WhatsApp con el mensaje de cobro listo, para recordar los pagos rápido.

**Criterios de aceptación**
1. `[Int]` Dado un acudiente con saldo, entonces devuelve el mensaje con el detalle de lo pendiente y el enlace `wa.me` a su celular.
2. `[Int]` Dado un acudiente sin celular, entonces responde 409 `GUARDIAN_WITHOUT_PHONE`.
3. `[Unit]` Dado un mensaje con tildes, saltos de línea y montos en pesos, entonces el enlace queda bien codificado.

**Contrato**
- `GET /api/v1/tenants/{tenantId}/guardians/{guardianId}/reminder` → 200
- Respuesta: `{ phone, message, waUrl }`
- Errores: 404 · 409 `GUARDIAN_WITHOUT_PHONE`

**Notas técnicas:** destinatario: el acudiente consultado (normalmente el principal o el que tenga `receives_notifications`). Montos en COP con formato colombiano.
**Impacto en arquitectura:** —
**Impacto en documentación:** catálogo de errores (6.2): `GUARDIAN_WITHOUT_PHONE`.

#### HU-7.2 Lista diaria de recordatorios
Post-MVP · S · Depende de: 7.1 · Pendiente — *por refinar*

**Descripción:** cobros por vencer y vencidos del día, cada uno con su enlace de WhatsApp.

#### HU-7.3 Recibo por correo
Post-MVP · M · Depende de: E5 · Pendiente — *por refinar*

**Descripción:** al confirmar un pago, enviar el recibo por correo con la marca de la academia.

#### HU-7.4 API oficial de WhatsApp
Futuro · — · Depende de: 7.1 · Pendiente — *por refinar*

---

### E6 — Facturación electrónica

**Estado:** Pendiente · **Prioridad:** MVP (proveedor falso primero) · **Esfuerzo:** 2 S + 2 M

**Descripción**
Que cada pago genere su factura electrónica a través de un proveedor autorizado.
- **Incluye:** configurar proveedor, emitir al confirmar el pago, reintentos, PDF.
- **No incluye:** nota crédito (Futuro).

**Criterios de aceptación**
- Un pago confirmado produce una factura ISSUED con el proveedor falso, a nombre del pagador y con solo los conceptos pagados.
- Una factura rechazada se puede reintentar.
- Las credenciales del proveedor nunca están en la base ni en el repositorio.

**Contrato de la épica**

| Método | Ruta | HU |
|---|---|---|
| PUT | `/api/v1/tenants/{tenantId}/invoicing-settings` | 6.1 |
| GET | `/api/v1/tenants/{tenantId}/payments/{paymentId}/invoice` | 6.2 |
| POST | `/api/v1/tenants/{tenantId}/invoices/{invoiceId}/retry` | 6.3 |
| GET | `/api/v1/tenants/{tenantId}/invoices/{invoiceId}/pdf` | 6.4 |

| HU | Título | Prioridad | Tamaño | Depende de | Estado |
|---|---|---|---|---|---|
| 6.1 | Configurar el proveedor de facturación | MVP | S | 1.7 | Pendiente |
| 6.2 | Emitir factura al confirmar un pago | MVP | M | 6.1, 5.1 | Pendiente |
| 6.3 | Reintentar facturas rechazadas o fallidas | MVP | M | 6.2 | Pendiente |
| 6.4 | Descargar la factura (PDF) | MVP | S | 6.2 | Pendiente |
| 6.5 | Nota crédito | Futuro | — | 6.2 | Pendiente |

#### HU-6.1 Configurar el proveedor de facturación
MVP · S · Depende de: 1.7 · Pendiente

**Descripción:** como owner, quiero configurar mi proveedor de facturación, para que los pagos se facturen solos.

**Criterios de aceptación**
1. `[Int]` Dado un proveedor y sus credenciales, cuando guardo, entonces las credenciales van a Vault y en la base queda solo la referencia → 200.
2. `[Int]` Dados datos legales incompletos (HU-1.7), entonces responde 409 `LEGAL_PROFILE_INCOMPLETE`.
3. `[Int]` Dada una consulta de la configuración, entonces nunca devuelve las credenciales.

**Contrato**
- `PUT /api/v1/tenants/{tenantId}/invoicing-settings` → 200 · `GET` → 200 `{ provider, isConfigured }`
- Petición: `{ provider, credentials: { ... } }`
- Errores: 400 `VALIDATION_ERROR` · 403 `INSUFFICIENT_ROLE` · 409 `LEGAL_PROFILE_INCOMPLETE`

**Impacto en arquitectura:** primer uso de Vault desde `Providers.Supabase`.
**Impacto en documentación:** catálogo de errores (6.2): `LEGAL_PROFILE_INCOMPLETE`.

#### HU-6.2 Emitir factura al confirmar un pago
MVP · M · Depende de: 6.1, 5.1 · Pendiente

**Descripción:** como academia, quiero que cada pago confirmado se facture solo, para cumplir con la DIAN sin trabajo manual.

**Criterios de aceptación**
1. `[Int]` Dado un pago confirmado, entonces se registra la emisión en el outbox en la misma transacción y la factura queda PENDING.
2. `[Int]` Dado el job de emisión con el proveedor falso, entonces la factura pasa a ISSUED con número y CUFE, o a REJECTED con el mensaje de error.
3. `[Unit]` Dado un pago repartido, entonces la factura incluye solo los conceptos pagados y va a nombre del pagador (o de sus datos de factura si existen).

**Contrato**
- `GET /api/v1/tenants/{tenantId}/payments/{paymentId}/invoice` → 200 `{ id, status, number, cufe, issuedAt, errorMessage }` · 404 si no hay factura
- La respuesta de `POST /payments` incluye `invoiceStatus`.

**Notas técnicas:** puerto `IInvoiceProvider`; primero el proveedor falso, luego el real con su sandbox.
**Impacto en arquitectura:** primer uso del outbox y del puerto `IInvoiceProvider`.
**Impacto en documentación:** —

#### HU-6.3 Reintentar facturas rechazadas o fallidas
MVP · M · Depende de: 6.2 · Pendiente

**Descripción:** como owner, quiero que las facturas fallidas se reintenten, para no perder ninguna.

**Criterios de aceptación**
1. `[Int]` Dado un error temporal del proveedor, entonces el job reintenta con un límite y espera creciente.
2. `[Int]` Dada una factura REJECTED, cuando el owner la reintenta, entonces vuelve a PENDING y se encola.

**Contrato**
- `POST /api/v1/tenants/{tenantId}/invoices/{invoiceId}/retry` → 202
- `GET /api/v1/tenants/{tenantId}/invoices?status=REJECTED` → 200, lista paginada
- Errores: 409 `INVOICE_NOT_RETRYABLE`

**Impacto en arquitectura:** —
**Impacto en documentación:** catálogo de errores (6.2): `INVOICE_NOT_RETRYABLE`.

#### HU-6.4 Descargar la factura (PDF)
MVP · S · Depende de: 6.2 · Pendiente

**Descripción:** como miembro, quiero descargar o compartir el PDF de la factura, para entregárselo al acudiente.

**Criterios de aceptación**
1. `[Int]` Dada una factura ISSUED, entonces devuelve una URL firmada y temporal al PDF.
2. `[Int]` Dada una factura que no está ISSUED, entonces responde 409 `INVOICE_NOT_ISSUED`.

**Contrato**
- `GET /api/v1/tenants/{tenantId}/invoices/{invoiceId}/pdf` → 200 `{ url, expiresAt }`
- Errores: 404 · 409 `INVOICE_NOT_ISSUED`

**Notas técnicas:** PDF en Storage, carpeta del tenant (`IFileStorage`).
**Impacto en arquitectura:** —
**Impacto en documentación:** catálogo de errores (6.2): `INVOICE_NOT_ISSUED`.

#### HU-6.5 Nota crédito
Futuro · — · Depende de: 6.2 · Pendiente — *por refinar*

**Descripción:** anular contablemente una factura emitida (necesario para revertir pagos ya facturados).

---

### E0-M — Fundaciones del móvil

**Estado:** Pendiente · **Prioridad:** MVP · Empieza después de E1 (necesita `GET /me/tenants`).

**Descripción**
Dejar lista la base de la app móvil para que cada historia de operación tenga su pantalla.
- **Incluye:** proyecto Expo, cliente de la API, autenticación, errores, contexto de academia, builds del piloto.
- **No incluye:** pantallas de negocio (van con cada épica).

**Criterios de aceptación**
- En un celular de prueba, el usuario inicia sesión, elige academia y ve el inicio con la marca de la academia.
- Un error de la API se muestra con un mensaje claro en español.

**Contrato de la épica:** consume `GET /api/v1/me/tenants` (HU-1.2); no expone endpoints.

| HU | Título | Prioridad | Tamaño | Depende de | Estado |
|---|---|---|---|---|---|
| E0-M01 | Proyecto Expo con gluestack-ui v5 y NativeWind v5 | MVP | M | — | Pendiente |
| E0-M02 | Cliente de la API con TanStack Query | MVP | S | E0-M01, E0-07 | Pendiente |
| E0-M03 | Autenticación con Supabase en el móvil | MVP | M | E0-M01 | Pendiente |
| E0-M04 | Manejo de errores | MVP | S | E0-M02 | Pendiente |
| E0-M05 | Contexto de academia y marca | MVP | M | E0-M03, 1.2 | Pendiente |
| E0-M06 | Builds y distribución del piloto | MVP | M | E0-M05, E0-08 | Pendiente |

#### HU-E0-M01 Proyecto Expo con gluestack-ui v5 y NativeWind v5
MVP · M · Pendiente

**Descripción:** crear el proyecto móvil con su estructura y sistema de estilos, para construir pantallas consistentes desde el inicio.

**Criterios de aceptación**
1. `[M]` Expo SDK 57 con Expo Router, gluestack-ui v5 y NativeWind v5 según 6.5; estructura `app/` + `src/features/` + `src/shared/` (3.4).
2. `[M]` Metro resuelve `packages/api-client` y `packages/domain` del workspace de pnpm.
3. `[V]` Typecheck y lint (con límites de importación) pasan en CI (`mobile.yml`).
4. `[Unit]` La app renderiza el layout raíz con sus proveedores.

#### HU-E0-M02 Cliente de la API con TanStack Query
MVP · S · Pendiente

**Descripción:** llamar a la API con el cliente generado desde el OpenAPI versionado, para no escribir tipos a mano ni duplicar estado.

**Criterios de aceptación**
1. `[Unit]` Cada llamada lleva `Authorization: Bearer` y la ruta `/api/v1/tenants/{tenantId}/...` con la academia activa.
2. `[V]` CI regenera el cliente desde `apps/api/openapi/v1.json` y falla si está desactualizado.

#### HU-E0-M03 Autenticación con Supabase en el móvil
MVP · M · Pendiente

**Descripción:** como usuario, quiero iniciar sesión, registrarme y cerrar sesión desde el celular, para usar la app.

**Criterios de aceptación**
1. `[M]` Login, registro y cierre de sesión funcionan contra Supabase local; la sesión se guarda en SecureStore y se renueva sola.
2. `[Unit]` Sin sesión, las rutas de `(app)` redirigen a `(auth)`.

#### HU-E0-M04 Manejo de errores
MVP · S · Pendiente

**Descripción:** como usuario, quiero mensajes de error claros, para entender qué pasó.

**Criterios de aceptación**
1. `[Unit]` Un Problem Details se traduce al mensaje en español según su `code`; un `code` desconocido muestra un mensaje genérico con el `traceId`.
2. `[Unit]` Los `errors` de validación se asignan a los campos del formulario.
3. `[Unit]` Un 401 cierra la sesión y lleva al login.

#### HU-E0-M05 Contexto de academia y marca
MVP · M · Pendiente

**Descripción:** como usuario, quiero elegir la academia en la que trabajo y que la app la recuerde, para no elegirla cada vez.

**Criterios de aceptación**
1. `[M]` Con una membresía entra directo; con varias, ve el selector; sin membresías, la pantalla "sin academia".
2. `[Unit]` Sin academia elegida, las rutas de `(app)` redirigen a `select-tenant`.
3. `[M]` La academia activa se recuerda (SecureStore), se puede cambiar desde "Más" y aplica su color primario.

#### HU-E0-M06 Builds y distribución del piloto
MVP · M · Pendiente

**Descripción:** como operador, quiero instalar la app en los celulares de la academia piloto y corregirla rápido, para validar sin publicar en las tiendas.

**Criterios de aceptación**
1. `[V]` Expo Build genera el perfil *preview* para Android e iOS.
2. `[M]` Distribución con TestFlight y prueba interna de Google Play; una corrección de JavaScript llega con Expo Update.
3. `[M]` Las variables `EXPO_PUBLIC_*` contienen solo valores públicos.

**Pruebas de E0-M:** 7 `[Unit]`.

---

### E0-W — Fundaciones de la web

**Estado:** Pendiente · **Prioridad:** Post-MVP (después del piloto) · *por refinar*

**Descripción**
Dejar lista la base de la web de administración, con lo que el piloto muestre que las academias quieren hacer solas.
- **Incluye:** proyecto Angular 22 + PrimeNG 22 + Tailwind CSS v4 (6.4), cliente de la API, autenticación, interceptores y errores, contexto de academia y marca, despliegue.

**Criterios de aceptación**
- Un owner inicia sesión en la web, elige academia y ve el panel con su marca.

| HU | Título | Prioridad | Tamaño | Depende de | Estado |
|---|---|---|---|---|---|
| E0-W01 | Proyecto Angular 22 con PrimeNG 22 y Tailwind CSS v4 | Post-MVP | M | — | Pendiente |
| E0-W02 | Cliente de la API generado | Post-MVP | S | E0-W01 | Pendiente |
| E0-W03 | Autenticación con Supabase en la web | Post-MVP | M | E0-W01 | Pendiente |
| E0-W04 | Interceptores y manejo de errores | Post-MVP | S | E0-W02 | Pendiente |
| E0-W05 | Contexto de academia y marca | Post-MVP | M | E0-W03 | Pendiente |
| E0-W06 | Despliegue de la web | Post-MVP | M | E0-08 | Pendiente |

Los criterios iniciales siguen la sección 6.4 (incluida la llave de licencia `PRIMEUI_LICENSE_KEY`, que nunca entra al repositorio) y las pruebas mínimas de la web en 6.3. Se refinan al llegar a esta épica.

---

### E8 — Marca blanca

**Estado:** Pendiente · **Prioridad:** Post-MVP · *por refinar*

**Descripción**
Que cada academia vea la plataforma con su identidad.
- **Incluye:** configurar marca, marca por subdominio. **Futuro:** dominio propio, correos de Auth con la marca.

| HU | Título | Prioridad | Tamaño | Depende de | Estado |
|---|---|---|---|---|---|
| 8.1 | Configurar marca (logo, colores, nombre visible, WhatsApp, pie de recibos) | Post-MVP | M | E1 | Pendiente |
| 8.2 | Marca por subdominio (`GET /api/v1/public/branding?host=`, solo datos públicos) | Post-MVP | S | 8.1 | Pendiente |
| 8.3 | Dominio propio | Futuro | — | 8.2 | Pendiente |
| 8.4 | Correos de Auth con la marca de la academia (*Send Email Hook*) | Futuro | — | 8.1 | Pendiente |

---

### E9 — Planes y suscripciones de la plataforma

**Estado:** Pendiente · **Prioridad:** Post-MVP · *por refinar* (en el piloto, un plan "Piloto" con todo habilitado, cargado por seed)

**Descripción**
Cobrarles a las academias y controlar lo que incluye cada plan.

| HU | Título | Prioridad | Tamaño | Depende de | Estado |
|---|---|---|---|---|---|
| 9.1 | Gestionar planes (precio, `limits`, `features`) | Post-MVP | S | E1 | Pendiente |
| 9.2 | Asignar suscripción a una academia (una vigente; precio especial opcional) | Post-MVP | S | 9.1 | Pendiente |
| 9.3 | Registrar pago de una academia | Post-MVP | S | 9.2 | Pendiente |
| 9.4 | Suspender y reactivar academias por falta de pago (PAST_DUE → SUSPENDED; datos intactos) | Post-MVP | M | 9.3 | Pendiente |
| 9.5 | Aplicar límites y funciones del plan (403 `PLAN_FEATURE_DISABLED`, 422 `PLAN_LIMIT_REACHED`) | Post-MVP | M | 9.1 | Pendiente |

---

## 8. Ubicación en el repositorio

| Qué | Dónde |
|---|---|
| Esta especificación completa (decisiones, arquitectura, seguridad, modelo, convenciones, backlog, pendientes) | `docs/specification.md` |
| Diagramas | `docs/diagrams/` |
| Reglas permanentes para el agente (resumen que apunta a las secciones de este documento) | `CLAUDE.md` en la raíz + `apps/api/CLAUDE.md` + `apps/mobile/CLAUDE.md` + `apps/web/CLAUDE.md` |
| Contrato de la API | `apps/api/openapi/v1.json` (generado) |
| Qué es y cómo levantarlo | `README.md` |

No hay archivos de documentación separados ni issues para el backlog: cada PR actualiza este documento (estado de la historia, impactos).

---

## 9. Pendientes y preguntas abiertas

| Tema | Pregunta | Cuándo decidir |
|---|---|---|
| Plan de la VPS | Plan (KVM 1 o 2), plazo de pago y región (la misma de Supabase) | Al llegar a E0-08 |
| Worker y RLS | ¿Rol de sistema que salta RLS, o políticas con contexto de sistema (`app.is_system`)? | Al implementar HU-4.5 |
| Sesiones y excepciones | Sesiones de entrenamiento por día y excepciones (lluvia, cambio de cancha puntual) a partir de las plantillas | Cuando se aborde asistencia |
| Sucursales (`branches`) | Solo si un cliente necesita vista consolidada o comparte acudientes entre sedes (ADR 0021) | Cuando aparezca el caso |
| Sesión entre subdominios | ¿Una sesión por academia o cookie compartida en `.tuapp.com`? | E8 |
| Región de Supabase | ¿Estados Unidos (lista de la SIC) o São Paulo (verificar)? | E0-02 |
| Wireframes del móvil | Validar las 10 pantallas con la academia piloto (¿desde dónde registran pagos hoy?, ¿se entiende el pago parcial?) | Antes de E0-M |
| Cuentas de desarrollador | Apple (USD 99/año) y Google (USD 25 una vez) a nombre de quién | Antes de E0-M06 |
| Acceso del acudiente | Si los acudientes entran a la app: rol (¿`GUARDIAN`?), permisos y qué ven | Después del piloto |
| Nombre comercial | Marca visible (app, tiendas, dominio); revisar dominio, tiendas y registro de marca. No afecta el código (ADR 0024) | Antes de E0-M06 |
| Licencia del repositorio | Público: ¿MIT, otra, o todos los derechos reservados? | Antes del primer release |
| Licencia de PrimeNG | Renovar la licencia Community cada año y confirmar elegibilidad (menos de 5 desarrolladores, menos de 10 empleados, menos de USD 1 M de ingresos); si se deja de calificar, pasar a la comercial | Cada año desde la emisión (al empezar la web) |
| Migración a Angular 23 | Angular 23 se espera hacia junio de 2027; Angular 22 tiene LTS hasta junio de 2028 | Planificar en 2027 |
| Proveedor de facturación | Factus, Alegra o Dataico: sandbox, modelo aliado y precio | Antes de HU-6.2 |
| Cambio de slug | ¿Permitir y redirigir, o bloquear? | E8 |
| Validación legal | Revisión con un especialista en protección de datos | Antes del piloto con datos reales |
| Contrato de transmisión | Texto del contrato academia–plataforma | Antes del piloto |
| Estado de cuenta | Definir la vista `v_account_statements` | HU-5.3 |
| Distribución automática de pagos | ¿Proponer por antigüedad por defecto? | HU-5.1 |
