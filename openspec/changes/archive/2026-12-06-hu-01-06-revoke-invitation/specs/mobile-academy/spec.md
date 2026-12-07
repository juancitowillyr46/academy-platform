## ADDED Requirements

### Requirement: Owners and admins revoke an invitation from its action sheet
Al tocar una invitación pendiente en «Miembros», el owner o admin SHALL ver su hoja de acciones con «Cancelar invitación», que pide confirmación («El enlace dejará de servir»), actualiza la lista y muestra el aviso «Invitación cancelada». La invitación del dueño(a) SHALL no tener acciones.

#### Scenario: [M] Cancelar desde el celular
- **WHEN** un owner o admin toca una invitación pendiente, elige «Cancelar invitación» y confirma
- **THEN** la invitación sale de la lista y se ve «Invitación cancelada»; la fila de la invitación del dueño(a) no muestra «›» ni abre la hoja
