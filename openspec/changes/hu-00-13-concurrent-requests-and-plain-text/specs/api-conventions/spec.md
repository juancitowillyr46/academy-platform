## ADDED Requirements

### Requirement: Simultaneous requests never end in a server error
Las operaciones que chocan con otra petición SHALL reintentarse hasta 12 veces con una espera al azar, y cada una SHALL terminar en su éxito o en su error de negocio, sin datos duplicados ni a medias (HU-00.13, criterio 1).

#### Scenario: [Int] Diez peticiones a la vez
- **WHEN** llegan 10 peticiones a la vez de una misma operación: inscribir jugador, vincular acudiente, corregir persona, borrar jugador, crear concepto o guardar datos legales
- **THEN** ninguna responde 500 y la base queda sin duplicados ni datos a medias

### Requirement: A rejected operation saves nothing
Una operación que una regla de negocio rechaza después de escribir en la base SHALL NOT dejar nada guardado (HU-00.13, criterio 3).

#### Scenario: [Int] Rechazo después de escribir
- **WHEN** se registra un jugador con su acudiente y la inscripción falla por una regla de negocio
- **THEN** responde el error de negocio y no quedan personas, roles ni vínculos

### Requirement: Exhausted retries fail cleanly
Si el choque se repite en los 12 intentos, la API SHALL responder 500 `INTERNAL_ERROR` sin datos internos y SHALL NOT guardar nada (HU-00.13, criterio 4).

#### Scenario: [Int] Choque que no termina
- **WHEN** la base cancela todos los intentos de un registro por un bloqueo mutuo
- **THEN** hay 12 intentos, responde 500 sin datos internos y no queda nada guardado

### Requirement: Single-line text rejects control characters
El nombre de la academia, el motivo de quitar cobros, el motivo de revertir un pago y las notas de un pago SHALL rechazar los caracteres de control con 400 `VALIDATION_ERROR` y el campo (HU-00.13, criterio 5).

#### Scenario: [Unit] Caracteres de control
- **WHEN** se valida cada uno de esos campos con un nulo, una tabulación y un salto de línea, y con un texto con tildes y signos
- **THEN** falla el campo en los tres primeros casos y el último es válido

#### Scenario: [Int] Carácter nulo por la API
- **WHEN** se envía un carácter nulo en el nombre de la academia y en el motivo de quitar cobros
- **THEN** responde 400 `VALIDATION_ERROR` con el campo y nada cambia
