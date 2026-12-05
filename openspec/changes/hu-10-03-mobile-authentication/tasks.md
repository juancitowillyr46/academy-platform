## 1. Comprobación previa

- [ ] 1.1 Instalar `@supabase/supabase-js` y `expo-secure-store`; comprobar login con Supabase local en Jest y en Expo Go (iPhone), y que el iPhone alcanza los puertos 54321 y 5080. Si falla, plan B del diseño y avisar al Product Owner

## 2. Pruebas primero

- [x] 2.1 `[Unit]` Sin sesión, una ruta de `(app)` muestra el login (`renderRouter`, sesión simulada): falla antes del código
- [x] 2.2 `[Unit]` Con sesión, un 401 de la API (`fetch` simulado) cierra la sesión y muestra el login con «Tu sesión terminó. Entra de nuevo»: falla antes del código

## 3. Código

- [x] 3.1 `shared/auth`: `chunked-secure-store.ts`, `supabase.ts` (con `AppState`), `session.tsx`; `.env.example`
- [x] 3.2 `shared/api/api.ts`: instancia del cliente con `getToken` y `onUnauthorized`; `signOut` borra la caché
- [x] 3.3 Rutas `(auth)/login`, `(app)/_layout`, `(app)/index`; `Stack.Protected` en el layout raíz; borrar `app/index.tsx`; pasan 2.1 y 2.2
- [x] 3.4 `features/auth`: login según el wireframe 1 y mensajes en español; `shared/ui/confirm-dialog`; inicio con «Salir» (confirmación del wireframe 25) y la línea de `/me/tenants` en desarrollo

## 4. Cierre

- [x] 4.1 Revisión de los 8 puntos de `tenant-isolation-reviewer.md` (aplica en lo que toca: token, academia en la ruta, `service_role`)
- [ ] 4.2 `[M]` Prueba en el iPhone del Product Owner (Expo Go, QR en el chat): login, reabrir sin contraseña, `/me/tenants` 200, «Salir» con confirmación (Cancelar y Salir). Apagar Supabase local y la API al terminar
- [ ] 4.3 Aplicar los impactos en `docs/` (3.8); marcar HU-10.03 como Hecha; nota en `iterations.md`
- [ ] 4.4 `openspec validate --strict`; typecheck, lint y tests del móvil en verde; CI en verde
