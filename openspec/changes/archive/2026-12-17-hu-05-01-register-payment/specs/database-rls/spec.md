## ADDED Requirements

### Requirement: Payments are protected by RLS
`payments`, `payment_allocations` y `receipt_counters` SHALL tener RLS: leen y crean OWNER, ADMIN y STAFF de la academia; VIEWER no ve nada; nadie borra; un pago solo cambia para revertirse y un abono nunca cambia.

#### Scenario: [Int] Pagos en la base
- **WHEN** como `app_api`, un VIEWER lee pagos, un STAFF cambia el monto de un pago o de un abono, y alguien los borra
- **THEN** el VIEWER lee 0 filas y los cambios y borrados fallan

### Requirement: Staff updates charge status but cannot void
STAFF SHALL poder cambiar el estado de un cobro a PENDING, PARTIAL o PAID; la base SHALL impedirle dejarlo VOID.

#### Scenario: [Int] STAFF y cobros
- **WHEN** como `app_api` con rol STAFF se cambia un cobro a PARTIAL y otro a VOID
- **THEN** el primero cambia y el segundo falla
