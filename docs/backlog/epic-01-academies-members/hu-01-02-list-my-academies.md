# HU-01.02 Ver mis academias
MVP · S · Depende de: HU-01.01

Épica: [EP-01](README.md) · Estado: ver la tabla de la épica
Cambio: openspec/changes/hu-01-02-list-my-academies

**Descripción:** como usuario, quiero ver las academias a las que pertenezco, para entrar a la que necesito.

**Criterios de aceptación**
1. `[Int]` Dado un usuario en dos academias, cuando consulta, entonces recibe ambas con su rol.
2. `[Int]` Dada una membresía DISABLED o un tenant SUSPENDED, entonces esa academia no aparece.
3. `[Int]` Dado un usuario sin membresías, entonces recibe una lista vacía (la app muestra "sin academia").
4. `[Int]` Dada una academia sin marca, cuando su miembro consulta, entonces aparece con su nombre como `displayName` y sin color; la lista va ordenada por `displayName`.
5. `[Int]` Dados dos usuarios de academias distintas, cuando cada uno consulta, entonces solo recibe las suyas; sin sesión responde 401, y en la base `anon`, `authenticated` y `service_role` no pueden ejecutar la función.

**Contrato**
- `GET /api/v1/me/tenants` → 200
- Respuesta: `[{ tenantId, name, slug, role, branding: { displayName, primaryColor, logoUrl } }]`
- Lista simple, sin páginas (excepción a 6.2): una persona pertenece a pocas academias.
- `displayName`: el de la marca o, si no hay, el nombre de la academia. `primaryColor` puede ser `null`. `logoUrl` es `null` hasta que se active el almacenamiento de archivos.
- Errores: 401 `UNAUTHENTICATED`

**Notas técnicas:** no lleva `tenantId` en la ruta; es una consulta que cruza tenants y solo devuelve las membresías del propio usuario.
**Nota de HU-00.10:** desde HU-00.10, `tenant_members`, `tenant_invitations`, `tenant_branding` y `tenant_legal_profiles` llevan el filtro `Tenant`, y RLS exige la academia de la ruta. Como este caso de uso no tiene academia en la ruta, necesita una función propia en `database/functions/` (como `resolve_tenant_access`), acotada al usuario de la sesión y sin permisos para `anon` ni `authenticated`.
**Impacto en arquitectura:** función `list_my_tenants` (security definer, sin parámetros); sin tablas nuevas.
**Impacto en documentación:** [6.2](../../conventions.md#62-api-rest) (excepción de páginas), [4.1](../../security.md) (función que lista las academias propias).
