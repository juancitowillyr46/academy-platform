Historia: docs/backlog/epic-00-api-foundations/hu-00-03-supabase-authentication.md

## Why

HU-00.03 Autenticación con Supabase (barrera B2): aceptar solo tokens válidos de Supabase, para que nadie pueda hacerse pasar por otro usuario. Además se saca la CLI de Supabase de la máquina del desarrollador y se fija en el repositorio.

## What Changes

- `Providers.Supabase` configura `JwtBearer` (firma por JWKS, emisor, audiencia, expiración; `MapInboundClaims = false`) con Options validadas al arrancar; el host lo registra con una línea.
- Puerto `ICurrentUser` en `Shared.Contracts` (lee el claim `sub`) y su adaptador en `Providers.Supabase`.
- Respuesta 401 `UNAUTHENTICATED` en Problem Details (con `traceId`) para token ausente, alterado, vencido o de otro emisor.
- `GET /dev/me` protegido, solo fuera de Production (en Production responde 404).
- Herramientas: `package.json` en la raíz con la CLI de Supabase como dependencia de desarrollo (versión fija) y scripts `db:start`, `db:stop` y los que pidan las pruebas E2E; `[inbucket]` en `supabase/config.toml` pasa a su sección actual; README con prerrequisitos y cómo encender/apagar Supabase local.
- Sin migración ni tablas nuevas. Sin cambios en OpenAPI/Scalar (HU-00.07); el `v1.json` se regenera tras actualizar con main.

## Capabilities

### New Capabilities
- `supabase-authentication`: validación de JWT de Supabase, `ICurrentUser` y el endpoint de desarrollo `/dev/me`.

### Modified Capabilities
- `solution-structure`: solo si el spec vigente describe prerrequisitos de herramientas; se confirma al aplicar (por ahora ninguna).

## Impact

- Código: `Providers.Supabase`, `Shared.Contracts`, `Hosts/AcademyPlatform.Api/Configuration/Authentication*.cs` (+ una línea por bloque en `Program.cs`), pruebas `[Int]`, `[Arq]` y `[E2E]`.
- Raíz: `package.json`, lockfile, `.gitignore` si hace falta; `supabase/config.toml`.
- Docs: `README.md`, `docs/architecture.md` (2, 3.4), `docs/testing.md`.
- Secretos: URL/emisor/audiencia en User Secrets o variables de entorno; nunca en el repo.
