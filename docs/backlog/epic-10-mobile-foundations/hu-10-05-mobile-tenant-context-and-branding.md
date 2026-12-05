# HU-10.05 Contexto de academia y marca
MVP · M

Épica: [EP-10](README.md) · Estado: ver la tabla de la épica

Cambio: openspec/changes/hu-10-05-mobile-tenant-context-and-branding

**Descripción:** como usuario, quiero elegir la academia en la que trabajo y que la app la recuerde, para no elegirla cada vez.

**Criterios de aceptación**
1. `[M]` Con una membresía entra directo; con varias, ve el selector; sin membresías, la pantalla "sin academia".
2. `[Unit]` Sin academia elegida, las rutas de `(app)` redirigen a `select-tenant`.
3. `[M]` La academia activa se recuerda (SecureStore), se puede cambiar desde "Cambiar de academia" y aplica su color primario (`branding.primaryColor` de HU-01.02) si es uno de los colores probados de [6.5](../../conventions.md#65-convenciones-del-móvil-expo--react-native); si es `null` u otro color, el azul por defecto.

**Contrato**
- Consume `GET /api/v1/me/tenants` (HU-01.02). No expone endpoints.
- Rutas: `select-tenant` (con sesión): selector «¿A qué academia entras?» (wireframe «2 · Elegir academia») o «sin academia» (wireframe «26 · Sin academia»); `(app)/...` con sesión y academia ([3.8.4](../../mobile-architecture.md#384-navegación)).
- Cliente de la API (HU-10.02): `getTenantId` devuelve la academia activa.
- Rol en el selector: OWNER «Dueño», ADMIN «Administrador», STAFF «Personal», VIEWER «Solo consulta».

**Notas técnicas:** la academia activa vive en `shared/tenant` (Zustand + SecureStore) junto con el usuario de la sesión, y se borra al cerrar sesión. Al abrir la app se entra con la academia guardada y se confirma en segundo plano con `/me/tenants`; si ya no está en la lista, se va al selector. "Cambiar de academia" vive en Academia › Tu cuenta (wireframe 18, HU-01.11) y solo se muestra con más de una academia; hasta entonces, en el inicio provisional. El seed usa colores probados (Los Pumas verde, Tigres morado) para la prueba manual. `MemberRole` sale vacío en el OpenAPI: la app solo muestra los cuatro roles conocidos (corrección en HU-00.12).

**Impacto en documentación:** [3.8](../../mobile-architecture.md) (navegación, academia activa, marca, tabla de lo que existe).
