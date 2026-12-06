# HU-02.17 Pantallas de inscribir: jugador, acudiente y autorización
MVP · M · Depende de: HU-02.15, HU-02.01, HU-02.02

Épica: [EP-02](README.md) · Estado: ver la tabla de la épica

**Descripción:** como owner, admin o staff, quiero inscribir a un jugador con su acudiente y su autorización de datos desde el celular, en pocos pasos, para hacerlo en la cancha mientras la familia está presente.

**Criterios de aceptación**
1. `[M]` Dado "Inscribir" en el inicio, entonces el paso 1 pide los datos del jugador y el paso 2 los del acudiente principal, su parentesco y la autorización de datos ("Firmó en papel", "Por WhatsApp" o "Aún no").
2. `[M]` Dado el paso 2 completo, cuando toco "Inscribir", entonces se registra el jugador con su acudiente (HU-02.01) y, si eligió una forma de autorización, la autorización (HU-02.02); termina en la ficha del jugador con el mensaje "Jugador inscrito".
3. `[Unit]` Dado "Aún no", entonces no se envía la autorización y la ficha queda con el aviso de autorización pendiente.
4. `[M]` Dado que la autorización falla después de registrar al jugador, entonces el jugador queda inscrito, la app lo dice y deja reintentar la autorización desde la ficha; no se registra dos veces.
5. `[M]` Dado un error en un campo, entonces vuelve al paso donde está el campo, con el mensaje en el campo y sin perder lo escrito.
6. `[M]` Las pantallas siguen el sistema de diseño de 6.5: indican el paso ("Paso 1 de 2"), un botón principal "Continuar", sin barra inferior; volver atrás conserva lo escrito.
7. `[M]` Dada la ficha de un jugador, entonces los datos del jugador muestran "Autorización de datos": "Vigente, de <quien la dio>" o "Falta", como en la pantalla 5 de los bocetos; un VIEWER no la ve.
8. `[Int]` Dada la ficha (`GET /players/{playerId}`), entonces trae la autorización GENERAL vigente (fecha y nombre de quien la dio) o `null` si no tiene; para un VIEWER, que no puede leer autorizaciones, siempre `null`.

**Contrato:** sin rutas nuevas. `GET /players/{playerId}` agrega la autorización GENERAL vigente (`null` para VIEWER). Usa `POST /players` y `POST /consents`.

**Notas técnicas:** pantallas 11 y 12 de los bocetos. Los criterios 7 y 8 vienen de la prueba de HU-02.15 en el celular (2026-12-06): el Product Owner decidió mostrar la autorización en la ficha aquí, donde ya se registra y se reintenta. El paso 3 (paquete y cobros) lo agrega EP-04; el contador pasa entonces a "de 3". Buscar al acudiente por documento ("Ya está registrado") llega con HU-02.14. Prueba unitaria solo del criterio 3, porque decide qué llamadas se hacen (6.3).

**Impacto en arquitectura:** —
**Impacto en documentación:** —
