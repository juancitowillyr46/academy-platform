Historia: docs/backlog/epic-01-academies-members/hu-01-05-disable-or-reactivate-member.md

## Why

HU-01.05 Deshabilitar o reactivar un miembro: el owner debe poder quitar o devolver el acceso a un miembro, para controlar quién ve la academia.

## What Changes

- `GET /members` (OWNER, ADMIN) y `PATCH /members/{memberId}` (OWNER).
- Función de solo lectura con nombres y correos, y trigger que protege al último owner y la identidad de la membresía.
- La política de cambio de `tenant_members` pasa de OWNER y ADMIN a solo OWNER.
- Fuera de alcance: cambiar roles, filtrar o buscar, crear `profiles` (HU-10.03).

## Capabilities

### New Capabilities
- `members`: ver los miembros y quitar o devolver su acceso.

### Modified Capabilities
- `audit-soft-delete`: un archivo más con SQL directo permitido, que solo lee.

## Impact

- Módulo Tenancy: slices `ListMembers` y `ChangeMemberStatus`.
- Base: una migración (función, trigger y política) y `database/roles/app_api.sql`. Sin cambios de tablas.
- Pruebas existentes: la de RLS que espera un error cuando un ADMIN se asciende a OWNER pasa a esperar cero filas.
- Docs: `security.md` 4.3, `data-model.md` 5.4, `conventions.md` 6.2, `open-questions.md`.
- Contrato: `apps/api/openapi/v1.json` gana dos operaciones.
