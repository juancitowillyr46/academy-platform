## Context

- **Verificado:** la API envía `code`, `traceId` y, en `VALIDATION_ERROR`, `errors` con claves camelCase con puntos (`player.firstName`), que coinciden con los nombres de React Hook Form. Los mensajes de FluentValidation salen en español (`LanguageManager.Culture = es`). Los únicos códigos de la API fuera de 6.2 (`NOT_PLATFORM_ADMIN`, `TENANT_NOT_FOUND`) son resultados internos de funciones de la base, no llegan al cliente.
- **Sin contrato:** la historia consume los errores que ya define 6.2. Con HU-10.02, el tipo del Problem Details sale del cliente generado.

## Goals / Non-Goals

**Goals:** mensaje por `code`, genérico con `traceId`, errores en los campos, aviso de 401.

**Non-Goals:** sesión y login (HU-10.03), pantalla de error, reintentos, sin conexión.

## Decisions

- **`packages/domain/src/errors/`:** `errorMessages` (un mensaje por cada `code` de 6.2), `toUserMessage(problem)` y `fieldErrors(problem)` (primer mensaje de cada clave de `errors`). Son funciones puras, sin React, para que la web las reuse. Una respuesta que no es Problem Details (sin `code`) da el mensaje genérico sin código.
- **`shared/errors/apply-field-errors.ts`:** llama a `setError` de React Hook Form con cada campo. Se agrega `react-hook-form` (6.5 ya lo elige).
- **401:** `createApiClient` recibe `onUnauthorized`; el middleware de respuesta lo llama ante un 401. HU-10.03 le pasa el cierre de sesión y la navegación al login.
- **Mensajes** (revisar):

| code | Mensaje |
|---|---|
| (desconocido) | Algo salió mal. Si se repite, comparte este código con soporte: {traceId} |
| VALIDATION_ERROR | Revisa los datos marcados. |
| UNAUTHENTICATED | Tu sesión terminó. Inicia sesión de nuevo. |
| INSUFFICIENT_ROLE | No tienes permiso para hacer esto. |
| TENANT_SUSPENDED | La academia está suspendida. Comunícate con soporte. |
| EMAIL_NOT_CONFIRMED | Confirma tu correo antes de continuar. |
| INVITATION_EMAIL_MISMATCH | Esta invitación es para otro correo. |
| PLAN_FEATURE_DISABLED | Tu plan no incluye esta función. |
| RESOURCE_NOT_FOUND | No encontramos lo que buscas. |
| METHOD_NOT_ALLOWED | Esta acción no está disponible. |
| CHARGE_ALREADY_PAID | Este cobro ya está pagado. |
| ALLOCATION_EXCEEDS_BALANCE | El valor supera el saldo pendiente. |
| PAYER_NOT_LINKED | Quien paga no es acudiente de este jugador. |
| PAYMENT_ALREADY_INVOICED | Este pago ya tiene factura. |
| SLUG_TAKEN | Ese identificador ya está en uso. |
| ALREADY_MEMBER | Esa persona ya es miembro de la academia. |
| MEMBER_DISABLED | Ese miembro está desactivado. |
| LAST_OWNER | La academia necesita al menos un dueño. |
| DOCUMENT_ALREADY_EXISTS | Ya existe una persona con ese documento. |
| GUARDIAN_NOT_LINKED | Ese acudiente no está vinculado al jugador. |
| GUARDIAN_ALREADY_LINKED | Ese acudiente ya está vinculado al jugador. |
| GUARDIAN_IS_PRIMARY | No puedes quitar al acudiente principal. Elige otro primero. |
| GUARDIAN_HAS_CONSENTS | Ese acudiente tiene autorizaciones vigentes. |
| PERSON_MUST_BE_ADULT | Esta persona debe ser mayor de edad. |
| PLAYER_HAS_CONSENTS | Este jugador tiene autorizaciones vigentes. |
| GUARDIAN_IN_USE | Ese acudiente sigue vinculado a un jugador. |
| PERSON_HAS_OTHER_ROLE | Esta persona también es jugador o acudiente. |
| CONSENT_ALREADY_EXISTS | Esa autorización ya está registrada. |
| NO_PENDING_INVITATION | No hay una invitación pendiente. |
| JERSEY_NUMBER_TAKEN | Ese número de camiseta ya está asignado. |
| VENUE_NAME_TAKEN | Ya existe una sede con ese nombre. |
| VENUE_IN_USE | Esa sede está en uso. |
| SCHEDULE_TEMPLATE_IN_USE | Ese horario está en uso. |
| INVITATION_EXPIRED | La invitación venció. Pide una nueva. |
| SCHEDULE_OVERLAP | El horario se cruza con otro. |
| CONCURRENCY_CONFLICT | Alguien cambió estos datos. Recarga e intenta de nuevo. |
| PLAN_LIMIT_REACHED | Llegaste al límite de tu plan. |
| RATE_LIMITED | Demasiados intentos. Espera un momento. |
| INTERNAL_ERROR | Algo salió mal. Si se repite, comparte este código con soporte: {traceId} |
| EMAIL_NOT_SENT | No pudimos enviar el correo. Intenta más tarde. |

## Archivos

- `packages/domain/src/errors/` (`messages.ts`, `problem.ts`, `index.ts`), `packages/domain/src/index.ts`.
- `apps/mobile/`: `src/shared/errors/apply-field-errors.ts`, `src/shared/api/client.ts`, `package.json`, `__tests__/errors.test.ts`.
- `pnpm-lock.yaml`.

## Migration Plan

Sin migraciones.

## Risks / Trade-offs

- [Los mensajes por defecto de FluentValidation pueden nombrar el campo en inglés (`'First Name' ...`)] → se revisa en la prueba manual de las pantallas; no se corrige aquí.
- [Un `code` nuevo en la API sin mensaje] → cae en el genérico con `traceId`; se agrega al catálogo con su historia.
- [`packages/domain` no tiene Jest propio] → sus pruebas corren en el Jest del móvil.
