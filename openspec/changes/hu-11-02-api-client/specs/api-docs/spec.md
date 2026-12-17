## ADDED Requirements

### Requirement: The contract declares enum values and route parameters
`v1.json` SHALL declarar los valores de todos los enumerados y todos los parámetros de ruta de cada operación, sin cambiar lo que viaja por la red; el móvil SHALL seguir compilando con los tipos regenerados.

#### Scenario: [V] Contrato completo
- **WHEN** se regeneran `v1.json` y los tipos de `packages/api-client`
- **THEN** ningún enumerado queda vacío, cada `{param}` de cada ruta está declarado y el móvil pasa typecheck y pruebas
