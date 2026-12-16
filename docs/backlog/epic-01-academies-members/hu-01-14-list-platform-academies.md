# HU-01.14 Listar las academias (operador)
MVP · S · Depende de: HU-01.01, HU-01.09

Épica: [EP-01](README.md) · Estado: ver la tabla de la épica

Cambio: openspec/changes/hu-01-14-list-platform-academies

**Descripción:** como administrador de plataforma, quiero ver todas las academias con su estado y el de la invitación del dueño, para saber cuáles existen y a cuáles les falta entrar.

**Criterios de aceptación**
1. `[Int]` Dado un administrador de plataforma, cuando lista, entonces recibe todas las academias, de la más nueva a la más antigua, paginadas → 200. Cada una trae `id`, `name`, `slug`, `status`, `createdAt`, `ownerEmail` y `ownerInvitation`: `PENDING`, `EXPIRED` o `null` si el dueño ya es miembro.
2. `[Int]` Dado `search` o `status`, entonces solo vuelven las academias cuyo nombre contiene el texto, sin distinguir mayúsculas, o que están en ese estado. Sin coincidencias → 200 con `items` vacío.
3. `[Int]` Dado un usuario que no es administrador de plataforma, aunque sea owner de una academia, entonces responde 403 `INSUFFICIENT_ROLE` (sin sesión, 401); tampoco puede obtener la lista directamente en la base, ni `anon` ni `authenticated`.
4. `[Int]` Dado un administrador de plataforma, cuando lista, entonces no recibe ningún otro dato de las academias (personas, miembros, cobros, motivo de suspensión ni tokens) y sigue sin poder leerlos.

**Contrato**
- `GET /api/v1/platform/tenants?search&status&page&pageSize` → 200
- Respuesta: `{ items: [{ id, name, slug, status, createdAt, ownerEmail, ownerInvitation }], page, pageSize, totalCount, totalPages }`
- Errores: 400 `VALIDATION_ERROR` · 401 `UNAUTHENTICATED` · 403 `INSUFFICIENT_ROLE`

**Notas técnicas:** el administrador no es miembro, así que RLS le oculta las academias: la lista sale de una función `security definer` que comprueba `platform_admins` y devuelve solo esas columnas, como `create_platform_tenant`. El correo del dueño sale de la invitación OWNER sin aceptar; si no hay, del miembro OWNER activo más antiguo. Sin tablas nuevas.
**Impacto en arquitectura:** función `list_platform_tenants`.
**Impacto en documentación:** [4.3](../../security.md#43-usuarios-tenants-y-membresías) (lo que el operador puede ver).
