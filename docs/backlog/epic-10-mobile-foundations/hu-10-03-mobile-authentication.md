# HU-10.03 Autenticación con Supabase en el móvil
MVP · M

Épica: [EP-10](README.md) · Estado: ver la tabla de la épica

**Descripción:** como usuario, quiero iniciar sesión, registrarme y cerrar sesión desde el celular, para usar la app.

**Criterios de aceptación**
1. `[M]` Login, registro y cierre de sesión funcionan contra Supabase local; la sesión se guarda en SecureStore y se renueva sola.
2. `[Unit]` Sin sesión, las rutas de `(app)` redirigen a `(auth)`.
3. `[Unit]` Un 401 de la API cierra la sesión y lleva al login (usa el aviso de 401 de HU-10.04).
