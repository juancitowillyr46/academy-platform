# HU-01.02 Ver mis academias
MVP · S · Depende de: HU-01.01

Épica: [EP-01](README.md) · Estado: ver la tabla de la épica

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
**Nota de HU-00.10:** desde HU-00.10, `tenant_members`, `tenant_invitations`, `tenant_branding` y `tenant_legal_profiles` llevan el filtro `Tenant`, y RLS exige la academia de la ruta. Como este caso de uso no tiene academia en la ruta, necesita una función propia en `database/functions/` (como `resolve_tenant_access`), acotada al usuario de la sesión y sin permisos para `anon` ni `authenticated`.
**Impacto en arquitectura:** —
**Impacto en documentación:** —
