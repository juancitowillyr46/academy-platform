# Spec Delta

## MODIFIED Requirements

### Requirement: Buscar jugadores
Buscar SHALL listar los jugadores que coinciden por nombre o documento, con su edad, su acudiente principal y su estado, sin aviso de autorización en las filas; por defecto solo activos, con los filtros «Todos» y «Sin autorización» (este último no para VIEWER). El campo SHALL ocupar todo el ancho, sin «Cancelar»; el teclado SHALL cerrarse al deslizar la lista, al tocar fuera o con «Buscar», y una «×» SHALL borrar el texto. La lista SHALL cargar más al bajar.

#### Scenario: [M] Buscar y cargar más
- **WHEN** escribe parte de un nombre, desliza la lista, cambia a «Todos» y baja hasta el final de una lista de más de 20
- **THEN** el teclado se cierra, ve los que coinciden con su edad, acudiente y estado, y la lista carga la página siguiente

#### Scenario: [M] Filtro sin autorización
- **WHEN** un owner toca «Ver» en el aviso del inicio, y un viewer abre Buscar
- **THEN** el owner ve Buscar con «Sin autorización» elegido; el viewer no ve ese filtro

### Requirement: Ficha del jugador
La ficha SHALL seguir la pantalla 5: iniciales, nombre, estado y edad; «Datos personales» (documento y nacimiento) y «Datos del jugador» («En la academia desde») en dos columnas, y sus acudientes, cada sección con su ícono, con llamar y escribir por WhatsApp si tienen celular. Un dato sin valor SHALL decir «Sin registrar» en gris. Lo pendiente por pagar SHALL NOT mostrarse hasta EP-05.

#### Scenario: [M] Ficha con acudientes
- **WHEN** toca un jugador con dos acudientes con celular
- **THEN** ve las dos secciones y los acudientes, el principal primero, y llamar y WhatsApp abren el teléfono y WhatsApp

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
Para OWNER y ADMIN, «Editar» en «Datos personales» SHALL abrir «Datos personales de <nombre>» con nombres, apellidos, documento y fecha de nacimiento llenos con los datos actuales; «Guardar cambios» SHALL enviar solo lo que cambió en una llamada y volver a la ficha con «Datos guardados».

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

## ADDED Requirements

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
