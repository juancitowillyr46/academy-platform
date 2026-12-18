# Design: HU-00.13

## Contrato

Sin rutas, campos ni códigos nuevos. Roles, 401, 403 y 404 no cambian. Bajo `/api/v1/tenants/{tenantId}` salvo la última:

| Ruta | Caso | Respuesta |
|---|---|---|
| `PATCH /people/{personId}` | nacimiento posterior al ingreso | 400 `VALIDATION_ERROR` · `birthDate` · «La fecha de nacimiento no puede ser posterior a la fecha de ingreso.» |
| `DELETE /players/{playerId}` | jugador con pagos | 409 `PLAYER_IN_USE` · «El jugador tiene pagos registrados.» |
| `PATCH` del nombre, quitar cobros, revertir pago y registrar pago | carácter de control | 400 `VALIDATION_ERROR` · `name`, `reason` o `notes` · «El texto no es válido.» |
| `POST /api/v1/platform/tenants` | carácter de control en el nombre | 400 `VALIDATION_ERROR` · `name` |

## Decisions

- **`SerializableTransaction` pasa de Billing a `Shared.Infrastructure/Persistence`.** Razón de 6.1: una regla, un lugar; hoy hay 11 copias que no reintentan los mismos errores. Reintenta `40001`, `40P01` y `23505`.
- **Confirma solo con éxito.** Dos versiones, para `Result` y `Result<T>`. Hoy confirma siempre, y `RegisterPlayerHandler` escribe antes de inscribir: sin este cambio, una inscripción rechazada quedaría a medias. `SaveLegalProfile` pasa a devolver `Result<LegalProfileResponse>`.
- **12 intentos para todos**, sin parámetro. Es lo medido: 0 de 60 errores en las seis operaciones; con 5 intentos, hasta 21 de 60. En el peor caso las esperas suman cerca de 1,3 s.
- **Todo en aislamiento serializable.** Cambiar vínculo, datos legales y cancelar invitación usaban `RepeatableRead`, y crear concepto no abría transacción. Puede haber más choques; los absorbe el reintento.
- **`23505` con significado propio se resuelve dentro del trabajo.** Documento repetido al corregir (`DOCUMENT_ALREADY_EXISTS`) y autorización repetida (`CONSENT_ALREADY_EXISTS`) se traducen al guardar, como ya hace `RegisterConsent`; así no se reintentan 12 veces ni terminan en 500.
- **Posiciones:** `UpdatePlayer` usa el mismo reintento. En serializable, borrar una fila que otra petición ya borró da `40001`, que se reintenta, y no `DbUpdateConcurrencyException`.
- **Jugador con pagos:** `IPlayerCharges.HasPaymentsAsync(playerId)`, una consulta que une los dos casos: pagador, o abono a uno de sus cobros. `PayersAmongAsync` solo ve el primero.
- **Nacimiento e ingreso:** la consulta que hoy solo dice si es jugador trae su fecha de ingreso; sin consultas de más. Se revisa antes que la mayoría de edad.
- **Regla de texto:** extensión de FluentValidation en `Shared.Infrastructure`, `WithoutControlCharacters()`, con el patrón y el mensaje actuales. También rechaza saltos de línea: motivos y notas son de un renglón, como el campo «Motivo» del celular.
- **Fuera:** `InviteMemberHandler` reintenta una vez y envía un correo dentro de la transacción; repetirla lo enviaría otra vez.

## Risks

- Los pagos usan este reintento: las pruebas de pagos, reversas y cobros a la vez deben pasar sin cambios.
- Las carreras dependen de la máquina: los números se midieron con una base pequeña y local.

## Files

- Nuevos: `Shared.Infrastructure/Persistence/SerializableTransaction.cs` (movido), `Shared.Infrastructure/Validation/PlainTextRules.cs`.
- People: los handlers de registrar, vincular, cambiar vínculo, desvincular, corregir, editar y borrar jugador, borrar acudiente y autorización; validadores de registrar, vincular y corregir.
- Tenancy: `RevokeInvitation`, `SaveLegalProfile`; validadores de crear y renombrar academia, unirse y datos legales.
- Billing: `CreateConcept`, los handlers que ya usan el reintento, `PlayerCharges`, `IPlayerCharges`; `ConceptRules`, `PackageRules` y validadores de pago, reversa y quitar cobros.
- Migración: ninguna.
