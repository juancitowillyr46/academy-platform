## ADDED Requirements

### Requirement: Public sign-up is closed
Supabase Auth SHALL rechazar crear cuentas con la clave pública: las cuentas nacen solo de una invitación.

#### Scenario: [E2E] Registro público cerrado
- **WHEN** alguien llama a `POST /auth/v1/signup` de Supabase local con la clave pública
- **THEN** responde con el error `signup_disabled` y no se crea la cuenta

### Requirement: Joined accounts can sign in
Con Supabase local, una cuenta creada al unirse SHALL poder entrar con su correo y su contraseña, y unirse otra vez con el mismo correo SHALL responder 409 `ACCOUNT_EXISTS`.

#### Scenario: [E2E] Unirse y entrar
- **WHEN** se une con una invitación del seed y después se entra con ese correo y esa contraseña, y se une otra vez
- **THEN** entrar devuelve una sesión y el segundo intento responde 409
