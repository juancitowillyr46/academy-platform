## 1. Pruebas primero

- [x] 1.1 `[Int]` Usuario en dos academias: ambas con su rol
- [x] 1.2 `[Int]` Membresía DISABLED y academia SUSPENDED no aparecen
- [x] 1.3 `[Int]` Usuario sin membresías: lista vacía
- [x] 1.4 `[Int]` Academia sin marca y orden por `displayName`
- [x] 1.5 `[Int]` Aislamiento entre usuarios, 401 sin sesión y permisos de la función

## 2. Código

- [x] 2.1 Función, permisos y migración; pasa la parte de base de 1.5
- [x] 2.2 Slice `ListMyTenants` y `RawSqlRules`; pasan 1.1 a 1.5 y las pruebas `[Arq]`

## 3. Cierre

- [x] 3.1 Revisión propia de los 8 puntos de aislamiento, anotada en el PR
- [x] 3.2 Prueba manual con Supabase local y las E2E en verde; después se apaga
- [x] 3.3 Regenerar `apps/api/openapi/v1.json`; pasa su prueba
- [x] 3.4 Aplicar los impactos en `docs/`
- [x] 3.5 Marcar HU-01.02 como Hecha; nota en `iterations.md`
- [x] 3.6 `openspec validate --strict`, build, formato y todas las pruebas en verde

## Workflow follow-up

- Archivar el cambio como último commit del PR; en la historia, `Cambio:` pasa a `Spec:`.
