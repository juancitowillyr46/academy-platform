# HU-00.03 Autenticación con Supabase (barrera B2)
MVP · M · Depende de: HU-00.02

Épica: [EP-00](README.md) · Estado: ver la tabla de la épica

**Descripción:** aceptar solo tokens válidos de Supabase, para que nadie pueda hacerse pasar por otro usuario.

**Criterios de aceptación**
1. `[Int]` Dado un endpoint protegido, cuando llamo sin token, con el token alterado, vencido o de otro emisor, entonces responde 401 `UNAUTHENTICATED`.
2. `[E2E]` Dado un token real de Supabase Auth local, cuando llamo `GET /dev/me`, entonces devuelve `sub`, `role`, `aud`, `iss`, `exp`.
3. `[Int]` Dado el entorno Production, cuando pido `/dev/me`, entonces responde 404.
4. `[M]` `ICurrentUser` es la única forma en que los módulos conocen al usuario; la configuración JWT vive en `Providers.Supabase`.

**Contrato:** `GET /dev/me` → 200 `{ sub, role, aud, iss, exp }` · 401 `UNAUTHENTICATED`.
**Notas técnicas:** `JwtBearer` valida firma, emisor, audiencia y expiración; `MapInboundClaims = false`.
**Impacto en arquitectura:** —
**Impacto en documentación:** `README.md` (prerrequisitos y cómo encender y apagar Supabase local con Docker Desktop), `docs/architecture.md` 2 y 3.4 (CLI de Supabase como dependencia de desarrollo del repo), `docs/testing.md` (comandos para E2E).
**Herramientas del repo (tarea adicional, sin criterio propio):** la CLI de Supabase no se instala globalmente: es dependencia de desarrollo con versión fijada en un `package.json` de la raíz, con los scripts `db:start` y `db:stop` (más los que pidan las pruebas E2E). En `supabase/config.toml` la sección obsoleta `[inbucket]` pasa a su nombre actual (Mailpit).
Cambio: openspec/changes/hu-00-03-supabase-authentication
