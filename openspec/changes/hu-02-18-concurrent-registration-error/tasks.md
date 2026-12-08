# Tasks

## 1. Pruebas primero

- [ ] 1.1 `[Int]` `RegisterPlayerTests`: «Mismo jugador» y «Mismo acudiente» en un ciclo de 20 repeticiones (criterios 1 y 2)
- [ ] 1.2 `[Int]` Error de la base sin carrera → 500 sin datos internos (criterio 3)
- [ ] 1.3 Reproducir el fallo en local y anotar el `SqlState`; si no es `40P01`/`40001`, detenerse y consultar
- [ ] 1.4 Actualizar las filas de `docs/test-inventory.md` (6.3.1)

## 2. API

- [ ] 2.1 `RegisterPlayerHandler`: reintentar también el código confirmado; todas las pruebas de la API pasan

## 3. Cierre

- [ ] 3.1 Autorrevisión de aislamiento (8 puntos) y marcar la historia como Hecha en la tabla de EP-02
- [ ] 3.2 Detener Supabase local
- [ ] 3.3 `openspec validate --strict`
