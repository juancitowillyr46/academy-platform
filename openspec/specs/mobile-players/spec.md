# mobile-players Specification

## Purpose

Las pantallas del móvil para atender a una familia en la cancha: el inicio de la academia, buscar jugadores y ver su ficha con sus acudientes, con las acciones que permite el rol.

## Requirements

### Requirement: Inicio de la academia
El inicio SHALL mostrar los jugadores activos y los nuevos del mes, sin aviso de autorización, y el botón «Buscar jugador»; a quien maneja dinero SHALL mostrarle también cuántos están al día y cuántos tienen pagos vencidos. Nada pendiente de otras historias SHALL mostrarse.

#### Scenario: [M] Inicio con jugadores sin autorización
- **WHEN** un owner abre el inicio de una academia con jugadores sin autorización
- **THEN** ve el número de activos y el botón «Buscar jugador», sin aviso

#### Scenario: [M] Inicio por rol
- **WHEN** abren el inicio un STAFF y un VIEWER
- **THEN** STAFF ve los cuatro datos de jugadores (boceto 3b) y VIEWER solo activos y nuevos (boceto 3c), los dos sin el recaudo

### Requirement: Buscar jugadores
Buscar SHALL listar los jugadores que coinciden por nombre o documento, con las filas de «Fila de jugador»; por defecto solo activos, con los filtros «Todos» y «Sin autorización» (este último no para VIEWER). El campo SHALL ocupar todo el ancho, sin «Cancelar»; el teclado SHALL cerrarse al deslizar la lista, al tocar fuera o con «Buscar», y una «×» SHALL borrar el texto. La lista SHALL cargar más al bajar.

#### Scenario: [M] Buscar y cargar más
- **WHEN** escribe parte de un nombre, desliza la lista, cambia a «Todos» y baja hasta el final de una lista de más de 20
- **THEN** el teclado se cierra, ve los que coinciden con su edad y año, la etiqueta solo en los no activos, y la lista carga la página siguiente

#### Scenario: [M] Filtro sin autorización
- **WHEN** un owner toca «Sin autorización», y un viewer abre Buscar
- **THEN** el owner ve solo los activos sin autorización; el viewer no ve ese filtro

### Requirement: Ficha del jugador
La ficha SHALL seguir la pantalla 5: iniciales, nombre, estado y edad; «Acudientes» primero (el principal arriba) y después «Datos personales» y «Datos del jugador», con títulos sin ícono y los datos en una columna, la etiqueta del documento con el nombre de su tipo; «Sin registrar» para un dato vacío; y llamar, WhatsApp y correo como botones de 34 con 44 de toque.

#### Scenario: [M] Ficha con acudientes
- **WHEN** toca un jugador con dos acudientes con celular
- **THEN** ve las dos secciones y los acudientes, el principal primero, y llamar y WhatsApp abren el teléfono y WhatsApp; la fecha de nacimiento dice «12-ABR-2016» y las demás, DD/MM/AAAA; los datos van en una columna bajo los acudientes

### Requirement: Acciones de la ficha
Para OWNER y ADMIN, tocar un acudiente SHALL abrir sus acciones (hacerlo principal si no lo es, quitarlo), cada sección de datos SHALL tener «Editar» y «Más» SHALL ofrecer solo borrar al jugador; quitar y borrar SHALL pedir confirmación y decir su consecuencia.

#### Scenario: [M] Hacer principal, quitar y borrar
- **WHEN** un admin toca un acudiente y lo hace principal, toca al que ya no es principal y lo quita, y desde «Más» borra a un jugador registrado por error
- **THEN** cada acción pide lo que corresponde, la ficha se actualiza y, al borrar, vuelve a Buscar sin el jugador

### Requirement: Acciones según el rol
STAFF y VIEWER SHALL NOT ver las acciones que no pueden hacer, tampoco «Editar»; VIEWER SHALL NOT ver documentos, celulares, el filtro ni el aviso de autorización.

#### Scenario: [M] Staff y viewer
- **WHEN** entra un staff y luego un viewer a la misma ficha
- **THEN** ninguno ve «Más» ni «Editar»; el viewer no ve documento, celulares, llamar, WhatsApp ni avisos de autorización

### Requirement: Errores de la API en las pantallas
Ante un error de la API, la pantalla SHALL mostrar el mensaje en español de `packages/domain` y la ficha SHALL NOT cambiar.

#### Scenario: [M] Borrar un jugador con autorización vigente
- **WHEN** intenta borrar un jugador con autorización vigente
- **THEN** ve «Este jugador tiene autorizaciones vigentes.» y la ficha sigue igual

### Requirement: Sistema de diseño en las pantallas
Las pantallas SHALL seguir 6.5 en claro y oscuro, con estados de carga, vacío («No hay jugadores con ese nombre») y error con «Reintentar».

#### Scenario: [M] Claro, oscuro y estados
- **WHEN** las recorre en modo claro y oscuro, busca un nombre que no existe y repite sin conexión
- **THEN** usan los tokens de 6.5, muestran el vacío con ese texto y el error con «Reintentar»

### Requirement: Editar los datos del jugador
Para OWNER y ADMIN, «Editar» en «Datos personales» SHALL abrir «Datos personales de <nombre>» con nombres, apellidos, documento y fecha de nacimiento (mostrada como DD/MM/AAAA), el documento sin puntos y el celular como «300 5550101», llenos con los datos actuales; «Guardar cambios» SHALL enviar solo lo que cambió en una llamada y volver a la ficha con «Datos guardados».

#### Scenario: [M] Editar nombre y fecha
- **WHEN** un admin toca «Editar» en «Datos personales», cambia el apellido, elige otra fecha de nacimiento y guarda
- **THEN** vuelve a la ficha con los datos nuevos, la edad recalculada y el mensaje «Datos guardados»

### Requirement: Cambiar el estado del jugador
Para OWNER y ADMIN, «Editar» en «Datos del jugador» SHALL abrir «Datos de jugador de <nombre>» con «En la academia desde» y el estado; «Guardar cambios» SHALL enviar lo que cambió en una llamada y volver a la ficha con «Datos guardados».

#### Scenario: [M] Cambiar a inactivo
- **WHEN** un owner cambia «En la academia desde» y pone «Inactivo», y guarda
- **THEN** la ficha muestra la fecha nueva e «Inactivo», y el jugador ya no aparece en Buscar con «Activos»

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
Los formularios SHALL seguir 6.5: un campo por línea, teclado numérico en documento y celular, fechas en el calendario, listas de opciones en la hoja compartida, «×» para cancelar, botón principal abajo con el verbo de la acción y sin barra inferior.

#### Scenario: [M] Formularios en claro y oscuro
- **WHEN** abre los formularios de jugadores en modo claro y oscuro
- **THEN** usan los tokens de 6.5, los teclados indicados, el calendario, la hoja de opciones, la «×» y el botón abajo, sin barra inferior

### Requirement: Iniciales en la lista de jugadores
Cada jugador de Buscar SHALL mostrar a la izquierda un círculo con las iniciales de su primer nombre y su primer apellido.

#### Scenario: [M] Ver la lista de jugadores
- **WHEN** busca «Ríos» y aparece «Ríos, Sofía»
- **THEN** su fila muestra el círculo con «SR», y su ficha las mismas iniciales

### Requirement: Títulos de sección sin ícono
En toda la app, los títulos de sección SHALL mostrar solo su texto, con su acción o su conteo.

#### Scenario: [M] Revisar las secciones
- **WHEN** abre Buscar, Academia y Miembros
- **THEN** ningún título de sección tiene ícono

### Requirement: Fila de jugador
La fila de un jugador SHALL decir su edad y año de nacimiento, sin acudiente ni aviso de autorización, y SHALL mostrar la etiqueta de estado solo si no está activo.

#### Scenario: [M] Filas con y sin etiqueta
- **WHEN** busca con «Todos» y hay un jugador activo y otro inactivo nacidos en 2015
- **THEN** los dos dicen «11 años (2015)» y solo el inactivo lleva etiqueta

### Requirement: Formato de documento y celular
El documento numérico SHALL llevar puntos de miles solo donde se consulta; pasaporte, documento de otro país y números con letras SHALL NOT llevarlos. El celular colombiano SHALL mostrarse como «300 5550101».

#### Scenario: [M] Ficha y edición
- **WHEN** abre la ficha de un jugador con TI 1098765432 y celular +573005550101 y luego lo edita
- **THEN** la ficha dice «TI 1.098.765.432» y «300 5550101»; el campo dice «1098765432» y «300 5550101»

### Requirement: Listas de opciones en una hoja
En todos los formularios de la app, cada lista de opciones SHALL ser un campo de una línea que abre la misma hoja (boceto 11b): título del campo, una fila por opción con su detalle y marca en la elegida, cerrándose al elegir; con más de 10 opciones SHALL traer un buscador arriba. Las pastillas SHALL quedar solo para la autorización de datos.

#### Scenario: [M] Tipo de documento y municipio
- **WHEN** elige el tipo de documento en editar datos personales y el municipio en «Datos legales»
- **THEN** las dos listas abren la misma hoja; la de municipios trae buscador y la de documentos no

### Requirement: Campos obligatorios marcados
En todos los formularios de la app, incluido «Datos legales», los obligatorios SHALL llevar « *» con la nota «Completa los datos marcados con *.» bajo el título, y ninguna etiqueta SHALL decir «(opcional)»; un opcional con valor SHALL validarse igual que uno obligatorio.

#### Scenario: [M] Obligatorios y opcionales
- **WHEN** abre agregar acudiente y «Datos legales», y escribe un correo mal formado en un campo opcional
- **THEN** ve « *» en los obligatorios, la nota bajo el título, ningún «(opcional)», y el correo muestra su error

### Requirement: Notas seguidas bajo un ícono
Varias notas informativas seguidas SHALL mostrarse como párrafos bajo un solo ícono.

#### Scenario: [M] Notas de datos del jugador
- **WHEN** abre «Datos de jugador de <nombre>»
- **THEN** las notas sobre el estado y la camiseta aparecen como párrafos bajo un ícono

### Requirement: Celular colombiano y WhatsApp
Todo campo de celular o teléfono SHALL mostrar la bandera de Colombia, plana, y «+57» fijos, con el número agrupado como «300 5550101» y guardado como `+57` y los dígitos; el botón de escribir a un acudiente SHALL llevar el ícono de WhatsApp.

#### Scenario: Celular y WhatsApp [M]
- **WHEN** alguien llena un celular y mira los contactos de un acudiente
- **THEN** ve la bandera y «+57» en el campo y el ícono de WhatsApp en el botón de escribir

### Requirement: Buscar por apellido
«Buscar» SHALL mostrar jugadores y acudientes como «Apellidos, Nombres», en orden de apellido, con un encabezado por la inicial solo si la lista tiene dos o más iniciales distintas; las fichas SHALL seguir con «Nombres Apellidos».

#### Scenario: Lista agrupada por apellido [M]
- **WHEN** alguien abre «Buscar»
- **THEN** ve las filas como «Apellidos, Nombres», agrupadas bajo la inicial; si todas empiezan igual, sin encabezado

### Requirement: Estados vacíos
Una lista o sección sin elementos SHALL mostrar un bloque con ícono y mensaje, con botón solo si hay algo útil que hacer y no está ya a la vista.

#### Scenario: [M] Listas y secciones sin elementos
- **WHEN** busca un texto sin coincidencias, filtra «Sin autorización» sin pendientes, abre una academia sin jugadores y la ficha de un jugador sin acudientes
- **THEN** cada una muestra su bloque con su mensaje, y la búsqueda sin coincidencias ofrece «Borrar búsqueda»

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

### Requirement: Posiciones y pie dominante
«Datos del jugador» de la ficha SHALL mostrar «Posición» (la principal) y «Pie dominante» («Sin registrar» si no hay). En el boceto 8b, OWNER y ADMIN SHALL editarlos con «Posición principal», «También juega de» (varias, se cierra con «Listo», sin la principal) y «Pie dominante» («Derecho», «Izquierdo», «Ambos»), con las etiquetas Arquero, Defensa, Volante y Delantero.

#### Scenario: [M] Registrar posiciones y pie
- **WHEN** un admin abre el boceto 8b, elige «Volante», marca «Delantero» y «Defensa» en «También juega de», toca «Listo», elige «Izquierdo» y guarda
- **THEN** la ficha muestra «Volante» y «Izquierdo» con «Datos guardados», y al volver al boceto 8b siguen marcados

### Requirement: Género y carné de la liga
«Datos personales» de la ficha SHALL mostrar «Género» y «Datos del jugador» SHALL mostrar «Carné de la liga» («Sin registrar» si no hay); se editan en el boceto 8 (lista «Femenino», «Masculino», «Prefiere no decir») y en el boceto 8b. Un VIEWER SHALL NOT verlos.

#### Scenario: [M] Registrar género y carné
- **WHEN** un admin elige «Femenino» en el boceto 8 y escribe el carné en el boceto 8b, y luego entra un viewer
- **THEN** la ficha muestra «Femenino» y el carné en mayúsculas; el viewer no ve las dos filas

### Requirement: Autorización de datos en la ficha
«Datos del jugador» SHALL mostrar «Autorización de datos: Sí» o «No», en texto normal, sin aviso rojo; un VIEWER SHALL NOT ver la fila.

#### Scenario: [M] Ver la autorización
- **WHEN** un staff abre la ficha de un jugador sin autorización y luego entra un viewer
- **THEN** el staff ve «No» con el ícono para registrarla; el viewer no ve la fila

### Requirement: Registrar la autorización desde la ficha
Con «No», para OWNER, ADMIN y STAFF, el ícono SHALL abrir la hoja «Autorización de datos de <nombre>» (boceto 5b) con «Quién la da» (sus acudientes, el principal elegido) y «Cómo la dio» («Firmó en papel» o «Por WhatsApp»); «Registrar autorización» SHALL guardarla con propósito GENERAL y la ficha SHALL mostrar «Sí» con el aviso «Autorización registrada».

#### Scenario: [M] Registrar por WhatsApp
- **WHEN** un staff toca el ícono, deja al principal, elige «Por WhatsApp» y toca «Registrar autorización»
- **THEN** la hoja se cierra, la ficha muestra «Sí» y aparece «Autorización registrada»

### Requirement: Error al registrar la autorización
Ante un error al registrar, la hoja SHALL mostrar el mensaje en español y dejar reintentar; la ficha SHALL NOT cambiar.

#### Scenario: [M] Sin conexión
- **WHEN** registra sin conexión y luego con conexión
- **THEN** primero ve el mensaje en la hoja con la ficha en «No», y luego se registra

### Requirement: Datos que envía la hoja
La hoja SHALL enviar la versión de la política fija de `packages/domain` («1.0»), el canal `PAPER` o `WHATSAPP` según la opción, el jugador y el acudiente elegido.

#### Scenario: [Unit] Cuerpo de la autorización
- **WHEN** se arma la petición con el segundo acudiente y «Firmó en papel»
- **THEN** lleva `subjectPersonId` del jugador, `grantedByPersonId` del segundo acudiente, `purpose` `GENERAL`, `policyVersion` «1.0» y `channel` `PAPER`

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

### Requirement: Inscribir en dos pasos
Desde "Inscribir", OWNER, ADMIN y STAFF SHALL ver el paso del jugador y el del acudiente, parentesco y autorización; VIEWER SHALL NOT ver el botón. Los datos opcionales del jugador SHALL abrirse con «Agregar contacto» y «Agregar datos deportivos», cada uno bajo su título.

#### Scenario: [M] Recorrido
- **WHEN** cada rol abre el inicio y STAFF avanza los pasos
- **THEN** VIEWER no ve el botón; STAFF ve los campos de los bocetos 11 y 12

### Requirement: Inscripción completa
Al inscribir SHALL registrarse el jugador con su acudiente y, si se dio, la autorización GENERAL.

#### Scenario: [M] Con autorización
- **WHEN** se inscribe con "Firmó en papel"
- **THEN** abre la ficha con "Jugador inscrito" y la autorización en "Sí"

### Requirement: Autorización pendiente
Con "Aún no" SHALL NOT enviarse la autorización.

#### Scenario: [Unit] Aún no
- **WHEN** se arma el envío con "Aún no"
- **THEN** no hay petición de autorización

### Requirement: Autorización fallida
Si la autorización falla después del registro, SHALL avisarse en la ficha sin registrar dos veces.

#### Scenario: [M] Falla la segunda llamada
- **WHEN** el registro responde 201 y la autorización falla
- **THEN** la ficha dice "Jugador inscrito, pero no se guardó la autorización. Regístrala aquí"

### Requirement: Errores en su paso
Un error de campo SHALL volver a su paso sin perder lo escrito.

#### Scenario: [M] Error del paso 1
- **WHEN** la API responde error en un dato del jugador
- **THEN** se ve el paso 1 con el mensaje en el campo

### Requirement: Acudiente ya registrado al inscribir
SHALL mostrarse sus datos y exigir el celular si le falta.

#### Scenario: [M] Sin celular
- **WHEN** se escribe el documento de un acudiente sin celular
- **THEN** aparecen sus datos y el celular obligatorio

### Requirement: Jugador adulto
Con 18 años o más SHALL preguntarse quién responde; "El mismo jugador" pide solo su celular y la autorización, y la autorización la da siempre el jugador.

#### Scenario: [Unit] Quién autoriza
- **WHEN** se arma el envío de un adulto, solo y con acudiente
- **THEN** autoriza el jugador en los dos, y solo se envía `SELF` sin acudiente

#### Scenario: [M] Pantalla del adulto
- **WHEN** la fecha da 18 años o más
- **THEN** se ven los campos de los bocetos 12d y 12e

### Requirement: Forma de los pasos
Las pantallas SHALL seguir 6.5: "Paso 1 de 2", un botón principal y sin barra inferior.

#### Scenario: [M] Volver
- **WHEN** se vuelve del paso 2 al 1
- **THEN** lo escrito sigue

### Requirement: Respuesta perdida
Un reintento tras perder la respuesta SHALL NOT duplicar.

#### Scenario: [M] Reintento
- **WHEN** se reintenta un registro que ya se guardó
- **THEN** sale "Ya hay un jugador con ese documento"

### Requirement: Botón deshabilitado hasta completar
"Continuar" e "Inscribir" SHALL estar deshabilitados mientras falte un obligatorio, haya un campo mal escrito o se esté buscando el acudiente, y el campo mal escrito SHALL mostrar su mensaje al salir.

#### Scenario: [M] Paso incompleto
- **WHEN** falta un obligatorio o un documento está mal escrito, también el celular del principal
- **THEN** el botón no responde y el campo mal escrito dice cómo corregirlo

### Requirement: Enrollment section in the player file
La ficha SHALL mostrar «Inscripción» como una tarjeta con «Inscrito desde {fecha}» y el paquete, «N conceptos» o «Sin cobros asignados», sin saldo ni pagos.

#### Scenario: [M] Con y sin cobros
- **WHEN** abro la ficha de un inscrito con paquete, la de uno por conceptos y la de uno sin cobros
- **THEN** las tres tarjetas tienen el mismo tamaño y solo la última ofrece «Asignar cobros»

### Requirement: An active player without enrollment can be enrolled
Un jugador activo sin inscripción SHALL poder inscribirse desde su ficha.

#### Scenario: [M] Sin inscripción
- **WHEN** abro su ficha y toco «Asignar cobros»
- **THEN** al guardar queda inscrito con sus cobros

### Requirement: Assigning charges shows what will be charged
«Asignar cobros» SHALL mostrar lo que se cobra al inicio, el total y lo que sigue cada mes.

#### Scenario: [Unit] Resumen
- **WHEN** se calcula con un paquete con promoción y con conceptos sueltos
- **THEN** líneas, total y meses siguientes coinciden con las reglas de HU-04.03

#### Scenario: [M] Asignar
- **WHEN** elijo, completo fecha y día y guardo
- **THEN** vuelvo a la ficha con los cobros asignados

### Requirement: Removing charges asks for a reason
«Quitar cobros» SHALL mostrar lo que se anula y exigir un motivo.

#### Scenario: [M] Quitar
- **WHEN** OWNER abre «Quitar cobros», escribe el motivo y confirma
- **THEN** la ficha queda sin cobros; STAFF no ve la opción

### Requirement: Viewers see no enrollment
Un VIEWER SHALL NOT ver la sección «Inscripción».

#### Scenario: [M] Viewer
- **WHEN** un VIEWER abre una ficha
- **THEN** no hay sección ni se pide la inscripción

### Requirement: Filter of players without charges
Buscar SHALL filtrar los jugadores activos sin cobros.

#### Scenario: [M] Filtro
- **WHEN** toco «Sin cobros»
- **THEN** veo solo esos jugadores; un VIEWER no ve el filtro

### Requirement: Enrollment screens follow the design system
Las pantallas SHALL seguir 6.5.

#### Scenario: [M] Forma
- **WHEN** uso los formularios
- **THEN** sin barra inferior, un botón principal deshabilitado hasta completar y errores en español

### Requirement: Enrolling has a charges step
«Inscribir» SHALL tener un paso 3 para elegir paquete, conceptos o dejar los cobros para después.

#### Scenario: [Unit] Petición
- **WHEN** se arma con paquete, con conceptos y con «Definir los cobros después»
- **THEN** una sola llamada de registro con el `enrollment` correcto

#### Scenario: [M] Paso 3
- **WHEN** completo los tres pasos
- **THEN** queda inscrito y la ficha dice «Jugador inscrito»

### Requirement: Errors of the third step stay there
Un error del paso 3 SHALL verse en él sin perder lo escrito.

#### Scenario: [M] Error
- **WHEN** el paquete dejó de estar disponible
- **THEN** vuelvo al paso 3 con el mensaje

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

### Requirement: Celular siempre obligatorio para el acudiente
En «Agregar acudiente», el celular SHALL estar marcado como obligatorio siempre, y «Recibe los avisos de pago» SHALL NOT decir «Necesita el celular».

#### Scenario: [M] Acudiente sin avisos
- **WHEN** un staff apaga «Recibe los avisos de pago», deja el celular vacío y guarda
- **THEN** ve el error en el celular y no se guarda

### Requirement: Celular repetido entre acudientes
En las cuatro pantallas, tras 400 ms, el celular repetido SHALL bloquear el envío y usar la misma tarjeta ámbar con alerta que los dos avisos de documento: «Ese celular ya es de otro acudiente» y «Escribe otro número.», sin borde rojo. Con número guardado sin campo SHALL salir encima del botón al guardar. Un jugador que no es acudiente puede repetirlo (HU-02.25 criterio 7).

#### Scenario: [M] Consultar el celular antes de guardar (criterio 10)
- **WHEN** se escribe un celular válido de otro acudiente en las cuatro pantallas y pasan 400 ms sin cambios
- **THEN** aparece la tarjeta ámbar junto al campo y no se envía; con celular guardado sin campo el 409 se muestra con la misma tarjeta encima del botón

### Requirement: Text examples explain the expected input
Los campos de las cuatro pantallas SHALL mostrar los ejemplos del criterio 13: «Como en su documento», «Sin puntos ni espacios», «10 dígitos, empieza por 3», «nombre@correo.com», «Número del carné» y «dd/mm/aaaa». La tarjeta registrada SHALL decir «Celular terminado en NNNN».

#### Scenario: [M] Ejemplos y tarjeta minimizada (criterio 13)
- **WHEN** se abren las cuatro pantallas y se encuentra una persona registrada con celular terminado en 0101
- **THEN** los campos muestran sus ejemplos, las fechas usan «dd/mm/aaaa» y la tarjeta dice «Celular terminado en 0101» sin mostrar el celular completo

### Requirement: Enrollment checks the player document while typing
Inscribir SHALL consultar tras 400 ms y mostrar tarjeta ámbar con alerta: «Existe un jugador con ese documento»; coincidencia exacta bloquea Continuar con «Búscalo en lugar de inscribirlo de nuevo.»; otro tipo permite continuar con «Está registrado como RC.» (criterio 5).

#### Scenario: [M] Documento repetido al inscribir
- **WHEN** se deja de escribir el documento durante 400 ms en el paso 1
- **THEN** la tarjeta muestra coincidencia exacta bloqueante u otro tipo informativo según los bocetos 11e y 11f

### Requirement: Player editing excludes its own document
Editar datos SHALL usar el mismo aviso con `exceptPlayerId`; su documento no avisa y un acudiente que no juega solo se rechaza al guardar, debajo del campo (criterio 6).

#### Scenario: [M] Documento al editar jugador
- **WHEN** se edita el documento propio, el de otro jugador y el de un acudiente que no juega
- **THEN** el propio no avisa, el otro jugador muestra la tarjeta y el acudiente solo muestra el error de guardar bajo el campo

### Requirement: Home shows the month's collection
A owner y admin, el inicio SHALL mostrar lo recibido en el mes, lo pagado de lo que vence en el mes con su barra y porcentaje, lo vencido de meses anteriores y el recaudo de los últimos 6 meses. Sin cobros en el mes SHALL NOT salir la barra ni el porcentaje; sin deuda anterior SHALL NOT salir esa fila.

#### Scenario: [M] Recaudo del mes
- **WHEN** un admin abre el inicio con pagos y cobros en el mes y deuda anterior, y toca «Vencido de meses anteriores»
- **THEN** lo ve como el boceto 3 y se abre Cobros

#### Scenario: [M] Sin cobros en el mes ni deuda anterior
- **WHEN** nada vence en el mes y no hay deuda anterior
- **THEN** ve lo recibido y los 6 meses, sin barra, porcentaje ni fila de vencido

### Requirement: The percentage never overstates
El porcentaje SHALL redondearse hacia abajo y SHALL existir solo si algo vence en el mes.

#### Scenario: [Unit] Porcentaje
- **WHEN** se ha pagado $2.900.000 de $4.100.000, $999.000 de $1.000.000, todo, o nada vence en el mes
- **THEN** da 70, 99, 100 y ninguno

### Requirement: Home stays up to date
El inicio SHALL pedir de nuevo los datos al volver a la pestaña y después de registrar o revertir un pago, con carga hasta tenerlos y los errores con su mensaje en español.

#### Scenario: [M] Después de un pago
- **WHEN** un admin registra un pago, vuelve al inicio, y luego lo abre con la API caída
- **THEN** lo recibido ya incluye el pago y, sin API, ve el mensaje de error con «Reintentar»
