## 1. Pruebas primero

- [x] 1.1 `[Int]` Aceptar, también como OWNER, y la academia aparece en la lista
- [x] 1.2 `[Int]` Token vencido, revocado, usado y desconocido
- [x] 1.3 `[Int]` Otro correo
- [x] 1.4 `[Int]` Conserva otras membresías
- [x] 1.5 `[Int]` Correo sin confirmar
- [x] 1.6 `[Int]` Ya es miembro, activo y deshabilitado
- [x] 1.7 `[Int]` Academia suspendida
- [x] 1.8 `[Int]` Aceptaciones simultáneas
- [x] 1.9 `[Int]` Historial
- [x] 1.10 `[Int]` Aislamiento, sin sesión y permisos de la función

## 2. Código

- [x] 2.1 Función, permisos y migración; pasan las pruebas de base de 1.10
- [x] 2.2 `InvitationToken.HashOf`; siguen pasando las pruebas de HU-01.03 y HU-01.09
- [x] 2.3 Slice `AcceptInvitation` y `RawSqlRules`; pasan 1.1 a 1.10 y las pruebas `[Arq]`

## 3. Cierre

- [x] 3.1 Revisión propia de los 8 puntos de aislamiento, anotada en el PR
- [x] 3.2 Prueba manual y E2E con Supabase local; después se apaga
- [x] 3.3 Regenerar `apps/api/openapi/v1.json`; pasa su prueba
- [x] 3.4 Aplicar los impactos en `docs/` y `CLAUDE.md`
- [x] 3.5 Marcar HU-01.04 como Hecha; nota en `iterations.md`
- [x] 3.6 `openspec validate --strict`, build, formato y todas las pruebas en verde

## Workflow follow-up

- Archivar el cambio como último commit del PR; en la historia, `Cambio:` pasa a `Spec:`.
