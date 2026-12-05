# mobile-authentication Specification

## Purpose

Sesión de Supabase Auth en la app móvil: iniciar y cerrar sesión, guardarla de forma segura, renovarla y proteger las rutas que la necesitan.

## Requirements

### Requirement: Login and sign-out work on the phone with a stored, self-renewing session
La app móvil SHALL permitir iniciar sesión con correo y contraseña contra Supabase Auth y cerrarla, SHALL guardar la sesión en SecureStore y SHALL renovar el token sola. Salir SHALL pedir confirmación. Con la sesión, una llamada real a la API SHALL responder 200.

#### Scenario: [M] Login, sesión guardada y llamada real desde el celular
- **WHEN** el Product Owner inicia sesión en su iPhone (Expo Go) con un usuario del seed contra Supabase local, cierra y vuelve a abrir la app, y luego toca «Salir»
- **THEN** entra al inicio sin volver a escribir la contraseña, `GET /api/v1/me/tenants` responde 200 desde el celular, «Salir» pregunta «¿Salir de PlayerTech?», «Cancelar» lo deja en el inicio y «Salir» lo lleva al login

### Requirement: Routes in (app) require a session
Sin sesión, las rutas del grupo `(app)` SHALL redirigir al grupo `(auth)`.

#### Scenario: [Unit] Redirección sin sesión
- **WHEN** se abre una ruta de `(app)` sin sesión
- **THEN** se muestra la pantalla de login

### Requirement: A 401 from the API signs the user out
Una respuesta 401 de la API SHALL cerrar la sesión y llevar al login con el aviso «Tu sesión terminó. Entra de nuevo».

#### Scenario: [Unit] 401 cierra la sesión
- **WHEN** con sesión, una llamada a la API responde 401
- **THEN** la sesión se cierra y se muestra la pantalla de login con «Tu sesión terminó. Entra de nuevo»
