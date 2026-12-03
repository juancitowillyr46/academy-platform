# academy-creation Specification

## Purpose

Alta de una academia con su owner por el administrador de plataforma, sin darle acceso a los datos de ninguna academia.

## Requirements

### Requirement: Platform admin creates an academy with an existing owner
Un administrador de plataforma SHALL poder crear una academia con nombre y slug válidos; si el correo del owner es de una cuenta con correo confirmado, la academia y la membresía OWNER SHALL crearse en una sola operación.

#### Scenario: [Int] Owner con cuenta confirmada
- **WHEN** el administrador envía nombre, slug, tipo de negocio y el correo confirmado de un usuario
- **THEN** responde 201 con `Location` y `ownerMemberId`, y existen la academia ACTIVE y la membresía OWNER

### Requirement: Owner without a confirmed account gets an invitation
Si el correo no tiene cuenta o la cuenta no está confirmada, SHALL crearse la academia y una invitación OWNER que vence en 7 días, sin membresía.

#### Scenario: [Int] Owner sin cuenta o sin confirmar
- **WHEN** el administrador usa un correo sin cuenta, y después otro con cuenta sin confirmar
- **THEN** en ambos casos responde 201 con `ownerInvitationId`, hay una invitación OWNER a 7 días y ninguna membresía

### Requirement: Invalid or taken slugs are rejected
Un slug enviado reservado o con formato inválido SHALL responder 400 `VALIDATION_ERROR`; uno en uso, 409 `SLUG_TAKEN`. En ambos casos no se crea nada.

#### Scenario: [Int] Slug reservado, inválido o en uso
- **WHEN** el administrador envía un slug reservado, uno con formato inválido y uno en uso
- **THEN** responde 400, 400 y 409 `SLUG_TAKEN`, y no queda ninguna fila nueva

### Requirement: Only platform admins create academies
Quien no es administrador de plataforma SHALL recibir 403 `INSUFFICIENT_ROLE`, y sin sesión 401 `UNAUTHENTICATED`.

#### Scenario: [Int] Usuario sin permiso
- **WHEN** un OWNER de una academia que no es administrador de plataforma, y una petición sin token, llaman a la operación
- **THEN** responde 403 `INSUFFICIENT_ROLE` y 401 `UNAUTHENTICATED`, y no se crea nada

### Requirement: Missing slugs are generated from the name
Sin slug, SHALL generarse desde el nombre: sin tildes, eñes ni puntos, en minúsculas, con guiones y máximo 40 caracteres, sufijo incluido; si está reservado o en uso SHALL agregarse `-2`, `-3`… Un nombre sin letras ni números SHALL responder 400 `VALIDATION_ERROR`.

#### Scenario: [Unit] Generación del slug
- **WHEN** el nombre es "Academia Los Pumas F.C.", y después ese slug está en uso o reservado
- **THEN** se genera `academia-los-pumas-fc`, y después `academia-los-pumas-fc-2`

### Requirement: Creating an academy is audited atomically
El alta de la academia y de la membresía o la invitación SHALL quedar en `audit_logs`, en la misma transacción, con el administrador como autor y `token_hash` como `[REDACTED]`.

#### Scenario: [Int] Historial del alta
- **WHEN** se crea una academia con cada tipo de owner, y otra alta falla
- **THEN** cada alta tiene dos filas CREATE con el administrador como autor y sin el valor del token, y la fallida no deja ninguna

### Requirement: Platform admins get no access to academy data
Crear una academia SHALL NOT dar al administrador acceso a datos de academias de las que no es miembro. Quien no es administrador, `anon` y `authenticated` SHALL NOT poder crear academias directamente en la base.

#### Scenario: [Int] Aislamiento del administrador y de la base
- **WHEN** el administrador (que no es miembro) lee y escribe en la academia A y en la B por la API, y por SQL como `app_api`
- **THEN** la API responde 404 y la base no devuelve ni cambia filas
- **WHEN** un no administrador intenta el alta por SQL como `app_api`, con o sin `set role authenticated`, o escribe en `platform_admins`
- **THEN** la base lo rechaza y no se crea nada; `anon` y `authenticated` no pueden ejecutar las funciones de alta

### Requirement: Concurrent creations get different slugs
Dos altas simultáneas con el mismo nombre y sin slug SHALL crear dos academias con slugs distintos.

#### Scenario: [Int] Altas simultáneas
- **WHEN** dos altas con el mismo nombre y sin slug se envían a la vez
- **THEN** ambas responden 201 con slugs distintos
