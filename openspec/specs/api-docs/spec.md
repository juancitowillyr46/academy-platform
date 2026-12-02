# api-docs Specification

## Purpose

Documentación interactiva y contrato de la API: documento OpenAPI v1 generado desde el código con esquema Bearer y errores Problem Details, Scalar solo en Development y contrato versionado en `apps/api/openapi/v1.json`.

## Requirements

### Requirement: OpenAPI and Scalar are not exposed outside Development
`GET /openapi/v1.json` y `GET /scalar` SHALL existir solo en el entorno Development; en Production (y en cualquier otro entorno) SHALL responder 404.

#### Scenario: [Int] Production no expone la documentación
- **WHEN** se piden `/scalar` y `/openapi/v1.json` con el entorno Production
- **THEN** ambas responden 404

### Requirement: OpenAPI document declares Bearer and tenant routes
El documento OpenAPI SHALL declarar el esquema de seguridad Bearer (JWT), aplicarlo a los endpoints protegidos y mostrar `tenantId` como parámetro de ruta en las rutas de academia. Los errores documentados SHALL usar `application/problem+json`.

#### Scenario: [Int] El documento declara Bearer y tenantId
- **WHEN** se pide `/openapi/v1.json` en Development
- **THEN** `components.securitySchemes` incluye un esquema `http` `bearer`, los endpoints protegidos lo declaran en `security`, y las rutas `/api/v1/tenants/{tenantId}/...` tienen el parámetro `tenantId`

#### Scenario: [M] Scalar envía el token como Bearer
- **WHEN** en Development se pega un token en Scalar y se llama a un endpoint protegido
- **THEN** la petición lleva `Authorization: Bearer <token>` y los errores documentados usan Problem Details

### Requirement: OpenAPI contract is versioned in the repository
El build SHALL escribir el documento generado en `apps/api/openapi/v1.json`; el archivo SHALL NOT editarse a mano.

#### Scenario: [Int] El archivo versionado coincide con el documento generado
- **WHEN** se compara `apps/api/openapi/v1.json` con el documento que genera la API
- **THEN** son idénticos
