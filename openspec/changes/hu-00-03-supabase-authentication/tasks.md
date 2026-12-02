## 1. Tests primero

- [ ] 1.1 `[Int]` Sin token, alterado, vencido y de otro emisor → 401 `UNAUTHENTICATED`
- [ ] 1.2 `[Int]` Production → `/dev/me` 404
- [ ] 1.3 `[E2E]` Token real de Supabase Auth local → `/dev/me` con `sub`, `role`, `aud`, `iss`, `exp` (no se ejecuta; la corre el orquestador)
- [ ] 1.4 `[Arq]` `ICurrentUser` implementado solo en `Providers.Supabase`; módulos sin referencia al proveedor

## 2. Código

- [ ] 2.1 `ICurrentUser` en `Shared.Contracts`
- [ ] 2.2 `SupabaseAuthOptions`, `AddSupabaseAuthentication` y adaptador de `ICurrentUser` en `Providers.Supabase`
- [ ] 2.3 Respuesta 401 `UNAUTHENTICATED` (Problem Details)
- [ ] 2.4 Host: `Configuration/Authentication*.cs`, `/dev/me` y una línea por bloque en `Program.cs`

## 3. Herramientas del repo

- [ ] 3.1 `package.json` raíz con la CLI de Supabase fijada y scripts `db:start`, `db:stop` (y los de E2E); lockfile; `.gitignore`
- [ ] 3.2 `[inbucket]` → sección actual en `supabase/config.toml`
- [ ] 3.3 README: prerrequisitos (sin CLI global) y encender/apagar Supabase local con Docker Desktop

## 4. Cierre

- [ ] 4.1 Actualizar con main (HU-00.07) y regenerar `apps/api/openapi/v1.json`
- [ ] 4.2 Impactos en docs: `README.md`, `docs/architecture.md` (2, 3.4), `docs/testing.md`
- [ ] 4.3 Marcar la historia como Hecha en la tabla de su épica; `openspec validate --strict`
