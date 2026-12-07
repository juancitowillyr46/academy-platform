# HU-02.21 Registrar la autorización de datos desde la ficha
MVP · S · Depende de: HU-02.02, HU-02.19

Épica: [EP-02](README.md) · Estado: ver la tabla de la épica

Cambio: openspec/changes/hu-02-21-register-consent-from-player-file

**Descripción:** como owner, admin o staff, quiero ver en la ficha si un jugador tiene autorización de datos y registrarla ahí mismo cuando falte, para ponerme al día con la familia sin buscar otra pantalla.

**Criterios de aceptación**
1. `[Int]` Dada la ficha (`GET /players/{playerId}`), entonces trae `hasActiveConsent`: `true` si tiene una autorización GENERAL sin revocar, `false` si no; para un VIEWER, que no puede leer autorizaciones, `null`.
2. `[M]` Dada la ficha (boceto 5), entonces "Datos del jugador" muestra "Autorización de datos: Sí" o "No", en texto normal, sin aviso rojo; un VIEWER no ve la fila.
3. `[M]` Dado "No" y un owner, admin o staff, cuando toca el ícono junto a la autorización, entonces se abre la hoja "Autorización de datos de <nombre>" (boceto 5b) con "Quién la da" (lista con sus acudientes, el principal elegido) y "Cómo la dio" ("Firmó en papel" o "Por WhatsApp"); "Registrar autorización" la guarda (`POST /consents`, propósito GENERAL) y la ficha muestra "Sí" con el aviso "Autorización registrada".
4. `[M]` Dado un error al registrar, entonces la hoja muestra el mensaje en español y deja reintentar; la ficha no cambia.
5. `[Unit]` Dada la hoja, entonces envía la versión de la política fija de `packages/domain` ("1.0"), el canal `PAPER` o `WHATSAPP` según la opción y el acudiente elegido.

**Contrato:** `GET /api/v1/tenants/{tenantId}/players/{playerId}` agrega `hasActiveConsent` (`null` para VIEWER). Usa `POST /api/v1/tenants/{tenantId}/consents` (HU-02.02) sin cambios.

**Notas técnicas:** reemplaza los criterios 7 y 8 de HU-02.17 (la autorización en la ficha), que pasan aquí por el cambio de alcance del flujo 31; "Sí/No" y el ícono los decidió el Product Owner en los bocetos (2026-12-06). La versión de la política la envía la app sin que la API la compruebe (HU-02.02); `tenant_legal_profiles.data_policy_version` existe pero no se expone: decisión del 2026-12-06, valor fijo "1.0" en `packages/domain` hasta resolver la sección 9 de [open-questions.md](../../open-questions.md) (qué texto firma la familia). Prueba unitaria solo del criterio 5, porque decide qué se envía (6.3). Toca la autorización de datos de menores: historia delicada.

**Impacto en arquitectura:** —
**Impacto en documentación:** [open-questions.md](../../open-questions.md) sección 9 (versión del texto de la autorización).
