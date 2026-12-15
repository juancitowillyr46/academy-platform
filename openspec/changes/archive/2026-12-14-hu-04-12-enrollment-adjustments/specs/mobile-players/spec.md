# Spec Delta

## MODIFIED Requirements

### Requirement: Enrollment section in the player file
La ficha SHALL mostrar «Inscripción» como una tarjeta con «Inscrito desde {fecha}» y el paquete, «N conceptos» o «Sin cobros asignados», sin saldo ni pagos.

#### Scenario: [M] Con y sin cobros
- **WHEN** abro la ficha de un inscrito con paquete, la de uno por conceptos y la de uno sin cobros
- **THEN** las tres tarjetas tienen el mismo tamaño y solo la última ofrece «Asignar cobros»

### Requirement: Campos obligatorios marcados
En todos los formularios de la app, incluido «Datos legales», los obligatorios SHALL llevar « *» con la nota «Completa los datos marcados con *.» bajo el título, y ninguna etiqueta SHALL decir «(opcional)»; un opcional con valor SHALL validarse igual que uno obligatorio.

#### Scenario: [M] Obligatorios y opcionales
- **WHEN** abre agregar acudiente y «Datos legales», y escribe un correo mal formado en un campo opcional
- **THEN** ve « *» en los obligatorios, la nota bajo el título, ningún «(opcional)», y el correo muestra su error

## ADDED Requirements

### Requirement: Detalle de la inscripción
Al tocar la tarjeta de un jugador con cobros, la app SHALL mostrar «Cada mes, el día N» con los conceptos mensuales y su precio, y «Al inscribirse» con los cobros de la inscripción; OWNER y ADMIN SHALL poder quitar los cobros desde ahí.

#### Scenario: [M] Detalle y quitar cobros
- **WHEN** un admin toca la tarjeta, quita los cobros, y un staff abre el detalle de otro jugador
- **THEN** el admin vuelve a la ficha, que dice «Sin cobros asignados», y el staff no ve «Quitar cobros»

### Requirement: Adulto guardado que aún no es acudiente
En «Inscribir» y «Agregar acudiente», el documento de un adulto que no es acudiente SHALL mostrar sus datos sin pedir nombres, y SHALL pedir el celular solo si le falta.

#### Scenario: [M] Jugador adulto como acudiente
- **WHEN** escribe en cada pantalla el documento de un jugador adulto sin celular y guarda
- **THEN** ve su nombre, se le pide solo el celular y queda como acudiente

### Requirement: Mismo número con otro tipo
En «Inscribir» y «Agregar acudiente», sin documento exacto, un adulto con ese número y un tipo ofrecido para acudientes SHALL avisarse con «Cambiar a {tipo}», sin impedir continuar.

#### Scenario: [M] Aviso de otro tipo
- **WHEN** escribe como CC un número que un adulto tiene como CE, toca «Cambiar a CE», y en otro intento sigue sin cambiar
- **THEN** al cambiar aparecen sus datos; sin cambiar puede seguir

### Requirement: Error de acudiente menor en el documento
El rechazo de un acudiente menor SHALL verse en el documento del acudiente sin perder lo escrito.

#### Scenario: [M] Documento de un menor
- **WHEN** envía «Inscribir» o «Agregar acudiente» con el documento de un menor
- **THEN** ve «El acudiente debe ser mayor de edad.» en el documento
