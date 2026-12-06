# Spec Delta

## ADDED Requirements

### Requirement: Editar los datos del jugador
Para OWNER y ADMIN, «Editar datos» en «Más» SHALL abrir un formulario con nombres, apellidos, documento y fecha de nacimiento (elegida en el calendario, mostrada como DD/MM/AAAA) llenos con los datos actuales; «Guardar cambios» SHALL enviar solo lo que cambió y volver a la ficha con «Datos guardados».

#### Scenario: [M] Editar nombre y fecha
- **WHEN** un admin cambia el apellido, elige otra fecha de nacimiento en el calendario y toca «Guardar cambios»
- **THEN** vuelve a la ficha con los datos nuevos, la edad recalculada y el mensaje «Datos guardados»

### Requirement: Cambiar el estado del jugador
En el mismo formulario, el estado (activo, inactivo, graduado) SHALL guardarse con su propio endpoint; si los datos se guardan y el estado falla, la pantalla SHALL decir qué faltó y dejar reintentar sin perder lo escrito.

#### Scenario: [M] Cambiar a inactivo
- **WHEN** un owner cambia el estado a «Inactivo» y guarda
- **THEN** la ficha muestra «Inactivo» y el jugador ya no aparece en Buscar con «Activos»

### Requirement: Agregar un acudiente
Para OWNER, ADMIN y STAFF, «Agregar» en los acudientes de la ficha SHALL abrir un formulario con documento, nombres, apellidos, celular, parentesco y si recibe avisos; al guardar, el acudiente SHALL quedar en la ficha.

#### Scenario: [M] Staff agrega un acudiente
- **WHEN** un staff agrega a «Carlos Ríos», papá, con celular y avisos
- **THEN** vuelve a la ficha y Carlos aparece en los acudientes con llamar y WhatsApp

### Requirement: Errores en su campo
Un campo mal escrito o un error de la API SHALL mostrarse en su campo, diciendo cómo corregirlo, sin perder lo escrito: `VALIDATION_ERROR` por campo, `DOCUMENT_ALREADY_EXISTS` y `GUARDIAN_ALREADY_LINKED` en el documento, `PERSON_MUST_BE_ADULT` en la fecha; los demás, arriba del botón.

#### Scenario: [M] Documento repetido y celular inválido
- **WHEN** guarda un documento que ya tiene otra persona y luego un celular sin indicativo
- **THEN** cada mensaje aparece en su campo y los demás datos siguen escritos

### Requirement: Diseño de los formularios
Los formularios SHALL seguir 6.5: un campo por línea, teclado numérico en documento y celular, fechas en el calendario, «×» para cancelar, botón principal abajo con el verbo de la acción y sin barra inferior.

#### Scenario: [M] Formularios en claro y oscuro
- **WHEN** abre los dos formularios en modo claro y oscuro
- **THEN** usan los tokens de 6.5, los teclados indicados, el calendario, la «×» y el botón abajo, sin barra inferior
