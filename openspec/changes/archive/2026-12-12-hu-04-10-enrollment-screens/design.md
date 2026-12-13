# Design: HU-04.10

## API

- `GET /players?withoutCharges=true` (OWNER, ADMIN, STAFF): VIEWER → 403, como `withoutConsent`. Se combina con `search` y `status`; siempre limita a ACTIVE.
- `Billing.Contracts.IPlayerCharges` agrega la lista de ids de jugadores con cobros o ítems vigentes; `SearchPlayers` los excluye antes de contar y paginar. Con el tamaño de una academia basta una lista; no se cruzan consultas entre módulos.

## Móvil

- `features/billing`: consultas de inscripción, asignar y quitar; pantallas `assign-charges-screen` (boceto 5d) y `remove-charges-screen` (5e); el cálculo del resumen en un archivo puro con su prueba.
- `features/players`: lugar de la sección en la ficha (5 y 5c) y chip en Buscar (4). La sección es de `features/billing` y la monta la ruta, porque una feature no importa otra (6.5); las rutas de asignar y quitar leen el jugador y lo pasan a la pantalla.
- Un jugador activo sin inscripción usa la sección de 5c sin inicio ni día; «Asignar cobros» llama a `POST /enrollments` y no a la ruta de asignar. Un jugador no activo sin inscripción no muestra la sección.
- Los cuerpos de las hojas y el selector de paquete o conceptos se escriben para que HU-04.11 los reutilice en el paso 3.
