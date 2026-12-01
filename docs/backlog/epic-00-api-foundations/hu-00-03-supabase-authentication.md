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
**Impacto en documentación:** —
