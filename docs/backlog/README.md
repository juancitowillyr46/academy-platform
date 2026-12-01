# 7. Épicas e historias de usuario

## 7.1 Cómo se trabaja el backlog

El backlog vive en `docs/backlog/`: este archivo explica cómo se trabaja y el orden; cada épica tiene su archivo `epic-NN-<nombre>.md` con sus historias. Al terminar una historia, su PR actualiza su **Estado** en el archivo de la épica y, si cambia, en la tabla de 7.2.

**Códigos:** épicas `EP-NN`; historias `HU-NN.MM` (`NN` = épica, `MM` = historia). Un código no se reutiliza ni se renumera; una historia nueva recibe el siguiente número libre de su épica. Ver [Códigos](../README.md#códigos).

**Formato de la épica**

| Campo | Contenido |
|---|---|
| Descripción | Objetivo en una frase + **Incluye** / **No incluye** |
| Criterios de aceptación | De 2 a 4 condiciones verificables que la dan por terminada |
| Contrato de la épica | Mapa de endpoints (método, ruta, propósito). Se revisa al empezar la épica para que las rutas, nombres y paginación sean coherentes entre sí |
| Estado | Pendiente · En curso · Hecha · Descartada |
| Prioridad | MVP · Post-MVP · Futuro |
| Esfuerzo | Suma de los tamaños de sus historias |

**Formato de la historia (HU)**

| Campo | Contenido |
|---|---|
| Encabezado | `HU-NN.MM Título` (verbo + objeto) · Prioridad · Tamaño · Depende de · Estado |
| Descripción | *Como… quiero… para…* en una línea. En las historias técnicas (EP-00), solo el objetivo |
| Criterios de aceptación | De 2 a 5, en *Dado / Cuando / Entonces*, cada uno con su marca de verificación |
| Contrato | Endpoint, petición, respuesta y errores. **Es parte del entregable** |
| Notas técnicas | Tablas, reglas, detalles de implementación que no son del contrato |
| Impacto en arquitectura | Solo si agrega un módulo, un puerto o una tabla, cambia una barrera o pide un ADR. Si no, "—" |
| Impacto en documentación | Qué archivos de `docs/` se actualizan (diccionario, ADR, convenciones, `CLAUDE.md`). Si no, "—" |

**Tamaño:** **S** = una sesión de trabajo · **M** = 2 o 3 sesiones · **L** = se divide antes de empezar. Los tamaños del backlog son una primera estimación.

**Prioridad:** **MVP** = necesario para el piloto · **Post-MVP** = después del piloto · **Futuro** = cuando se pida. Las historias Post-MVP y Futuro están *por refinar*: tienen solo descripción y criterios iniciales.

**Marcas de verificación** (ver [6.3](../testing.md#63-estrategia-de-pruebas)):

| Marca | Significado |
|---|---|
| `[Unit]` | Test unitario |
| `[Arq]` | Test de arquitectura |
| `[Int]` | Test de integración (API en memoria + PostgreSQL en Testcontainers) |
| `[E2E]` | Test punta a punta contra Supabase local |
| `[V]` | Verificación en CI (build, migración, escáner, contrato) |
| `[M]` | Revisión manual en el PR |

**Contratos: por historia, con mapa por épica**
- **Al empezar una épica** se revisa su *Contrato de la épica*: la lista de endpoints. Así las rutas y los nombres son coherentes antes de escribir código.
- **Cada historia entrega su contrato completo**: petición, respuesta, códigos de estado y errores. El contrato se escribe al refinar la historia y se confirma en el PR.
- **El contrato vivo es el OpenAPI generado por la API.** Se guarda en el repositorio (`apps/api/openapi/v1.json`); CI lo regenera y falla si el archivo no coincide con el código. Así cada cambio de contrato aparece en el diff del PR y no hay un YAML escrito a mano que mantener.
- Un cambio que rompe un contrato ya entregado (renombrar o quitar un campo) requiere anotarlo en *Impacto en arquitectura*.

**Lista para empezar (todas las historias):** tiene criterios y contrato; sus dependencias están Hechas; sus tablas están en el diccionario ([5.4](../data-model.md#54-diccionario-de-datos)).

**Terminada (todas las historias):** los tests marcados existen y pasan; CI en verde (incluida la verificación del OpenAPI); criterios `[M]` revisados en el PR; contrato visible en Scalar con sus errores; impactos aplicados en `docs/`; Estado actualizado a Hecha.

## 7.2 Resumen y orden de trabajo (backend)

| Orden | Épica | Nombre | Prioridad | Historias MVP | Esfuerzo MVP | Estado |
|---|---|---|---|---|---|---|
| 1 | EP-00 | Fundaciones técnicas (API) | MVP | HU-00.01 a HU-00.07, HU-00.10 | 8 M | Pendiente |
| 2 | EP-01 | Academias, miembros y acceso | MVP | HU-01.01, HU-01.02, HU-01.03, HU-01.04, HU-01.05, HU-01.07 | 3 S + 3 M | Pendiente |
| 3 | EP-02 | Personas: jugadores y acudientes | MVP | HU-02.01, HU-02.02, HU-02.08, HU-02.03, HU-02.04 | 4 S + 1 M | Pendiente |
| 4 | EP-04 | Conceptos e inscripciones | MVP | HU-04.01, HU-04.02, HU-04.03, HU-04.04, HU-04.06, HU-04.05 | 3 S + 3 M | Pendiente |
| 5 | EP-05 | Pagos y estado de cuenta | MVP | HU-05.01, HU-05.02, HU-05.03, HU-05.04, HU-05.05 | 3 S + 2 M | Pendiente |
| 6 | EP-07 | Notificaciones | MVP | HU-07.01 | 1 S | Pendiente |
| 7 | EP-03 | Grupos y horarios | MVP (parcial) | HU-03.05, HU-03.06, HU-03.01, HU-03.07 | 3 S + 1 M | Pendiente |
| 8 | EP-06 | Facturación electrónica | MVP | HU-06.01, HU-06.02, HU-06.03, HU-06.04 | 2 S + 2 M | Pendiente |
| 9 | EP-00 (cierre) | Aislamiento completo y despliegue del piloto | MVP | HU-00.09, HU-00.08 | 2 M | Pendiente |
| — | EP-10 | Fundaciones del móvil | MVP | HU-10.01 a HU-10.06 | — | Pendiente (empieza después de EP-01) |
| — | EP-11 | Fundaciones de la web | Post-MVP | HU-11.01 a HU-11.06 | — | Pendiente (después del piloto) |
| — | EP-08 | Marca blanca | Post-MVP | — | — | Pendiente |
| — | EP-09 | Planes y suscripciones | Post-MVP | — (en el piloto: plan "Piloto" por seed) | — | Pendiente |

**Por qué este orden:** todo depende del tenant y las membresías (EP-01); un cobro necesita jugador y acudiente (EP-02 antes de EP-04); el dinero es lo que más valora la academia (EP-04 y EP-05 antes de EP-03); la facturación depende de los pagos y de trámites externos (resolución DIAN, credenciales del proveedor) que avanzan en paralelo. La prueba "academia A no ve a la academia B" se agrega en cada épica; HU-00.09 solo la completa y revisa al final.

**Despliegue:** el piloto corre en una VPS de Hostinger con Dokploy (ADR 0022). Se contrata y configura en el cierre (orden 9), no antes.
