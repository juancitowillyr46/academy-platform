## 1. Pruebas primero

- [x] 1.1 `[Int]` Buscar por nombre y documento
- [x] 1.2 `[Int]` Filtro de estado
- [x] 1.3 `[Int]` Ficha
- [x] 1.4 `[Int]` Ficha y búsqueda de VIEWER
- [x] 1.5 `[Int]` Aislamiento
- [x] 1.6 `[Int]` Inexistente
- [x] 1.7 `[Int]` Símbolos
- [x] 1.8 `[Int]` Otro orden
- [x] 1.9 `[Int]` Orden y páginas
- [x] 1.10 `[Int]` Parámetros inválidos
- [x] 1.11 `[Int]` No es jugador
- [x] 1.12 `[Int]` Sin sesión

## 2. Código

- [x] 2.1 Función, migración y permisos
- [x] 2.2 Slices `SearchPlayers` y `GetPlayer`; pasan todas, incluidas las `[Arq]`
- [x] 2.3 Comprobar que los registros de la API no guardan el texto buscado

## 3. Cierre

- [x] 3.1 Revisión propia de los 8 puntos de aislamiento, anotada en el PR
- [x] 3.2 Prueba manual y E2E con Supabase local
- [x] 3.3 Regenerar `apps/api/openapi/v1.json`; pasa su prueba
- [x] 3.4 Aplicar los impactos en `docs/`
- [x] 3.5 Marcar HU-02.08 como Hecha; nota en `iterations.md`
- [x] 3.6 `openspec validate --strict`, build, formato y todas las pruebas en verde

## Workflow follow-up

- Archivar el cambio como último commit del PR; en la historia, `Cambio:` pasa a `Spec:`.
