# HU-02.17 Pantallas de inscribir: jugador, acudiente y autorización
MVP · M · Depende de: HU-02.02, HU-02.14, HU-02.15, HU-02.19, HU-02.21, HU-02.23

Épica: [EP-02](README.md) · Estado: ver la tabla de la épica

Cambio: openspec/changes/hu-02-17-enroll-player-screens

**Descripción:** como owner, admin o staff, quiero inscribir a un jugador con su acudiente y su autorización de datos desde el celular, en pocos pasos, para hacerlo en la cancha mientras la familia está presente.

**Criterios de aceptación**
1. `[M]` Dado "Inscribir" en el inicio (OWNER, ADMIN y STAFF; VIEWER no lo ve), entonces el paso 1 pide los datos del jugador y el paso 2 el acudiente principal, su parentesco y la autorización de datos ("Firmó en papel", "Por WhatsApp" o "Aún no") (bocetos 11, 11b y 12). En el paso 1, los datos opcionales se abren con «Agregar contacto» y «Agregar datos deportivos», cada uno bajo su título (boceto 11d).
2. `[M]` Dado el paso 2 completo, cuando toco "Inscribir", entonces se registra el jugador (HU-02.23) y, si eligió una forma, la autorización GENERAL (HU-02.02); termina en la ficha con "Jugador inscrito".
3. `[Unit]` Dado "Aún no", entonces no se envía la autorización.
4. `[M]` Dado que la autorización falla después de registrar, entonces la ficha dice "Jugador inscrito, pero no se guardó la autorización. Regístrala aquí"; no se registra dos veces.
5. `[M]` Dado un error en un campo, entonces vuelve al paso donde está, con el mensaje en el campo y sin perder lo escrito.
6. `[M]` Dado un acudiente ya registrado, entonces se muestran sus datos y, si le falta el celular, se pide y es obligatorio (bocetos 12b y 12c).
7. `[Unit]` `[M]` Dado un jugador de 18 años o más, entonces el paso 2 pregunta quién responde; "El mismo jugador" pide solo su celular (obligatorio) y la autorización; en los dos casos la autorización la da el jugador (bocetos 12d y 12e).
8. `[M]` Las pantallas siguen 6.5: "Paso 1 de 2", un botón principal, sin barra inferior; volver conserva lo escrito.
9. `[M]` Dado que se pierde la respuesta después de registrar, cuando reintento, entonces sale "Ya hay un jugador con ese documento" y no se duplica; la autorización se registra desde su ficha.
10. `[M]` Dado un campo con * vacío o cualquier campo mal escrito, entonces "Continuar" e "Inscribir" están deshabilitados; al salir del campo mal escrito se ve su mensaje. Con un acudiente, esperan a que termine la búsqueda por documento (boceto 11c).

**Contrato:** sin rutas nuevas. Usa `POST /players` y `POST /consents`.

**Notas técnicas:** bocetos 11 a 12e, aprobados el 2026-12-12; el 11d y los textos cortos, también el 2026-12-12. El botón deshabilitado es solo de Inscribir por ahora (decisión del Product Owner, 2026-12-12). El paso 3 (paquete y cobros, boceto 13) lo agrega HU-04.03 en el flujo 34. Pruebas unitarias solo de los criterios 3 y 7, porque deciden qué llamadas se hacen (6.3).

**Impacto en arquitectura:** —
**Impacto en documentación:** —
