# Design: HU-05.07

## Contrato

| Método y ruta | Roles | Respuesta | Errores |
|---|---|---|---|
| `GET /api/v1/tenants/{tenantId}/payments/monthly-summary` | OWNER, ADMIN | 200 `{ month, received, due, paid, overdueBefore, months: [{ month, received }] }` | 403 `INSUFFICIENT_ROLE`, 404 `RESOURCE_NOT_FOUND` |
| `GET /api/v1/tenants/{tenantId}/players/summary` | Todos | 200 `{ active, joinedThisMonth, upToDate, overdue }`; los dos últimos `null` para VIEWER | 404 `RESOURCE_NOT_FOUND` |

Sin parámetros: el mes sale de `IAcademyClock.TodayAsync`. Los montos son `decimal` y los meses, texto `"yyyy-MM"`, como `charges.period`.

## API

- **Dos consultas, una por módulo.** El dinero es de Billing y el estado del jugador, de People. Una sola respuesta obligaría a un módulo a leer las tablas del otro.
- **`Billing/Features/GetMonthlySummary`:** tres consultas agregadas en la base: pagos `CONFIRMED` por mes desde el primer día de hace 5 meses (de ahí salen `received` y `months`; los meses sin filas se completan con 0), cobros del mes no `VOID` en `v_charge_balances` (`Amount` y `Paid`) y `Overdue(primer día del mes)` para `overdueBefore`, con el filtro que ya existe.
- **`People/Features/GetPlayersSummary`:** cuenta los activos con `count` condicional y pide a Billing los que tienen cobros vencidos, como hace hoy el filtro «Sin cobros».
- **`IPlayerCharges.PlayersWithOverdueChargesAsync(today)`** (nuevo en `Billing.Contracts`): los ids distintos con un cobro vencido. People cuenta solo los que están activos.
- **VIEWER:** no se llama a Billing. RLS no le deja leer `charges`, así que la cuenta daría 0 vencidos y todos «al día»: por eso `null`. Se decide con `PrivateData.IsVisible`, como el filtro «Sin cobros».

## Seguridad

- El aislamiento no cambia: filtro de academia de EF Core, RLS de las cuatro tablas y vista `security_invoker`.
- La restricción a OWNER y ADMIN está en el endpoint. No se toca RLS: STAFF necesita leer `payments` para registrar y consultar pagos, así que esto no le oculta datos, solo el resumen.
- Solo hay lecturas; ningún dato personal en las respuestas.

## Móvil

- **`features/home/api.ts`:** una consulta pide el resumen de jugadores y, si `seesCollections(role)`, también el recaudo, en paralelo. Reemplaza el conteo con `pageSize=1`. La llave sigue bajo `playersKey`, que ya se invalida al registrar o revertir un pago y al cambiar un jugador o sus cobros; además se vuelve a pedir al enfocar la pestaña, como en Cobros.
- **`seesCollections`** en `packages/domain/roles.ts` (OWNER y ADMIN): `reversesPayments` tiene los mismos roles, pero es otro permiso.
- **`features/home/collections.ts`**, puro: porcentaje hacia abajo y nombre del mes.
- **Gráfico:** `View` con altura proporcional al mes mayor, sin librería nueva; todos los meses en 0 se ven con altura mínima. Cada valor va en una línea y se reduce si no cabe (con la letra al 130 % o bajo el millón, que no se abrevia). Cada columna se lee como «diciembre, $ 3,2 M».

## Riesgos

- Sin HU-04.05, `due` solo trae los primeros meses de cada inscripción y el porcentaje se ve mejor de lo que es. Aceptado por el Product Owner el 2026-12-18; no cambia nada cuando llegue esa historia.
- Revertir un pago viejo cambia el recaudo de su mes. Es lo esperado.
- Volumen: en la evaluación, con 7.200 cobros y 7.200 pagos más en una academia y RLS activo, consultas equivalentes tardaron menos de 0,1 s. El SQL que genere EF Core se confirma al implementar.
