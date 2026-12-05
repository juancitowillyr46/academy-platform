# supabase-authentication Specification

## Purpose

Barrera B2: la API acepta solo JWT válidos de Supabase (firma por JWKS, emisor, audiencia, expiración), expone al usuario a los módulos únicamente por `ICurrentUser` y ofrece `GET /dev/me` fuera de Production.

## Requirements

### Requirement: Protected endpoints reject invalid tokens
Todo endpoint protegido SHALL responder 401 Problem Details con `code` `UNAUTHENTICATED` cuando la petición no trae token, o este está alterado, vencido o emitido por otro emisor. `JwtBearer` valida firma (JWKS), emisor, audiencia y expiración, con `MapInboundClaims = false`.

#### Scenario: [Int] Token ausente, alterado, vencido o de otro emisor
- **WHEN** se llama a un endpoint protegido sin token, con el token alterado, vencido o de otro emisor
- **THEN** la respuesta es 401 con `code` `UNAUTHENTICATED` y `traceId`

### Requirement: GET /dev/me returns the token identity
`GET /dev/me` SHALL devolver 200 `{ sub, role, aud, iss, exp }` para un token válido de Supabase Auth.

#### Scenario: [E2E] Token real de Supabase Auth local
- **WHEN** se llama a `GET /dev/me` con un token real de Supabase Auth local
- **THEN** la respuesta es 200 con `sub`, `role`, `aud`, `iss` y `exp`

### Requirement: /dev/me does not exist in Production
El endpoint `/dev/me` SHALL existir solo fuera del entorno Production.

#### Scenario: [Int] Entorno Production
- **WHEN** se pide `/dev/me` con el entorno Production
- **THEN** la respuesta es 404

### Requirement: ICurrentUser is the only way modules know the user
`ICurrentUser` (puerto en `Shared.Contracts`) SHALL ser la única forma en que los módulos conocen al usuario, y la configuración JWT SHALL vivir en `Providers.Supabase`, sin que ningún módulo lo referencie.

#### Scenario: [M] Frontera del puerto
- **WHEN** se revisa el código del cambio
- **THEN** los módulos solo usan `ICurrentUser` y la configuración JWT está en `Providers.Supabase`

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
