# HU-02.23 Registrar en una sola llamada todos los datos de la inscripción
MVP · M · Depende de: HU-02.01, HU-02.05, HU-02.13, HU-02.20

Épica: [EP-02](README.md) · Estado: ver la tabla de la épica

Cambio: openspec/changes/hu-02-23-register-full-enrollment

**Descripción:** como owner, admin o staff, quiero que el registro del jugador guarde de una vez todos sus datos y el celular del acudiente principal, para no dejar fichas a medias.

**Criterios de aceptación**
1. `[Int]` Dado un registro con género, "en la academia desde", celular, correo, posiciones, pie dominante o carné del jugador, entonces se guardan en la misma transacción → 201. Todos son opcionales; sin fecha de ingreso es la de hoy.
2. `[Unit]` `[Int]` Dado un dato opcional mal escrito, posiciones que no cumplen HU-02.05 o una fecha de ingreso futura o anterior al nacimiento, entonces responde 400 `VALIDATION_ERROR` con el campo y nada cambia.
3. `[Unit]` `[Int]` Dado un jugador que es su propio acudiente (`SELF`) sin celular guardado ni enviado, entonces no se registra: 400 `VALIDATION_ERROR` en `player.phone` si la persona es nueva, 409 `GUARDIAN_PHONE_REQUIRED` si ya existe.
4. `[Int]` Dado un acudiente ya registrado sin celular (por `existingGuardianId` o por documento), cuando registro sin enviarlo, entonces responde 409 `GUARDIAN_PHONE_REQUIRED` y nada cambia; con el celular, se guarda en sus datos → 201.
5. `[Int]` Dada una persona ya registrada, entonces sus datos guardados no cambian: solo se completan los que estaban vacíos.
6. `[Int]` Dado un STAFF, cuando registra con posiciones, entonces se guardan → 201; después sigue sin poder cambiarlas ni borrarlas (HU-02.05).

**Contrato**
- Sin rutas nuevas. `POST /api/v1/tenants/{tenantId}/players`:
  - `player` agrega, opcionales: `gender`, `joinedAt`, `phone`, `email`, `primaryPosition`, `otherPositions`, `dominantFoot`, `leagueCardNumber`.
  - `guardian.phone` se acepta junto con `existingGuardianId`.
- Errores: 409 `GUARDIAN_PHONE_REQUIRED` (ya existe en el catálogo).

**Notas técnicas:** sin tablas nuevas; una migración deja que STAFF inserte en `player_positions` (decisión del Product Owner, 2026-12-12), cambiar y borrar siguen siendo de OWNER y ADMIN. Toca datos de menores: historia delicada. El celular del principal es obligatorio (decisión del Product Owner, 2026-12-12); las reglas de opcionales son las de `PATCH /players/{playerId}` y `PATCH /people/{personId}`.

**Impacto en arquitectura:** —
**Impacto en documentación:** [5.4 y 5.5](../../data-model.md) (el celular del acudiente principal es obligatorio al registrar; STAFF inserta posiciones) y HU-02.01 (un adulto sin celular ya no es válido).
