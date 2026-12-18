# HU-02.25 Avisar al escribir el documento de un jugador ya registrado
MVP · S · Depende de: HU-02.10, HU-02.17, HU-02.24

Épica: [EP-02](README.md) · Estado: ver la tabla de la épica

Spec: openspec/specs/players
Spec: openspec/specs/mobile-players

**Descripción:** como owner, admin o staff, quiero saber mientras escribo el documento de un jugador que ya hay un jugador con ese documento, para no llenar toda la inscripción y enterarme al final. Además, los avisos de dato repetido (documento y celular) se ven iguales.

**Criterios de aceptación**
1. `[Int]` Dado un tipo y número de documento, cuando owner, admin o staff consulta si está en uso, entonces responde `{ inUse: true, otherType: null }` solo si es de un jugador vigente de la academia con ese mismo tipo y número. No cuentan los acudientes que no son jugadores, los borrados, otra academia ni el jugador de `exceptPlayerId`. El número se normaliza como al guardar.
2. `[Int]` Dado un número que un jugador tiene con otro tipo (por ejemplo RC, al consultar TI), entonces responde `{ inUse: false, otherType: "RC" }`. Si hay varios tipos, devuelve uno. Si nadie lo tiene, `{ inUse: false, otherType: null }`.
3. `[Int]` La respuesta nunca trae nombres, ids ni otros datos del jugador. VIEWER recibe 403. Un tipo desconocido o un número mal escrito responde 400 `VALIDATION_ERROR`. Con el token de la academia A no se ven los jugadores de B.
4. `[Int]` Dada una inscripción con el documento de un jugador existente, entonces sigue respondiendo 409 `DOCUMENT_ALREADY_EXISTS`, ahora con el mensaje «Existe un jugador con ese documento.».
5. `[M]` En «Inscribir», paso 1, al dejar de escribir el documento (400 ms, como el celular) sale una tarjeta ámbar con ícono de alerta:
   - mismo tipo y número: «Existe un jugador con ese documento» y «Búscalo en lugar de inscribirlo de nuevo.», y «Continuar» no avanza hasta cambiarlo (boceto 11e);
   - mismo número con otro tipo: «Existe un jugador con ese documento» y «Está registrado como RC.», y se puede seguir (boceto 11f).
6. `[M]` En «Editar datos» del jugador pasa lo mismo, enviando `exceptPlayerId` con el jugador que se edita: su propio documento no avisa. Si el documento es de un acudiente que no juega, no se revisa al escribir; la API lo rechaza al guardar, como hoy, con el mensaje debajo del campo.
7. `[M]` El aviso de celular de otro acudiente, en «Inscribir», «Agregar acudiente», «Editar acudiente» y «Editar datos», pasa al mismo formato: tarjeta ámbar con ícono de alerta, «Ese celular ya es de otro acudiente» y «Escribe otro número.», sin borde rojo en el campo. El que sale encima del botón cuando el número guardado no está en el formulario usa la misma tarjeta (bocetos 9b y 24, punto 7). Los tres avisos usan un solo componente.

**Contrato**
- `GET /api/v1/tenants/{tenantId}/players/document-in-use?documentType=TI&documentNumber=1098765432&exceptPlayerId={uuid?}` → 200 `{ "inUse": bool, "otherType": "RC" | null }` (OWNER, ADMIN, STAFF).
- `POST /api/v1/tenants/{tenantId}/players` (HU-02.01): el 409 `DOCUMENT_ALREADY_EXISTS` dice «Existe un jugador con ese documento.». No cambia el código.
- `PATCH /people/{personId}` no cambia: sigue con «Ya hay otra persona con ese documento.», porque puede ser un acudiente.

**Notas técnicas:**
- Decisión del Product Owner (2026-12-17): solo se revisan jugadores. En «Inscribir», si el documento es de un acudiente que no juega, la API reutiliza a esa persona y no hay error.
- Es un slice nuevo en People. Valida tipo y número como `FindPersonByDocument` (no la reutiliza: esa solo busca adultos y devuelve datos que aquí sobran). Normaliza con `PersonQueries.NormalizeDocument`.
- La API vuelve a revisar al guardar, porque dos inscripciones pueden llegar a la vez.
- Probar documentos solo dice si existe un jugador con ese número, dentro de la academia y para roles que ya pueden buscar jugadores (minimización, Ley 1581). Datos de menores: historia delicada.

**Bocetos:** aprobados por el Product Owner el 2026-12-17: 9b (ajustado), 11e y 11f (nuevos) y 24 (puntos 2 y 7).

**Impacto en arquitectura:** —
**Impacto en documentación:**
- Contrato en el [README de EP-02](README.md).
- Mensaje de `DOCUMENT_ALREADY_EXISTS` en el catálogo de [6.2](../../conventions.md) si lo nombra.
