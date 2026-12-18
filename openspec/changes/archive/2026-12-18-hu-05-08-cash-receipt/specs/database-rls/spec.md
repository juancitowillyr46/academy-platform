## ADDED Requirements

### Requirement: Receipt issuer data is readable by money handlers only
La función `receipt_issuer` SHALL devolver a OWNER, ADMIN y STAFF de la academia de la sesión, si tiene datos legales, solo el nombre visible, la razón social, el tipo y número de identificación con su dígito, la dirección, el municipio, el teléfono, el correo y el pie de recibo; a VIEWER o sin academia SHALL devolver nada.

#### Scenario: [Int] Emisor del recibo
- **WHEN** como `app_api` un STAFF, un VIEWER y una sesión de otra academia llaman la función
- **THEN** el STAFF recibe una fila con esos datos de su academia y los otros no reciben filas; `tenant_legal_profiles` sigue sin filas para STAFF
