# legal-profile Specification

## Purpose

Ver y guardar los datos legales de una academia, sin que la API pueda escribir el contrato firmado (HU-01.07).

## Requirements

### Requirement: Owners save the legal profile
Un OWNER SHALL poder guardar razón social, identificación, régimen, dirección, municipio, correo y, si quiere, teléfono. Guardar otra vez SHALL reemplazar esos datos.

#### Scenario: [Int] Guardar
- **WHEN** un owner guarda y vuelve a guardar otros datos
- **THEN** ambas respuestas son 200 y la consulta muestra los últimos

### Requirement: Required fields are validated
Un dato obligatorio faltante SHALL responder 400 `VALIDATION_ERROR` con el campo y sin cambios.

#### Scenario: [Int] Dato faltante
- **WHEN** falta cada dato obligatorio
- **THEN** responde 400 con ese campo

### Requirement: The API never writes the signed agreement
Guardar SHALL NOT cambiar la versión ni la fecha del contrato de transmisión, la versión de la política de datos ni los datos de facturación. La base SHALL impedir que `app_api` escriba las dos primeras.

#### Scenario: [Int] Contrato firmado
- **WHEN** el operador registra el contrato, el owner guarda enviando otra versión y `app_api` intenta escribirla en un alta y en un cambio
- **THEN** la respuesta muestra la del operador, los demás datos siguen igual y la base rechaza ambos intentos

### Requirement: Owners and admins read the legal profile
OWNER y ADMIN SHALL ver los datos, sin los de facturación. STAFF y VIEWER SHALL recibir 403 `INSUFFICIENT_ROLE` y la base SHALL NOT mostrarles la fila.

#### Scenario: [Int] Permisos para ver
- **WHEN** cada rol consulta por la API y por SQL como `app_api`
- **THEN** OWNER y ADMIN ven los datos; STAFF y VIEWER reciben 403 y cero filas

### Requirement: Only owners save the legal profile
ADMIN, STAFF y VIEWER SHALL recibir 403 `INSUFFICIENT_ROLE` al guardar, y la base SHALL impedirlo.

#### Scenario: [Int] Permisos para guardar
- **WHEN** un ADMIN, un STAFF y un VIEWER guardan por la API y por SQL
- **THEN** responde 403 y la base no crea ni cambia filas

### Requirement: A missing legal profile is not found
Consultar una academia sin datos legales SHALL responder 404 `RESOURCE_NOT_FOUND`.

#### Scenario: [Int] Sin datos
- **WHEN** un owner consulta antes del primer guardado
- **THEN** responde 404

### Requirement: Legal profiles are isolated between academies
Nadie SHALL ver ni cambiar los datos legales de otra academia: 404.

#### Scenario: [Int] Aislamiento
- **WHEN** un owner de A consulta y guarda en B
- **THEN** responde 404 y B no cambia

### Requirement: Identification and contact formats are validated
Un NIT SHALL llevar su dígito de verificación correcto y una CC SHALL NOT llevarlo. Municipio, correo y teléfono SHALL tener un formato válido. Si no, responde 400 `VALIDATION_ERROR` con el campo.

#### Scenario: [Unit] Dígito de verificación
- **WHEN** se calcula el de NIT conocidos
- **THEN** coincide

#### Scenario: [Int] Formato inválido
- **WHEN** se guarda cada dato mal escrito
- **THEN** responde 400 con el campo

### Requirement: Legal profile changes are audited
Cada guardado SHALL quedar en `audit_logs` con su autor. Guardar lo mismo SHALL responder 200 sin agregar historial.

#### Scenario: [Int] Historial
- **WHEN** un owner crea, cambia y repite el cambio
- **THEN** hay un CREATE y un UPDATE, con su autor

### Requirement: Concurrent first saves keep one row
Dos primeros guardados a la vez SHALL responder 200 ambos y dejar una sola fila. Dos guardados a la vez SHALL NOT mezclar sus datos.

#### Scenario: [Int] Primeros guardados a la vez
- **WHEN** dos owners guardan por primera vez datos distintos a la vez
- **THEN** ambos reciben 200, hay una fila, un CREATE y un UPDATE

#### Scenario: [Int] Cambios a la vez
- **WHEN** dos owners cambian a la vez campos distintos
- **THEN** ambos reciben 200 y la fila queda completa como la envió uno de ellos
