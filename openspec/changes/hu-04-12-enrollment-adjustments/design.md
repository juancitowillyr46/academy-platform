# Design

## Context

La app busca acudientes con `GET /guardians?documentType=&documentNumber=`, que solo devuelve acudientes. Al registrar o vincular, la API reutiliza a cualquier persona con ese documento y descarta los nombres enviados. `LinkGuardian` no completa el celular de una persona guardada. `EnrollmentResponse` solo nombra los conceptos mensuales.

## Goals / Non-Goals

**Goals:** los nueve criterios de la historia, sin tablas ni migraciones.

**Non-Goals:** buscar acudientes por nombre en estas pantallas; reemplazar datos guardados; quitar los parámetros de documento de `GET /guardians` (HU-02.14 los pide, aunque la app deje de usarlos).

## Contrato

**Inscripción.** `GET /api/v1/tenants/{tenantId}/players/{playerId}/enrollment` y las demás respuestas `EnrollmentResponse` agregan `concepts: [string]`. Estados y errores sin cambios.

**Personas por documento.** `GET /api/v1/tenants/{tenantId}/people/by-document?documentType=&documentNumber=` · OWNER, ADMIN, STAFF.

```json
{ "exact": { "id": "…", "firstName": "…", "lastName": "…", "documentType": "CC", "phone": null,
             "isPlayer": true, "isGuardian": false, "players": [{ "firstName": "…", "relationship": "MOTHER" }] },
  "otherTypes": [] }
```

200 siempre que la consulta sea válida (`exact: null` si no hay). Errores: 400 `VALIDATION_ERROR` (falta uno de los dos, tipo desconocido, más de 100 caracteres o caracteres de control) · 401 `UNAUTHENTICATED` · 403 `INSUFFICIENT_ROLE` · 404 en la ruta de otra academia.

**Registrar y vincular.** `POST /players` y `POST /players/{playerId}/guardians`: peticiones sin cambios; el 400 de acudiente menor agrega `guardian.documentNumber` o `documentNumber`.

## Decisions

- **Slice nuevo** `People/Features/FindPersonByDocument/`, en lugar de ampliar `/guardians`: esa lista es de acudientes y la usa «Buscar».
- **Adultos:** se leen las pocas personas con ese número (una por tipo como máximo) y se filtran con `Age.IsAdult` y la fecha de la academia. Restar 18 años en la consulta daría otro resultado para quien nació un 29 de febrero.
- **Menor exacto:** responde igual que un documento que no existe. El rechazo llega al guardar.
- **`otherTypes`** devuelve todos los tipos; la app avisa solo con los que ofrece para un acudiente.
- **`players`** son los nombres de pila y parentescos de los jugadores a cargo, como ya entrega la lista de acudientes.
- **Conceptos:** nombres de los ítems y de los cobros no anulados, sin repetir por concepto, en orden alfabético; un concepto borrado conserva su nombre (sin apagar el filtro de academia).
- **Tarjeta y detalle:** la tarjeta sigue en `billing/components`; el detalle es la pantalla `billing/screens/enrollment-screen` en `players/[playerId]/enrollment`, y la ruta le pasa el jugador como a «Quitar cobros», porque una feature no importa otra. No cambia la API: la tarjeta cuenta `concepts` y el detalle lee `recurringItems` (el precio ya incluye la cantidad) y `charges`. No muestra hasta cuándo dura una promoción: no está en el boceto.
- **Celular al vincular:** `person.Phone ??= request.Phone` solo si la persona aún no es acudiente. A un acudiente guardado sin celular se le sigue respondiendo `GUARDIAN_PHONE_REQUIRED` (HU-02.13); su celular se cambia en «Editar». El validador exige celular cuando recibe avisos, así que la app envía el guardado.
- **App:** `useGuardianByDocument` pasa a ser `usePersonByDocument`. Si es acudiente, se envía `existingGuardianId` como hoy. Si no, se envían el documento y los nombres guardados al armar la petición, sin escribirlos en los campos, para que al cambiar de documento no queden.

## Risks / Trade-offs

- Quien registra personas puede saber de quién es un documento de un adulto, aunque no sea acudiente. Ya podía hallar a los jugadores por documento completo en «Buscar».
- El número viaja en la URL, como en la búsqueda actual. No se ha verificado qué registran los logs del servidor de esa URL.
- El aviso no cubre a quien está guardado con TI o RC y llega con CC.
