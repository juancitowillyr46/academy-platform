# billing-concepts Specification

## Purpose

Catálogo de conceptos de cobro de cada academia: listar, crear, cambiar y borrar, sin duplicados ni centavos (HU-04.01).

## Requirements

### Requirement: Crear concepto
El sistema SHALL crear un concepto activo con un código generado a partir del nombre.

#### Scenario: [Int] Alta
- **WHEN** un admin crea «Mensualidad Sub-10», mensual, de 80000
- **THEN** responde 201, activo, con código `MENSUALIDAD_SUB_10`

### Requirement: Código sin repetir
El sistema MUST generar un código distinto cuando el del nombre ya existe en la academia.

#### Scenario: [Int] Nombre repetido
- **WHEN** se crea otro concepto con el mismo nombre
- **THEN** responde 201 con otro código

### Requirement: Borrar un concepto en un paquete
El sistema SHALL NOT borrar un concepto incluido en un paquete no borrado.

#### Scenario: [Int] En un paquete
- **WHEN** un admin borra un concepto incluido en un paquete
- **THEN** responde 409 `CONCEPT_IN_USE` y se puede desactivar

### Requirement: Periodicidad de un concepto en un paquete
El sistema SHALL NOT cambiar la periodicidad de un concepto incluido en un paquete no borrado.

#### Scenario: [Int] Cambiar periodicidad
- **WHEN** un admin cambia de mensual a una vez un concepto en un paquete
- **THEN** responde 409 `CONCEPT_IN_USE`

### Requirement: Borrar un concepto sin uso
El borrado SHALL ser lógico.

#### Scenario: [Int] Sin uso
- **WHEN** un admin borra un concepto que no está en paquetes
- **THEN** responde 204 y no aparece en la lista

### Requirement: Roles de conceptos
OWNER y ADMIN SHALL gestionar; STAFF solo listar; VIEWER SHALL NOT acceder.

#### Scenario: [Int] Por rol
- **WHEN** un staff y un viewer usan las rutas
- **THEN** el staff lista y recibe 403 al escribir; el viewer recibe 403

### Requirement: Aislamiento de conceptos
Una academia MUST NOT leer ni escribir conceptos de otra.

#### Scenario: [Int] A no toca B
- **WHEN** un admin de A lista, cambia o borra un concepto de B
- **THEN** la lista no lo trae y cambiar o borrar responden 404

### Requirement: Precio sin centavos
El sistema MUST rechazar un precio con centavos al crear o cambiar un concepto.

#### Scenario: [Int] Con centavos
- **WHEN** un admin crea o cambia un concepto con un precio de 80000.50
- **THEN** responde 400 `VALIDATION_ERROR` y no se guarda nada

### Requirement: A charged concept is in use
Un concepto con ítems recurrentes vigentes o cobros no anulados SHALL responder 409 CONCEPT_IN_USE al borrarlo o cambiar su periodicidad.

#### Scenario: [Int] Concepto cobrado
- **WHEN** se borra o se cambia la periodicidad de un concepto usado al inscribir
- **THEN** 409 CONCEPT_IN_USE
