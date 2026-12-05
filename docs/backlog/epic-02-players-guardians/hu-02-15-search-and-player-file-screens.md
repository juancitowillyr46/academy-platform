# HU-02.15 Pantallas de buscar y ficha del jugador
MVP · M · Depende de: HU-10.05, HU-02.08, HU-02.04, HU-02.09, HU-02.11

Épica: [EP-02](README.md) · Estado: ver la tabla de la épica

**Descripción:** como miembro, quiero buscar a un jugador desde el celular y ver su ficha con sus acudientes, para atender rápido a una familia en la cancha.

**Criterios de aceptación**
1. `[M]` Dado un texto en "Buscar", entonces la lista muestra los jugadores que coinciden por nombre o documento (HU-02.08), con su edad, su acudiente principal, su estado y el aviso "Falta autorización de datos" si no tiene una vigente; por defecto solo los activos, con el filtro "Todos" para ver el resto. La lista carga más al bajar.
2. `[M]` Dado un jugador, cuando lo toco, entonces veo su ficha en este orden: datos del jugador, acudientes (con llamar y escribir por WhatsApp si tienen celular) y, cuando exista EP-05, lo pendiente por pagar.
3. `[M]` Dado un owner o admin, cuando abro "Más" en la ficha, entonces puedo corregir los datos (HU-02.16), hacer principal a otro acudiente (HU-02.04), quitar un acudiente (HU-02.09) o borrar al jugador (HU-02.11); quitar y borrar piden confirmación y dicen su consecuencia.
4. `[M]` Dado un STAFF o VIEWER, entonces no ve las acciones que no puede hacer; un VIEWER no ve documentos ni celulares (como la API).
5. `[M]` Dado un error de la API (por ejemplo, 409 al borrar un jugador con autorización vigente), entonces la pantalla muestra el mensaje en español de `packages/domain` y la ficha no cambia.
6. `[Int]` Dada la búsqueda (HU-02.08), entonces cada jugador trae `hasActiveConsent` (si tiene una autorización GENERAL vigente), y el filtro `withoutConsent=true` devuelve solo los que no la tienen, para el aviso del inicio ("3 jugadores sin autorización de datos"). Otra academia no cuenta.
7. `[M]` Las pantallas siguen el sistema de diseño de [6.5](../../conventions.md#65-convenciones-del-móvil-expo--react-native) en modo claro y oscuro, con estados de carga, vacío ("No hay jugadores con ese nombre") y error.

**Contrato:** `GET /api/v1/tenants/{tenantId}/players` (HU-02.08) agrega `hasActiveConsent` a cada jugador y el filtro `withoutConsent`. Usa además `GET /players/{playerId}`, `PATCH` y `DELETE /players/{playerId}/guardians/{guardianId}` y `DELETE /players/{playerId}`.

**Notas técnicas:** pantallas 4, 5 y 7 de los bocetos. Lo que todavía no da la API queda fuera y lo agrega su historia: acudientes en la búsqueda y ficha del acudiente (HU-02.14), deuda en la lista y en la ficha (EP-05). Pruebas: integración para el criterio 6; el resto, revisión manual en el celular (6.3). Toca datos de menores (autorización): historia delicada. El aviso de autorización en la lista lo decidió el Product Owner (2026-12-04).

**Impacto en arquitectura:** —
**Impacto en documentación:** [3.5](../../architecture.md#35-reparto-de-funcionalidades-móvil-y-web) (pantallas construidas).
