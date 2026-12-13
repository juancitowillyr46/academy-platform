# Design: HU-02.23

## Context

`RegisterPlayerHandler` guarda todo con un solo `SaveChanges` y reintenta ante `23505` y `40P01`. Hoy `PlayerData` no trae los opcionales, el validador rechaza `phone` con `existingGuardianId` y el handler ignora el celular enviado cuando el documento del acudiente ya existe. Las políticas RLS de `people` ya permiten a OWNER, ADMIN y STAFF actualizar; la de inserción de `player_positions` solo dejaba a OWNER y ADMIN.

## Goals / Non-Goals

**Goals:** criterios 1 a 5.
**Non-Goals:** la autorización en la misma llamada (sigue en `POST /consents`), paquete y cobros (HU-04.03), foto.

## Decisions

**Contrato**: `POST /api/v1/tenants/{tenantId}/players` (OWNER, ADMIN, STAFF) → 201 + `Location`.

```
{ player: { firstName, lastName, birthDate, documentType, documentNumber,
            gender?, joinedAt?, phone?, email?, primaryPosition?, otherPositions?, dominantFoot?, leagueCardNumber? },
  guardian: { existingGuardianId, phone? } | { firstName, lastName, documentType, documentNumber, phone, email? } | null,
  relationship }
→ { playerId, guardianId, relationship, isPrimary }
```

Errores: 400 `VALIDATION_ERROR` · 401 `UNAUTHENTICATED` · 403 `INSUFFICIENT_ROLE` / `TENANT_SUSPENDED` · 404 `RESOURCE_NOT_FOUND` · 409 `DOCUMENT_ALREADY_EXISTS` / `GUARDIAN_PHONE_REQUIRED`.

- **Celular del principal en dos niveles.** El validador solo revisa su formato: que haga falta depende de lo guardado (también cuando el acudiente se encuentra por documento, criterio 4), así que lo decide el handler con la persona leída. Persona nueva sin celular → 400 en `player.phone` (`SELF`) o `guardian.phone`; persona existente sin celular → 409 `GUARDIAN_PHONE_REQUIRED`.
- **STAFF inserta posiciones**: se amplía `player_positions_insert` con la migración `AllowStaffToAddPositions`; `update` y `delete` no cambian y `PATCH /players` sigue siendo de OWNER y ADMIN. La base no distingue «al inscribir»: esa barrera la pone la API.
- **Solo completar vacíos** (`??=`) en género, celular, correo y fecha de nacimiento; nunca reemplazar.
- **Reglas de formato** iguales a las de `PATCH /players` y `PATCH /people`; `joinedAt` no futura ni anterior a la fecha de nacimiento que queda guardada; sin `joinedAt`, hoy en la zona de la academia.
- **Posiciones**: las mismas reglas de `PATCH /players` (`primaryPosition` y `otherPositions` van juntas); filas `PlayerPosition` en el mismo `SaveChanges`.
- `otherPositions` sin `primaryPosition` → 400; `primaryPosition` sin `otherPositions` se acepta como lista vacía.
