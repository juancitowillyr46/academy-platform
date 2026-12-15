# enrollments Specification

## Purpose

Inscripción de un jugador con un paquete o con conceptos sueltos, y los cobros que genera, aislados por academia.

## Requirements

### Requirement: Enrolling with a package creates items and charges
Inscribir con un paquete SHALL crear un ítem recurrente por concepto mensual, con su cobro del primer mes, y un cobro por concepto único, todos PENDING a nombre del acudiente principal.

#### Scenario: [Unit] Precios copiados
- **WHEN** se calculan los ítems de un paquete con precio promocional de 3 meses, precio fijo, precio vacío y cantidad 2
- **THEN** salen precio, precio regular, último periodo de promoción y monto multiplicado por la cantidad

#### Scenario: [Int] Inscripción con paquete
- **WHEN** STAFF inscribe con ese paquete
- **THEN** 201, la inscripción trae los ítems y los cobros PENDING del acudiente principal

### Requirement: A free concept is born paid
Un cobro de $0 SHALL quedar PAID.

#### Scenario: [Int] Concepto en cero
- **WHEN** se inscribe con un concepto de precio 0
- **THEN** su cobro queda PAID

### Requirement: The first month is charged in full
El primer periodo SHALL ser el mes de la fecha de inicio, cobrarse completo y vencer en la fecha de inicio o, si ya pasó, hoy.

#### Scenario: [Unit] Periodo y vencimiento
- **WHEN** la fecha de inicio es pasada, hoy o futura
- **THEN** el periodo es su mes y el vencimiento es el mayor entre hoy y el inicio

#### Scenario: [Int] Zona de la academia y límites
- **WHEN** la fecha de inicio es anterior al día 1 del mes en curso, posterior a 60 días o el día de cobro no está entre 1 y 28
- **THEN** 400 con el campo y nada cambia

### Requirement: Prices stay as copied
Un cambio posterior en paquetes o precios SHALL NOT cambiar inscripciones ni cobros.

#### Scenario: [Int] Paquete cambiado
- **WHEN** se cambian el paquete y el precio de lista después de inscribir
- **THEN** la consulta devuelve los montos originales

### Requirement: Loose concepts use the list price
Los conceptos elegidos uno por uno SHALL generarse igual, al precio de lista.

#### Scenario: [Int] Sin paquete
- **WHEN** se inscribe con un concepto mensual y uno único
- **THEN** un ítem y dos cobros al precio de lista

### Requirement: Charges can be left for later
Sin paquete ni conceptos SHALL quedar inscrito sin cobros, y los cobros SHALL asignarse una sola vez.

#### Scenario: [Int] Cobros después
- **WHEN** se inscribe sin cobros, se asignan con otra fecha y día, y se intenta asignar otra vez
- **THEN** 201 sin cobros, 200 con ellos y la fecha y el día nuevos, y 409 ENROLLMENT_HAS_CHARGES

### Requirement: Only active players are enrolled
Un jugador INACTIVE o GRADUATED SHALL NOT inscribirse ni recibir cobros.

#### Scenario: [Int] Jugador no activo
- **WHEN** se inscribe o se asignan cobros a uno INACTIVE y a uno GRADUATED
- **THEN** 409 PLAYER_NOT_ACTIVE

### Requirement: A player has one enrollment
Un jugador SHALL tener una sola inscripción no terminada.

#### Scenario: [Int] Dos veces y a la vez
- **WHEN** se inscribe dos veces, en serie y en paralelo
- **THEN** una sola inscripción y 409 PLAYER_ALREADY_ENROLLED a las demás

### Requirement: Unavailable choices are rejected
Un paquete no disponible SHALL responder 409 PACKAGE_NOT_AVAILABLE y un concepto inactivo o inexistente 400 con el campo.

#### Scenario: [Int] No disponible
- **WHEN** se usa un paquete inactivo, vencido o con concepto inactivo, y un concepto inactivo
- **THEN** 409 o 400 y nada cambia

### Requirement: The responsible guardian is historic
Los cobros pendientes SHALL conservar su responsable.

#### Scenario: [Int] Cambio de principal
- **WHEN** se cambia el acudiente principal después de inscribir
- **THEN** los cobros siguen a nombre del anterior

### Requirement: The enrollment of a player can be read
OWNER, ADMIN y STAFF SHALL ver la inscripción con sus ítems y cobros no anulados; VIEWER no.

#### Scenario: [Int] Consulta y roles
- **WHEN** consultan STAFF y VIEWER, y STAFF un jugador sin inscripción
- **THEN** 200, 403 INSUFFICIENT_ROLE y 404

### Requirement: Enrollments are isolated between academies
Una academia SHALL NOT leer ni escribir inscripciones o cobros de otra.

#### Scenario: [Int] A contra B
- **WHEN** un miembro de A usa rutas de B, o ids de jugador, paquete, concepto o inscripción de B en las suyas
- **THEN** 404 y nada cambia

#### Scenario: [Int] La base también
- **WHEN** app_api con el usuario de A consulta o inserta filas de B, o borra o cambia el monto de un cobro
- **THEN** cero filas o error de la base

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

### Requirement: Existing active players are enrolled
La migración SHALL inscribir sin cobros a cada jugador ACTIVE sin inscripción.

#### Scenario: [Int] Migración
- **WHEN** hay activos sin inscripción, uno ya inscrito, inactivos, graduados y borrados en dos academias
- **THEN** solo los primeros ganan una, en su academia, con inicio en su ingreso y día 5; aplicarla dos veces no duplica

### Requirement: The enrollment names its concepts
La inscripción SHALL devolver en `concepts` los nombres de sus conceptos, mensuales y de una sola vez, sin repetir y sin contar lo anulado.

#### Scenario: [Int] Conceptos de la inscripción
- **WHEN** consulta una inscripción con una matrícula y una mensualidad, y otra a la que le quitaron los cobros
- **THEN** la primera devuelve los dos nombres una sola vez y la segunda una lista vacía
