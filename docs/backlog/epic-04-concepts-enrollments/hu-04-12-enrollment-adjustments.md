# HU-04.12 Ajustes de la inscripción tras probarla en el celular
MVP · M · Depende de: HU-04.11, HU-04.10, HU-02.14, HU-02.16

Épica: [EP-04](README.md) · Estado: ver la tabla de la épica

Spec: openspec/specs/enrollments, openspec/specs/mobile-players, openspec/specs/players

**Descripción:** como owner, admin o staff, quiero ver de un vistazo que un jugador está inscrito, consultar aparte qué se le cobra y saber de quién es un documento antes de inscribirlo o agregarlo como acudiente, para no confundirme ni registrar mal a una persona.

**Criterios de aceptación**
1. `[Int]` Dada una inscripción, cuando la consulto, entonces recibo los nombres de sus conceptos (mensuales y de una sola vez), sin repetir y sin contar lo anulado.
2. `[M]` Dada la ficha de un jugador inscrito, entonces «Inscripción» es una tarjeta de tamaño fijo que dice «Inscrito desde {fecha}» y debajo el paquete, «N conceptos» o «Sin cobros asignados» (con «Asignar cobros»), sin listar conceptos ni mostrar el día de cobro (bocetos 5, 5f y 5c). Reemplaza HU-04.10 criterio 1.
3. `[Int]` Dado un tipo y número de documento, cuando un owner, admin o staff lo consulta, entonces recibe el adulto (o sin fecha de nacimiento) con ese documento exacto, sea o no acudiente, con sus jugadores a cargo y si es jugador, y los adultos con el mismo número y otro tipo. Nunca menores, personas borradas ni de otra academia; un VIEWER recibe 403.
4. `[M]` En «Inscribir» y «Agregar acudiente», si el documento es de un adulto que aún no es acudiente, se muestra y se usan sus datos; solo se pide el celular si le falta (boceto 12g).
5. `[M]` En «Inscribir» y «Agregar acudiente», si no hay documento exacto pero un adulto tiene ese número con otro tipo de los que se ofrecen para un acudiente, se avisa con el botón «Cambiar a {tipo}»; se puede seguir sin cambiar (boceto 12f).
6. `[Int]` `[M]` Dado el documento de un menor como acudiente, entonces no se registra nada y «El acudiente debe ser mayor de edad.» sale en el documento del acudiente, sin mostrar datos del menor.
7. `[Int]` Dada una persona sin celular que aún no es acudiente, cuando la agrego con un celular, entonces el celular queda guardado en sus datos y queda vinculada.
8. `[M]` En todos los formularios, la nota bajo el título dice «Completa los datos marcados con *.» (reemplaza el texto de HU-02.19).
9. `[M]` Dada la tarjeta de un jugador con cobros, cuando la toco, entonces veo «Inscripción» con «Cada mes, el día N» y sus conceptos mensuales con precio, «Al inscribirse» con los cobros de la inscripción y, si soy owner o admin, «Quitar cobros»; al quitarlos vuelvo a la ficha (bocetos 5g y 5e).

**Contrato**
- `GET /api/v1/tenants/{tenantId}/players/{playerId}/enrollment` (y las respuestas que devuelven la inscripción) agrega `concepts: [string]`.
- `GET /api/v1/tenants/{tenantId}/people/by-document?documentType=&documentNumber=` (OWNER, ADMIN, STAFF) → 200 `{ exact: persona | null, otherTypes: [persona] }`, con persona `{ id, firstName, lastName, documentType, phone, isPlayer, isGuardian, players: [{ firstName, relationship }] }`.
- Errores: 400 `VALIDATION_ERROR` · 401 `UNAUTHENTICATED` · 403 `INSUFFICIENT_ROLE`
- `POST /players` y `POST /players/{playerId}/guardians`: el error de acudiente menor agrega el campo del documento (`guardian.documentNumber` y `documentNumber`). Las peticiones no cambian: con una persona que no es acudiente, la app envía su documento y sus nombres guardados. Al vincular, el celular enviado completa a quien no lo tiene, sin reemplazar el guardado.

**Notas técnicas:** bocetos 5, 5c, 5e, 5f, 5g, 12f y 12g, aprobados el 2026-12-13; el detalle usa lo que ya entrega la inscripción; «Agregar acudiente» usa las mismas tarjetas de 12f y 12g, sin bocetos propios (decisión del Product Owner, 2026-12-13). Amplía a quién alcanza la búsqueda por documento (antes solo acudientes, HU-02.14), incluidos adultos que son jugadores; los menores quedan fuera (decisión del Product Owner, 2026-12-13). Datos personales: historia delicada. Sin tablas ni migración. El criterio 7 es la única excepción a HU-02.03 criterio 3 (reutilizar sin cambiar datos): solo completa un celular vacío de quien aún no es acudiente.
**Impacto en arquitectura:** —
**Impacto en documentación:** [6.5](../../conventions.md) (texto de la nota).
