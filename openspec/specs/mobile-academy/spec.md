# mobile-academy Specification

## Purpose

Pantallas del móvil para que el owner y el admin vean y gestionen su academia: la pestaña Academia, los datos legales, los miembros y las invitaciones.

## Requirements

### Requirement: The Academia tab shows the academy and the user's role
La pestaña «Academia» SHALL mostrar las iniciales, el nombre de la academia y, debajo, el rol, sin «Tu rol:»; OWNER y ADMIN SHALL ver el bloque «Tu academia» con los datos legales y los miembros (activos e invitaciones pendientes); todos SHALL ver «Tu cuenta» (cambiar de academia y salir). Las opciones de cada bloque SHALL ir en una lista blanca con líneas divisorias. Los roles SHALL mostrarse sin género en toda la app.

#### Scenario: [M] Pestaña Academia según el rol
- **WHEN** un owner, admin, staff o viewer abre la pestaña Academia
- **THEN** el owner y el admin ven «Tu academia» con sus conteos y «Tu cuenta», el staff y el viewer solo su rol y «Tu cuenta», y el rol dice «Administrador(a) principal», «Administrador(a)», «Staff» o «Solo consulta»

### Requirement: The owner edits the legal data
El owner SHALL completar y guardar los datos legales con «Guardar cambios»; el admin SHALL verlos sin poder cambiarlos.

#### Scenario: [M] Guardar los datos legales
- **WHEN** un owner llena el formulario (documento en una línea, régimen y municipio de una lista, teléfono opcional con «+57» y bandera) y toca «Guardar cambios»
- **THEN** quedan guardados y se ve el aviso «Datos legales guardados»; una academia sin datos abre el formulario vacío y un admin ve los datos sin poder cambiarlos

### Requirement: Owners and admins see members and pending invitations
La pantalla «Miembros» SHALL listar los miembros (iniciales, rol y «Deshabilitada» si aplica) y las invitaciones pendientes (rol y vencimiento); las filas SHALL no tener botones y SHALL mostrar «›» solo si tienen acciones.

#### Scenario: [M] Lista de miembros e invitaciones
- **WHEN** un owner o admin abre Miembros
- **THEN** ve los miembros y las invitaciones pendientes con «vence el 11/12/2026», y «›» solo en las filas con acciones

### Requirement: The owner disables or reactivates a member from the action sheet
Al tocar a otro miembro, el owner SHALL ver la hoja de acciones con «Deshabilitar a <nombre>», con confirmación y su consecuencia, o «Reactivar a <nombre>», sin confirmación. Su propia fila y, para un admin, las filas de miembros SHALL no tener acciones.

#### Scenario: [M] Deshabilitar y reactivar
- **WHEN** un owner deshabilita a un miembro y confirma, o lo reactiva
- **THEN** la lista se actualiza y se ve el aviso «Se deshabilitó a <nombre>» o «Se reactivó a <nombre>»; si es el último owner ve el mensaje de `LAST_OWNER`

### Requirement: Owners and admins invite a member
Invitar SHALL pedir el correo y el rol, elegido en tarjetas explicadas en palabras, y enviar con «Enviar invitación».

#### Scenario: [M] Invitar
- **WHEN** un owner o admin invita con un correo y un rol
- **THEN** el mensaje dice «Invitación enviada» y la invitación aparece en las pendientes

### Requirement: The screens follow the design system
Las pantallas SHALL seguir 6.5 en modo claro y oscuro, con estados de carga, vacío y error. Cada acción que cambia algo SHALL mostrar un aviso corto; las notas informativas que no van debajo de un campo SHALL llevar el ícono de información, y los textos SHALL hablarle al usuario de tú.

#### Scenario: [M] Claro, oscuro y estados
- **WHEN** se abren las pantallas en claro y oscuro, sin datos, cargando o con error
- **THEN** se ven según 6.5 con su estado, sus avisos y sus notas con ícono

### Requirement: Every academy uses the default blue until white label
La app y la página web de la invitación (HU-01.13) SHALL usar el azul `#1D4ED8` para toda academia, aunque tenga otro color guardado, hasta HU-08.01.

#### Scenario: [M] Academia con color verde guardado
- **WHEN** se abre la app o la página de invitación de una academia con `primary_color` verde
- **THEN** todo se ve en azul `#1D4ED8`

### Requirement: The invitation page phone has a fixed +57 with the flag
El celular de la página web de la invitación SHALL llevar fijo «+57» con la bandera, como en la app; se escribe solo el número y SHALL enviarse como `+57` seguido de los dígitos. Sigue siendo opcional. La página SHALL nombrar los roles igual que la app.

#### Scenario: [M] Unirse con celular
- **WHEN** alguien escribe «300 123 4567» y se une
- **THEN** su celular queda como `+573001234567`; si lo deja vacío, se une sin celular

### Requirement: The municipality list finds municipalities and gives their DANE code
La lista DIVIPOLA en `packages/domain` SHALL encontrar municipios por nombre o departamento sin importar tildes ni mayúsculas, y cada resultado SHALL dar su código de 5 dígitos.

#### Scenario: [Unit] Buscar un municipio
- **WHEN** se busca «pereira», «BOGOTA» o «risaralda»
- **THEN** aparecen Pereira (66001), Bogotá, D.C. (11001) y los municipios de Risaralda, y todo código tiene 5 dígitos

### Requirement: The owner renames the academy from the phone
La pantalla «Datos de la academia» (boceto 19) SHALL dejar al owner cambiar el nombre con «Guardar cambios», con la ayuda «Así aparece tu academia para tu equipo y los acudientes.», y SHALL mostrar sin título la zona horaria, la moneda y la dirección web con la nota «Estos datos los configura la plataforma.» y el ícono de información; un admin SHALL verla sin poder cambiar nada.

#### Scenario: [M] Cambiar el nombre en el celular
- **WHEN** un owner cambia el nombre y toca «Guardar cambios», y cuando un admin abre la pantalla
- **THEN** se ve el aviso «Nombre guardado», el nombre nuevo se ve en la pestaña Academia, y el admin ve los datos sin campos editables

### Requirement: Owners and admins revoke an invitation from its action sheet
Al tocar una invitación pendiente en «Miembros», el owner o admin SHALL ver su hoja de acciones con «Cancelar invitación», que pide confirmación («El enlace dejará de servir»), actualiza la lista y muestra el aviso «Invitación cancelada». La invitación del dueño(a) SHALL no tener acciones.

#### Scenario: [M] Cancelar desde el celular
- **WHEN** un owner o admin toca una invitación pendiente, elige «Cancelar invitación» y confirma
- **THEN** la invitación sale de la lista y se ve «Invitación cancelada»; la fila de la invitación del dueño(a) no muestra «›» ni abre la hoja

### Requirement: Empty invitation list
La sección de invitaciones pendientes sin elementos SHALL mostrar el bloque vacío con ícono y «No hay invitaciones pendientes».

#### Scenario: [M] Sin invitaciones
- **WHEN** un owner abre Miembros sin invitaciones pendientes
- **THEN** ve el bloque con su ícono y el mensaje
