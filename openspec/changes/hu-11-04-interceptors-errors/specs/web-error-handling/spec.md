## Purpose

Envío de la sesión a la API y tratamiento de sus errores en la web, desde un solo sitio y sin mostrar detalles internos.

## ADDED Requirements

### Requirement: The token goes only to the API
Con sesión, el token SHALL enviarse solo en las llamadas a `/api` del mismo origen.

#### Scenario: [Unit] API y otro destino
- **WHEN** hay sesión y se llama a `/api/v1/...` y a una dirección de otro origen
- **THEN** solo la primera lleva `Authorization`

### Requirement: Problem Details reach the screen in Spanish
Ante un Problem Details, la pantalla SHALL recibir su `code`, sus errores por campo y su `traceId`, con el mensaje del catálogo de `packages/domain`.

#### Scenario: [Unit] Error con campos
- **WHEN** la API responde un Problem Details con `code` y `errors`
- **THEN** la pantalla recibe `code`, el primer mensaje de cada campo, `traceId` y el mensaje del catálogo

### Requirement: Other failures show a generic message
Una respuesta que no es Problem Details o la falta de conexión SHALL mostrar un mensaje genérico sin detalles internos.

#### Scenario: [Unit] HTML de error o sin conexión
- **WHEN** llega un 502 con HTML, o la petición no sale
- **THEN** el mensaje es el genérico y no contiene el cuerpo, la dirección ni el texto técnico

### Requirement: A 401 ends the session
Ante un 401 de la API, la web SHALL cerrar la sesión y volver a la pantalla de entrada.

#### Scenario: [Unit] Sesión rechazada
- **WHEN** una llamada a `/api` responde 401
- **THEN** se cierra la sesión y se navega a `/entrar`
