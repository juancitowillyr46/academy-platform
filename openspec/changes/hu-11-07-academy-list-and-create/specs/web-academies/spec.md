## Purpose

Las academias en el panel del operador: verlas, buscarlas, crearlas con la invitación a su dueño y reenviarla.

## ADDED Requirements

### Requirement: The operator sees the academies
«Academias» SHALL ser la del boceto W2: búsqueda por nombre, filtro por estado, páginas, y los avisos de lista vacía, sin resultados y error con «Reintentar».

#### Scenario: [M] Lista y sus estados
- **WHEN** se abre la lista, se busca, se filtra, se busca algo que no existe y se abre con la API apagada
- **THEN** se ve como W2 y cada caso muestra su aviso de W5

### Requirement: Creating an academy sends the owner invitation
Con el formulario de W3 válido, la web SHALL crear la academia y, si quedó una invitación, enviarla; el aviso SHALL decir si se envió o si el dueño ya puede entrar en la app.

#### Scenario: [Unit] Dueño nuevo y dueño con cuenta
- **WHEN** se crea una academia cuya respuesta trae `ownerInvitationId`, y otra que trae `ownerMemberId`
- **THEN** la primera envía la invitación y avisa que se envió; la segunda no envía nada y avisa que ya puede entrar

### Requirement: A failed email does not recreate the academy
Si la academia se creó y el correo falló, la web SHALL decirlo, SHALL NOT crearla de nuevo y la invitación SHALL poder reenviarse con «Reenviar».

#### Scenario: [Unit] El correo falla
- **WHEN** la creación responde 201 y el envío 503 `EMAIL_NOT_SENT`
- **THEN** se cierra el diálogo, se avisa, se recarga la lista y hubo una sola petición de creación

### Requirement: The form is blocked while sending and keeps what was typed
Mientras se envía, los botones SHALL quedar bloqueados; una dirección web repetida y los errores de validación SHALL mostrarse en su campo sin perder lo escrito.

#### Scenario: [Unit] Bloqueo, repetida y validación
- **WHEN** se envía y la API responde 409 `SLUG_TAKEN` o 400 `VALIDATION_ERROR`
- **THEN** durante el envío no se puede enviar otra vez; después el mensaje sale en su campo y los valores siguen

### Requirement: Resend is offered only for pending or expired invitations
«Reenviar» SHALL aparecer solo con la invitación pendiente o vencida de una academia activa, y SHALL confirmar el envío.

#### Scenario: [M] Reenviar
- **WHEN** se mira la lista y se toca «Reenviar»
- **THEN** solo lo tienen esas filas y aparece la confirmación del envío
