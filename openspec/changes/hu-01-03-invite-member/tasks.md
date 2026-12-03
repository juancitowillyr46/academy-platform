## 1. Pruebas primero

- [ ] 1.1 `[Unit]` Rol OWNER rechazado por la validación
- [ ] 1.2 `[Int]` Invitar a un STAFF: 201, vencimiento, correo, hash e historial (correo falso en las pruebas)
- [ ] 1.3 `[Int]` STAFF y VIEWER reciben 403
- [ ] 1.4 `[Int]` Miembro activo y deshabilitado: 409
- [ ] 1.5 `[Int]` Renovación, simultáneas e invitación OWNER intacta
- [ ] 1.6 `[Int]` Fallo de envío: 503 sin cambios
- [ ] 1.7 `[Int]` Lista de pendientes
- [ ] 1.8 `[Int]` Aislamiento entre academias y permisos de la función
- [ ] 1.9 `[E2E]` Entrega en Mailpit

## 2. Código

- [ ] 2.1 Índice, función, permisos y migración; pasan las pruebas de base de 1.8
- [ ] 2.2 `IEmailSender`, `Providers.Email`, configuración, `supabase/config.toml` y reglas `[Arq]`; pasa 1.9
- [ ] 2.3 `RequireTenantRole`; pasa 1.3 con los slices
- [ ] 2.4 Slice `InviteMember` y `RawSqlRules`; pasan 1.1, 1.2 y 1.4 a 1.6
- [ ] 2.5 Slice `ListInvitations`; pasan 1.7 y 1.8

## 3. Cierre

- [ ] 3.1 Revisión propia de los 8 puntos de aislamiento, anotada en el PR
- [ ] 3.2 Prueba manual y E2E con Supabase local; después se apaga
- [ ] 3.3 Regenerar `apps/api/openapi/v1.json`; pasa su prueba
- [ ] 3.4 Aplicar los impactos en `docs/` y `apps/api/CLAUDE.md`
- [ ] 3.5 Marcar HU-01.03 como Hecha; nota en `iterations.md`
- [ ] 3.6 `openspec validate --strict`, build, formato y todas las pruebas en verde

## Workflow follow-up

- Archivar el cambio como último commit del PR; en la historia, `Cambio:` pasa a `Spec:`.
