Historia: docs/backlog/epic-01-academies-members/hu-01-07-manage-legal-profile.md

## Why

HU-01.07 Gestionar datos legales de la academia: el owner debe registrar los datos legales de su academia, para poder emitir facturas y cumplir la protección de datos.

## What Changes

- `GET` (OWNER, ADMIN) y `PUT` (OWNER) de `/legal-profile`.
- Las políticas de `tenant_legal_profiles` pasan a: leer OWNER y ADMIN; escribir solo OWNER.
- Un trigger impide que la API escriba la versión y la fecha del contrato de transmisión.
- Fuera de alcance: pantalla del operador para registrar el contrato, lista oficial de municipios, datos de facturación (HU-06.01).

## Capabilities

### New Capabilities
- `legal-profile`: ver y guardar los datos legales de la academia.

### Modified Capabilities

Ninguna.

## Impact

- Módulo Tenancy: slices `GetLegalProfile` y `SaveLegalProfile`.
- Base: una migración (políticas y trigger) y los dígitos de verificación del seed. Sin cambios de tablas.
- Pruebas existentes de RLS y auditoría de `tenant_legal_profiles`: se ajustan solo si contradicen las reglas nuevas.
- Docs: `data-model.md` 5.4, `security.md` 4.4, `open-questions.md`.
- Contrato: `apps/api/openapi/v1.json` gana dos operaciones.
