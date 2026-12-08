# Spec Delta

## ADDED Requirements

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
