# HU-02.18 Corregir el error 500 al registrar el mismo jugador a la vez
MVP · S · Depende de: HU-02.01

Épica: [EP-02](README.md) · Estado: ver la tabla de la épica

Cambio: openspec/changes/hu-02-18-concurrent-registration-error

**Descripción:** como owner, admin o staff, quiero que dos registros simultáneos del mismo jugador terminen siempre en "registrado" y "ya existe", para no ver un error del servidor ni dudar si quedó guardado.

**Criterios de aceptación**
1. `[Int]` Dados dos registros del mismo jugador a la vez, repetidos al menos 20 veces seguidas, entonces en cada repetición uno responde 201, el otro 409 `DOCUMENT_ALREADY_EXISTS`, y queda un solo jugador, una persona por documento y un vínculo. Nunca 500.
2. `[Int]` Dados dos jugadores distintos con el mismo acudiente nuevo a la vez, repetidos al menos 20 veces seguidas, entonces ambos responden 201 y queda un solo acudiente. Nunca 500.
3. `[Int]` Dado un error de la base que no sea un registro duplicado, entonces sigue respondiendo 500 sin datos internos (no se oculta como 409).

**Contrato:** sin cambios. `POST /api/v1/tenants/{tenantId}/players` (HU-02.01).

**Notas técnicas:** la prueba `RegisterPlayerTests.The_same_player_at_once` (criterio 11 de HU-02.01) falló una vez en CI el 2026-12-06 con `[Created, InternalServerError]` y pasó al repetirla, en CI y en local. El registro de CI no guarda la excepción del servidor, así que la causa no está comprobada. El manejador reintenta solo ante `23505` (único violado); otras causas posibles, sin verificar: un error distinto de PostgreSQL en la carrera (por ejemplo, una llave foránea o un bloqueo) o el quinto reintento agotado. La evaluación técnica empieza por reproducirlo en un ciclo y registrar la excepción. Hipótesis sin verificar (evaluación del flujo 31): un bloqueo mutuo (`40P01`) entre las dos inserciones de personas, que pueden quedar en orden contrario porque los ids v7 creados en el mismo milisegundo no tienen orden fijo. Decisión del Product Owner (2026-12-06): reproducir primero con las 20 repeticiones; si se confirma, el bloqueo mutuo entra en el mismo reintento. Resultado (2026-12-06): no se reprodujo con 20 repeticiones, ni con 100 repeticiones tres veces (600 carreras), ni con la suite completa (522 pruebas); además, el id del acudiente nuevo se crea después de una consulta a la base, así que las dos peticiones insertan en el mismo orden y la hipótesis pierde fuerza. Decisión del Product Owner: cerrar con las pruebas de 20 repeticiones y con la excepción del servidor (tipo, `SqlState` y mensaje) en el mensaje de la prueba que falle, para conocer la causa si vuelve a aparecer en CI; el reintento no cambia.
**Impacto en arquitectura:** —
**Impacto en documentación:** —
