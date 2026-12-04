## 1. Pruebas primero

- [x] 1.1 `[Int]` Registro nuevo, por cada rol permitido
- [x] 1.2 `[Int]` Reutilizar personas
- [x] 1.3 `[Unit]` Sin fecha de nacimiento
- [x] 1.4 `[Int]` Su propio acudiente
- [x] 1.5 `[Int]` Sin permiso, por la API y en la base
- [x] 1.6 `[Int]` Aislamiento
- [x] 1.7 `[Int]` Acudiente inexistente
- [x] 1.8 `[Int]` Jugador repetido
- [x] 1.9 `[Unit]` `[Int]` Datos inválidos
- [x] 1.10 `[Unit]` `[Int]` Acudiente menor o la misma persona
- [x] 1.11 `[Int]` Registros a la vez
- [x] 1.12 `[Int]` Fallo al guardar
- [x] 1.13 `[Int]` Historial sin datos personales

## 2. Código

- [x] 2.1 Entidades, migración y políticas; pasan las pruebas de base
- [x] 2.2 `IAcademyClock` y su adaptador
- [x] 2.3 Slice `RegisterPlayer`; pasan todas, incluidas las `[Arq]`

## 3. Cierre

- [x] 3.1 Revisión propia de los 8 puntos de aislamiento, anotada en el PR
- [x] 3.2 Prueba manual y E2E con Supabase local; después se apaga
- [x] 3.3 Regenerar `apps/api/openapi/v1.json`; pasa su prueba
- [x] 3.4 Aplicar los impactos en `docs/`
- [x] 3.5 Marcar HU-02.01 como Hecha; EP-02 En curso; nota en `iterations.md`
- [x] 3.6 `openspec validate --strict`, build, formato y todas las pruebas en verde

## Workflow follow-up

- Archivar el cambio como último commit del PR; en la historia, `Cambio:` pasa a `Spec:`.
