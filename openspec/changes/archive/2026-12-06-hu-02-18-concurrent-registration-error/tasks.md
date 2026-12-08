# Tasks

## 1. Pruebas primero

- [x] 1.1 `[Int]` `RegisterPlayerTests`: «Mismo jugador» y «Mismo acudiente» en un ciclo de 20 repeticiones (criterios 1 y 2)
- [x] 1.2 `[Int]` Error de la base sin carrera → 500 sin datos internos (criterio 3)
- [x] 1.3 Reproducir el fallo en local y anotar el `SqlState`: no se reprodujo (20, 3 × 100 y la suite completa); consultado al Product Owner
- [x] 1.4 Actualizar las filas de `docs/test-inventory.md` (6.3.1)

## 2. API

- [x] 2.1 Sin cambios en `RegisterPlayerHandler` (decisión del Product Owner); las pruebas muestran la excepción del servidor si fallan; todas las pruebas de la API pasan

## 3. Cierre

- [x] 3.1 Autorrevisión de aislamiento (8 puntos) y marcar la historia como Hecha en la tabla de EP-02
- [x] 3.2 Sin Supabase local: las pruebas de integración usan Testcontainers
- [x] 3.3 `openspec validate --strict`
