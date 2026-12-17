## Purpose

Lo que el administrador de plataforma ve y hace sobre las academias sin ser miembro ni acceder a sus datos.

## ADDED Requirements

### Requirement: The platform admin lists all academies
`GET /api/v1/platform/tenants` SHALL responder 200 al administrador de plataforma con todas las academias, de la más nueva a la más antigua y paginadas, cada una con `id`, `name`, `slug`, `status`, `createdAt`, `ownerEmail` y `ownerInvitation` (`PENDING`, `EXPIRED` o `null` si el dueño ya es miembro).

#### Scenario: [Int] Lista con los tres casos de dueño
- **WHEN** hay una academia con dueño miembro, otra con invitación pendiente y otra con invitación vencida
- **THEN** llegan las tres, ordenadas por fecha, con su correo y `ownerInvitation` `null`, `PENDING` y `EXPIRED`

### Requirement: The list is searched and filtered
`search` SHALL devolver las academias cuyo nombre contiene el texto, sin distinguir mayúsculas, y `status` las de ese estado; sin coincidencias, 200 con `items` vacío. Un `status` desconocido o un `search` de más de 100 caracteres SHALL responder 400 `VALIDATION_ERROR`.

#### Scenario: [Int] Búsqueda, filtro y sin resultados
- **WHEN** se lista con parte del nombre en otra capitalización, con `status=SUSPENDED`, con un texto que no existe y con una página más allá del final
- **THEN** vuelven solo las que corresponden; las dos últimas, `items` vacío con el `totalCount` correcto

### Requirement: Only platform admins list academies
Cualquier otro usuario, aunque sea owner de una academia, SHALL recibir 403 `INSUFFICIENT_ROLE`; sin sesión, 401. La base SHALL no entregar la lista a quien no es administrador, ni a `anon` ni a `authenticated`.

#### Scenario: [Int] Otros no obtienen la lista
- **WHEN** un owner llama a la ruta, alguien llama sin sesión, `app_api` ejecuta la función con la sesión de un owner y `anon` o `authenticated` intentan ejecutarla
- **THEN** 403, 401, cero filas y permiso denegado

### Requirement: The list gives no other academy data
La respuesta SHALL no incluir personas, miembros, cobros, motivo de suspensión ni tokens, y el administrador SHALL seguir sin poder leerlos.

#### Scenario: [Int] Nada más que la lista
- **WHEN** el administrador lista y después pide una ruta de una academia
- **THEN** cada elemento trae solo esos siete campos y la ruta de la academia responde 404
