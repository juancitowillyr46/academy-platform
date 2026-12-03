## 1. Pruebas primero

- [x] 1.1 `[Int]` Deshabilitar: 404 al entrar y cuenta de Auth intacta
- [x] 1.2 `[Int]` Último owner, por la API y en la base; con dos owners
- [x] 1.3 `[Int]` Historial y cambio repetido
- [x] 1.4 `[Int]` Lista paginada y permisos para verla
- [x] 1.5 `[Int]` Solo el owner cambia el estado, por la API y en la base
- [x] 1.6 `[Int]` Reactivar
- [x] 1.7 `[Int]` Aislamiento y permisos de la función
- [x] 1.8 `[Int]` Dos owners a la vez
- [x] 1.9 `[Int]` Identidad de la membresía
- [x] 1.10 `[Int]` Estado inválido
- [x] 1.11 `[Int]` Miembro sin perfil

## 2. Código

- [x] 2.1 Función, trigger, política, permisos y migración; ajustar la prueba de RLS del ADMIN; pasan las pruebas de base
- [x] 2.2 Slice `ListMembers` y `RawSqlRules`; pasan 1.4, 1.7 y 1.11
- [x] 2.3 Slice `ChangeMemberStatus`; pasan las demás y las pruebas `[Arq]`

## 3. Cierre

- [x] 3.1 Revisión propia de los 8 puntos de aislamiento, anotada en el PR
- [x] 3.2 Prueba manual y E2E con Supabase local; después se apaga
- [x] 3.3 Regenerar `apps/api/openapi/v1.json`; pasa su prueba
- [x] 3.4 Aplicar los impactos en `docs/`
- [x] 3.5 Marcar HU-01.05 como Hecha; nota en `iterations.md`
- [x] 3.6 `openspec validate --strict`, build, formato y todas las pruebas en verde

## Workflow follow-up

- Archivar el cambio como último commit del PR; en la historia, `Cambio:` pasa a `Spec:`.
