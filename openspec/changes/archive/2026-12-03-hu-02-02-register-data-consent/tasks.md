## 1. Pruebas primero

- [x] 1.1 `[Int]` Registrar
- [x] 1.2 `[Int]` Acudiente no vinculado
- [x] 1.3 `[Int]` Revocar, repetir y dos a la vez
- [x] 1.4 `[Int]` Permisos, por la API y en la base
- [x] 1.5 `[Int]` Aislamiento
- [x] 1.6 `[Int]` Inexistentes
- [x] 1.7 `[Int]` Adultos y menores
- [x] 1.8 `[Int]` Repetida y dos a la vez
- [x] 1.9 `[Int]` Autorizar de nuevo
- [x] 1.10 `[Int]` Lista
- [x] 1.11 `[Int]` Datos inválidos
- [x] 1.12 `[Int]` Inmutable en la base
- [x] 1.13 `[Int]` Historial

## 2. Código

- [x] 2.1 Tabla, migración, políticas y trigger; pasan las pruebas de base
- [x] 2.2 Slices `RegisterConsent`, `ListConsents` y `RevokeConsent`; pasan todas, incluidas las `[Arq]`

## 3. Cierre

- [x] 3.1 Revisión propia de los 8 puntos de aislamiento, anotada en el PR
- [x] 3.2 Prueba manual y E2E con Supabase local; después se apaga
- [x] 3.3 Regenerar `apps/api/openapi/v1.json`; pasa su prueba
- [x] 3.4 Aplicar los impactos en `docs/`
- [x] 3.5 Marcar HU-02.02 como Hecha; nota en `iterations.md`
- [x] 3.6 `openspec validate --strict`, build, formato y todas las pruebas en verde

## Workflow follow-up

- Archivar el cambio como último commit del PR; en la historia, `Cambio:` pasa a `Spec:`.
