# EP-09 — Planes y suscripciones de la plataforma

**Estado:** Pendiente · **Prioridad:** Post-MVP · *por refinar* (en el piloto, un plan "Piloto" con todo habilitado, cargado por seed)

**Descripción**
Cobrarles a las academias y controlar lo que incluye cada plan.

| HU | Título | Prioridad | Tamaño | Depende de | Estado |
|---|---|---|---|---|---|
| HU-09.01 | Gestionar planes (precio, `limits`, `features`, `trial_days`, plan de autorregistro) | Post-MVP | S | EP-01 | Pendiente |
| HU-09.02 | Asignar suscripción a una academia (una vigente; precio especial opcional) | Post-MVP | S | HU-09.01 | Pendiente |
| HU-09.03 | Registrar pago de una academia | Post-MVP | S | HU-09.02 | Pendiente |
| HU-09.04 | Suspender y reactivar academias por falta de pago (PAST_DUE → SUSPENDED; datos intactos) | Post-MVP | M | HU-09.03 | Pendiente |
| HU-09.05 | Aplicar límites y funciones del plan (403 `PLAN_FEATURE_DISABLED`, 422 `PLAN_LIMIT_REACHED`) | Post-MVP | M | HU-09.01 | Pendiente |
| HU-09.06 | Vencer la prueba gratis (`TRIALING` vencida → `PAST_DUE` → suspensión de HU-09.04) | Post-MVP | S | HU-09.04 | Pendiente |

**Prueba gratis (decidido para el autorregistro, HU-01.08)**
- La duración se configura en el plan: `platform_plans.trial_days` (vacío = sin prueba). Valor inicial: 30 días.
- Un solo plan activo marcado `is_signup_default`: es el que recibe una academia que se registra sola.
- Al vencer la prueba sin pago, la suscripción pasa a `PAST_DUE` y, tras los días de gracia, la academia queda `SUSPENDED` (403 `TENANT_SUSPENDED`) con sus datos intactos. Los días de gracia se definen en HU-09.04.
- Sin pasarela de pagos: la academia contacta al operador, que registra el pago (HU-09.03) y la suscripción pasa a `ACTIVE`. La app muestra un aviso con la fecha de vencimiento.
