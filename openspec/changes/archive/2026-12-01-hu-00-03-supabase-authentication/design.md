## Context

Barrera B2 (docs/security.md 4.1). `Providers.Supabase` es el único proyecto que conoce Supabase (ADR 0005). HU-00.07 toca el host (OpenAPI/Scalar) en paralelo y se fusiona primero: la configuración va en archivos propios.

## Goals / Non-Goals

- Goals: validar JWT de Supabase; `ICurrentUser`; `/dev/me`; CLI de Supabase fijada en el repo.
- Non-Goals: membresía/tenant (B3), políticas RLS (B5), uso de `ICurrentUser` en el interceptor de auditoría, OpenAPI/Scalar, migraciones.

## Decisions

- Contrato: `GET /dev/me` (sin petición) → 200 `{ sub, role, aud, iss, exp }` (`exp` en segundos Unix, número; el resto texto) · 401 `UNAUTHENTICATED` (Problem Details con `code` y `traceId`) · 404 en Production (la ruta no se mapea).
- `Shared.Contracts`: `ICurrentUser { Guid? UserId }` (claim `sub`); adaptador `HttpContextCurrentUser` en `Providers.Supabase` sobre `IHttpContextAccessor`. Justificación: puerto listado en architecture 3.3.
- `Providers.Supabase`: `SupabaseAuthOptions` (`Authority`/URL, `Issuer`, `Audience`) validadas con `ValidateOnStart`; `AddSupabaseAuthentication(IConfiguration)` registra `JwtBearer` con `MetadataAddress`/JWKS, `MapInboundClaims = false`, `ClockSkew` pequeño. Valores en User Secrets/entorno (`SupabaseAuth__...`); `appsettings.json` solo con valores no secretos por defecto del entorno local.
- 401: `OnChallenge` escribe Problem Details con `code` `UNAUTHENTICATED` reutilizando el formato de HU-00.06 (sin detalles internos del validador).
- Host: `Configuration/Authentication*.cs` con `AddApiAuthentication()` y `UseApiAuthentication()` (authN/authZ); en `Program.cs` una línea por bloque. `/dev/me` en `Configuration/DevEndpoints.cs`, mapeado solo si `!env.IsProduction()`, con `RequireAuthorization()`.
- Pruebas `[Int]` (WebApplicationFactory): tokens firmados con una clave de prueba y JWKS/clave simétrica sustituida en la fábrica; casos: sin token, alterado, vencido, otro emisor; Production → 404. Un endpoint protegido de prueba se registra en la fábrica. `[E2E]` en `AcademyPlatform.E2E.Tests` con token real del Auth local (escrita, no ejecutada por el agente). `[Arq]`: los módulos no referencian `Providers.Supabase` (ya existe) y `ICurrentUser` solo se implementa en el proveedor.
- Herramientas: `package.json` raíz (`private`, `devDependencies.supabase` con versión exacta, scripts `db:start`, `db:stop`, `db:status`, `db:reset` no usado por agentes). Gestor: ver pregunta abierta; los scripts son iguales con npm o pnpm. `[inbucket]` → `[mailpit]` (mismo puerto 54324), comprobando que la CLI fijada no avise.

## Risks / Trade-offs

- La CLI por npm descarga un binario en `postinstall`; con pnpm 10 hay que permitirlo en `onlyBuiltDependencies`.
- JWKS de Supabase local usa claves asimétricas solo en CLI recientes; si el Auth local firma con secreto HS256, la validación usará la clave simétrica de User Secrets (se confirma al aplicar con el E2E del orquestador).

## Open Questions

- Gestor de paquetes (npm vs corepack pnpm) y si `package.json` raíz coexiste después con `pnpm-workspace.yaml`.
- Nombre exacto de la sección que reemplaza a `[inbucket]` (se verifica con la CLI fijada).
