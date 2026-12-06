## Purpose

Pantallas del móvil para que el owner y el admin vean y gestionen su academia: la pestaña Academia, los datos legales, los miembros y las invitaciones.

## ADDED Requirements

### Requirement: The Academia tab shows the academy and the user's role
La pestaña «Academia» SHALL mostrar las iniciales, el nombre de la academia y «Tu rol: <rol>»; OWNER y ADMIN SHALL ver el bloque «Tu academia» con los datos legales y los miembros (activos e invitaciones pendientes); todos SHALL ver «Tu cuenta» (cambiar de academia y salir). Los roles SHALL mostrarse sin género en toda la app.

#### Scenario: [M] Pestaña Academia según el rol
- **WHEN** un owner, admin, staff o viewer abre la pestaña Academia
- **THEN** el owner y el admin ven «Tu academia» con sus conteos y «Tu cuenta», el staff y el viewer solo su rol y «Tu cuenta», y el rol dice «Dueño(a)», «Administrador(a)», «Staff» o «Solo consulta»

### Requirement: The owner edits the legal data
El owner SHALL completar y guardar los datos legales con «Guardar cambios»; el admin SHALL verlos sin poder cambiarlos.

#### Scenario: [M] Guardar los datos legales
- **WHEN** un owner llena el formulario (documento en una línea, régimen y municipio de una lista, teléfono opcional con «+57» y bandera) y toca «Guardar cambios»
- **THEN** quedan guardados; una academia sin datos abre el formulario vacío y un admin ve los datos sin poder cambiarlos

### Requirement: Owners and admins see members and pending invitations
La pantalla «Miembros» SHALL listar los miembros (iniciales, rol y «Deshabilitada» si aplica) y las invitaciones pendientes (rol y vencimiento); las filas SHALL no tener botones y SHALL mostrar «›» solo si tienen acciones.

#### Scenario: [M] Lista de miembros e invitaciones
- **WHEN** un owner o admin abre Miembros
- **THEN** ve los miembros y las invitaciones pendientes con «vence el 11-DIC-2026», y «›» solo en las filas con acciones

### Requirement: The owner disables or reactivates a member from the action sheet
Al tocar a otro miembro, el owner SHALL ver la hoja de acciones con «Deshabilitar a <nombre>», con confirmación y su consecuencia, o «Reactivar a <nombre>», sin confirmación. Su propia fila y, para un admin, las filas de miembros SHALL no tener acciones.

#### Scenario: [M] Deshabilitar y reactivar
- **WHEN** un owner deshabilita a un miembro y confirma, o lo reactiva
- **THEN** la lista se actualiza; si es el último owner ve el mensaje de `LAST_OWNER`

### Requirement: Owners and admins invite a member
Invitar SHALL pedir el correo y el rol, elegido en tarjetas explicadas en palabras, y enviar con «Enviar invitación».

#### Scenario: [M] Invitar
- **WHEN** un owner o admin invita con un correo y un rol
- **THEN** el mensaje dice «Invitación enviada» y la invitación aparece en las pendientes

### Requirement: The screens follow the design system
Las pantallas SHALL seguir 6.5 en modo claro y oscuro, con estados de carga, vacío y error.

#### Scenario: [M] Claro, oscuro y estados
- **WHEN** se abren las pantallas en claro y oscuro, sin datos, cargando o con error
- **THEN** se ven según 6.5 con su estado

### Requirement: The municipality list finds municipalities and gives their DANE code
La lista DIVIPOLA en `packages/domain` SHALL encontrar municipios por nombre o departamento sin importar tildes ni mayúsculas, y cada resultado SHALL dar su código de 5 dígitos.

#### Scenario: [Unit] Buscar un municipio
- **WHEN** se busca «pereira», «BOGOTA» o «risaralda»
- **THEN** aparecen Pereira (66001), Bogotá, D.C. (11001) y los municipios de Risaralda, y todo código tiene 5 dígitos
