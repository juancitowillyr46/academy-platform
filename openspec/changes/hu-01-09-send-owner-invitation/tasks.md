## 1. Pruebas primero

- [ ] 1.1 `[Int]` Enviar y reenviar, también vencida
- [ ] 1.2 `[Int]` Sin permiso: API, función y permisos de los roles
- [ ] 1.3 `[Int]` Academia inexistente, suspendida y sin invitación pendiente
- [ ] 1.4 `[Int]` Fallo de envío sin cambios
- [ ] 1.5 `[Int]` Historial
- [ ] 1.6 `[Int]` Aislamiento del administrador y de las demás invitaciones
- [ ] 1.7 `[Int]` Envíos simultáneos

## 2. Código

- [ ] 2.1 Función, permisos y migración; pasan las pruebas de base de 1.2
- [ ] 2.2 `InvitationToken` e `InvitationEmail` en `Domain/`; siguen pasando las pruebas de HU-01.03
- [ ] 2.3 Slice `SendOwnerInvitation` y `RawSqlRules`; pasan 1.1 a 1.7 y las pruebas `[Arq]`

## 3. Cierre

- [ ] 3.1 Revisión propia de los 8 puntos de aislamiento, anotada en el PR
- [ ] 3.2 Prueba manual y E2E con Supabase local; después se apaga
- [ ] 3.3 Regenerar `apps/api/openapi/v1.json`; pasa su prueba
- [ ] 3.4 Aplicar los impactos en `docs/` y `CLAUDE.md`
- [ ] 3.5 Marcar HU-01.09 como Hecha; nota en `iterations.md`
- [ ] 3.6 `openspec validate --strict`, build, formato y todas las pruebas en verde

## Workflow follow-up

- Archivar el cambio como último commit del PR; en la historia, `Cambio:` pasa a `Spec:`.
