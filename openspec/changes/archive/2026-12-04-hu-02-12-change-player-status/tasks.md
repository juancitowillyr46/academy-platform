## 1. Pruebas primero

- [x] 1.1 `[Int]` Cambiar el estado: falla antes del código y pasa después
- [x] 1.2 `[Int]` Mismo estado: falla antes del código y pasa después
- [x] 1.3 `[Int]` Sin permiso para cambiar el estado: falla antes del código y pasa después
- [x] 1.4 `[Int]` Aislamiento del estado: falla antes del código y pasa después
- [x] 1.5 `[Int]` No es jugador: falla antes del código y pasa después
- [x] 1.6 `[Unit]` Estado requerido: falla antes del código y pasa después
- [x] 1.7 `[Int]` Estado inválido: falla antes del código y pasa después
- [x] 1.8 `[Int]` Fallo al cambiar el estado: falla antes del código y pasa después
- [x] 1.9 `[Int]` Historial del estado: falla antes del código y pasa después
- [x] 1.10 `[Int]` Cambiar el estado sin sesión: falla antes del código y pasa después

## 2. Código

- [x] 2.1 Política y migración; pasa la parte SQL de 1.3 y 1.4, y `Down` quita la política
- [x] 2.2 Slice `ChangePlayerStatus`; pasan todas, incluidas las `[Arq]`

## 3. Cierre

- [x] 3.1 Revisión propia de los 8 puntos de aislamiento, anotada en el PR, con petición de revisión al Product Owner
- [x] 3.2 Prueba manual y E2E con Supabase local; después se apaga
- [x] 3.3 Regenerar `apps/api/openapi/v1.json`; pasa su prueba
- [x] 3.4 Aplicar los impactos en `docs/`: revisar el diff
- [x] 3.5 Marcar HU-02.12 como Hecha; nota en `iterations.md`
- [x] 3.6 `openspec validate --strict`, build, formato y todas las pruebas en verde

## Workflow follow-up

- Archivar el cambio como último commit del PR; en la historia, `Cambio:` pasa a `Spec:`.
