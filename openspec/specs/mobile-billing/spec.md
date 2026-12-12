# mobile-billing Specification

## Purpose

Configurar desde el celular lo que la academia cobra: conceptos y paquetes (HU-04.01, HU-04.02).

## Requirements

### Requirement: Configurar conceptos en el móvil
«Academia» SHALL ofrecer «Conceptos y paquetes» solo a OWNER y ADMIN, para crear, editar, desactivar y borrar conceptos.

#### Scenario: [M] Flujo del admin
- **WHEN** un admin crea, edita, desactiva y borra un concepto, y un staff abre «Academia»
- **THEN** el admin ve cada cambio en la lista y el staff no ve la opción

### Requirement: Configurar paquetes en el móvil
OWNER y ADMIN SHALL poder crear, editar, desactivar y borrar paquetes con sus conceptos.

#### Scenario: [M] Flujo del admin
- **WHEN** un admin crea un paquete con tres conceptos, lo edita, lo desactiva y lo borra
- **THEN** ve cada cambio en la pestaña de paquetes
