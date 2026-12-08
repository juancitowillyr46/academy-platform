# Spec Delta

## ADDED Requirements

### Requirement: Acudientes en Buscar
Buscar (boceto 4) SHALL mostrar también los acudientes que coinciden, en su propia sección, como «Apellidos, Nombres», con letras solo si hay dos o más iniciales y con su parentesco y sus jugadores («Mamá de Tomás y Sofía»); tocar uno SHALL abrir su ficha.

#### Scenario: [M] Buscar un acudiente
- **WHEN** escribe el apellido de una familia en Buscar
- **THEN** ve a los jugadores y, aparte, a los acudientes con ese apellido, cada uno con «Mamá de …» o «Papá de …», y tocar uno abre su ficha

### Requirement: Ficha del acudiente
La ficha del acudiente (boceto 10) SHALL mostrar su contacto en una columna, con la etiqueta del documento según su tipo y botones de llamar, WhatsApp y correo, y sus jugadores a cargo, cada uno con parentesco, si es principal y si recibe avisos; tocar un jugador SHALL abrir su ficha. «Lo que debe» SHALL NOT mostrarse hasta HU-05.03. «Ver ficha» en las acciones del acudiente (boceto 7b) SHALL abrirla.

#### Scenario: [M] Ver la ficha del acudiente
- **WHEN** un admin toca «Ver ficha» en las acciones de un acudiente con dos jugadores
- **THEN** ve su celular con llamar y WhatsApp, su correo con el botón de escribir y los dos jugadores; un viewer ve la misma ficha sin documento ni contacto

### Requirement: Acudiente ya registrado
En agregar acudiente (boceto 9), al escribir un documento ya registrado SHALL aparecer «Ya está registrado, se usan sus datos» y SHALL NOT pedirse de nuevo nombres ni celular.

#### Scenario: [M] Agregar un acudiente registrado
- **WHEN** un staff escribe el documento de un acudiente de otro jugador y guarda con el parentesco
- **THEN** ve la nota con su nombre, no se le piden nombres ni celular, y el acudiente aparece en la ficha

### Requirement: Estados vacíos de acudientes
La ficha de un acudiente sin jugadores SHALL mostrar el bloque vacío; Buscar SHALL mostrar «No encontramos a nadie» solo si no coinciden jugadores ni acudientes.

#### Scenario: [M] Coincide solo un acudiente
- **WHEN** busca un texto que coincide con un acudiente y con ningún jugador
- **THEN** ve solo al acudiente, sin bloque vacío de jugadores
