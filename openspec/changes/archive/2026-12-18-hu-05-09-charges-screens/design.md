# Design: HU-05.09

## API

- `GetChargesSummary`: `ChargesSummaryResponse` agrega `Today`, el valor que el handler ya pide a `IAcademyClock`.
- `ListCharges`: parámetro `newestFirst` (bool opcional, falso por defecto). Verdadero: `DueDate` descendente y los mismos desempates (`Description`, `Id`), para que las páginas no repitan ni salten cobros. `ChargeListItem` agrega `ResponsibleGuardianId`, que ya está en `ChargeWithBalance`.
- Sin consulta, tabla ni migración nueva; el filtro por academia y los roles no cambian.

## Móvil

- **Consultas** en `features/billing/charges-api.ts` (TanStack Query, bajo `billingKey`): resumen, vencidos por acudiente, cobros, pagos y estado de cuenta. Las listas largas se paginan como `usePlayerSearch`.
- **Hoy:** la pestaña pide primero el resumen y usa su `today` para los pagos del día, su total y los días de vencido. Como la pestaña queda montada, vuelve a pedir los datos al enfocarse; así también cambia de día. La hora del pago se muestra en la zona del celular.
- **Pantallas:** `charges-tab-screen` (14 y 14b), `player-movements-screen` (6 y 6b, ruta `players/[playerId]/movements`) y la sección `guardian-account-section` (10).
- **Movimientos:** «Pendientes» usa el filtro por defecto, del más viejo al más nuevo; «Todos» usa `status=PENDING,PARTIAL,PAID` y `newestFirst=true`.
- **Pestaña:** `href: null` para quien no maneja dinero. Expo Router la quita de las rutas que recibe nuestra `TabBar`, que solo necesita el ícono nuevo.
- **Roles:** `handlesMoney(role)` en `packages/domain` (OWNER, ADMIN y STAFF); reemplaza la comparación escrita a mano de `enrollment-section`.
- **Ficha del jugador:** `usePlayer` agrega `balance` y `renderEnrollment` lo pasa a la sección, sin otra petición. La sección se muestra también si el jugador está inactivo o sin inscripción y `pendingCount` es mayor que 0.
- **Ficha del acudiente:** `GuardianScreen` recibe la sección desde la ruta, como la del jugador, porque una feature no importa otra (6.5).
- **Textos:** un archivo puro de `features/billing` arma «Martín, 2 mensualidades» y «35 días»; con varios jugadores los separa con « · ». `shortMoneyText` en `packages/domain` abrevia desde un millón con un decimal («$ 2,8 M», «$ 3 M»), solo en el resumen de la pestaña.
- **Nombres vacíos:** la API puede dar sin nombre a una persona borrada; se muestra «Sin nombre».

## Entrega

Un PR propio. «Registrar pago» y abrir un pago no se muestran hasta HU-05.10: las filas de pagos no se tocan ni llevan «›».
