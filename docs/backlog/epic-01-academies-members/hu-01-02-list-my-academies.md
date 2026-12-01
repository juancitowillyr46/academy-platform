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
**Impacto en arquitectura:** —
**Impacto en documentación:** —
