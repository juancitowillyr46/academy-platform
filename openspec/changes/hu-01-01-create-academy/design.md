## Context

La base rechaza el alta directa y el historial, porque el administrador no es miembro. `app_api` no lee `auth.users`. Se comprobó en una base temporal con un prototipo.

## Goals / Non-Goals

**Goals:** alta en una sola transacción, comprobada en la API y en la base.

**Non-Goals:** dar al administrador acceso a academias; enviar correos.

## Contrato

`POST /api/v1/platform/tenants` (Bearer)
- Petición: `{ name, slug?, businessType, ownerEmail }`. `name` de 1 a 100 caracteres; `slug` hasta 40; `ownerEmail` con formato de correo, se guarda en minúsculas.
- 201 + `Location: /api/v1/platform/tenants/{id}`: `{ id, name, slug, businessType, status, ownerMemberId, ownerInvitationId }`; uno de los dos últimos es `null`. Todavía no hay `GET` para esa ruta.
- 400 `VALIDATION_ERROR` · 401 `UNAUTHENTICATED` · 403 `INSUFFICIENT_ROLE` · 409 `SLUG_TAKEN`.
- El permiso se comprueba antes de validar los datos.

## Decisions

- **Dos funciones `security definer` con `search_path = ''`:** `create_platform_tenant` comprueba `auth.uid()` en `platform_admins` y llama a `create_tenant`. `app_api` solo ejecuta la primera; la segunda queda para HU-01.08. Alternativa descartada: políticas que dejen insertar al administrador (darían más acceso).
- **Usuario:** sale de `auth.uid()`, nunca de un parámetro. El rol OWNER va fijo en la función.
- **Correo:** solo cuenta `email_confirmed_at`, no `confirmed_at` (que también puede reflejar el teléfono). Si el correo coincide con más de una cuenta confirmada, se trata como sin cuenta.
- **Slug en uso:** `on conflict (slug) do nothing` y resultado `SLUG_TAKEN`, sin escribir nada más. Sin slug enviado, el handler prueba el siguiente sufijo; cada intento es atómico.
- **Comprobación en la API:** `platform_admins` tiene RLS y una política de lectura de la propia fila. `app_api` pierde `insert` y `update` en esa tabla, también en `roles/app_api.sql`. Platform define una política de autorización y expone su nombre en `Platform.Contracts`, porque Tenancy no puede usar su interior. Una política se evalúa antes de leer el cuerpo; un filtro de endpoint, después.
- **Token:** la API genera 32 bytes aleatorios y envía solo su SHA-256. El valor se descarta: HU-01.03 emite otro.
- **Auditoría:** la función escribe las dos filas con el formato del interceptor. Las columnas `created_by` y `updated_by` son el administrador.
- **Invitaciones:** el `check` admite OWNER; las políticas de insert y update exigen `role <> 'OWNER'`, también en `using`. La de delete también.
- **Reservados:** en configuración, validados al arrancar.
- **Pruebas:** la imagen no tiene `email_confirmed_at`; el fixture la agrega. Solo cambia la base de pruebas. El fixture también carga el modelo de Platform.

## Archivos

- `Modules/Tenancy/Features/CreateTenant/*`, `SlugGenerator` en `Domain/`, `TenancyEnums.cs`, `TenancyModule.cs`.
- `Modules/Platform/Persistence/PlatformAdmin.cs`, `Platform.Contracts/PlatformPolicies.cs`, `Authorization/PlatformAdminHandler.cs` y `PlatformModule.cs`.
- `database/functions/create_tenant.sql`, `create_platform_tenant.sql`, `database/policies/platform_admins.sql`, `tenant_invitations.sql`, `database/roles/app_api.sql`, seed.
- `RawSqlRules.cs`: agrega solo el handler, por ruta completa.

## Migration Plan

Una migración `AddPlatformAdminsAndCreateTenant`: tabla, `check`, funciones y políticas. `Down` quita las funciones, la tabla y las políticas nuevas; falla si ya hay invitaciones OWNER, para no borrar datos. Después se ejecuta `roles/app_api.sql`.

## Risks / Trade-offs

- [Un error en la función permite crear academias] → doble comprobación, permisos mínimos y pruebas por SQL.
- [La función escribe historial fuera del interceptor] → excepción única y documentada.
- [Una invitación OWNER no puede aceptarse todavía] → HU-01.03 y HU-01.04.
- [Supabase cambia `auth.users`] → E2E con Supabase local.
