## ADDED Requirements

### Requirement: Inscribir en dos pasos
Desde "Inscribir", OWNER, ADMIN y STAFF SHALL ver el paso del jugador y el del acudiente, parentesco y autorización; VIEWER SHALL NOT ver el botón. Los datos opcionales del jugador SHALL abrirse con «Agregar contacto» y «Agregar datos deportivos», cada uno bajo su título.

#### Scenario: [M] Recorrido
- **WHEN** cada rol abre el inicio y STAFF avanza los pasos
- **THEN** VIEWER no ve el botón; STAFF ve los campos de los bocetos 11 y 12

### Requirement: Inscripción completa
Al inscribir SHALL registrarse el jugador con su acudiente y, si se dio, la autorización GENERAL.

#### Scenario: [M] Con autorización
- **WHEN** se inscribe con "Firmó en papel"
- **THEN** abre la ficha con "Jugador inscrito" y la autorización en "Sí"

### Requirement: Autorización pendiente
Con "Aún no" SHALL NOT enviarse la autorización.

#### Scenario: [Unit] Aún no
- **WHEN** se arma el envío con "Aún no"
- **THEN** no hay petición de autorización

### Requirement: Autorización fallida
Si la autorización falla después del registro, SHALL avisarse en la ficha sin registrar dos veces.

#### Scenario: [M] Falla la segunda llamada
- **WHEN** el registro responde 201 y la autorización falla
- **THEN** la ficha dice "Jugador inscrito, pero no se guardó la autorización. Regístrala aquí"

### Requirement: Errores en su paso
Un error de campo SHALL volver a su paso sin perder lo escrito.

#### Scenario: [M] Error del paso 1
- **WHEN** la API responde error en un dato del jugador
- **THEN** se ve el paso 1 con el mensaje en el campo

### Requirement: Acudiente ya registrado al inscribir
SHALL mostrarse sus datos y exigir el celular si le falta.

#### Scenario: [M] Sin celular
- **WHEN** se escribe el documento de un acudiente sin celular
- **THEN** aparecen sus datos y el celular obligatorio

### Requirement: Jugador adulto
Con 18 años o más SHALL preguntarse quién responde; "El mismo jugador" pide solo su celular y la autorización, y la autorización la da siempre el jugador.

#### Scenario: [Unit] Quién autoriza
- **WHEN** se arma el envío de un adulto, solo y con acudiente
- **THEN** autoriza el jugador en los dos, y solo se envía `SELF` sin acudiente

#### Scenario: [M] Pantalla del adulto
- **WHEN** la fecha da 18 años o más
- **THEN** se ven los campos de los bocetos 12d y 12e

### Requirement: Forma de los pasos
Las pantallas SHALL seguir 6.5: "Paso 1 de 2", un botón principal y sin barra inferior.

#### Scenario: [M] Volver
- **WHEN** se vuelve del paso 2 al 1
- **THEN** lo escrito sigue

### Requirement: Respuesta perdida
Un reintento tras perder la respuesta SHALL NOT duplicar.

#### Scenario: [M] Reintento
- **WHEN** se reintenta un registro que ya se guardó
- **THEN** sale "Ya hay un jugador con ese documento"

### Requirement: Botón deshabilitado hasta completar
"Continuar" e "Inscribir" SHALL estar deshabilitados mientras falte un obligatorio, haya un campo mal escrito o se esté buscando el acudiente, y el campo mal escrito SHALL mostrar su mensaje al salir.

#### Scenario: [M] Paso incompleto
- **WHEN** falta un obligatorio o un documento está mal escrito, también el celular del principal
- **THEN** el botón no responde y el campo mal escrito dice cómo corregirlo
