## 1. Tests primero

- [x] 1.1 `[Int]` Sin token, alterado, vencido y de otro emisor → 401 `UNAUTHENTICATED`
- [x] 1.2 `[Int]` Production → `/dev/me` 404
- [x] 1.3 `[E2E]` Token real de Supabase Auth local → `/dev/me` con `sub`, `role`, `aud`, `iss`, `exp` (no se ejecuta; la corre el orquestador)

## 2. Código

- [x] 2.1 `ICurrentUser` en `Shared.Contracts`
- [x] 2.2 `SupabaseAuthOptions`, `AddSupabaseAuthentication` y adaptador de `ICurrentUser` en `Providers.Supabase`
- [x] 2.3 Respuesta 401 `UNAUTHENTICATED` (Problem Details)
- [x] 2.4 Host: `Configuration/Authentication*.cs`, `/dev/me` y una línea por bloque en `Program.cs`

## 3. Herramientas del repo

- [x] 3.1 `package.json` raíz con pnpm 12.25.1 (corepack) y la CLI de Supabase 3.5.0 fijada y scripts `db:start`, `db:stop` (y los de E2E); lockfile; `.gitignore`
- [x] 3.2 `[inbucket]` → sección actual en `supabase/config.toml`
- [x] 3.3 README: prerrequisitos (sin CLI global) y encender/apagar Supabase local con Docker Desktop

## 4. Cierre

- [x] 4.1 Actualizar con main (HU-00.07) y regenerar `apps/api/openapi/v1.json` (diferido: se hace al actualizar con main tras HU-00.07)
- [ ] 4.2 Impactos en docs: `README.md`, `docs/architecture.md` (2, 3.4), `docs/testing.md`
- [ ] 4.3 Marcar la historia como Hecha en la tabla de su épica; `openspec validate --strict`
