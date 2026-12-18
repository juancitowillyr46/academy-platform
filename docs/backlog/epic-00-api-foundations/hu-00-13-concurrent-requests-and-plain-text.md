# HU-00.13 Responder bien a peticiones simultáneas y a textos inválidos
MVP · M · Depende de: HU-02.10, HU-02.11, HU-05.04

Épica: [EP-00](README.md) · Estado: ver la tabla de la épica

Cambio: openspec/changes/hu-00-13-concurrent-requests-and-plain-text

**Descripción:** como miembro de una academia, quiero que la API responda bien cuando varios guardamos a la vez o llega un texto inválido, para no ver errores del servidor ni dudar si algo quedó guardado.

**Criterios de aceptación**
1. `[Int]` Dadas 10 peticiones a la vez de una misma operación (inscribir jugador, vincular acudiente, corregir persona, borrar jugador, crear concepto o guardar datos legales), entonces cada una responde su éxito o su error de negocio, nunca 500, y no quedan datos duplicados ni a medias.
2. `[Int]` Dados 10 cambios a la vez de las posiciones de un jugador, entonces todos responden 200 y quedan exactamente las posiciones de uno de ellos.
3. `[Int]` Dada una operación rechazada por una regla de negocio después de haber escrito en la base, entonces no queda nada guardado.
4. `[Int]` Dado un choque que se repite en los doce intentos, entonces responde 500 `INTERNAL_ERROR` sin datos internos y no se guarda nada.
5. `[Unit]` `[Int]` Dado un carácter de control (nulo, tabulación o salto de línea) en el nombre de la academia (al crearla o cambiarlo), en el motivo de quitar cobros o de revertir un pago, o en las notas de un pago, entonces responde 400 `VALIDATION_ERROR` con el campo y nada cambia.

Con esta historia se entregan también el criterio 11 de [HU-02.10](../epic-02-players-guardians/hu-02-10-edit-person.md) y el 15 de [HU-02.11](../epic-02-players-guardians/hu-02-11-delete-person.md).

**Contrato:** sin rutas, campos ni códigos nuevos. Cambian estas respuestas:

| Ruta (bajo `/api/v1/tenants/{tenantId}`) | Antes | Ahora |
|---|---|---|
| `PATCH /people/{personId}`, nacimiento posterior al ingreso | 200 | 400 `VALIDATION_ERROR` (`birthDate`) |
| `DELETE /players/{playerId}`, jugador con pagos | 204 | 409 `PLAYER_IN_USE` |
| Texto con caracteres de control (criterio 5; también `POST /api/v1/platform/tenants`) | 500, o se guardaba | 400 `VALIDATION_ERROR` |

**Notas técnicas:** el reintento está copiado en 8 handlers de People, 2 de Tenancy y 1 de Billing, sin espera entre intentos. Medido el 2026-12-18 con 10 peticiones a la vez: entre 5 y 15 de 30 respuestas fueron 500 en las seis operaciones del criterio 1; con espera al azar y 12 intentos, 0 de 60. Cambiar posiciones falla incluso con 2. Invitar a un miembro queda fuera: envía un correo dentro de la transacción y repetirla lo enviaría otra vez.
**Impacto en arquitectura:** —
**Impacto en documentación:** [6.1](../../conventions.md#61-código-net), tabla de patrones: transacción con reintento compartida; validación: la regla de texto de una línea. [Inventario de pruebas](../../test-inventory.md).
