# Spec Delta

## ADDED Requirements

### Requirement: Tipos de documento de familias migrantes
La lista de tipo de documento (boceto 11b) SHALL ofrecer los 8 tipos con su nombre, entre ellos «Permiso por Protección Temporal», «Permiso Especial de Permanencia» y «Documento de otro país», en editar datos personales y agregar acudiente.

#### Scenario: [M] Elegir PPT
- **WHEN** un admin abre el tipo de documento en editar datos personales y elige «Permiso por Protección Temporal»
- **THEN** ve los 8 tipos, guarda y la ficha muestra el documento con ese tipo

### Requirement: Celular y correo del jugador
«Datos personales» de la ficha SHALL mostrar «Celular» y «Correo» («Sin registrar» si no hay), que se cambian en el boceto 8; un VIEWER SHALL NOT verlos.

#### Scenario: [M] Agregar el celular del jugador
- **WHEN** un owner escribe el celular de un jugador en el boceto 8 y guarda
- **THEN** la ficha muestra el celular nuevo y un viewer no ve la fila

### Requirement: Celular del acudiente según los avisos
En agregar acudiente, el celular SHALL ser obligatorio solo si «Recibe los avisos de pago» está activo.

#### Scenario: [M] Acudiente sin avisos
- **WHEN** un staff apaga «Recibe los avisos de pago», deja el celular vacío y guarda; luego lo enciende sin celular
- **THEN** el primero se guarda y el segundo muestra el error en el celular
