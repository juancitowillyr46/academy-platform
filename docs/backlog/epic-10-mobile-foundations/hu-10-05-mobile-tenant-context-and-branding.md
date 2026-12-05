# HU-10.05 Contexto de academia y marca
MVP · M

Épica: [EP-10](README.md) · Estado: ver la tabla de la épica

**Descripción:** como usuario, quiero elegir la academia en la que trabajo y que la app la recuerde, para no elegirla cada vez.

**Criterios de aceptación**
1. `[M]` Con una membresía entra directo; con varias, ve el selector; sin membresías, la pantalla "sin academia".
2. `[Unit]` Sin academia elegida, las rutas de `(app)` redirigen a `select-tenant`.
3. `[M]` La academia activa se recuerda (SecureStore), se puede cambiar desde "Más" y aplica su color primario (`branding.primaryColor` de HU-01.02); si es `null`, el azul por defecto ([6.5](../../conventions.md#65-convenciones-del-móvil-expo--react-native)).
