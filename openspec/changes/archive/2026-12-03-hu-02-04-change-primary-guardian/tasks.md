## 1. Pruebas primero

- [x] 1.1 `[Int]` Cambiar el principal: falla antes del código y pasa después
- [x] 1.2 `[Int]` Cambiar los datos del vínculo: falla antes del código y pasa después
- [x] 1.3 `[Int]` Ya es principal: falla antes del código y pasa después
- [x] 1.4 `[Int]` Sin permiso para cambiar: falla antes del código y pasa después
- [x] 1.5 `[Int]` Aislamiento de cambios: falla antes del código y pasa después
- [x] 1.6 `[Int]` Vínculo inexistente: falla antes del código y pasa después
- [x] 1.7 `[Unit]` Datos del cambio: falla antes del código y pasa después
- [x] 1.8 `[Int]` Cambio inválido: falla antes del código y pasa después
- [x] 1.9 `[Unit]` Cambio a SELF: falla antes del código y pasa después
- [x] 1.10 `[Int]` Cambio desde SELF: falla antes del código y pasa después
- [x] 1.11 `[Int]` Principal menor: falla antes del código y pasa después
- [x] 1.12 `[Int]` Cambios a la vez: falla antes del código y pasa después
- [x] 1.13 `[Int]` Fallo al cambiar: falla antes del código y pasa después
- [x] 1.14 `[Int]` Historial del cambio: falla antes del código y pasa después
- [x] 1.15 `[Int]` Cambiar sin sesión: falla antes del código y pasa después
- [x] 1.16 `[Int]` Clave de varias columnas: falla antes del código y pasa después

## 2. Código

- [x] 2.1 Política y migración; pasa la parte SQL de 1.4 y 1.5, y `Down` quita la política
- [x] 2.2 Historial con clave de varias columnas; las pruebas de auditoría anteriores siguen pasando
- [x] 2.3 Slice `ChangeGuardianLink`; pasan todas, incluidas las `[Arq]`

## 3. Cierre

- [x] 3.1 Revisión propia de los 8 puntos de aislamiento, anotada en el PR, con petición de revisión al Product Owner
- [x] 3.2 Prueba manual y E2E con Supabase local; después se apaga
- [x] 3.3 Regenerar `apps/api/openapi/v1.json`; pasa su prueba
- [x] 3.4 Aplicar los impactos en `docs/`: revisar el diff
- [x] 3.5 Marcar HU-02.04 como Hecha; nota en `iterations.md`
- [x] 3.6 `openspec validate --strict`, build, formato y todas las pruebas en verde

## Workflow follow-up

- Archivar el cambio como último commit del PR; en la historia, `Cambio:` pasa a `Spec:`.
