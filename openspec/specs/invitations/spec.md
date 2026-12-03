# invitations Specification

## Purpose

Invitar por correo a una persona para que se una a una academia, y ver las invitaciones pendientes.

## Requirements

### Requirement: Owners and admins invite members by email
Un OWNER o ADMIN SHALL poder invitar con un correo y el rol ADMIN, STAFF o VIEWER. La invitación SHALL vencer en 7 días y el correo SHALL llevar el enlace con el token. La base SHALL guardar solo el hash; el historial SHALL NOT mostrar el token ni el hash.

#### Scenario: [Int] Invitar a un STAFF
- **WHEN** un OWNER invita un correo con el rol STAFF
- **THEN** responde 201 con `Location`, hay una invitación a 7 días, se envía un correo cuyo token tiene el hash guardado, y `audit_logs` lo muestra como `[REDACTED]`

### Requirement: Only owners and admins manage invitations
Un STAFF o VIEWER SHALL recibir 403 `INSUFFICIENT_ROLE` al invitar o ver invitaciones.

#### Scenario: [Int] Rol sin permiso
- **WHEN** un STAFF y un VIEWER invitan y piden la lista
- **THEN** responde 403 `INSUFFICIENT_ROLE`, no se crea nada y no se envía ningún correo

### Requirement: Members cannot invite owners
El rol OWNER en la petición SHALL responder 400 `VALIDATION_ERROR`.

#### Scenario: [Unit] Rol OWNER
- **WHEN** la petición lleva el rol OWNER
- **THEN** la validación la rechaza con un error en `role`

### Requirement: Existing members cannot be invited
Un correo de un miembro activo SHALL responder 409 `ALREADY_MEMBER`; el de uno deshabilitado, 409 `MEMBER_DISABLED`. No SHALL crearse la invitación ni enviarse el correo.

#### Scenario: [Int] Miembro activo o deshabilitado
- **WHEN** un OWNER invita el correo de un miembro activo y el de uno deshabilitado, también con mayúsculas
- **THEN** responde 409 `ALREADY_MEMBER` y 409 `MEMBER_DISABLED`, sin invitación ni correo

### Requirement: Inviting again renews the invitation
Con una invitación sin aceptar ni revocar, invitar otra vez SHALL renovar la misma fila (token, vencimiento y rol). SHALL existir como máximo una por correo y academia, sin contar las OWNER, que SHALL NOT cambiar.

#### Scenario: [Int] Renovación y simultáneas
- **WHEN** un OWNER invita dos veces el mismo correo, y otro correo con dos peticiones a la vez
- **THEN** todas responden 201, queda una sola invitación por correo y solo vale el hash más reciente; una invitación OWNER existente no cambia

### Requirement: Nothing is saved when the email fails
Si el correo no se puede enviar, SHALL responder 503 `EMAIL_NOT_SENT` sin guardar cambios.

#### Scenario: [Int] Fallo de envío
- **WHEN** el envío falla al crear y al renovar una invitación
- **THEN** responde 503 `EMAIL_NOT_SENT`, no hay fila nueva ni historial, y la renovada conserva su hash

### Requirement: Owners and admins list pending invitations
La lista SHALL ser paginada y mostrar solo invitaciones no aceptadas, no revocadas y no vencidas.

#### Scenario: [Int] Lista de pendientes
- **WHEN** un OWNER y un ADMIN piden la lista cuando hay pendientes, aceptadas, revocadas y vencidas
- **THEN** reciben 200 solo con las pendientes, sin token ni hash; otro `status` responde 400

### Requirement: Invitations are isolated between academies
Un miembro de la academia A SHALL NOT leer ni crear invitaciones de B, ni conocer sus miembros.

#### Scenario: [Int] A no lee ni escribe B
- **WHEN** un OWNER de A, que no es miembro de B, invita y pide la lista en la ruta de B, y en A invita el correo de un miembro de B
- **THEN** en B responde 404 y no cambia nada; en A responde 201, sin revelar que es miembro de B
