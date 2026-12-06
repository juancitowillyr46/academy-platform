# mobile-players Specification

## Purpose

Las pantallas del móvil para atender a una familia en la cancha: el inicio de la academia, buscar jugadores y ver su ficha con sus acudientes, con las acciones que permite el rol.

## Requirements

### Requirement: Inicio de la academia
El inicio SHALL mostrar cuántos jugadores activos hay, el aviso «N jugadores sin autorización de datos» (solo activos, solo si N > 0, nunca para VIEWER), que abre Buscar con ese filtro, y el botón Buscar. La barra inferior SHALL tener Inicio y Buscar. SHALL NOT mostrar Inscribir, Cobros, recaudo ni Academia hasta sus historias; «Cambiar de academia» y «Salir» siguen en el inicio hasta HU-01.11.

#### Scenario: [M] Inicio con jugadores sin autorización
- **WHEN** un owner abre el inicio de una academia con jugadores activos, algunos sin autorización, y toca el aviso
- **THEN** ve el número de activos y el aviso con su número, y Buscar se abre con el filtro «sin autorización»

### Requirement: Buscar jugadores
Buscar SHALL listar los jugadores que coinciden por nombre o documento, con su edad, su acudiente principal, su estado y «Falta autorización de datos» si no la tiene; por defecto solo activos, con el filtro «Todos». El teclado SHALL cerrarse al deslizar la lista, al tocar fuera o con «Buscar», y una «×» SHALL borrar el texto. La lista SHALL cargar más al bajar.

#### Scenario: [M] Buscar y cargar más
- **WHEN** escribe parte de un nombre, desliza la lista, cambia a «Todos» y baja hasta el final de una lista de más de 20
- **THEN** el teclado se cierra, ve los que coinciden con su edad, acudiente, estado y aviso, y la lista carga la página siguiente

### Requirement: Ficha del jugador
La ficha SHALL seguir la pantalla 5: iniciales, nombre, estado y edad; los datos del jugador en dos columnas y sus acudientes, cada sección con su ícono, con llamar y escribir por WhatsApp si tienen celular. Lo pendiente por pagar SHALL NOT mostrarse hasta EP-05.

#### Scenario: [M] Ficha con acudientes
- **WHEN** toca un jugador con dos acudientes con celular
- **THEN** ve sus datos y los acudientes, el principal primero, y llamar y WhatsApp abren el teléfono y WhatsApp

### Requirement: Acciones de la ficha
Para OWNER y ADMIN, tocar un acudiente SHALL abrir sus acciones (hacerlo principal si no lo es, quitarlo) y «Más» (texto) SHALL ofrecer borrar al jugador; quitar y borrar SHALL pedir confirmación y decir su consecuencia. «Editar datos» SHALL NOT aparecer hasta HU-02.16.

#### Scenario: [M] Hacer principal, quitar y borrar
- **WHEN** un admin toca un acudiente y lo hace principal, toca al que ya no es principal y lo quita, y desde «Más» borra a un jugador registrado por error
- **THEN** cada acción pide lo que corresponde, la ficha se actualiza y, al borrar, vuelve a Buscar sin el jugador

### Requirement: Acciones según el rol
STAFF y VIEWER SHALL NOT ver las acciones que no pueden hacer; VIEWER SHALL NOT ver documentos, celulares ni el aviso de autorización.

#### Scenario: [M] Staff y viewer
- **WHEN** entra un staff y luego un viewer a la misma ficha
- **THEN** ninguno ve «Más»; el viewer no ve documento, celulares, llamar, WhatsApp ni avisos de autorización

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
