# 3. Arquitectura de la solución

## 3.1 Componentes y despliegue

| Componente | Tecnología | Despliegue |
|---|---|---|
| API REST | .NET 10, Minimal APIs, EF Core | VPS Hostinger con Dokploy (Traefik + HTTPS), en la región de Supabase; se contrata al llegar a HU-00.08. En desarrollo, local |
| Servicio interno (Worker) | .NET 10, Hangfire | Al inicio, dentro de la API (Hangfire); el proyecto `Worker` se crea cuando Hangfire salga de la API |
| Base de datos | PostgreSQL en Supabase (nube) | Supabase; plan Pro cuando haya pilotos |
| Autenticación | Supabase Auth (JWT) | Supabase |
| Archivos | Supabase Storage | Supabase |
| Móvil (MVP) | Expo SDK 58 (React Native) + gluestack-ui v5 + NativeWind v5 (mismo repositorio) | Piloto: TestFlight (iOS) y prueba interna (Android) con Expo Build/Submit; correcciones con Expo Update. Después, tiendas |
| Web (después del piloto) | Angular 22 + PrimeNG 22 + Tailwind CSS v4 (mismo repositorio) | Contenedor en Dokploy (nginx) |

Entorno local: .NET 10 SDK en Windows (`dotnet watch`) + Supabase local en Docker Desktop (`corepack pnpm db:start`; la CLI de Supabase no se instala global, es dependencia de desarrollo con versión fija en el `package.json` de la raíz: Postgres 54322, API/Auth 54321, Studio 54323, Mailpit 54324 y su SMTP 54325).

### QuestPDF: versión, uso y licencia

Librería con la que la API genera los PDF (ADR 0037). Revisado el 2026-12-18.

| Tema | Detalle |
|---|---|
| Versión | **2026.9.2**, fijada exacta en `apps/api/Directory.Packages.props` |
| Dónde se usa | Solo en la API, en `Providers.Pdf`, detrás del puerto `IPdfGenerator` ([3.3](#33-servicios-internos-puertos)). Los módulos arman un `PdfDocument` y no conocen la librería; las apps descargan el PDF ya hecho |
| Para qué | Recibo de caja (HU-05.08). Se genera cada vez que se pide, sin guardarlo |
| Licencia | **Community** (términos 3.0 del 2026-07-06). No es MIT: es gratuita, también para uso comercial, con menos de USD 1 M de ingresos brutos en el último año fiscal. No pide registro ni llave; se declara en el código (`LicenseType.Community`) |
| No aplica a | Entidades públicas y empresas que cotizan en bolsa, sin importar sus ingresos |
| Si se supera el límite | 90 días desde el cierre de ese año fiscal para comprar la licencia o dejar de usarla |
| Al actualizar | Cada versión trae sus propios términos: leer `LICENSE.md` del paquete antes de subir la versión |
| Plataformas | Incluye binarios nativos (unos 11 MB en Linux x64). Verificado en Windows y en la imagen `mcr.microsoft.com/dotnet/aspnet:10.0` |
| Fuente | Public Sans (licencia OFL), incluida en el proyecto; no usa las fuentes del sistema |

**Por qué no PDFsharp + MigraDoc:** desde la versión 6.5.0 (2026-10-14) su licencia es AGPL o comercial. La última MIT es la 6.2.4 (2026-01-06), que además trae `System.Security.Cryptography.Pkcs` 8.0.1 con vulnerabilidades conocidas. Queda como salida si QuestPDF deja de servir: se cambia solo el adaptador.

**PdfPig** 0.1.16 (Apache 2.0) lee el texto de los PDF, solo en las pruebas de integración.

## 3.2 Módulos

| Módulo | Tablas | Responsabilidad |
|---|---|---|
| Tenancy | tenants, tenant_members, tenant_invitations, tenant_branding, tenant_legal_profiles, profiles | Academias, miembros, invitaciones, marca blanca. Barrera B3. Sirve la página web del enlace de invitación (`/invite/{token}`, HU-01.13, ADR 0034) como recursos embebidos de `Features/InvitePage/` |
| Platform | platform_admins, platform_plans, tenant_subscriptions, platform_payments | Planes, suscripciones, límites y funciones por plan |
| People | people, guardians, players, player_positions, guardian_links, person_health, data_consents | Personas, roles, autorizaciones de datos |
| Groups | groups, group_assignments, venues, schedule_templates, schedule_template_slots | Categorías, grupos, camisetas, lugares de entrenamiento y horarios |
| Billing | billing_concepts, enrollment_packages, package_items, enrollments, enrollment_items, charges, payments, payment_allocations | Inscripciones, cobros, pagos, saldos |
| Invoicing | invoices | Facturación electrónica con proveedor |
| Notifications | (por definir) | Recordatorios y correos |
| Audit | audit_logs | Consulta de la auditoría. `audit_logs` la escribe la infraestructura común (`Shared.Infrastructure`, interceptor de auditoría), salvo el alta de una academia (`create_tenant`), el envío de la invitación OWNER (`renew_owner_invitation`) y la aceptación de una invitación (`accept_invitation`), en la base; el módulo solo la consultará |

Reglas: cada módulo es dueño de sus tablas; comunicación por `*.Contracts` (interfaces, DTOs, eventos; por ejemplo, People pide a `Tenancy.Contracts` la fecha de hoy de la academia con `IAcademyClock`); ningún módulo referencia el núcleo de otro ni `Providers.*`. Verificado con tests de arquitectura.

## 3.3 Servicios internos (puertos)

| Puerto | Adaptador inicial | Futuro |
|---|---|---|
| `IEmailSender` | SMTP (`Providers.Email`, MailKit); Mailpit en local | Resend (candidato), por SMTP o con otro adaptador |
| `IUserAccounts` | API de administración de Supabase Auth (`Providers.Supabase`, `SupabaseUserAccounts`); el único código con la clave secreta (ADR 0033) | Otro proveedor de Auth |
| `IFileStorage` (ruta con `tenant_id` armada por el adaptador) | Supabase Storage | S3 |
| `IWhatsAppNotifier` | Enlaces `wa.me` | API de WhatsApp Business |
| `IInvoiceProvider` (módulo Invoicing) | Falso | Factus, Alegra o Dataico |
| `IPdfGenerator` | QuestPDF (`Providers.Pdf`); versión y licencia en [3.1](#questpdf-versión-uso-y-licencia) | PDFsharp + MigraDoc 6.2.4 |
| `ISecretStore` | Supabase Vault | — |
| `ICurrentUser` | Lee el claim `sub` del JWT de Supabase | Otro proveedor de identidad |
| `IClock` | Reloj del sistema | Reloj fijo en tests |

## 3.4 Estructura del proyecto (monorepo)

Un solo repositorio público con la API, la app móvil y la web. Cada historia se entrega en **un solo PR** que incluye la API y su interfaz (móvil o web).

```
academy-platform/
├── CLAUDE.md                        → reglas generales para Claude Code (corto)
├── README.md                        → qué es, cómo levantar todo en local
├── .editorconfig  .gitignore  .gitattributes  global.json   → global.json fija el SDK de .NET (10.0.400, rollForward latestFeature)
├── package.json                     → herramientas de desarrollo (CLI de Supabase fijada, scripts `db:start`/`db:stop`) y workspaces JS/TS (web y packages; mobile después)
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
│   └── pull_request_template.md     → historia (HU-NN.MM) + lista de criterios [M] + impactos aplicados
│
├── .claude/
│   ├── commands/                    → comandos propios (por ejemplo /nueva-historia)
│   └── agents/                      → story-developer (propone e implementa una HU) · tenant-isolation-reviewer (fugas entre academias)
│
├── docs/
│   ├── README.md                    → índice de la documentación (única fuente de verdad: toda la carpeta docs/)
│   ├── context.md, decisions.md, architecture.md, security.md, data-model.md, conventions.md, testing.md, open-questions.md
│   ├── backlog/                     → README.md (cómo se trabaja y orden) + epic-NN-<nombre>/ (README.md de la épica + hu-NN-MM-<slug>.md por historia)
│   └── diagrams/                    → modelo_datos, componentes_movil, componentes_web (.png / .svg)
│
├── openspec/                        → OpenSpec (ADR 0026)
│   ├── config.yaml                  → idioma, contexto y reglas del proyecto
│   ├── changes/                     → un cambio por historia en curso (hu-NN-MM-<slug>/); archive/ al terminar
│   └── specs/                       → lo que el sistema hace, por capacidad
│
├── database/                        → SQL versionado que no genera EF
│   ├── policies/                    → una por tabla (tenants.sql, tenant_members.sql, …), solo `to app_api`
│   ├── views/                       → v_charge_balances.sql, …
│   ├── functions/                   → is_member.sql, has_role.sql, resolve_tenant_access.sql (B3), create_tenant.sql, …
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
│   │   │   │   ├── AcademyPlatform.Api/        → arranque, registro de los endpoints de cada módulo, filtros (B3), OpenAPI/Scalar, Dockerfile
│   │   │   │   └── AcademyPlatform.Worker/     → jobs (Hangfire). Todavía no existe: se crea cuando Hangfire salga de la API
│   │   │   ├── Shared/
│   │   │   │   ├── AcademyPlatform.Shared.Kernel/          → TenantEntity, ITenantContext, Result, IClock
│   │   │   │   ├── AcademyPlatform.Shared.Contracts/       → puertos: IEmailSender, IFileStorage, ICurrentUser, …
│   │   │   │   └── AcademyPlatform.Shared.Infrastructure/  → AppDbContext, interceptores, conversor de enums, outbox
│   │   │   ├── Providers/
│   │   │   │   ├── AcademyPlatform.Providers.Email/        → correo por SMTP
│   │   │   │   ├── AcademyPlatform.Providers.Pdf/          → PDF con QuestPDF (IPdfGenerator)
│   │   │   │   └── AcademyPlatform.Providers.Supabase/     → JWT, cuentas (IUserAccounts), RLS, Storage, Vault, Send Email Hook
│   │   │   └── Modules/
│   │   │       ├── Tenancy/      (Tenancy.Contracts + Tenancy: Domain/, Features/, Persistence/)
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
│   │       └── AcademyPlatform.E2E.Tests/             → requiere `corepack pnpm db:start`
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
│   └── mobile/                      → Expo SDK 58 · React Native · gluestack-ui v5 + NativeWind v5
│       ├── CLAUDE.md                → reglas propias del móvil (Expo Router, features/shared, estado, estilos)
│       ├── app.config.ts            → nombre, íconos, esquema de enlaces, variables EXPO_PUBLIC_*
│       ├── eas.json                 → perfiles de build: development, preview (piloto), production
│       ├── package.json
│       ├── metro.config.js          → NativeWind + workspace de pnpm
│       ├── global.css               → tokens del sistema de diseño (Tailwind CSS v4, NativeWind v5)
│       ├── eslint.config.js         → límites de importación (features / shared)
│       ├── jest.config.js  postcss.config.mjs  nativewind-env.d.ts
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
- Proyectos de módulo: `AcademyPlatform.Modules.<Módulo>` y `AcademyPlatform.Modules.<Módulo>.Contracts`, en `src/Modules/<Módulo>/`. Cada uno expone `Add<Módulo>` y `Map<Módulo>Endpoints` en `<Módulo>Module.cs`; `Program.cs` del host los llama una sola vez y no se edita al agregar casos de uso.
- Las reglas de dependencia entre proyectos las verifica `AcademyPlatform.Architecture.Tests` leyendo los `.csproj` (sin librería externa).

## 3.5 Reparto de funcionalidades: móvil y web

- **Móvil (React Native):** la operación diaria en la cancha y la gestión de la academia por el owner y el admin, según su rol (ADR 0031). MVP.
- **Web (Angular):** sin fecha (ADR 0031). Cuando llegue: reportes, vistas amplias y panel de plataforma.
- **Operador de la plataforma:** solo crea academias y administra la plataforma (planes, suspensión, reintentos de facturas). No gestiona academias; para soporte usa una membresía explícita ([4.3](security.md#43-usuarios-tenants-y-membresías)).

| Área | Funcionalidad | HU | Móvil | Web | En el MVP |
|---|---|---|---|---|---|
| Acceso | Login, registro, cierre de sesión | HU-10.03, HU-10.07 / HU-11.03 | ✅ | ✅ | Móvil |
| | Selector de academia / "sin academia" | HU-01.02 | ✅ | ✅ | Móvil |
| | Aceptar invitación (enlace) | HU-01.04 | ✅ | ✅ | Móvil |
| | Crear academia | HU-01.01 | — | ✅ (plataforma) | Operador (Scalar) |
| | Registrar mi academia (autorregistro + primer lugar opcional) | HU-01.08 | ✅ | — | Post-MVP |
| | Invitar (owner, admin), deshabilitar miembros (owner) | HU-01.03, HU-01.05 | ✅ | ✅ | Móvil |
| | Datos legales de la academia (owner) | HU-01.07 | ✅ | ✅ | Móvil |
| | Nombre de la academia (owner) | HU-01.10 | ✅ | ✅ | Móvil |
| Personas | Registrar jugador con acudiente principal | HU-02.01 | ✅ Rápido (datos mínimos) | ✅ Completo | Móvil |
| | Autorización de datos | HU-02.02 | ✅ Al registrar | ✅ | Móvil |
| | Vincular acudiente adicional, cambiar principal | HU-02.03, HU-02.04 | ✅ | ✅ | Móvil |
| | Corregir datos, quitar acudiente, cambiar estado y fecha de ingreso, borrar (owner, admin) | HU-02.09–HU-02.12, HU-02.19 | ✅ Desde la ficha: "Editar" en cada sección | ✅ | Móvil |
| | Buscar jugador y acudiente | HU-02.08, HU-02.14, HU-02.19 | ✅ Búsqueda, con el filtro "Sin autorización"; los acudientes que coinciden van debajo | ✅ Tabla con filtros | Móvil |
| | Ficha del jugador | HU-02.08, HU-02.15, HU-02.19 | ✅ Resumida: acudientes, datos personales y datos del jugador (qué debe llega con EP-05) | ✅ Completa | Móvil |
| | Ficha del acudiente | HU-02.14, HU-02.22 | ✅ Contacto (llamar, WhatsApp y correo), jugadores a cargo y "Editar" (owner, admin); lo que debe llega con HU-05.03 | ✅ Completa | Móvil |
| | Posiciones, salud | HU-02.05, HU-02.06 | — | ✅ | Post-MVP |
| Grupos | Crear y gestionar grupos, camisetas | HU-03.01–HU-03.03 | ✅ | ✅ | Móvil (crear) / Post-MVP |
| | Lugares de entrenamiento | HU-03.05 | ✅ | ✅ | Móvil |
| | Plantillas de horario y asignación a grupos | HU-03.06, HU-03.07 | ✅ | ✅ | Móvil |
| | Horario en la ficha del grupo y del jugador | HU-03.06 | ✅ "Mar y jue · La Villa · 3:30–5:30 p. m." | ✅ | Móvil |
| | Quién entrena hoy (+ mapa del lugar) | HU-03.08 | ✅ En el inicio | ✅ | Post-MVP |
| Cobros | Conceptos y paquetes | HU-04.01, HU-04.02 | ✅ | ✅ | Móvil |
| | Inscribir con paquete | HU-04.03 | ✅ | ✅ | Móvil |
| | Inscribir con conceptos sueltos | HU-04.03 | ✅ | ✅ | Móvil |
| | Cobro suelto (uniforme, torneo) | HU-04.04 | ✅ | ✅ | Móvil |
| | Anular cobro | HU-04.06 | ✅ | ✅ | Móvil |
| Pagos | **Registrar pago con abonos** (y comprobante) | HU-05.01 | ✅ **Principal** | ✅ | Móvil |
| | Cobros pendientes | HU-05.02 | ✅ | ✅ | Móvil |
| | Estado de cuenta del acudiente | HU-05.03 | ✅ Resumido + compartir | ✅ Completo | Móvil |
| | Revertir pago, cambiar pagador | HU-05.04, HU-05.05 | ✅ | ✅ | Móvil |
| | Cartera por antigüedad | HU-05.06 | — | ✅ | Post-MVP (el operador envía un CSV si se pide) |
| | Recaudo del mes | HU-05.07 | ✅ Indicador | ✅ | Móvil |
| Facturación | Configurar proveedor | HU-06.01 | ✅ | ✅ | Móvil |
| | Emisión automática | HU-06.02 | (worker) | (worker) | Automática |
| | Estado de la factura de un pago | HU-06.02 | ✅ | ✅ | Móvil |
| | Reintentar facturas | HU-06.03 | — | ✅ | Operador (panel de Hangfire) |
| | PDF de la factura | HU-06.04 | ✅ Compartir | ✅ Descargar | Móvil |
| Notificaciones | Recordatorio por WhatsApp (`wa.me`) | HU-07.01 | ✅ **Principal** | ✅ | Móvil |
| Inicio | Panel | — | ✅ Simple (recaudo del mes solo para owner y admin, jugadores al día y vencidos) | ✅ Completo | Móvil |
| Marca | Configurar / aplicar marca blanca | 8.x | Aplicar | Configurar y aplicar | Post-MVP |
| Plataforma | Planes y suscripciones | 9.x | — | ✅ | Operador |

**Navegación del móvil:** barra inferior con Inicio, Buscar, Cobros y Academia; se oculta en formularios y flujos (ADR 0031). Acciones de gestión según el rol: lo que el rol no permite no se muestra.

**Pantallas del móvil en el MVP:** login y registro · selector de academia · inicio · buscar · ficha del jugador (con más acciones) · ficha del acudiente · inscribir · **registrar pago** · cobro suelto · cobros · recordatorio por WhatsApp · editar jugador · agregar acudiente · academia (nombre, datos legales, miembros, invitar, conceptos y paquetes). Los bocetos se validan con la academia piloto ([9](open-questions.md)); las pantallas de grupos, lugares, horarios y facturación se diseñan al llegar a sus épicas. **Construidas:** login (HU-10.03), selector de academia y «sin academia» (HU-10.05), inicio con el recaudo del mes y los jugadores según el rol (HU-05.07), buscar y ficha del jugador con «Más» (HU-02.15), ficha del acudiente (HU-02.14) y su edición (HU-02.22), la pestaña Academia con datos legales, miembros con su hoja de acciones e invitar (HU-01.11), e inscribir: jugador, acudiente y autorización (HU-02.17; el paquete y los cobros llegan con HU-04.03); «Cambiar de academia» y «Salir» están en Academia › Tu cuenta. Barra inferior: Inicio, Buscar y Academia; Cobros se agrega con EP-05.

## 3.6 Diagramas de componentes

Versiones completas: `docs/diagrams/componentes_movil.png` / `.svg` y `docs/diagrams/componentes_web.png` / `.svg`. La arquitectura del móvil, con sus diagramas y su stack, está en [3.8](mobile-architecture.md).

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

## 3.7 Entorno de desarrollo local

Todo lo que no es código .NET corre en **contenedores de Docker**. En Windows no se instala nada más que Docker Desktop, Node.js 24 y el SDK de .NET 10 (fijado en `global.json`).

### corepack y pnpm

| Pieza | Qué es |
|---|---|
| **pnpm** | Gestor de paquetes de Node, alternativo a npm: más rápido, ocupa menos disco y maneja bien un monorepo (`apps/`, `packages/`). |
| **corepack** | Viene con Node.js 24. Lee `"packageManager": "pnpm@x.y.z"` del `package.json` de la raíz, descarga **esa versión exacta** de pnpm a una caché del usuario (una sola vez) y la ejecuta. Es el equivalente a `global.json` para el SDK de .NET. |

- Se usa siempre como `corepack pnpm <comando>`. No se ejecuta `corepack enable` ni se instala pnpm de forma global: no se toca el PATH.
- La CLI de Supabase es una dependencia de desarrollo del repositorio (versión exacta en `package.json`); vive en `node_modules`, no en el sistema.

### Comandos

| Comando | Qué hace |
|---|---|
| `corepack pnpm install` | Trae las dependencias de Node del repositorio, incluida la CLI de Supabase. La primera vez y cuando cambien. |
| `corepack pnpm db:start` | Crea y enciende los contenedores de Supabase de este proyecto (`supabase_*_academy-platform`) con la configuración de `supabase/config.toml`. |
| `corepack pnpm db:status` | Muestra URLs y claves locales (`anon`, `service_role`, solo de desarrollo). |
| `corepack pnpm db:reset` | Deja la base local lista desde cero, sin `supabase db reset` (no usamos `supabase/migrations`): recrea el esquema `public`, aplica las migraciones de EF Core (usuario `postgres`), `database/roles/app_api.sql` (contraseña local de `app_api`, `APP_API_PASSWORD` opcional) y `database/seed/seed_local.sql`. Requiere `db:start`, Docker y el SDK de .NET; borra los datos del esquema `public` (el esquema `auth` no se toca). Flujo de un clon nuevo: `install` → `db:start` → `db:reset`. |
| `corepack pnpm db:token <correo> [contraseña]` | Imprime solo el `access_token` (JWT) de un usuario del seed (contraseña por defecto `Test1234!`) para pegarlo como Bearer en Scalar. La anon key se lee de la CLI fijada (`supabase status -o env`). Falla con mensaje claro y código distinto de 0 si Supabase local no está encendido o el login falla. |
| `corepack pnpm dev` | Levanta todo para probar en el celular: Docker Desktop (lo abre si está apagado), Supabase local, la API en la red (puerto 5080) y Expo con la IP del PC (`LAN_IP` la fija a mano). Ctrl+C detiene la API y Expo; Supabase sigue encendido. No reinicia la base. El registro de la API queda en `academy-api.log`, en la carpeta temporal. |
| `corepack pnpm db:stop` | Apaga y **borra los contenedores**; los datos quedan en el volumen. |
| `corepack pnpm --filter @academy-platform/mobile start` | Arranca Expo; en el iPhone se abre con Expo Go escaneando el código QR (misma red Wi-Fi). También `typecheck`, `lint` y `test`. |

**Servicios encendidos (7):** `db` (Postgres), `auth`, `kong` (entrada por el puerto 54321), `rest`, `inbucket` (Mailpit), `studio` y `pg_meta`. Realtime, Storage, Edge Functions y Analytics están apagados en `supabase/config.toml` porque hoy no se usan; la historia que necesite uno lo activa ahí, en su PR. La primera vez, `db:start` descarga las imágenes de la versión fijada de la CLI (puede tardar minutos); después arranca en segundos.

En el día a día también sirven los botones de Docker Desktop (▶ y ■), que equivalen a `docker start` y `docker stop`: dejan los contenedores creados. Tras cambiar `supabase/config.toml` hay que usar `db:stop` y `db:start` para que los contenedores se recreen con la configuración nueva.

### Probar la API desde Scalar

1. `corepack pnpm db:start` y `corepack pnpm db:reset` (base local con migraciones y seed).
2. Cadena de conexión de `app_api` en User Secrets (`ConnectionStrings:Default`; la imprime `db:reset`).
3. `dotnet run --project apps/api/src/Hosts/AcademyPlatform.Api`: perfil `http` de `launchSettings.json`, entorno Development, **`http://localhost:5080`**.
4. Abrir `http://localhost:5080/scalar`.
5. `corepack pnpm db:token ana.owner@test.com` y pegar el resultado como Bearer en Scalar.
6. Probar `GET /dev/me`: devuelve `sub`, `role`, `aud`, `iss`, `exp` del token.

### Accesos

| Qué | Dónde |
|---|---|
| Studio (panel web: tablas, editor SQL, usuarios de Auth) | `http://localhost:54323` |
| API de Supabase (Auth, REST) | `http://localhost:54321` |
| Base de datos (DBeaver, pgAdmin, `psql`) | `localhost:54322`, usuario `postgres`, contraseña `postgres` |
| Mailpit (correos de Auth y de la API, no salen de la máquina) | `http://localhost:54324` (SMTP en 54325) |

### Dónde se configura cada cosa

| Qué | Dónde |
|---|---|
| Ajustes de Supabase (puertos, Auth, plantillas de correo) | `supabase/config.toml` y después `db:stop` + `db:start` |
| Tablas y columnas | Migraciones de EF Core |
| Políticas RLS, vistas, funciones | `database/`, aplicadas por migración |
| Datos de prueba (ficticios) | `database/seed/seed_local.sql` |
| Explorar y probar | Studio o el editor SQL, libremente. Lo que deba quedarse pasa a un archivo del repositorio |

### Versiones de las imágenes

Las imágenes de Supabase se descargan de registros remotos. Si cada desarrollador usara una versión distinta, o si lo local se separara de la nube, aparecerían incompatibilidades (un tipo, una función o un comportamiento de Auth que existe en un lado y no en el otro). Reglas:

1. **La versión de la CLI fija las imágenes del entorno local.** Está fijada en `package.json` (versión exacta, sin `^`); todos los desarrolladores y la CI usan las mismas imágenes.
2. **`[db] major_version` de `supabase/config.toml`** (hoy 17) debe coincidir con la versión mayor de Postgres del proyecto en la nube.
3. **Las pruebas de integración usan una imagen fijada** de `supabase/postgres` (hoy `public.ecr.aws/supabase/postgres:17.12.0.006`, la misma que usa la CLI 3.5.0 en local; al subir la CLI se actualiza junto con ella). Nunca etiquetas flotantes (`latest`, `17-alpine`): una etiqueta flotante cambia sola de versión.
4. **Al crear el proyecto en la nube**, se comparan sus versiones (Postgres, Auth) con las locales. `supabase link` permite que la CLI use las versiones de servicios del proyecto remoto; queda por decidir si esos archivos de versión se guardan en el repositorio (ver [pendientes](open-questions.md)).
5. **Actualizar versiones es un PR propio:** CLI, imagen de las pruebas y `major_version` juntos, con CI en verde.

### Volumen de datos

Un **volumen de Docker** es una carpeta que administra Docker, separada de los contenedores. La base de datos local guarda ahí sus archivos: `supabase_db_academy-platform` contiene todo lo de Postgres (tablas, datos del seed, usuarios de Auth, migraciones aplicadas).

| Situación | Qué pasa con los datos |
|---|---|
| `db:stop` (los contenedores se borran) | Se **conservan** en el volumen; `db:start` crea contenedores nuevos que vuelven a usarlo |
| Botón ■ de Docker Desktop (`docker stop`) | Se conservan |
| Borrar el volumen (`supabase stop --no-backup` o `docker volume rm supabase_db_academy-platform`) | **Se pierden**: el siguiente `db:start` crea una base vacía; hay que aplicar las migraciones y cargar el seed de nuevo |

- Cada proyecto tiene sus propios volúmenes (el nombre termina en el `project_id` de `config.toml`), así que otros proyectos locales de Supabase no se mezclan con este.
- El volumen no está en el repositorio ni se comparte: cada desarrollador tiene el suyo. Solo contiene datos ficticios.
