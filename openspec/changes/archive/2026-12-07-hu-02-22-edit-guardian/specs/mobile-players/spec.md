# Spec Delta

## ADDED Requirements

### Requirement: Editar acudiente
La ficha del acudiente SHALL ofrecer «Editar» solo a OWNER y ADMIN, que abre la pantalla 10b con nombres, apellidos, documento, celular y correo guardados.

#### Scenario: [M] Abrir la edición
- **WHEN** un admin toca «Editar» en la ficha de un acudiente
- **THEN** ve «Editar a <primer nombre>» con sus datos; un staff y un viewer no ven «Editar»

### Requirement: Guardar los cambios del acudiente
Al guardar SHALL enviarse solo lo que cambió en una llamada y volver a la ficha con «Datos guardados»; el celular y el correo SHALL NOT borrarse; un celular de otro país SHALL mostrarse sin «+57».

#### Scenario: [M] Cambiar el celular
- **WHEN** un admin cambia el celular y guarda, y después intenta dejar vacío el correo
- **THEN** primero ve el celular nuevo y «Datos guardados», y luego el aviso en el campo del correo sin que se guarde nada
