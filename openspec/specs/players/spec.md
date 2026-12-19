# players Specification

## Purpose

Registrar jugadores con su acudiente principal, sin duplicados y sin datos personales en el historial (HU-02.01); buscarlos y ver su ficha (HU-02.08); vincular otros acudientes (HU-02.03); cambiar el principal (HU-02.04); quitar un acudiente (HU-02.09); corregir los datos de una persona (HU-02.10); cambiar el estado de un jugador (HU-02.12); borrar un jugador o un acudiente (HU-02.11).

## Requirements

### Requirement: Staff register a player with a primary guardian
OWNER, ADMIN y STAFF SHALL poder registrar un jugador con un acudiente nuevo. SHALL crearse ambas personas, sus roles y el vínculo principal, con ingreso hoy en la zona horaria de la academia.

#### Scenario: [Int] Registro nuevo
- **WHEN** cada rol registra un jugador con un acudiente nuevo
- **THEN** responde 201 con `Location`, y hay dos personas, un jugador, un acudiente y un vínculo principal

### Requirement: Existing people are reused
Una persona con el mismo tipo y número de documento, o un `existingGuardianId`, SHALL reutilizarse sin reemplazar sus datos. Solo lo vacío SHALL completarse: al registrar, como en HU-02.23; al vincular, el celular de quien aún no es acudiente.

#### Scenario: [Int] Reutilizar
- **WHEN** se registran dos hermanos con el mismo acudiente, por documento y por id, y después el acudiente como jugador
- **THEN** hay una sola fila del acudiente, con sus datos iguales y su fecha de nacimiento completada

### Requirement: Players need a birth date
Un jugador sin fecha de nacimiento SHALL responder 400 `VALIDATION_ERROR`.

#### Scenario: [Unit] Sin fecha de nacimiento
- **WHEN** se valida la petición sin ella
- **THEN** falla ese campo

### Requirement: Adults can be their own guardian
Con `SELF`, un jugador adulto SHALL quedar como una sola persona con ambos roles y con celular.

#### Scenario: [Int] Su propio acudiente
- **WHEN** un adulto con celular se registra con `SELF`
- **THEN** hay una persona, un jugador, un acudiente y un vínculo

### Requirement: Viewers cannot register players
Un VIEWER SHALL recibir 403 `INSUFFICIENT_ROLE` y la base SHALL impedirle escribir en las cuatro tablas.

#### Scenario: [Int] Sin permiso
- **WHEN** un VIEWER registra por la API y por SQL como `app_api`
- **THEN** responde 403 y la base rechaza cada escritura

### Requirement: Players are isolated between academies
Nadie SHALL ver, usar ni cambiar personas de otra academia: 404. El mismo documento SHALL poder existir en dos academias.

#### Scenario: [Int] Aislamiento
- **WHEN** A registra en B, usa un acudiente de B, lee y escribe en B por SQL, y repite un documento de B en A
- **THEN** recibe 404 y cero filas o error, B no cambia y el documento repetido crea otra persona en A

### Requirement: An unknown guardian is not found
Un `existingGuardianId` inexistente o que no es acudiente SHALL responder 404 `RESOURCE_NOT_FOUND` sin guardar nada.

#### Scenario: [Int] Acudiente inexistente
- **WHEN** se envía un id inventado y el de un jugador que no es acudiente
- **THEN** ambos responden 404 y no se crea nada

### Requirement: A player is registered once
Un jugador ya registrado SHALL responder 409 `DOCUMENT_ALREADY_EXISTS` sin cambios.

#### Scenario: [Int] Jugador repetido
- **WHEN** se registra otra vez el mismo documento
- **THEN** responde 409 y nada cambia

### Requirement: Registration data is validated
Un dato obligatorio faltante, un formato inválido o una fecha futura SHALL responder 400 `VALIDATION_ERROR` con el campo.

#### Scenario: [Unit] Formatos
- **WHEN** se valida cada dato mal escrito
- **THEN** falla ese campo

#### Scenario: [Int] Datos inválidos
- **WHEN** se envían datos inválidos por la API
- **THEN** responde 400 con el campo y no se crea nada

### Requirement: Minors need an adult guardian
Un menor de 18 años como su propio acudiente, la misma persona en ambos papeles sin `SELF` o un acudiente guardado que se sabe menor SHALL responder 400 `VALIDATION_ERROR`.

#### Scenario: [Unit] Mayoría de edad
- **WHEN** se calcula la edad el día antes y el día de cumplir 18
- **THEN** solo es adulto desde ese día

#### Scenario: [Int] Acudiente menor
- **WHEN** se envía cada caso
- **THEN** responde 400 y no se crea nada

### Requirement: Concurrent registrations do not duplicate
Dos registros a la vez SHALL NOT duplicar jugadores ni acudientes y SHALL NOT responder 500, aunque se repitan muchas veces seguidas.

#### Scenario: [Int] Mismo jugador
- **WHEN** dos peticiones registran al mismo jugador a la vez, 20 veces seguidas
- **THEN** en cada repetición una responde 201, la otra 409 `DOCUMENT_ALREADY_EXISTS`, y hay un jugador, una persona por documento y un vínculo

#### Scenario: [Int] Mismo acudiente
- **WHEN** dos peticiones registran jugadores distintos con el mismo acudiente nuevo a la vez, 20 veces seguidas
- **THEN** en cada repetición ambas responden 201 y hay un acudiente

### Requirement: Registration is all or nothing
Un fallo al guardar SHALL NOT dejar datos a medias.

#### Scenario: [Int] Fallo al guardar
- **WHEN** la base rechaza el vínculo
- **THEN** no quedan personas, roles ni historial

### Requirement: The audit log hides personal data
El registro SHALL quedar en `audit_logs` con su autor y los campos, sin valores personales.

#### Scenario: [Int] Historial
- **WHEN** se registra un jugador
- **THEN** hay filas CREATE de las cuatro tablas con su autor, y ningún nombre, documento, fecha de nacimiento, celular o correo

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

### Requirement: Staff link an additional guardian
OWNER, ADMIN y STAFF SHALL poder vincular otro acudiente a un jugador. SHALL quedar secundario y el principal SHALL NOT cambiar.

#### Scenario: [Int] Segundo acudiente
- **WHEN** cada rol vincula un acudiente nuevo
- **THEN** responde 201 con `Location` y el vínculo tiene `isPrimary = false`; el principal es el mismo

### Requirement: A guardian is linked once per player
Un acudiente ya vinculado al jugador, aunque sea el principal, SHALL responder 409 `GUARDIAN_ALREADY_LINKED` sin cambios.

#### Scenario: [Int] Vínculo repetido
- **WHEN** se vincula otra vez al principal y al secundario, por documento y por id
- **THEN** responde 409 y nada cambia

### Requirement: Linking reuses existing people
Una persona con el mismo documento, o un `existingGuardianId`, SHALL reutilizarse sin cambiar sus datos.

#### Scenario: [Int] Reutilizar al vincular
- **WHEN** se vincula por documento y por id a quien ya es acudiente de otro jugador, y por documento a un adulto que solo es jugador
- **THEN** no hay personas nuevas, sus datos son iguales y el adulto gana el rol de acudiente

### Requirement: Viewers cannot link guardians
Un VIEWER SHALL recibir 403 `INSUFFICIENT_ROLE` y la base SHALL impedirle insertar el vínculo.

#### Scenario: [Int] VIEWER no vincula
- **WHEN** un VIEWER vincula por la API y por SQL como `app_api`
- **THEN** responde 403 y la base rechaza la escritura

### Requirement: Guardian links are isolated between academies
Nadie SHALL vincular jugadores o acudientes de otra academia: 404.

#### Scenario: [Int] Aislamiento de vínculos
- **WHEN** A usa la ruta de B, un jugador de B, un acudiente de B, y lee y escribe por SQL un vínculo de B
- **THEN** recibe 404, cero filas o error, y B no cambia

### Requirement: Linking needs a known player and guardian
Un jugador inexistente, o un `existingGuardianId` inexistente o que no es acudiente, SHALL responder 404 `RESOURCE_NOT_FOUND`.

#### Scenario: [Int] Jugador o acudiente inexistente
- **WHEN** se envía cada caso
- **THEN** responde 404 y no se crea nada

### Requirement: Guardian link data is validated
Un dato faltante o mal escrito, o un id junto con datos de la persona, SHALL responder 400 `VALIDATION_ERROR` con el campo.

#### Scenario: [Unit] Formatos del acudiente
- **WHEN** se valida cada dato mal escrito
- **THEN** falla ese campo

#### Scenario: [Int] Datos del acudiente inválidos
- **WHEN** se envían por la API
- **THEN** responde 400 con el campo y no se crea nada

### Requirement: An additional guardian is another adult
`SELF`, la misma persona como jugador y acudiente, o un acudiente que se sabe menor de 18 años SHALL responder 400 `VALIDATION_ERROR`.

#### Scenario: [Unit] SELF no se permite
- **WHEN** se valida `SELF`
- **THEN** falla `relationship`

#### Scenario: [Int] Menor o la misma persona
- **WHEN** se envía un menor guardado y el mismo jugador, por documento y por id
- **THEN** responde 400 y no se crea nada

### Requirement: Notifications are on unless turned off
`receivesNotifications` SHALL guardarse como se envía; sin enviarlo SHALL quedar en `true`.

#### Scenario: [Int] Avisos
- **WHEN** se vincula con `false` y sin el campo
- **THEN** se guardan `false` y `true`

### Requirement: Players of any status accept guardians
Un jugador inactivo o graduado SHALL aceptar acudientes.

#### Scenario: [Int] Estado del jugador
- **WHEN** se vincula a un jugador de cada estado
- **THEN** responde 201

### Requirement: Concurrent links do not duplicate
Dos peticiones iguales a la vez SHALL dejar un solo vínculo.

#### Scenario: [Int] Vínculos a la vez
- **WHEN** dos peticiones iguales llegan a la vez, con un acudiente nuevo y con uno existente
- **THEN** una responde 201, la otra 409 y hay un vínculo

### Requirement: Linking is all or nothing
Un fallo al guardar SHALL NOT dejar datos a medias.

#### Scenario: [Int] Fallo al vincular
- **WHEN** la base rechaza el vínculo
- **THEN** no quedan persona, rol ni historial nuevos

### Requirement: Linking hides personal data in the audit log
El vínculo SHALL quedar en `audit_logs` con su autor, sin valores personales.

#### Scenario: [Int] Historial del vínculo
- **WHEN** se vincula un acudiente nuevo
- **THEN** hay filas CREATE con su autor y ningún nombre, documento, celular o correo

### Requirement: Linking needs a session
Una petición sin sesión SHALL responder 401.

#### Scenario: [Int] Vincular sin sesión
- **WHEN** se vincula sin token
- **THEN** responde 401 `UNAUTHENTICATED`

### Requirement: The primary guardian can be changed
OWNER y ADMIN SHALL poder marcar a un acudiente vinculado como principal. El anterior SHALL pasar a secundario en la misma operación y SHALL haber un solo principal.

#### Scenario: [Int] Cambiar el principal
- **WHEN** cada rol cambia el principal, de ida y de vuelta entre tres acudientes
- **THEN** responde 200 cada vez, el elegido es el único principal y los demás son secundarios

### Requirement: Guardian link data can be changed
El parentesco y los avisos SHALL guardarse si se envían; lo que no se envía SHALL NOT cambiar.

#### Scenario: [Int] Cambiar los datos del vínculo
- **WHEN** se envía solo `relationship`, y luego solo `receivesNotifications`
- **THEN** responde 200 y solo cambia el dato enviado; el principal es el mismo

### Requirement: Choosing the current primary changes nothing
Marcar al que ya es principal SHALL responder 200 sin cambios.

#### Scenario: [Int] Ya es principal
- **WHEN** se marca como principal al que ya lo es
- **THEN** responde 200, los vínculos son iguales y `audit_logs` no tiene filas nuevas

### Requirement: Only owners and admins change guardian links
STAFF y VIEWER SHALL recibir 403 `INSUFFICIENT_ROLE` y la base SHALL impedirles modificar vínculos.

#### Scenario: [Int] Sin permiso para cambiar
- **WHEN** STAFF y VIEWER cambian un vínculo por la API y por SQL como `app_api`
- **THEN** responde 403, por SQL cambian cero filas y los vínculos son iguales

### Requirement: Guardian link changes are isolated between academies
Nadie SHALL cambiar vínculos de otra academia: 404.

#### Scenario: [Int] Aislamiento de cambios
- **WHEN** un admin de A usa la ruta de B, un jugador de B, un acudiente de B, y modifica por SQL un vínculo de B
- **THEN** recibe 404 o cero filas, y B no cambia

### Requirement: Changing needs a known link
Un jugador inexistente, o un acudiente no vinculado a él, SHALL responder 404 `RESOURCE_NOT_FOUND`.

#### Scenario: [Int] Vínculo inexistente
- **WHEN** el jugador no existe, el acudiente no existe, o es acudiente solo de otro jugador
- **THEN** responde 404 y nada cambia

### Requirement: Guardian link changes are validated
`isPrimary` en `false`, un dato inválido o una petición sin datos SHALL responder 400 `VALIDATION_ERROR` con el campo. Un valor fuera de la lista de parentescos SHALL responder 400 `VALIDATION_ERROR`; el campo no se indica.

#### Scenario: [Unit] Datos del cambio
- **WHEN** se valida `isPrimary` en `false`, un parentesco fuera de la lista y una petición vacía
- **THEN** cada uno es inválido, con su campo

#### Scenario: [Int] Cambio inválido
- **WHEN** se envían esos datos por la API
- **THEN** responde 400 `VALIDATION_ERROR` y nada cambia

### Requirement: SELF is not set or removed
Un parentesco SHALL NOT cambiar a `SELF` ni desde `SELF`: 400 `VALIDATION_ERROR`.

#### Scenario: [Unit] Cambio a SELF
- **WHEN** se valida `relationship` con `SELF`
- **THEN** es inválido

#### Scenario: [Int] Cambio desde SELF
- **WHEN** un jugador adulto es su propio acudiente y se cambia ese parentesco; y a otro acudiente se le pone `SELF`
- **THEN** responde 400 y nada cambia

### Requirement: A known minor is not made primary
Un acudiente que se sabe menor de 18 años SHALL NOT pasar a principal: 400 `VALIDATION_ERROR`.

#### Scenario: [Int] Principal menor
- **WHEN** se marca como principal a un acudiente con fecha de nacimiento de menor
- **THEN** responde 400 y el principal es el mismo

### Requirement: Concurrent primary changes keep one primary
Dos cambios de principal a la vez SHALL responder 200 y SHALL dejar un solo principal: el último que se guarda.

#### Scenario: [Int] Cambios a la vez
- **WHEN** dos peticiones eligen a dos acudientes distintos a la vez
- **THEN** ambas responden 200 y hay un solo principal, uno de los dos

### Requirement: Changing a guardian link is all or nothing
Un fallo al guardar SHALL NOT dejar datos a medias.

#### Scenario: [Int] Fallo al cambiar
- **WHEN** falla guardar el principal nuevo, después de quitar el anterior
- **THEN** responde 500, el principal es el mismo y `audit_logs` no tiene filas nuevas

### Requirement: Guardian link changes are audited
`audit_logs` SHALL guardar el autor, la fecha, los ids del jugador y del acudiente, y el antes y el después, sin datos personales.

#### Scenario: [Int] Historial del cambio
- **WHEN** un admin cambia el principal
- **THEN** hay una fila por cada vínculo cambiado, con el autor, los dos ids y el antes y el después, sin nombres, documentos ni celulares

### Requirement: Changing a guardian link needs a session
Sin sesión SHALL responder 401 `UNAUTHENTICATED`.

#### Scenario: [Int] Cambiar sin sesión
- **WHEN** se cambia un vínculo sin token
- **THEN** responde 401

### Requirement: Owners and admins unlink a guardian
OWNER y ADMIN SHALL poder quitar un acudiente secundario: el vínculo SHALL borrarse y la persona, su rol y sus otros vínculos SHALL conservarse.

#### Scenario: [Int] Quitar un acudiente
- **WHEN** cada rol quita a un secundario que también es acudiente de otro jugador
- **THEN** responde 204, la ficha ya no lo muestra y su persona, su rol y su otro vínculo siguen

### Requirement: The primary guardian is not unlinked
Quitar al principal SHALL responder 409 `GUARDIAN_IS_PRIMARY` sin cambios.

#### Scenario: [Int] Quitar al principal
- **WHEN** se quita al principal
- **THEN** responde 409 y nada cambia

### Requirement: A guardian with active consents is not unlinked
Quien tiene una autorización vigente sobre el jugador SHALL recibir 409 `GUARDIAN_HAS_CONSENTS`; una revocada, o sobre otro jugador, SHALL NOT impedirlo.

#### Scenario: [Int] Autorizaciones vigentes
- **WHEN** se quita a un acudiente con una autorización vigente; luego se revoca y se quita; y se quita a otro que solo autorizó sobre otro jugador
- **THEN** la primera responde 409 sin cambios; las otras, 204

### Requirement: Only owners and admins unlink guardians
STAFF y VIEWER SHALL recibir 403 `INSUFFICIENT_ROLE` y la base SHALL impedirles borrar vínculos.

#### Scenario: [Int] Sin permiso para quitar
- **WHEN** STAFF y VIEWER quitan un vínculo por la API y por SQL como `app_api`
- **THEN** responde 403, por SQL se borran cero filas y el vínculo sigue

### Requirement: Unlinking is isolated between academies
Nadie SHALL quitar vínculos de otra academia: 404.

#### Scenario: [Int] Aislamiento al quitar
- **WHEN** un admin de A usa la ruta de B, un jugador de B, un acudiente de B, y borra por SQL un vínculo de B
- **THEN** recibe 404 o cero filas, y B no cambia

### Requirement: Unlinking needs a known link
Un jugador inexistente, o un acudiente no vinculado a él, SHALL responder 404 `RESOURCE_NOT_FOUND`.

#### Scenario: [Int] Vínculo inexistente al quitar
- **WHEN** el jugador no existe, el acudiente no existe, es acudiente solo de otro jugador, o ya se quitó
- **THEN** responde 404

### Requirement: Unlinking and making primary at once keep one primary
Quitar a un acudiente mientras otro lo hace principal SHALL dejar al jugador con un solo principal.

#### Scenario: [Int] Quitar y hacer principal a la vez
- **WHEN** dos peticiones, una lo quita y otra lo hace principal, a la vez
- **THEN** hay un solo principal; si quedó principal, el vínculo sigue

### Requirement: Unlinking and consenting at once leave no stray consent
Quitar a un acudiente mientras registra una autorización sobre el jugador SHALL NOT dejar una autorización vigente de alguien no vinculado.

#### Scenario: [Int] Quitar y autorizar a la vez
- **WHEN** dos peticiones, una lo quita y otra registra su autorización, a la vez
- **THEN** o el vínculo sigue, o no hay autorización vigente suya

### Requirement: An unlinked guardian can be linked again
Un vínculo quitado SHALL poder crearse otra vez.

#### Scenario: [Int] Volver a vincular
- **WHEN** se quita a un acudiente y se vincula otra vez
- **THEN** responde 201

### Requirement: Unlinking is all or nothing
Un fallo al borrar SHALL dejar el vínculo igual.

#### Scenario: [Int] Fallo al quitar
- **WHEN** falla el borrado del vínculo
- **THEN** responde 500, el vínculo sigue y `audit_logs` no tiene filas nuevas

### Requirement: Unlinking is audited
`audit_logs` SHALL guardar el autor, la fecha y la fila completa, con sus dos ids, sin datos personales.

#### Scenario: [Int] Historial al quitar
- **WHEN** un admin quita un vínculo
- **THEN** hay una fila DELETE con el autor y la fila completa, sin nombres, documentos ni celulares

### Requirement: Unlinking needs a session
Sin sesión SHALL responder 401 `UNAUTHENTICATED`.

#### Scenario: [Int] Quitar sin sesión
- **WHEN** se quita un vínculo sin token
- **THEN** responde 401

### Requirement: Owners and admins correct a person
OWNER y ADMIN SHALL poder corregir los datos de un jugador o un acudiente. Lo que no se envía SHALL NOT cambiar; el documento SHALL guardarse en mayúsculas.

#### Scenario: [Int] Corregir datos
- **WHEN** cada rol corrige todos los datos de un jugador, y solo el celular de un acudiente
- **THEN** responde 200 con los datos nuevos, el documento en mayúsculas, y lo no enviado sigue igual

### Requirement: A document belongs to one person
El documento de otra persona de la academia SHALL responder 409 `DOCUMENT_ALREADY_EXISTS` sin cambios, también a la vez.

#### Scenario: [Int] Documento repetido
- **WHEN** se corrige con el documento de otra persona, y dos personas se corrigen a la vez con el mismo documento
- **THEN** responde 409 y nada cambia; a la vez, una responde 200 y la otra 409

### Requirement: Guardians and grantors stay adults
Una fecha que vuelve menor a un acudiente (también de sí mismo) o a quien dio autorizaciones vigentes SHALL responder 409 `PERSON_MUST_BE_ADULT` sin cambios.

#### Scenario: [Int] Volver menor
- **WHEN** se corrige a menor la fecha de un acudiente, de un adulto que es su propio acudiente, y de quien dio una autorización vigente; y la de un jugador menor sin esos casos
- **THEN** las tres primeras responden 409 y nada cambia; la última responde 200

### Requirement: Corrections are validated
Un dato mal escrito, vacío, una fecha futura o anterior a 1900, o una petición sin datos SHALL responder 400 `VALIDATION_ERROR` con el campo.

#### Scenario: [Unit] Formatos de la corrección
- **WHEN** se valida cada campo con un valor inválido o vacío, y una petición sin datos
- **THEN** cada uno es inválido, con su campo

#### Scenario: [Int] Corrección inválida
- **WHEN** se envían esos datos por la API
- **THEN** responde 400 `VALIDATION_ERROR` con el campo y nada cambia

### Requirement: Only owners and admins correct people
STAFF y VIEWER SHALL recibir 403 `INSUFFICIENT_ROLE`.

#### Scenario: [Int] Sin permiso para corregir
- **WHEN** STAFF y VIEWER corrigen una persona
- **THEN** responde 403 y nada cambia

### Requirement: Corrections are isolated between academies
Nadie SHALL corregir personas de otra academia: 404.

#### Scenario: [Int] Aislamiento al corregir
- **WHEN** un admin de A corrige una persona de B, por la ruta de A y por la de B
- **THEN** responde 404 y B no cambia

### Requirement: Correcting needs a player or guardian
Una persona inexistente, o que no es jugador ni acudiente, SHALL responder 404 `RESOURCE_NOT_FOUND`.

#### Scenario: [Int] Persona inexistente
- **WHEN** la persona no existe, o solo es la ficha de un miembro
- **THEN** responde 404

### Requirement: Concurrent corrections keep both fields
Dos correcciones a la vez SHALL guardar los dos campos si son distintos; si es el mismo, SHALL ganar la última.

#### Scenario: [Int] Correcciones a la vez
- **WHEN** dos peticiones corrigen a la vez el nombre y el celular
- **THEN** ambas responden 200 y se guardan los dos datos

### Requirement: Correcting is all or nothing
Un fallo al guardar SHALL NOT cambiar nada.

#### Scenario: [Int] Fallo al corregir
- **WHEN** falla guardar la corrección
- **THEN** responde 500, la persona sigue igual y `audit_logs` no tiene filas nuevas

### Requirement: Corrections hide personal data in the audit log
`audit_logs` SHALL guardar el autor, la fecha y los nombres de los campos cambiados, con el valor oculto.

#### Scenario: [Int] Historial de la corrección
- **WHEN** un admin corrige nombre, documento y celular
- **THEN** hay una fila UPDATE con su autor y esos campos como `[REDACTED]`, sin los valores viejos ni nuevos

### Requirement: Correcting needs a session
Sin sesión SHALL responder 401 `UNAUTHENTICATED`.

#### Scenario: [Int] Corregir sin sesión
- **WHEN** se corrige sin token
- **THEN** responde 401

### Requirement: Owners and admins change the status of a player
OWNER y ADMIN SHALL poder poner cualquier estado a un jugador, también volver a ACTIVE.

#### Scenario: [Int] Cambiar el estado
- **WHEN** cada rol pasa un jugador por INACTIVE, GRADUATED y ACTIVE
- **THEN** responde 200 con `{ id, status }` y el estado guardado es el pedido

### Requirement: The same status changes nothing
Pedir el estado que ya tiene SHALL responder 200 sin cambios.

#### Scenario: [Int] Mismo estado
- **WHEN** se pide ACTIVE a un jugador activo
- **THEN** responde 200, la fila es igual y `audit_logs` no tiene filas nuevas

### Requirement: Only owners and admins change the status
STAFF y VIEWER SHALL recibir 403 `INSUFFICIENT_ROLE` y la base SHALL impedirles modificar jugadores.

#### Scenario: [Int] Sin permiso para cambiar el estado
- **WHEN** STAFF y VIEWER cambian el estado por la API y por SQL como `app_api`
- **THEN** responde 403, por SQL cambian cero filas y el jugador sigue igual

### Requirement: Status changes are isolated between academies
Nadie SHALL cambiar jugadores de otra academia: 404.

#### Scenario: [Int] Aislamiento del estado
- **WHEN** un admin de A cambia un jugador de B, por la ruta de A, por la de B y por SQL
- **THEN** recibe 404 o cero filas, y B no cambia

### Requirement: Changing the status needs a player
Un jugador inexistente, o una persona que no es jugador, SHALL responder 404 `RESOURCE_NOT_FOUND`.

#### Scenario: [Int] No es jugador
- **WHEN** el jugador no existe, o es un acudiente
- **THEN** responde 404

### Requirement: The status is validated
`status` y `joinedAt` SHALL ser opcionales, pero al menos uno SHALL enviarse; sin ninguno SHALL responder 400 `VALIDATION_ERROR`; un estado fuera de la lista SHALL responder 400 `VALIDATION_ERROR`.

#### Scenario: [Unit] Estado requerido
- **WHEN** se valida sin estado ni fecha de ingreso
- **THEN** es inválido

#### Scenario: [Int] Estado inválido
- **WHEN** se envía vacío, y con un estado fuera de la lista
- **THEN** responde 400 `VALIDATION_ERROR` y nada cambia

### Requirement: Changing the status is all or nothing
Un fallo al guardar SHALL NOT cambiar nada.

#### Scenario: [Int] Fallo al cambiar el estado
- **WHEN** falla guardar el estado
- **THEN** responde 500, el estado es el mismo y `audit_logs` no tiene filas nuevas

### Requirement: Status changes are audited
`audit_logs` SHALL guardar el autor, la fecha y el estado antes y después.

#### Scenario: [Int] Historial del estado
- **WHEN** un admin pasa un jugador a GRADUATED
- **THEN** hay una fila UPDATE con el autor, el id del jugador y `status` de ACTIVE a GRADUATED

### Requirement: Changing the status needs a session
Sin sesión SHALL responder 401 `UNAUTHENTICATED`.

#### Scenario: [Int] Cambiar el estado sin sesión
- **WHEN** se cambia sin token
- **THEN** responde 401

### Requirement: Owners and admins delete a player
Borrar un jugador SHALL responder 204, quitar sus vínculos con acudientes y borrar de forma lógica a la persona con sus roles.

#### Scenario: [Int] Borrar un jugador
- **WHEN** un owner y un admin borran cada uno un jugador
- **THEN** responde 204, sus vínculos ya no existen, la búsqueda no lo muestra, su ficha responde 404 y las filas siguen en la base con `deleted_at`

### Requirement: Guardians left without players are deleted with the player
Cada acudiente que queda sin jugadores SHALL borrarse con su persona, salvo que sea jugador o tenga una autorización vigente.

#### Scenario: [Int] Acudientes al borrar un jugador
- **WHEN** se borra un jugador con un acudiente solo suyo, uno vinculado a otro jugador, uno que también es jugador y uno con una autorización vigente sobre sí
- **THEN** el primero se borra con su persona y los otros tres siguen igual

### Requirement: A player with active consents is not deleted
Un jugador con una autorización vigente sobre él SHALL recibir 409 `PLAYER_HAS_CONSENTS`.

#### Scenario: [Int] Jugador con autorizaciones
- **WHEN** se borra un jugador con una autorización vigente, y otro con una revocada
- **THEN** el primero responde 409 sin cambios y el segundo 204

### Requirement: Owners and admins delete a guardian without players
Borrar un acudiente sin vínculos SHALL responder 204 y borrar a la persona completa.

#### Scenario: [Int] Borrar un acudiente
- **WHEN** se borra un acudiente al que se le quitaron sus vínculos
- **THEN** responde 204 y el acudiente y su persona tienen `deleted_at`

### Requirement: A guardian in use is not deleted
Un acudiente vinculado SHALL recibir 409 `GUARDIAN_IN_USE`; uno con una autorización vigente que dio o sobre él, 409 `GUARDIAN_HAS_CONSENTS`.

#### Scenario: [Int] Acudiente en uso
- **WHEN** se borra un acudiente vinculado, y otro sin vínculos con una autorización vigente
- **THEN** responden 409 con su código y nada cambia

### Requirement: A person with the other role is not deleted
Un jugador que es acudiente de otro jugador, o un acudiente que es jugador, SHALL recibir 409 `PERSON_HAS_OTHER_ROLE`.

#### Scenario: [Int] Persona con los dos roles
- **WHEN** se borra un jugador adulto que es acudiente de su hermano, y como acudiente a un jugador sin vínculos de acudiente
- **THEN** los dos responden 409 y nada cambia

### Requirement: Only owners and admins delete
STAFF y VIEWER SHALL recibir 403 `INSUFFICIENT_ROLE`, y la base SHALL impedirles modificar acudientes.

#### Scenario: [Int] Sin permiso para borrar
- **WHEN** STAFF y VIEWER borran un jugador y un acudiente por la API, y modifican `guardians` por SQL como `app_api`
- **THEN** responde 403, por SQL cambian cero filas y nada cambia

### Requirement: Deletes are isolated between academies
Nadie SHALL borrar jugadores ni acudientes de otra academia: 404.

#### Scenario: [Int] Aislamiento del borrado
- **WHEN** un admin de A borra un jugador y un acudiente de B, por la ruta de A, por la de B y por SQL
- **THEN** recibe 404 o cero filas, y B no cambia

### Requirement: Missing or deleted people return 404
Un jugador o acudiente que no existe o ya está borrado SHALL responder 404 `RESOURCE_NOT_FOUND`.

#### Scenario: [Int] No existe o ya borrado
- **WHEN** se borra un id que no existe, un jugador ya borrado y un acudiente ya borrado
- **THEN** responden 404

### Requirement: A deleted person's document can be registered again
Después de borrar a una persona, SHALL poder registrarse otra con el mismo documento.

#### Scenario: [Int] Mismo documento otra vez
- **WHEN** se borra un jugador y se registra otro con su documento (HU-02.01)
- **THEN** responde 201

### Requirement: Deleting and linking at the same time leave no link to a deleted person
Borrar y vincular a la vez SHALL terminar sin vínculos con personas borradas.

#### Scenario: [Int] Borrar y vincular a la vez
- **WHEN** se borra un jugador mientras se le vincula un acudiente, y se borra un acudiente mientras se vincula a un jugador
- **THEN** ningún vínculo apunta a un jugador o acudiente borrado

### Requirement: Deleting and registering a consent at the same time leave no active consent of a deleted player
Borrar un jugador y registrar una autorización sobre él a la vez SHALL terminar sin autorización vigente de un jugador borrado.

#### Scenario: [Int] Borrar y autorizar a la vez
- **WHEN** se borra un jugador mientras se registra una autorización sobre él
- **THEN** o el jugador sigue con la autorización, o está borrado y no hay autorización vigente

### Requirement: A failed delete changes nothing
Si guardar falla, SHALL no cambiar nada.

#### Scenario: [Int] Fallo al borrar
- **WHEN** guardar falla después de quitar los vínculos
- **THEN** el jugador, la persona, los acudientes y los vínculos siguen igual

### Requirement: Deletes are audited without personal data
Cada borrado SHALL dejar en `audit_logs` quién y cuándo, sin datos personales.

#### Scenario: [Int] Historial del borrado
- **WHEN** se borra un jugador con un acudiente solo suyo
- **THEN** `audit_logs` tiene filas de jugador, persona, acudiente y vínculos con el autor y la fecha, y los datos personales aparecen como `[REDACTED]`

### Requirement: Player search shows age and data consent
La búsqueda SHALL traer en cada jugador `age` (años cumplidos hoy en la zona horaria de la academia) y `hasActiveConsent` (autorización GENERAL sin revocar, solo de esa academia), y el filtro `withoutConsent=true` SHALL devolver solo a quienes no la tienen. Para VIEWER, `hasActiveConsent` SHALL ser `null` y el filtro SHALL responder 403 `INSUFFICIENT_ROLE`. La ficha SHALL traer `age`.

#### Scenario: [Int] Edad, autorización y filtro sin autorización
- **WHEN** la academia A tiene un jugador con autorización GENERAL vigente, uno con autorización revocada, uno con solo autorización HEALTH y uno sin autorización, y la academia B tiene una autorización GENERAL sobre una persona con el mismo documento; se busca con `status=ACTIVE&withoutConsent=true` como STAFF y como VIEWER, y se pide la ficha
- **THEN** para STAFF el primero trae `hasActiveConsent: true`, los otros tres `false`, el filtro devuelve esos tres y `totalCount` 3, y la autorización de B no cuenta; `age` es la edad cumplida hoy en la zona horaria de la academia, también en la ficha; para VIEWER `hasActiveConsent` es `null` y el filtro responde 403 `INSUFFICIENT_ROLE`

### Requirement: Player profile has first and last names
La ficha (`GET /players/{playerId}`) SHALL traer `firstName` y `lastName` además de `fullName`, para todos los roles.

#### Scenario: [Int] Nombres separados en la ficha
- **WHEN** un owner y un viewer piden la ficha de «Juan Pérez»
- **THEN** ambos reciben `firstName` «Juan» y `lastName` «Pérez», y el resto de la ficha no cambia

### Requirement: Other database errors are not hidden
Un error de la base que no sea un registro duplicado ni un bloqueo por la carrera SHALL responder 500 sin datos internos y SHALL NOT convertirse en 409.

#### Scenario: [Int] Error de la base sin carrera
- **WHEN** la base rechaza el registro por otra causa
- **THEN** responde 500 con Problem Details sin SQL ni nombres internos

### Requirement: Registration survives a deadlock
Un registro de jugador cancelado por la base por un bloqueo mutuo SHALL reintentarse hasta cinco veces sin dejar registros a medias; si todos fallan SHALL responder 500 sin datos internos.

#### Scenario: [Int] Bloqueo mutuo al registrar
- **WHEN** la base cancela por bloqueo mutuo el primer intento de un registro, y en otro caso todos los intentos
- **THEN** el primero responde 201 con un solo jugador, persona por documento y vínculo; el segundo responde 500 sin datos internos y no guarda nada

### Requirement: Player profile has the date the player joined
La ficha (`GET /players/{playerId}`) SHALL traer `joinedAt` (fecha ISO en que entró a la academia) para todos los roles.

#### Scenario: [Int] Fecha de ingreso en la ficha
- **WHEN** cada rol pide la ficha de un jugador que entró a la academia el 2026-01-01
- **THEN** todos, también el viewer, reciben `joinedAt` «2026-01-01»

### Requirement: Owners and admins correct the date the player joined
OWNER y ADMIN SHALL poder cambiar `joinedAt` con `PATCH /players/{playerId}`; una fecha futura o anterior al nacimiento SHALL responder 400 `VALIDATION_ERROR` en `joinedAt`, y lo que no se envía SHALL NOT cambiar.

#### Scenario: [Int] Corregir la fecha de ingreso
- **WHEN** un admin envía solo `joinedAt` con una fecha de hace tres años, luego una fecha de mañana y luego una anterior al nacimiento
- **THEN** la primera responde 200 y se guarda sin cambiar el estado; las otras dos responden 400 `VALIDATION_ERROR` en `joinedAt` y nada cambia

#### Scenario: [Int] Aislamiento de la fecha de ingreso
- **WHEN** un admin de A envía `joinedAt` a un jugador de B por la ruta de A y por la de B
- **THEN** recibe 404 y el jugador de B no cambia

### Requirement: Lists carry first and last names
Each item of `GET /players` SHALL include `firstName` and `lastName`.

#### Scenario: [Int] Nombres y apellidos separados
- **WHEN** a member lists players
- **THEN** each item has `firstName` and `lastName` besides `fullName`

### Requirement: Migrant documents are accepted
El tipo de documento SHALL aceptar `CC`, `TI`, `RC`, `CE`, `PA`, `PPT`, `PEP` y `FOREIGN_ID` al registrar, vincular y corregir; otro valor SHALL responder 400 `VALIDATION_ERROR` con el campo. La regla de un documento por persona SHALL seguir por tipo y número.

#### Scenario: [Unit] Tipos de documento
- **WHEN** se valida cada uno de los 8 tipos y un valor fuera de la lista
- **THEN** los 8 son válidos y el otro falla en el tipo de documento

#### Scenario: [Int] Registrar y corregir con PPT
- **WHEN** un admin registra un jugador con `PPT`, corrige a un acudiente a `FOREIGN_ID` y envía `XX`
- **THEN** los dos primeros se guardan con ese tipo y el tercero responde 400 `VALIDATION_ERROR` en el tipo de documento

### Requirement: Player profile has the player's contact
La ficha (`GET /players/{playerId}`) SHALL traer el `phone` y el `email` del jugador; para VIEWER, SHALL llegar en `null`.

#### Scenario: [Int] Contacto en la ficha
- **WHEN** un staff y un viewer piden la ficha de un jugador con celular y correo
- **THEN** el staff recibe los dos y el viewer los recibe en `null`

### Requirement: Members search guardians
`GET /guardians?search=` SHALL devolver la lista paginada de acudientes que coinciden por nombre (sin tildes ni mayúsculas, palabras en cualquier orden) o, para OWNER, ADMIN y STAFF, por número de documento, con `id`, `fullName`, `documentType`, `documentNumber`, `phone`, `playersCount`, `firstName`, `lastName` y `players` (`firstName` y `relationship` de cada jugador a cargo, del mayor al menor), ordenada por apellido, nombre e id.

#### Scenario: [Int] Buscar acudientes
- **WHEN** un staff busca «rios maria» en una academia con «María Ríos», acudiente de dos jugadores, y «Mario Pérez»
- **THEN** responde 200 con María Ríos, `playersCount` 2, el nombre y parentesco de sus dos jugadores del mayor al menor y los campos de paginación; un viewer recibe lo mismo de `players`, y ningún jugador de otra academia aparece

### Requirement: Exact document lookup is for those who register people
Con `documentType` y `documentNumber` juntos, OWNER, ADMIN y STAFF SHALL recibir ese acudiente o una lista vacía; VIEWER SHALL recibir 403 `INSUFFICIENT_ROLE`; enviar solo uno de los dos SHALL responder 400 `VALIDATION_ERROR`.

#### Scenario: [Int] Buscar por documento exacto
- **WHEN** un staff busca `CC` 1010 (registrado) y `CC` 9999 (no registrado), un viewer busca `CC` 1010 y un admin envía solo `documentNumber`
- **THEN** el staff recibe el acudiente y luego una lista vacía, el viewer 403 `INSUFFICIENT_ROLE` y el admin 400 `VALIDATION_ERROR`

### Requirement: Guardian profile
`GET /guardians/{guardianId}` SHALL devolver `id`, `fullName`, `documentType`, `documentNumber`, `phone`, `email` y sus jugadores a cargo con `playerId`, `fullName`, `relationship`, `isPrimary` y `receivesNotifications`, para todos los roles.

#### Scenario: [Int] Ficha del acudiente
- **WHEN** un admin pide la ficha de un acudiente principal de un jugador y secundario sin avisos de otro
- **THEN** responde 200 con su contacto y los dos jugadores, cada uno con su parentesco, si es principal y si recibe avisos

### Requirement: Player profile shows who receives notifications
La ficha del jugador SHALL traer `receivesNotifications` en cada acudiente.

#### Scenario: [Int] Avisos en la ficha del jugador
- **WHEN** se pide la ficha de un jugador con un acudiente con avisos y otro sin avisos
- **THEN** cada acudiente trae su `receivesNotifications`

### Requirement: Viewers see no guardian contact
Para VIEWER, la búsqueda y la ficha del acudiente SHALL traer `documentType`, `documentNumber`, `phone` y `email` en `null`, y `search` SHALL NOT encontrar por documento.

#### Scenario: [Int] Acudientes para VIEWER
- **WHEN** un viewer busca por el número de documento de un acudiente, luego por su nombre, y pide su ficha
- **THEN** la primera lista sale vacía y en las otras los cuatro datos llegan en `null`

### Requirement: Guardians are isolated and deleted ones are not found
Un acudiente borrado, de otra academia, o una persona que no es acudiente SHALL responder 404 `RESOURCE_NOT_FOUND`, y la búsqueda SHALL NOT incluirlo.

#### Scenario: [Int] Aislamiento de acudientes
- **WHEN** un admin de A busca el nombre y el documento de un acudiente de B y pide su ficha por la ruta de A y por la de B, y pide un acudiente borrado de A y un jugador de A como acudiente
- **THEN** la búsqueda sale vacía y cada ficha responde 404

#### Scenario: [Int] Búsqueda de acudientes sin sesión
- **WHEN** se busca o se pide una ficha de acudiente sin token
- **THEN** responde 401 `UNAUTHENTICATED`

### Requirement: Owners and admins set the player's positions
Con `PATCH /players/{playerId}`, OWNER y ADMIN SHALL guardar `primaryPosition` y `otherPositions` (`GOALKEEPER`, `DEFENDER`, `MIDFIELDER`, `FORWARD`) reemplazando las anteriores; `primaryPosition` en `null` con `otherPositions` vacío SHALL quitarlas todas. Las dos SHALL enviarse juntas.

#### Scenario: [Int] Guardar y reemplazar posiciones
- **WHEN** un admin envía principal `MIDFIELDER` y otras `[FORWARD]`, luego principal `DEFENDER` sin otras, y luego principal `null` con otras vacías
- **THEN** cada respuesta es 200 y quedan, en orden, volante con delantero, solo defensa, y ninguna posición

### Requirement: Positions are validated
Una posición repetida, la principal también entre las otras, otras posiciones sin principal, un valor fuera de la lista o enviar solo una de las dos SHALL responder 400 `VALIDATION_ERROR` en el campo, y nada SHALL cambiar.

#### Scenario: [Unit] Reglas de las posiciones
- **WHEN** se valida una repetida, la principal entre las otras, otras sin principal, un valor fuera de la lista y solo `otherPositions`
- **THEN** cada caso es inválido en su campo

#### Scenario: [Int] Posiciones inválidas
- **WHEN** un owner envía esos casos por la API a un jugador con posiciones
- **THEN** responde 400 `VALIDATION_ERROR` y las posiciones siguen iguales

### Requirement: Owners and admins set the dominant foot
`dominantFoot` (`RIGHT`, `LEFT` o `BOTH`) SHALL guardarse cuando se envía; otro valor SHALL responder 400 `VALIDATION_ERROR`; lo que no se envía SHALL NOT cambiar.

#### Scenario: [Int] Pie dominante
- **WHEN** un admin envía `LEFT`, luego solo posiciones y luego `HAND`
- **THEN** el pie queda `LEFT` después de las dos primeras y la tercera responde 400

### Requirement: Player profile has positions and foot
La ficha SHALL traer `dominantFoot`, `primaryPosition` y `otherPositions` (en el orden de la lista) para todos los roles.

#### Scenario: [Int] Posiciones en la ficha
- **WHEN** un viewer pide la ficha de un jugador volante, también delantero y defensa, zurdo
- **THEN** recibe `primaryPosition` `MIDFIELDER`, `otherPositions` `[DEFENDER, FORWARD]` y `dominantFoot` `LEFT`

### Requirement: Only owners and admins change positions and foot
STAFF y VIEWER SHALL recibir 403 `INSUFFICIENT_ROLE`; un jugador de otra academia SHALL responder 404; en los dos casos nada SHALL cambiar.

#### Scenario: [Int] Sin permiso y otra academia
- **WHEN** un staff y un viewer envían posiciones y pie, y un admin de A los envía a un jugador de B por la ruta de A y por la de B
- **THEN** los primeros reciben 403, el admin recibe 404 y ningún jugador cambia

### Requirement: Owners and admins record the gender
`PATCH /people/{personId}` SHALL aceptar `gender` (`FEMALE`, `MALE` o `UNDISCLOSED`) y guardarlo; otro valor SHALL responder 400 `VALIDATION_ERROR` sin nombrar el campo; si no se envía, SHALL NOT cambiar.

#### Scenario: [Int] Guardar el género
- **WHEN** un admin envía `FEMALE`, luego solo el apellido y luego `OTHER`
- **THEN** el género queda `FEMALE` después de las dos primeras y la tercera responde 400 `VALIDATION_ERROR`

### Requirement: Owners and admins record the league card
`PATCH /players/{playerId}` SHALL aceptar `leagueCardNumber` de 1 a 20 letras o números sin espacios y guardarlo en mayúsculas; mal escrito SHALL responder 400 `VALIDATION_ERROR` en `leagueCardNumber`. Es opcional y SHALL poder repetirse entre jugadores.

#### Scenario: [Int] Guardar el carné
- **WHEN** un owner envía `ab123` a dos jugadores, luego `AB 12` y uno de 21 caracteres
- **THEN** los dos quedan con `AB123` y los otros responden 400 en `leagueCardNumber`

### Requirement: Player profile has gender and league card
La ficha SHALL traer `gender` y `leagueCardNumber`; para VIEWER, los dos SHALL llegar en `null`.

#### Scenario: [Int] Género y carné en la ficha
- **WHEN** un staff y un viewer piden la ficha de una jugadora con género y carné
- **THEN** el staff recibe los dos y el viewer los recibe en `null`

### Requirement: Gender and league card are isolated between academies
Enviar el género o el carné a una persona o un jugador de otra academia SHALL responder 404, y nada SHALL cambiar.

#### Scenario: [Int] Aislamiento del género y el carné
- **WHEN** un admin de A envía el género a una persona de B y el carné a un jugador de B, por la ruta de A y por la de B
- **THEN** recibe 404 y B no cambia

### Requirement: Player profile shows the data consent
La ficha (`GET /players/{playerId}`) SHALL traer `hasActiveConsent`: `true` si el jugador tiene una autorización GENERAL sin revocar en esa academia y `false` si no; para VIEWER SHALL llegar en `null`.

#### Scenario: [Int] Autorización en la ficha
- **WHEN** un staff pide la ficha de un jugador con autorización GENERAL vigente, de uno con la autorización revocada y de uno con solo HEALTH, y un viewer pide la primera
- **THEN** el staff recibe `true`, `false` y `false`, y el viewer recibe `null`

#### Scenario: [Int] La autorización de otra academia no cuenta
- **WHEN** la academia B tiene una autorización GENERAL de una persona con el mismo documento que un jugador de A, y un admin de A pide su ficha
- **THEN** recibe `hasActiveConsent: false`

### Requirement: Guardian profile has the names apart
`GET /guardians/{guardianId}` SHALL devolver además `firstName` y `lastName`, para todos los roles.

#### Scenario: [Int] Nombres y apellidos en la ficha
- **WHEN** un miembro pide la ficha de «María Gómez»
- **THEN** responde 200 con `firstName` «María» y `lastName` «Gómez», y un viewer sigue sin documento, celular ni correo

### Requirement: Registration saves every enrollment field
El registro SHALL guardar en la misma transacción los datos opcionales del jugador: género, ingreso, celular, correo, posiciones, pie dominante y carné.

#### Scenario: [Int] Registro completo y aislado
- **WHEN** STAFF registra con todos los opcionales y otro jugador sin ninguno; un miembro de otra academia intenta registrar en esta
- **THEN** responden 201 y la ficha trae lo enviado (sin ingreso, el de hoy); al ajeno 404 y nada cambia

### Requirement: Optional registration data is validated
Un opcional mal escrito, posiciones que no cumplen sus reglas o un ingreso futuro o anterior al nacimiento SHALL responder 400 `VALIDATION_ERROR` con el campo.

#### Scenario: [Unit] Formato
- **WHEN** se valida cada dato mal escrito y un ingreso futuro
- **THEN** falla su campo

#### Scenario: [Int] Ingreso antes de nacer
- **WHEN** `joinedAt` es anterior al nacimiento
- **THEN** 400 y no queda ninguna fila

### Requirement: A self guardian needs a phone
Con `SELF`, sin celular guardado ni enviado, SHALL NOT registrarse: 400 en `player.phone` si la persona es nueva, 409 `GUARDIAN_PHONE_REQUIRED` si existe.

#### Scenario: [Unit] Celular mal escrito
- **WHEN** se valida `player.phone` mal escrito
- **THEN** falla ese campo

#### Scenario: [Int] Sin celular
- **WHEN** se registra con `SELF` sin celular una persona nueva y una existente
- **THEN** 400 y 409, sin cambios

### Requirement: A registered primary guardian needs a phone
Un acudiente registrado sin celular, por id o por documento, SHALL exigirlo (409 `GUARDIAN_PHONE_REQUIRED`) y guardarlo si se envía.

#### Scenario: [Int] Completar el celular
- **WHEN** se registra sin celular y después con él, por id y por documento
- **THEN** 409 sin cambios; luego 201 y el celular queda en sus datos

### Requirement: Registration only fills empty data
De una persona existente SHALL completarse solo lo vacío.

#### Scenario: [Int] No reemplaza
- **WHEN** se registra enviando celular y género distintos de los guardados
- **THEN** los guardados no cambian

### Requirement: Staff save positions only when registering
STAFF SHALL guardar las posiciones al registrar y SHALL NOT cambiarlas ni borrarlas después.

#### Scenario: [Int] STAFF y las posiciones
- **WHEN** STAFF registra con posiciones y después intenta cambiarlas por la API y borrarlas o modificarlas por SQL como `app_api`
- **THEN** se guardan al registrar; después 403 y nada cambia

### Requirement: Players and guardians with charges are not deleted
Un jugador con cobros no anulados SHALL responder 409 PLAYER_IN_USE y un acudiente responsable de alguno 409 GUARDIAN_IN_USE. Sin ellos, el borrado SHALL cerrar la inscripción como ENDED.

#### Scenario: [Int] Con cobros
- **WHEN** se borra un jugador con cobros, y un acudiente ya desvinculado que responde por alguno
- **THEN** 409 y nada cambia

#### Scenario: [Int] Sin cobros
- **WHEN** se borra un jugador inscrito sin cobros
- **THEN** 204 y su inscripción queda ENDED con fecha de hoy

### Requirement: Players can be filtered by missing charges
`withoutCharges=true` SHALL devolver los jugadores ACTIVE sin ítems recurrentes vigentes ni cobros no anulados.

#### Scenario: [Int] Filtro
- **WHEN** hay jugadores con cobros, con cobros anulados, inscritos sin cobros, sin inscripción e inactivos
- **THEN** salen los anulados, los sin cobros y los sin inscripción activos, con total y páginas correctos

#### Scenario: [Int] Roles y aislamiento
- **WHEN** lo pide un VIEWER, y otra academia tiene jugadores sin cobros
- **THEN** 403 INSUFFICIENT_ROLE y ningún dato ajeno

### Requirement: Registration enrolls the player
El registro SHALL guardar jugador, acudiente, inscripción y cobros en una sola transacción.

#### Scenario: [Int] Registro con inscripción
- **WHEN** STAFF registra con un paquete
- **THEN** 201 con `enrollmentId` y la consulta trae sus cobros; al ajeno 404 y nada cambia

### Requirement: Registration without enrollment data still enrolls
Sin `enrollment`, SHALL quedar inscrito sin cobros, con inicio en su ingreso y día 5.

#### Scenario: [Int] Sin datos de inscripción
- **WHEN** se registra como antes
- **THEN** queda una inscripción sin cobros

### Requirement: A failed enrollment registers nobody
Un error de la inscripción SHALL NOT dejar ningún dato.

#### Scenario: [Int] Todo o nada
- **WHEN** el paquete no está disponible o un concepto o fecha es inválido
- **THEN** el error con el campo bajo `enrollment.` y ninguna fila nueva

### Requirement: Adults are found by document
OWNER, ADMIN y STAFF SHALL recibir el adulto (o sin fecha de nacimiento) con el tipo y número exactos, sea o no acudiente, y los adultos con el mismo número y otro tipo. SHALL NOT recibir menores, personas borradas ni de otra academia.

#### Scenario: [Int] Consulta por documento y roles
- **WHEN** consultan el documento de un acudiente, de un jugador adulto, de un menor, de una persona borrada y un número que un adulto tiene con otro tipo; y luego un VIEWER
- **THEN** 200 con el adulto exacto o en `otherTypes` según el caso, vacío para el menor y el borrado, y 403 INSUFFICIENT_ROLE para el VIEWER

#### Scenario: [Int] Aislamiento entre academias
- **WHEN** un staff de la academia A consulta el documento de una persona de la academia B, en A y en la ruta de B
- **THEN** en A responde 200 sin resultados y en la ruta de B responde 404

### Requirement: A minor guardian is reported on the document
El rechazo de un acudiente menor, al registrar o al vincular, SHALL indicar el campo del documento y SHALL NOT incluir datos del menor.

#### Scenario: [Int] Documento de un menor
- **WHEN** se registra un jugador y se vincula un acudiente con el documento de un menor
- **THEN** 400 «El acudiente debe ser mayor de edad.» en `guardian.documentNumber` y `documentNumber`, sin cambios

### Requirement: Linking completes a missing phone
Al vincular por documento a una persona guardada sin celular, el celular enviado SHALL guardarse; uno ya guardado SHALL NOT reemplazarse.

#### Scenario: [Int] Adulto sin celular
- **WHEN** se vincula con un celular a un adulto sin celular que aún no es acudiente
- **THEN** 201, queda vinculado y su celular guardado

### Requirement: Enrolling rejects another guardian's phone
Inscribir SHALL responder 409 `GUARDIAN_PHONE_ALREADY_EXISTS` en `guardian.phone` (`player.phone` con `SELF`) cuando quien queda como acudiente usa el celular de otro acudiente, sin decir de quién es, y SHALL NOT registrar nada.

#### Scenario: [Int] Inscribir con el celular de otro acudiente
- **WHEN** un staff inscribe un jugador con un acudiente nuevo, y a un adulto como su propio acudiente, con el celular de otro acudiente
- **THEN** las dos responden 409 `GUARDIAN_PHONE_ALREADY_EXISTS` en su campo y no queda ninguna fila

### Requirement: Linking rejects another guardian's phone
Agregar como acudiente a alguien que aún no lo es SHALL responder 409 `GUARDIAN_PHONE_ALREADY_EXISTS` en `phone` si su celular, enviado o guardado, es de otro acudiente, y nada SHALL cambiar.

#### Scenario: [Int] Vincular con el celular de otro acudiente
- **WHEN** se agrega un acudiente nuevo con el celular de otro, y un jugador adulto cuyo celular guardado es de otro
- **THEN** las dos responden 409 en `phone` y no se crea acudiente ni vínculo

### Requirement: A guardian's phone change is unique
Cambiar el celular de un acudiente por el de otro SHALL responder 409 `GUARDIAN_PHONE_ALREADY_EXISTS` en `phone`. Una corrección que no cambia el celular SHALL guardarse aunque ya esté repetido.

#### Scenario: [Int] Corregir el celular
- **WHEN** un admin cambia el celular de un acudiente por el de otro, y luego corrige el nombre de uno que ya lo tenía repetido
- **THEN** el primero responde 409 sin cambios y el segundo 200

### Requirement: Players may share a phone
Un jugador que no es acudiente SHALL poder tener el celular de un acudiente o de otro jugador.

#### Scenario: [Int] Jugadores con celular repetido
- **WHEN** se inscriben dos hermanos con la misma acudiente y el celular de ella, y se corrige el celular de un jugador por el de un acudiente
- **THEN** las tres operaciones terminan bien

### Requirement: Concurrent guardians do not share a phone
Dos registros simultáneos de acudientes distintos con el mismo celular SHALL terminar en un 201 y un 409 `GUARDIAN_PHONE_ALREADY_EXISTS`, nunca en 500.

#### Scenario: [Int] Dos registros a la vez
- **WHEN** se lanzan a la vez, 20 veces seguidas, dos registros con acudientes distintos y el mismo celular
- **THEN** cada vez uno responde 201, el otro 409, y queda un solo acudiente con ese número

### Requirement: Phone uniqueness is per academy
El celular de un acudiente de otra academia, o de un acudiente borrado, SHALL poder usarse.

#### Scenario: [Int] Otra academia y acudiente borrado
- **WHEN** la academia A registra un acudiente con el celular de uno de B, y con el de uno borrado de A
- **THEN** las dos responden 201 y B no cambia

### Requirement: A new guardian needs a phone
Al agregar un acudiente nuevo, el celular efectivo (guardado o enviado) SHALL ser obligatorio, reciba avisos o no; sin él SHALL responder 400 `VALIDATION_ERROR` en `phone`. El validador SHALL comprobar el formato cuando se envíe; el handler SHALL resolver la obligatoriedad dentro de la transacción.

#### Scenario: [Int] Acudiente nuevo sin celular
- **WHEN** un staff agrega una persona nueva sin celular, una existente con celular guardado y `phone: null`, y una existente sin celular
- **THEN** la persona con celular guardado se vincula sin reenviarlo; las otras dos responden 400 `VALIDATION_ERROR` en `phone` sin crear nada

### Requirement: A saved guardian without a phone cannot be linked
Vincular a un acudiente registrado sin celular, o activarle los avisos, SHALL responder 409 `GUARDIAN_PHONE_REQUIRED` y nada SHALL cambiar.

#### Scenario: [Int] Acudiente guardado sin celular
- **WHEN** un acudiente sin celular se vincula a otro jugador sin avisos, y un admin le activa los avisos en su vínculo actual
- **THEN** las dos responden 409 `GUARDIAN_PHONE_REQUIRED` y nada cambia

#### Scenario: [Int] Aislamiento del contacto
- **WHEN** un admin de A pide la ficha de un jugador de B y activa los avisos de un vínculo de B
- **THEN** recibe 404 y B no cambia

### Requirement: Guardian phone availability is private and tenant scoped
`GET /api/v1/tenants/{tenantId}/guardians/phone-in-use` SHALL admitir `phone` y `exceptPersonId` opcional y devolver solo `{ "inUse": bool }` a OWNER, ADMIN y STAFF. SHALL contar solo otros acudientes vigentes de la academia usando `PersonQueries`; jugadores, borrados, otra academia y la persona excluida no cuentan. VIEWER SHALL recibir 403, el celular inválido 400 `VALIDATION_ERROR`, y un recurso de B consultado con acceso solo a A SHALL responder 404.

#### Scenario: [Int] Consultar disponibilidad con permisos y aislamiento (criterio 11)
- **WHEN** owner, admin y staff consultan un celular de otro acudiente y después uno de jugador, borrado, otra academia o de `exceptPersonId`; VIEWER y una petición inválida hacen la misma consulta
- **THEN** solo el otro acudiente vigente responde `inUse: true`, no se revelan identidades, VIEWER recibe 403, el celular inválido 400 y A no obtiene información de B

### Requirement: Document lookup returns only the phone ending
`GET /people/by-document` SHALL devolver `phoneEnding` con los últimos cuatro dígitos, o `null` sin celular, en `exact` y `otherTypes`; SHALL NOT devolver la propiedad `phone` ni el número completo.

#### Scenario: [Int] Minimizar el celular por documento (criterio 12)
- **WHEN** se busca un documento con coincidencia exacta y personas bajo otros tipos, con celular y sin él
- **THEN** cada resultado contiene únicamente `phoneEnding` con cuatro dígitos o `null`, sin `phone` ni celulares completos

### Requirement: A guardian who paid is not deleted
Un acudiente que hizo algún pago SHALL recibir 409 `GUARDIAN_IN_USE` al borrarlo, aunque ya no esté vinculado a jugadores.

#### Scenario: [Int] Acudiente con pagos
- **WHEN** se borra un acudiente sin vínculos que hizo un pago
- **THEN** 409 `GUARDIAN_IN_USE` y nada cambia

### Requirement: Player document availability uses live academy players
La consulta SHALL contar solo jugadores vigentes de la academia con el mismo tipo y número normalizado, excluyendo `exceptPlayerId`, acudientes que no juegan y borrados (criterio 1).

#### Scenario: [Int] Disponibilidad exacta de jugadores
- **WHEN** OWNER, ADMIN y STAFF consultan un documento con distintas combinaciones de roles, borrado y exclusión
- **THEN** solo otro jugador vigente con el tipo y número consultados devuelve `{ inUse: true, otherType: null }`

### Requirement: Player documents under another type are advisory
Sin coincidencia exacta, la consulta SHALL devolver un tipo distinto presente o `null` si nadie tiene el número (criterio 2).

#### Scenario: [Int] Otro tipo y número libre
- **WHEN** se consulta TI con un número registrado como RC, con varios tipos y después uno libre
- **THEN** devuelve `inUse: false` y respectivamente un tipo existente o `null`

### Requirement: Player document checks disclose no personal data
La consulta SHALL devolver solo `inUse` y `otherType`, permitir OWNER, ADMIN y STAFF, rechazar VIEWER con 403 y tipo o número inválidos con 400 `VALIDATION_ERROR` (criterio 3).

#### Scenario: [Int] Privacidad, validación y aislamiento del documento
- **WHEN** se consulta con VIEWER, datos inválidos y el token de A buscando jugadores de B
- **THEN** no hay datos personales, VIEWER recibe 403, los inválidos 400 y A no ve B; acceder a la ruta de B responde 404

### Requirement: Duplicate player registrations use a player specific message
Inscribir un jugador existente SHALL conservar 409 `DOCUMENT_ALREADY_EXISTS` y decir «Existe un jugador con ese documento.»; corregir una persona conserva su mensaje (criterio 4).

#### Scenario: [Int] Inscripción repetida
- **WHEN** se inscribe con el documento de un jugador existente
- **THEN** responde 409 `DOCUMENT_ALREADY_EXISTS` con «Existe un jugador con ese documento.»

### Requirement: Player balance comes from charges
El `balance` de `GET /players/{playerId}` SHALL salir de los cobros del jugador (`{ pending, pendingCount, overdue, overdueCount }`) y SHALL venir vacío para VIEWER.

#### Scenario: [Int] Saldo real
- **WHEN** se abre la ficha de un jugador con cobros pendientes, como ADMIN y como VIEWER
- **THEN** ADMIN recibe los valores reales y VIEWER recibe `balance` vacío

### Requirement: Simultaneous position changes keep one complete set
Los cambios a la vez de las posiciones de un jugador SHALL responder 200 y SHALL dejar exactamente las posiciones de uno de ellos (HU-00.13, criterio 2).

#### Scenario: [Int] Posiciones a la vez
- **WHEN** 10 peticiones cambian a la vez las posiciones del mismo jugador con valores distintos
- **THEN** todas responden 200 y quedan las posiciones de una sola, con un solo principal

### Requirement: A player with payments is not deleted
Un jugador que hizo algún pago, o con algún pago aplicado a sus cobros, SHALL responder 409 `PLAYER_IN_USE` al borrarlo, aunque los pagos estén revertidos y los cobros anulados (HU-02.11, criterio 15).

#### Scenario: [Int] Jugador con pagos revertidos
- **WHEN** se revierte el pago y se quitan los cobros de un jugador que es su propio acudiente y de otro cuyo pago hizo su acudiente, y se borra a cada uno
- **THEN** los dos responden 409 `PLAYER_IN_USE`, y siguen el jugador, sus vínculos y su inscripción

### Requirement: A corrected birth date is not after the joined date
Corregir la fecha de nacimiento de un jugador con una posterior a su fecha de ingreso SHALL responder 400 `VALIDATION_ERROR` en `birthDate` sin cambios (HU-02.10, criterio 11).

#### Scenario: [Int] Nacimiento posterior al ingreso
- **WHEN** se corrige el nacimiento de un jugador con el día siguiente a su ingreso, y luego con el mismo día del ingreso
- **THEN** la primera responde 400 con el campo `birthDate` y nada cambia; la segunda responde 200

### Requirement: The players summary counts active players
`GET /players/summary` SHALL dar cuántos jugadores activos hay (`active`), cuántos de ellos ingresaron en el mes en curso de la academia (`joinedThisMonth`), cuántos tienen al menos un cobro vencido (`overdue`) y cuántos no (`upToDate`), también si no tienen cobros.

#### Scenario: [Int] Al día, vencidos y nuevos
- **WHEN** hay 4 activos (uno con dos cobros vencidos, uno con un cobro que vence hoy, uno con su cobro vencido anulado y uno sin cobros que ingresó hoy) y un inactivo con un cobro vencido
- **THEN** `active` es 4, `overdue` 1, `upToDate` 3, y el inactivo no cuenta en ninguno

#### Scenario: [Int] Ingreso de otro mes
- **WHEN** un activo ingresó el último día del mes pasado y otro el primer día de este mes
- **THEN** `joinedThisMonth` cuenta solo al segundo

### Requirement: Viewers do not learn who owes
Para VIEWER, `upToDate` y `overdue` SHALL ser `null`, nunca 0.

#### Scenario: [Int] VIEWER
- **WHEN** un VIEWER y un STAFF piden el resumen de una academia con un jugador vencido
- **THEN** los dos ven `active` y `joinedThisMonth`; STAFF ve `overdue` 1 y VIEWER recibe `null` en los otros dos

### Requirement: The players summary is isolated by academy
El resumen SHALL contar solo a los jugadores de la academia de la ruta y responder 404 a quien no es miembro.

#### Scenario: [Int] Aislamiento del resumen
- **WHEN** un miembro de A pide el resumen de A y el de B, y B tiene jugadores vencidos
- **THEN** el de A no los cuenta y el de B responde 404
