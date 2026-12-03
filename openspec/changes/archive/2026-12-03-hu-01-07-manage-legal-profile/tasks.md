## 1. Pruebas primero

- [x] 1.1 `[Int]` Guardar y reemplazar
- [x] 1.2 `[Int]` Dato obligatorio faltante
- [x] 1.3 `[Int]` Contrato firmado y campos que no cambian, por la API y en la base
- [x] 1.4 `[Int]` Permisos para ver, por la API y en la base
- [x] 1.5 `[Int]` Permisos para guardar, por la API y en la base
- [x] 1.6 `[Int]` Sin datos
- [x] 1.7 `[Int]` Aislamiento
- [x] 1.8 `[Unit]` Dígito de verificación; `[Int]` formatos
- [x] 1.9 `[Int]` Historial
- [x] 1.10 `[Int]` Primeros guardados y cambios a la vez

## 2. Código

- [x] 2.1 Trigger, políticas, migración y seed; pasan las pruebas de base
- [x] 2.2 Slice `GetLegalProfile`
- [x] 2.3 Dígito de verificación y slice `SaveLegalProfile`; pasan todas, incluidas las `[Arq]`

## 3. Cierre

- [x] 3.1 Revisión propia de los 8 puntos de aislamiento, anotada en el PR
- [x] 3.2 Prueba manual y E2E con Supabase local; después se apaga
- [x] 3.3 Regenerar `apps/api/openapi/v1.json`; pasa su prueba
- [x] 3.4 Aplicar los impactos en `docs/`
- [x] 3.5 Marcar HU-01.07 como Hecha; nota en `iterations.md`
- [x] 3.6 `openspec validate --strict`, build, formato y todas las pruebas en verde

## Workflow follow-up

- Archivar el cambio como último commit del PR; en la historia, `Cambio:` pasa a `Spec:`.
