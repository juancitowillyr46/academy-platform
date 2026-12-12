# enrollment-packages Specification

## Purpose

Paquetes de inscripción: conceptos agrupados, con precios promocionales opcionales, y cuáles están disponibles para inscribir (HU-04.02).

## Requirements

### Requirement: Crear paquete
El sistema SHALL crear un paquete activo con sus ítems; sin precio, el ítem usa el de lista.

#### Scenario: [Int] Alta
- **WHEN** un admin crea un paquete con un ítem con precio y otro sin él
- **THEN** responde 201, activo

### Requirement: Promoción solo en mensuales
El sistema MUST rechazar `promoMonths` en un concepto de una vez.

#### Scenario: [Unit] Promoción en ONCE
- **WHEN** un ítem de un concepto ONCE trae `promoMonths`
- **THEN** responde 400 `VALIDATION_ERROR`

### Requirement: Vigencia
Un paquete vencido SHALL NOT estar disponible.

#### Scenario: [Int] Vencido
- **WHEN** se lista con `available=true`
- **THEN** el paquete no aparece

### Requirement: Desactivado
Un paquete desactivado SHALL NOT estar disponible y SHALL seguir en la lista completa.

#### Scenario: [Int] Inactivo
- **WHEN** se lista con y sin `available=true`
- **THEN** aparece solo sin el filtro

### Requirement: Ítems en la lista
Cada paquete listado SHALL traer sus ítems.

#### Scenario: [Int] Lista
- **WHEN** un admin lista los paquetes
- **THEN** cada uno trae sus ítems

### Requirement: Concepto desactivado
Un paquete con un concepto desactivado SHALL NOT estar disponible.

#### Scenario: [Int] Concepto inactivo
- **WHEN** se desactiva un concepto y se lista con `available=true`
- **THEN** el paquete no aparece

### Requirement: Roles de paquetes
OWNER y ADMIN SHALL gestionar; STAFF solo listar; VIEWER SHALL NOT acceder.

#### Scenario: [Int] Por rol
- **WHEN** un staff y un viewer usan las rutas
- **THEN** el staff lista y recibe 403 al escribir; el viewer recibe 403

### Requirement: Aislamiento de paquetes
Una academia MUST NOT leer ni escribir paquetes de otra ni usar sus conceptos.

#### Scenario: [Int] A no toca B
- **WHEN** un admin de A cambia o borra un paquete de B, o usa un concepto de B
- **THEN** responde 404 en el paquete y 400 en el concepto, sin guardar nada

### Requirement: Precio del ítem sin centavos
El sistema MUST rechazar un precio con centavos en un ítem al crear o cambiar un paquete.

#### Scenario: [Int] Con centavos
- **WHEN** un admin crea o cambia un paquete con un ítem a 80000.50
- **THEN** responde 400 `VALIDATION_ERROR` y no se guarda nada
