## ADDED Requirements

### Requirement: Owners and admins revoke a pending invitation
El OWNER o ADMIN SHALL cancelar una invitación pendiente de su academia con `POST /api/v1/tenants/{tenantId}/invitations/{invitationId}/revoke`, que responde 200 `{ id, revokedAt }`; la invitación SHALL quedar con `revoked_at` y SHALL salir de la lista de pendientes. Nunca se borra.

#### Scenario: [Int] Cancelar una invitación pendiente
- **WHEN** un owner o admin cancela una invitación pendiente
- **THEN** responde 200 con `id` y `revokedAt`, la fila sigue con `revoked_at`, y `GET /invitations` ya no la trae

### Requirement: A revoked invitation cannot be accepted
Aceptar una invitación cancelada SHALL responder igual que una invitación que no existe, y no SHALL crear la membresía.

#### Scenario: [Int] Aceptar después de cancelar
- **WHEN** el invitado acepta con el enlace de una invitación cancelada
- **THEN** responde como una invitación inexistente (HU-01.04) y no hay membresía nueva

### Requirement: Only pending invitations are revoked
Una invitación aceptada o ya cancelada SHALL responder 409 `INVITATION_NOT_PENDING` y nada SHALL cambiar.

#### Scenario: [Int] Invitación aceptada o cancelada
- **WHEN** se cancela una invitación ya aceptada o ya cancelada
- **THEN** responde 409 `INVITATION_NOT_PENDING` y `revoked_at` no cambia

### Requirement: Only owners and admins of the academy revoke invitations
STAFF y VIEWER SHALL recibir 403 `INSUFFICIENT_ROLE`; una invitación de otra academia SHALL responder 404. La base SHALL no cambiar la fila aunque el código lo intente.

#### Scenario: [Int] Rol y aislamiento
- **WHEN** un staff o viewer cancela, el owner de A cancela una invitación de B, y se ejecuta un `update` directo con la sesión de un staff
- **THEN** responde 403 `INSUFFICIENT_ROLE`, luego 404, la invitación de B sigue pendiente, y el `update` no afecta ninguna fila

### Requirement: The same email can be invited again after revoking
Después de cancelar, invitar el mismo correo SHALL crear una invitación nueva.

#### Scenario: [Int] Invitar otra vez
- **WHEN** se cancela una invitación y se invita de nuevo el mismo correo
- **THEN** responde 201 y hay una invitación pendiente nueva, distinta de la cancelada

### Requirement: Revoking is audited
La cancelación SHALL quedar en `audit_logs` con su autor.

#### Scenario: [Int] Historial de la cancelación
- **WHEN** un admin cancela una invitación
- **THEN** hay una fila `UPDATE` de `tenant_invitations` con `user_id` = el admin y `revoked_at` en `after`

### Requirement: The OWNER invitation is revoked only by the platform
La invitación de rol OWNER (HU-01.09) SHALL responder 403 `INSUFFICIENT_ROLE` a un owner o admin y nada SHALL cambiar; la base SHALL no cambiar la fila aunque el código lo intente.

#### Scenario: [Int] Cancelar la invitación del dueño(a)
- **WHEN** un owner o admin cancela la invitación OWNER, y se ejecuta un `update` directo con la sesión del owner
- **THEN** responde 403 `INSUFFICIENT_ROLE`, la invitación sigue pendiente y el `update` no afecta ninguna fila
