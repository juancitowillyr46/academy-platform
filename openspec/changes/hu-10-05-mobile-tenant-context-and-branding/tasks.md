## 1. Comprobación previa

- [x] 1.1 Instalar `zustand`; comprobar en el iPhone (Expo Go) que `vars()` cambia `primary` en un botón y dentro del `Modal` de confirmación. Si falla, plan B del diseño y avisar al Product Owner

## 2. Pruebas primero

- [x] 2.1 `[Unit]` Con sesión y sin academia activa, una ruta de `(app)` muestra `select-tenant`: falla antes del código

## 3. Código

- [x] 3.1 `shared/tenant`: store con hidratación por usuario y `clear()`; `use-my-tenants`; `clear()` en `SIGNED_OUT`; `getTenantId` en `api.ts`
- [x] 3.2 Rutas: `select-tenant`, guards en el layout raíz, espera de la hidratación, revalidación con `/me/tenants`; pasa 2.1 y siguen pasando las pruebas de HU-10.03
- [x] 3.3 `features/tenant`: selector (wireframe 2) y «sin academia» (wireframe 26), con carga y error
- [x] 3.4 `shared/theme/brand.tsx` y `BrandProvider`; inicio con nombre y «Cambiar de academia»; quitar la línea de prueba
- [x] 3.5 Seed: colores de Los Pumas y Tigres

## 4. Cierre

- [x] 4.1 Revisión de los 8 puntos de `tenant-isolation-reviewer.md` (toca `database/` solo en el seed y la academia de la ruta)
- [x] 4.2 `[M]` Prueba en el iPhone del Product Owner (QR en el chat): Ana, Gloria y Felipe; recordar, cambiar, colores en claro y oscuro; otro usuario no hereda la academia. Apagar Supabase, la API y Metro al terminar
- [x] 4.3 Aplicar los impactos en `docs/` (3.8); marcar HU-10.05 como Hecha; nota en `iterations.md`
- [x] 4.4 `openspec validate --strict`; typecheck, lint y tests del móvil en verde; CI en verde
