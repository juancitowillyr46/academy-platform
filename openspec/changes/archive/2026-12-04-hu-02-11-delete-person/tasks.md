## 1. Pruebas primero

- [x] 1.1 `[Int]` Borrar un jugador: falla antes del código y pasa después
- [x] 1.2 `[Int]` Acudientes al borrar un jugador: falla antes del código y pasa después
- [x] 1.3 `[Int]` Jugador con autorizaciones: falla antes del código y pasa después
- [x] 1.4 `[Int]` Borrar un acudiente: falla antes del código y pasa después
- [x] 1.5 `[Int]` Acudiente en uso: falla antes del código y pasa después
- [x] 1.6 `[Int]` Persona con los dos roles: falla antes del código y pasa después
- [x] 1.7 `[Int]` Sin permiso para borrar: falla antes del código y pasa después
- [x] 1.8 `[Int]` Aislamiento del borrado: falla antes del código y pasa después
- [x] 1.9 `[Int]` No existe o ya borrado: falla antes del código y pasa después
- [x] 1.10 `[Int]` Mismo documento otra vez: falla antes del código y pasa después
- [x] 1.11 `[Int]` Borrar y vincular a la vez: falla antes del código y pasa después
- [x] 1.12 `[Int]` Borrar y autorizar a la vez: falla antes del código y pasa después
- [x] 1.13 `[Int]` Fallo al borrar: falla antes del código y pasa después
- [x] 1.14 `[Int]` Historial del borrado: falla antes del código y pasa después

## 2. Código

- [x] 2.1 Política y migración; pasa la parte SQL de 1.7 y 1.8, y `Down` quita la política
- [x] 2.2 Slices `DeletePlayer` y `DeleteGuardian`; `LinkGuardian` serializable; pasan todas, incluidas las `[Arq]`

## 3. Cierre

- [x] 3.1 Revisión propia de los 8 puntos de aislamiento, anotada en el PR, con petición de revisión al Product Owner
- [x] 3.2 Prueba manual con Supabase local; después se apaga
- [x] 3.3 Regenerar `apps/api/openapi/v1.json`; pasa su prueba
- [x] 3.4 Aplicar los impactos en `docs/`: revisar el diff
- [x] 3.5 Marcar HU-02.11 como Hecha; nota en `iterations.md`
- [x] 3.6 `openspec validate --strict`, build, formato y todas las pruebas en verde

## Workflow follow-up

- Archivar el cambio como último commit del PR; en la historia, `Cambio:` pasa a `Spec:`.
