# HU-02.16 Pantallas de corregir datos y agregar acudiente
MVP · S · Depende de: HU-02.15, HU-02.10, HU-02.12, HU-02.03

Épica: [EP-02](README.md) · Estado: ver la tabla de la épica

**Descripción:** como owner o admin, quiero corregir los datos de un jugador y, con mi equipo, agregarle un acudiente desde el celular, para mantener la ficha al día sin un computador.

**Criterios de aceptación**
1. `[M]` Dado un owner o admin, cuando corrijo nombres, documento o fecha de nacimiento y guardo, entonces vuelvo a la ficha con los datos nuevos y el mensaje "Datos corregidos" (HU-02.10).
2. `[M]` Dado un owner o admin, cuando cambio el estado (activo, inactivo, graduado), entonces queda guardado y la ficha lo muestra (HU-02.12).
3. `[M]` Dado un owner, admin o staff, cuando agrego un acudiente con documento, nombre, celular, parentesco y si recibe avisos, entonces queda en la ficha (HU-02.03).
4. `[M]` Dado un campo mal escrito o un error de la API (documento repetido, celular inválido), entonces el mensaje aparece en el campo y dice cómo corregirlo; los datos escritos no se pierden.
5. `[M]` Las pantallas siguen el sistema de diseño de 6.5: un campo por línea, teclado numérico en documento y celular, botón principal abajo con el verbo de la acción, sin barra inferior.

**Contrato:** sin rutas nuevas. Usa `PATCH /people/{personId}`, `PATCH /players/{playerId}` y `POST /players/{playerId}/guardians`.

**Notas técnicas:** pantallas 8 y 9 de los bocetos. Los documentos PPT, PEP y extranjero, el celular y el correo opcionales y "Ya está registrado, se usan sus datos" llegan con HU-02.13 y HU-02.14, que amplían estas pantallas. Pruebas: solo revisión manual (6.3).

**Impacto en arquitectura:** —
**Impacto en documentación:** —
