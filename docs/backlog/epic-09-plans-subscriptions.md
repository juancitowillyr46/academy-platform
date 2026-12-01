# EP-09 — Planes y suscripciones de la plataforma

**Estado:** Pendiente · **Prioridad:** Post-MVP · *por refinar* (en el piloto, un plan "Piloto" con todo habilitado, cargado por seed)

**Descripción**
Cobrarles a las academias y controlar lo que incluye cada plan.

| HU | Título | Prioridad | Tamaño | Depende de | Estado |
|---|---|---|---|---|---|
| HU-09.01 | Gestionar planes (precio, `limits`, `features`) | Post-MVP | S | EP-01 | Pendiente |
| HU-09.02 | Asignar suscripción a una academia (una vigente; precio especial opcional) | Post-MVP | S | HU-09.01 | Pendiente |
| HU-09.03 | Registrar pago de una academia | Post-MVP | S | HU-09.02 | Pendiente |
| HU-09.04 | Suspender y reactivar academias por falta de pago (PAST_DUE → SUSPENDED; datos intactos) | Post-MVP | M | HU-09.03 | Pendiente |
| HU-09.05 | Aplicar límites y funciones del plan (403 `PLAN_FEATURE_DISABLED`, 422 `PLAN_LIMIT_REACHED`) | Post-MVP | M | HU-09.01 | Pendiente |
