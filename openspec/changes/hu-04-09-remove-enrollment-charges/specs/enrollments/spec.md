## ADDED Requirements

### Requirement: Charges of an enrollment are voided
Quitar cobros SHALL dejar VOID, con el motivo, los cobros de la inscripción y anulados sus ítems, sin borrar nada y sin tocar cobros de otro origen.

#### Scenario: [Int] Quitar
- **WHEN** ADMIN quita los cobros con un motivo
- **THEN** 200, todo VOID o anulado, el paquete vacío y el jugador inscrito

### Requirement: Paid charges are not voided
Con un cobro pagado o abonado SHALL responder 409 CHARGE_HAS_PAYMENTS.

#### Scenario: [Int] Con pagos
- **WHEN** un cobro está PARTIAL, o PAID con monto mayor que 0
- **THEN** 409 y nada cambia; un PAID de $0 no lo impide

### Requirement: There must be charges to remove
Una inscripción sin cobros SHALL responder 409 ENROLLMENT_WITHOUT_CHARGES.

#### Scenario: [Int] Sin cobros
- **WHEN** se quitan dos veces, también a la vez
- **THEN** la segunda responde 409

### Requirement: Charges can be assigned again
Después de quitar, SHALL poder asignarse otros cobros.

#### Scenario: [Int] Reasignar
- **WHEN** se quitan y se asigna otro paquete
- **THEN** 200 y la consulta trae solo los nuevos

### Requirement: The reason is required
El motivo SHALL ser obligatorio, de 1 a 200 caracteres.

#### Scenario: [Unit] Motivo
- **WHEN** el motivo está vacío, en blanco o tiene 201 caracteres
- **THEN** falla el campo reason

#### Scenario: [Int] Motivo inválido
- **WHEN** se envía sin motivo
- **THEN** 400 y nada cambia

### Requirement: Only owners and admins remove charges
STAFF y VIEWER SHALL recibir 403.

#### Scenario: [Int] Roles
- **WHEN** lo intentan STAFF y VIEWER, por la API y en la base
- **THEN** 403 INSUFFICIENT_ROLE y ninguna fila cambia

### Requirement: Removing charges is isolated between academies
Una academia SHALL NOT anular cobros de otra.

#### Scenario: [Int] A contra B
- **WHEN** un miembro de A usa la ruta de B o una inscripción de B
- **THEN** 404 y nada cambia

### Requirement: Removing charges is audited
El cambio SHALL quedar en `audit_logs` con autor, fecha, estado antes y después y motivo.

#### Scenario: [Int] Auditoría
- **WHEN** se quitan los cobros
- **THEN** cada cobro tiene su fila con PENDING, VOID y el motivo
