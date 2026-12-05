## 1. Pruebas primero

- [ ] 1.1 `[Int]` Vista previa, con y sin cuenta, sin cambios
- [ ] 1.2 `[Int]` Token vencido, revocado, usado y desconocido; academia suspendida (vista previa y unirse, sin llamar al puerto)
- [ ] 1.3 `[Int]` Unirse con el correo de la invitación; la invitación sigue sin aceptar
- [ ] 1.4 `[Int]` Cuenta que ya existe → 409
- [ ] 1.5 `[Int]` Contraseña corta, nombre vacío y celular sin formato → 400
- [ ] 1.6 `[Int]` Perfil al aceptar; un perfil existente no cambia
- [ ] 1.7 `[Int]` Aislamiento: solo datos de A, nada cambia en B, permisos de la función, sin token ni hash
- [ ] 1.8 `[Arq]` Clave secreta solo en el adaptador de cuentas
- [ ] 1.9 `[E2E]` Registro público cerrado
- [ ] 1.10 `[E2E]` Unirse, entrar y 409 al repetir

## 2. Código

- [ ] 2.1 `preview_invitation`, perfil en `accept_invitation`, permisos y migración; pasan las pruebas de base de 1.6 y 1.7, y siguen pasando las de HU-01.04
- [ ] 2.2 Puerto `IUserAccounts` y adaptador `SupabaseUserAccounts` con `SupabaseAuth:SecretKey`; pasa 1.8
- [ ] 2.3 Slices `PreviewInvitation` y `JoinWithInvitation`, validador y `RawSqlRules`; pasan 1.1 a 1.7 y las pruebas `[Arq]`
- [ ] 2.4 `supabase/config.toml`: registro cerrado y contraseña mínima de 8

## 3. Cierre

- [ ] 3.1 Revisión propia de los 8 puntos de aislamiento (punto 8 actualizado por el ADR 0033), anotada en el PR, y pedir revisión al Product Owner
- [ ] 3.2 E2E con Supabase local y la clave secreta en User Secrets; después se apaga
- [ ] 3.3 Regenerar `apps/api/openapi/v1.json`; pasa su prueba
- [ ] 3.4 Aplicar los impactos en `docs/` y en `.claude/agents/tenant-isolation-reviewer.md`
- [ ] 3.5 Marcar HU-01.12 como Hecha; nota en `iterations.md`
- [ ] 3.6 `openspec validate --strict`, build, formato y todas las pruebas en verde

## Workflow follow-up

- Archivar el cambio como último commit del PR; en la historia, `Cambio:` pasa a `Spec:`.
