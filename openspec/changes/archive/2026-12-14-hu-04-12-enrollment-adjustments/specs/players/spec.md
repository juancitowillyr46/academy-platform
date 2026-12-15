# Spec Delta

## MODIFIED Requirements

### Requirement: Existing people are reused
Una persona con el mismo tipo y número de documento, o un `existingGuardianId`, SHALL reutilizarse sin reemplazar sus datos. Solo lo vacío SHALL completarse: al registrar, como en HU-02.23; al vincular, el celular de quien aún no es acudiente.

#### Scenario: [Int] Reutilizar
- **WHEN** se registran dos hermanos con el mismo acudiente, por documento y por id, y después el acudiente como jugador
- **THEN** hay una sola fila del acudiente, con sus datos iguales y su fecha de nacimiento completada

## ADDED Requirements

### Requirement: Adults are found by document
OWNER, ADMIN y STAFF SHALL recibir el adulto (o sin fecha de nacimiento) con el tipo y número exactos, sea o no acudiente, y los adultos con el mismo número y otro tipo. SHALL NOT recibir menores, personas borradas ni de otra academia.

#### Scenario: [Int] Consulta por documento y roles
- **WHEN** consultan el documento de un acudiente, de un jugador adulto, de un menor, de una persona borrada y un número que un adulto tiene con otro tipo; y luego un VIEWER
- **THEN** 200 con el adulto exacto o en `otherTypes` según el caso, vacío para el menor y el borrado, y 403 INSUFFICIENT_ROLE para el VIEWER

#### Scenario: [Int] Aislamiento entre academias
- **WHEN** un staff de la academia A consulta el documento de una persona de la academia B, en A y en la ruta de B
- **THEN** en A responde 200 sin resultados y en la ruta de B responde 404

### Requirement: A minor guardian is reported on the document
El rechazo de un acudiente menor, al registrar o al vincular, SHALL indicar el campo del documento y SHALL NOT incluir datos del menor.

#### Scenario: [Int] Documento de un menor
- **WHEN** se registra un jugador y se vincula un acudiente con el documento de un menor
- **THEN** 400 «El acudiente debe ser mayor de edad.» en `guardian.documentNumber` y `documentNumber`, sin cambios

### Requirement: Linking completes a missing phone
Al vincular por documento a una persona guardada sin celular, el celular enviado SHALL guardarse; uno ya guardado SHALL NOT reemplazarse.

#### Scenario: [Int] Adulto sin celular
- **WHEN** se vincula con un celular a un adulto sin celular que aún no es acudiente
- **THEN** 201, queda vinculado y su celular guardado
