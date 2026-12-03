## 1. Pruebas primero

- [ ] 1.1 `[Int]` Usuario en dos academias: ambas con su rol
- [ ] 1.2 `[Int]` Membresía DISABLED y academia SUSPENDED no aparecen
- [ ] 1.3 `[Int]` Usuario sin membresías: lista vacía
- [ ] 1.4 `[Int]` Academia sin marca y orden por `displayName`
- [ ] 1.5 `[Int]` Aislamiento entre usuarios, 401 sin sesión y permisos de la función

## 2. Código

- [ ] 2.1 Función, permisos y migración; pasa la parte de base de 1.5
- [ ] 2.2 Slice `ListMyTenants` y `RawSqlRules`; pasan 1.1 a 1.5 y las pruebas `[Arq]`

## 3. Cierre

- [ ] 3.1 Revisión propia de los 8 puntos de aislamiento, anotada en el PR
- [ ] 3.2 Prueba manual con Supabase local y las E2E en verde; después se apaga
- [ ] 3.3 Regenerar `apps/api/openapi/v1.json`; pasa su prueba
- [ ] 3.4 Aplicar los impactos en `docs/`
- [ ] 3.5 Marcar HU-01.02 como Hecha; nota en `iterations.md`
- [ ] 3.6 `openspec validate --strict`, build, formato y todas las pruebas en verde

## Workflow follow-up

- Archivar el cambio como último commit del PR; en la historia, `Cambio:` pasa a `Spec:`.
