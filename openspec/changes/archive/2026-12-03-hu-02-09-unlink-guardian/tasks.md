## 1. Pruebas primero

- [x] 1.1 `[Int]` Quitar un acudiente: falla antes del código y pasa después
- [x] 1.2 `[Int]` Quitar al principal: falla antes del código y pasa después
- [x] 1.3 `[Int]` Autorizaciones vigentes: falla antes del código y pasa después
- [x] 1.4 `[Int]` Sin permiso para quitar: falla antes del código y pasa después
- [x] 1.5 `[Int]` Aislamiento al quitar: falla antes del código y pasa después
- [x] 1.6 `[Int]` Vínculo inexistente al quitar: falla antes del código y pasa después
- [x] 1.7 `[Int]` Quitar y hacer principal a la vez: falla antes del código y pasa después
- [x] 1.8 `[Int]` Quitar y autorizar a la vez: falla antes del código y pasa después
- [x] 1.9 `[Int]` Volver a vincular: falla antes del código y pasa después
- [x] 1.10 `[Int]` Fallo al quitar: falla antes del código y pasa después
- [x] 1.11 `[Int]` Historial al quitar: falla antes del código y pasa después
- [x] 1.12 `[Int]` Quitar sin sesión: falla antes del código y pasa después
- [x] 1.13 `[Int]` DELETE físico rechazado: falla antes del código y pasa después

## 2. Código

- [x] 2.1 Permiso, política y migración; pasan 1.4, 1.5 (SQL) y 1.13, y `Down` quita la política
- [x] 2.2 Transacción `Serializable` al registrar una autorización; las pruebas de HU-02.02 siguen pasando
- [x] 2.3 Slice `UnlinkGuardian`; pasan todas, incluidas las `[Arq]`

## 3. Cierre

- [x] 3.1 Revisión propia de los 8 puntos de aislamiento, anotada en el PR, con petición de revisión al Product Owner
- [x] 3.2 Prueba manual y E2E con Supabase local; después se apaga
- [x] 3.3 Regenerar `apps/api/openapi/v1.json`; pasa su prueba
- [x] 3.4 Aplicar los impactos en `docs/` y `CLAUDE.md`: revisar el diff
- [x] 3.5 Marcar HU-02.09 como Hecha; nota en `iterations.md`
- [x] 3.6 `openspec validate --strict`, build, formato y todas las pruebas en verde

## Workflow follow-up

- Archivar el cambio como último commit del PR; en la historia, `Cambio:` pasa a `Spec:`.
