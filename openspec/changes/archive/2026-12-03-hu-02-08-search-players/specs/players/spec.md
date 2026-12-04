## ADDED Requirements

### Requirement: Members search players
Todo miembro activo SHALL poder buscar por parte del nombre, sin distinguir mayúsculas ni tildes. OWNER, ADMIN y STAFF SHALL poder buscar por documento completo. La lista SHALL ser paginada.

#### Scenario: [Int] Buscar
- **WHEN** cada rol busca "nunez" y los tres primeros buscan por documento completo y parcial
- **THEN** aparece "Núñez", el documento completo lo encuentra y el parcial no

### Requirement: Players are filtered by status
El filtro SHALL admitir uno o varios estados; sin filtro SHALL devolver todos.

#### Scenario: [Int] Filtro de estado
- **WHEN** se filtra por un estado, por dos y sin filtro
- **THEN** solo aparecen los pedidos, y sin filtro todos

### Requirement: Player profile
La ficha SHALL incluir los acudientes, con el principal primero, y el saldo, que SHALL ser 0 hasta EP-05.

#### Scenario: [Int] Ficha
- **WHEN** se pide la ficha de un jugador con dos acudientes
- **THEN** responde 200, el principal va primero y el saldo es 0

### Requirement: Viewers see no documents or phones
VIEWER SHALL recibir documento y celulares en `null` y SHALL NOT encontrar jugadores por documento.

#### Scenario: [Int] Ficha para VIEWER
- **WHEN** un viewer pide la ficha y busca por documento
- **THEN** los datos llegan en `null` y la lista sale vacía

### Requirement: Player search is isolated between academies
Los jugadores de otra academia SHALL NOT aparecer y su ficha SHALL responder 404.

#### Scenario: [Int] Aislamiento de jugadores
- **WHEN** A busca y pide jugadores de B, en la ruta de A y en la de B
- **THEN** no aparece ninguno y responde 404

### Requirement: Unknown players are not found
Un jugador inexistente SHALL responder 404 `RESOURCE_NOT_FOUND`.

#### Scenario: [Int] Jugador inexistente
- **WHEN** se pide un id inventado
- **THEN** responde 404

### Requirement: Search wildcards are literal
`%`, `_` y `\` SHALL buscarse como texto normal.

#### Scenario: [Int] Símbolos
- **WHEN** se busca cada símbolo
- **THEN** solo aparecen los nombres que lo tienen

### Requirement: Search words in any order
Las palabras SHALL encontrarse en cualquier orden.

#### Scenario: [Int] Otro orden
- **WHEN** se busca "Pérez Juan"
- **THEN** aparece Juan Pérez

### Requirement: Players have a stable order
La lista SHALL salir por apellido y nombre, con el mismo orden entre páginas.

#### Scenario: [Int] Orden y páginas
- **WHEN** se recorren las páginas con nombres repetidos
- **THEN** salen en orden, sin repetidos ni faltantes

### Requirement: Search parameters are validated
Un estado desconocido o una búsqueda de más de 100 caracteres o con caracteres de control SHALL responder 400 `VALIDATION_ERROR`.

#### Scenario: [Int] Parámetros inválidos
- **WHEN** se envía cada caso
- **THEN** responde 400

### Requirement: Only players are listed
Una persona que no es jugador SHALL NOT aparecer y su ficha SHALL responder 404.

#### Scenario: [Int] No es jugador
- **WHEN** se busca un acudiente y se pide su ficha
- **THEN** no aparece y responde 404

### Requirement: Player search needs a session
Una petición sin sesión SHALL responder 401.

#### Scenario: [Int] Sin sesión
- **WHEN** se piden la lista y la ficha sin token
- **THEN** responde 401
