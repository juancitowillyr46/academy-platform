# Design: HU-05.09

## Móvil

- `features/billing`: consultas de cobros, resumen, vencidos por acudiente, pagos y estado de cuenta (TanStack Query, como las de inscripción); pantallas `charges-tab-screen` (14 y 14b), `player-movements-screen` (6 y 6b) y la sección `guardian-account-section` (10).
- La pestaña «Cobros» se agrega en `app/(app)/(tabs)/_layout.tsx` y se oculta con `href: null` para VIEWER (mismo helper de roles de `packages/domain`).
- La ficha del jugador ya muestra la sección «Inscripción» (HU-04.10); se le suma el saldo con `balance` de `GET /players/{id}` (HU-05.02), sin otra petición.
- La ficha del acudiente monta la sección de cuenta desde la ruta, porque una feature no importa otra (6.5).
- El texto «Martín, 2 mensualidades» y «35 días» lo arma un archivo puro de `features/billing` con las categorías y el vencimiento más viejo; montos y fechas con los formatos de `packages/domain`.
- «Registrar pago» y tocar un pago navegan a las rutas de HU-05.10; hasta que existan, esta historia se entrega junto con HU-05.10 en el celular.
