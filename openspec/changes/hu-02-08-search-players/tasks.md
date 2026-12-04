## 1. Pruebas primero

- [ ] 1.1 `[Int]` Buscar por nombre y documento
- [ ] 1.2 `[Int]` Filtro de estado
- [ ] 1.3 `[Int]` Ficha
- [ ] 1.4 `[Int]` Ficha y búsqueda de VIEWER
- [ ] 1.5 `[Int]` Aislamiento
- [ ] 1.6 `[Int]` Inexistente
- [ ] 1.7 `[Int]` Símbolos
- [ ] 1.8 `[Int]` Otro orden
- [ ] 1.9 `[Int]` Orden y páginas
- [ ] 1.10 `[Int]` Parámetros inválidos
- [ ] 1.11 `[Int]` No es jugador
- [ ] 1.12 `[Int]` Sin sesión

## 2. Código

- [ ] 2.1 Función, migración y permisos
- [ ] 2.2 Slices `SearchPlayers` y `GetPlayer`; pasan todas, incluidas las `[Arq]`
- [ ] 2.3 Comprobar que los registros de la API no guardan el texto buscado

## 3. Cierre

- [ ] 3.1 Revisión propia de los 8 puntos de aislamiento, anotada en el PR
- [ ] 3.2 Prueba manual y E2E con Supabase local
- [ ] 3.3 Regenerar `apps/api/openapi/v1.json`; pasa su prueba
- [ ] 3.4 Aplicar los impactos en `docs/`
- [ ] 3.5 Marcar HU-02.08 como Hecha; nota en `iterations.md`
- [ ] 3.6 `openspec validate --strict`, build, formato y todas las pruebas en verde

## Workflow follow-up

- Archivar el cambio como último commit del PR; en la historia, `Cambio:` pasa a `Spec:`.
