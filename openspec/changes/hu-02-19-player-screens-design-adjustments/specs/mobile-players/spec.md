# Spec Delta

## MODIFIED Requirements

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

### Requirement: Diseño de los formularios
Los formularios SHALL seguir 6.5: un campo por línea, teclado numérico en documento y celular, fechas en el calendario, listas de opciones en la hoja compartida, «×» para cancelar, botón principal abajo con el verbo de la acción y sin barra inferior.

#### Scenario: [M] Formularios en claro y oscuro
- **WHEN** abre los formularios de jugadores en modo claro y oscuro
- **THEN** usan los tokens de 6.5, los teclados indicados, el calendario, la hoja de opciones, la «×» y el botón abajo, sin barra inferior

### Requirement: Inicio de la academia
El inicio SHALL mostrar cuántos jugadores activos hay y el botón Buscar, sin aviso de autorización. La barra inferior SHALL seguir como hoy y nada pendiente de otras historias SHALL mostrarse.

#### Scenario: [M] Inicio con jugadores sin autorización
- **WHEN** un owner abre el inicio de una academia con jugadores sin autorización
- **THEN** ve el número de activos y el botón Buscar, sin aviso

## ADDED Requirements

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
En todos los formularios de la app, incluido «Datos legales», los obligatorios SHALL llevar « *» con la nota «Los campos con * son obligatorios.» bajo el título, y ninguna etiqueta SHALL decir «(opcional)»; un opcional con valor SHALL validarse igual que uno obligatorio.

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
