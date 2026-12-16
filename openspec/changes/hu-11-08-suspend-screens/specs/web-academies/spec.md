## ADDED Requirements

### Requirement: Suspending asks for a reason and confirmation
Al confirmar «Suspender» con un motivo, la web SHALL suspender la academia y la lista SHALL mostrar el estado nuevo; sin motivo SHALL no dejar confirmar.

#### Scenario: [Unit] Con y sin motivo
- **WHEN** se abre el diálogo de una academia activa, primero sin motivo (o solo espacios) y luego con uno
- **THEN** el botón está deshabilitado hasta que hay motivo; al confirmar se envía y la lista se recarga

### Requirement: Reactivating asks for confirmation
Al confirmar «Reactivar» en una academia suspendida, la web SHALL reactivarla y actualizar la lista.

#### Scenario: [Unit] Reactivar
- **WHEN** se confirma «Reactivar»
- **THEN** se envía y la lista se recarga

### Requirement: A status that already changed is reported
Ante un 409, la web SHALL avisar y recargar la lista.

#### Scenario: [Unit] Otro operador llegó antes
- **WHEN** la API responde `TENANT_ALREADY_SUSPENDED` o `TENANT_NOT_SUSPENDED`
- **THEN** se cierra el diálogo, se muestra el mensaje y se recarga la lista

### Requirement: The dialogs follow W4 and W5
Los diálogos SHALL ser los de los bocetos W4 y W5.

#### Scenario: [M] Diálogos
- **WHEN** se abren «Suspender» y «Reactivar»
- **THEN** se ven como W4 y W5
