## 1. Pruebas primero

- [x] 1.1 `[Int]` Corregir datos: falla antes del código y pasa después
- [x] 1.2 `[Int]` Documento repetido: falla antes del código y pasa después
- [x] 1.3 `[Int]` Volver menor: falla antes del código y pasa después
- [x] 1.4 `[Unit]` Formatos de la corrección: falla antes del código y pasa después
- [x] 1.5 `[Int]` Corrección inválida: falla antes del código y pasa después
- [x] 1.6 `[Int]` Sin permiso para corregir: falla antes del código y pasa después
- [x] 1.7 `[Int]` Aislamiento al corregir: falla antes del código y pasa después
- [x] 1.8 `[Int]` Persona inexistente: falla antes del código y pasa después
- [x] 1.9 `[Int]` Correcciones a la vez: falla antes del código y pasa después
- [x] 1.10 `[Int]` Fallo al corregir: falla antes del código y pasa después
- [x] 1.11 `[Int]` Historial de la corrección: falla antes del código y pasa después
- [x] 1.12 `[Int]` Corregir sin sesión: falla antes del código y pasa después

## 2. Código

- [x] 2.1 Slice `CorrectPerson`; pasan todas, incluidas las `[Arq]`

## 3. Cierre

- [x] 3.1 Revisión propia de los 8 puntos de aislamiento, anotada en el PR, con petición de revisión al Product Owner
- [x] 3.2 Prueba manual y E2E con Supabase local; después se apaga
- [x] 3.3 Regenerar `apps/api/openapi/v1.json`; pasa su prueba
- [x] 3.4 Aplicar los impactos en `docs/`: revisar el diff
- [x] 3.5 Marcar HU-02.10 como Hecha; nota en `iterations.md`
- [x] 3.6 `openspec validate --strict`, build, formato y todas las pruebas en verde

## Workflow follow-up

- Archivar el cambio como último commit del PR; en la historia, `Cambio:` pasa a `Spec:`.
