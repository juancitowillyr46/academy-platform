# Design: HU-05.10

## Móvil

- **Primero, la prueba en Expo Go:** descargar un PDF con el token (`expo-file-system`, `File.downloadFileAsync` con encabezado `Authorization`) y abrir `Sharing.shareAsync` en Android e iOS. Si falla, se para y se avisa antes de seguir.
- **Reparto propuesto en `packages/domain`** (`allocatePayment`, `allocationState`, `isValidAllocation`): funciones puras con sus pruebas, para que el celular y una futura web usen la misma regla. La API vuelve a validar todo.
- **Cobros que se pueden pagar:** la pantalla usa el estado de cuenta del responsable (HU-05.03), que trae todos sin páginas, ordenados por vencimiento. «Cambiar» lista los acudientes vinculados a todos los jugadores de esos cobros, con la ficha de cada jugador (HU-02.08): así cualquiera de la lista puede pagarlo todo. Se piden una sola vez al abrir: si se pierde la respuesta de un pago, un saldo nuevo cambiaría el pago y dejaría de ser un reintento.
- **`Idempotency-Key`:** un UUID creado al enviar y guardado en la pantalla; se reutiliza en cada reintento y se cambia solo si el usuario cambia datos del pago.
- **Rutas:** `payments/new` (desde la ficha del jugador o del acudiente, con el `responsibleGuardianId` de los cobros, HU-05.09; si los del jugador tienen responsables distintos, el del cobro más viejo), `payments/[paymentId]` (detalle) y `payments/[paymentId]/receipt` (recibo en pantalla con `GET /payments/{id}` y `GET /receipt-issuer`; el PDF solo se baja al compartir).
- **Sin datos legales:** si `GET /receipt-issuer` responde 409 `LEGAL_PROFILE_REQUIRED`, la ruta del recibo muestra el aviso; el enlace a «Datos legales» solo para OWNER.
- **Roles:** «Revertir pago» se oculta a STAFF con el helper de roles de `packages/domain`; la API también responde 403.
