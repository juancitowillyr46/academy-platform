# Iteraciones

Registro de iteraciones. Hasta la 29, por objetivo (ADR 0028): un objetivo y una historia a la vez, terminada al fusionarla. Desde la 30, por flujo (ADR 0035): concepto, diseño, historias y código de un recorrido de la app, terminado cuando sus historias están fusionadas y el flujo se probó en el celular. Cómo se trabaja: [7.1](README.md#71-cómo-se-trabaja-el-backlog).

## Iteración 1 · desde 2026-12-01

**Objetivo:** la solución .NET compila con su estructura modular y pasan los tests de arquitectura. Es el piloto del flujo con OpenSpec y subagentes.

| HU | Tamaño | Sesiones estimadas | Sesiones reales | Migración | Estado |
|---|---|---|---|---|---|
| [HU-00.01](epic-00-api-foundations/hu-00-01-modular-solution.md) Repositorio y solución con estructura modular | M | 2–3 | 1 (propuesta y desarrollo en una sesión de subagente, ≈6 min) | No | Hecha |

**Revisión:** solución con 36 proyectos, `Program.cs` cerrado (cada módulo se registra solo), 20 tests de arquitectura en verde, build sin advertencias, `dotnet format` y CI (`api.yml`).
**Retrospectiva:** (1) el worktree automático de Claude Code falla en Windows por mayúsculas de la unidad: el orquestador crea los worktrees a mano en `../academy-platform-wt/`; (2) al archivar, OpenSpec deja el `Purpose` de las specs nuevas en TBD: el subagente debe escribirlo y validar con `openspec validate --all --strict`; (3) `openapi/v1.json` queda para HU-00.07; (4) pendiente decidir en 3.4 cuándo se crea `Worker`.

## Iteración 2 · 2026-12-01

**Objetivo:** base de datos local con el núcleo del modelo y seed, y convenciones transversales de API. Primera iteración con dos subagentes en paralelo.

| HU | Tamaño | Sesiones estimadas | Sesiones reales | Migración | Estado |
|---|---|---|---|---|---|
| [HU-00.06](epic-00-api-foundations/hu-00-06-cross-cutting-conventions.md) Convenciones transversales de datos y API | M | 2–3 | 2 (propuesta ≈1 min · implementación ≈16 min) | No | Hecha |
| [HU-00.02](epic-00-api-foundations/hu-00-02-local-database-and-seed.md) Base de datos local, núcleo del modelo y seed | M | 2–3 | 3 (propuesta ≈2 min · implementación ≈25 min · actualización con main y enums ≈12 min) | Sí | Hecha |

**Revisión:** errores como Problem Details con `code` y `traceId`; enums `UPPER_SNAKE` verificados contra los `check` reales; 7 tablas del núcleo con RLS activado; `app_api` sin `bypassrls` ve 0 filas; `/health/db` 200 contra Supabase local; seed ficticio idempotente (3 academias, 6 membresías); gitleaks en CI. 48 tests en verde.

**Retrospectiva:** (1) el paralelo funcionó con orden de merge (HU-00.06 primero) y una actualización de HU-00.02 con 2 conflictos resueltos; (2) `git worktree remove` falla con rutas largas de `bin/obj`: se activó `core.longpaths`; un borrado manual con prefijo `\\?\` casi apunta a `C:\` (sin daños): los worktrees se borran solo con git; (3) Docker Desktop se cerró durante `supabase start` y hubo que reabrirlo; (4) la CLI de Supabase no está instalada globalmente (se usó la de otro proyecto): instalarla como prerrequisito; (5) un subagente reenvió su informe varias veces: el orquestador lo detiene al terminar.

## Iteración 3 · 2026-12-01

**Objetivo:** contrato OpenAPI generado y autenticación con Supabase (barrera B2), con la CLI de Supabase dentro del repositorio.

| HU | Tamaño | Sesiones estimadas | Sesiones reales | Migración | Estado |
|---|---|---|---|---|---|
| [HU-00.07](epic-00-api-foundations/hu-00-07-interactive-docs-and-contract.md) Documentación interactiva y contrato versionado | M | 2–3 | 2 (propuesta ≈1,5 min · implementación ≈10 min) | No | Hecha |
| [HU-00.03](epic-00-api-foundations/hu-00-03-supabase-authentication.md) Autenticación con Supabase (B2) | M | 2–3 | 3 (propuesta ≈1,5 min · implementación ≈13 min · cierre ≈6 min) + verificación E2E del orquestador | No | Hecha |

**Revisión:** `apps/api/openapi/v1.json` generado y verificado por una prueba; `/scalar` y `/openapi` solo en Development; JWT de Supabase validado por JWKS (el Auth local firma con ES256); `/dev/me` protegido y documentado con Bearer; E2E con token real en verde; CLI de Supabase 3.5.0 en el repositorio (`corepack pnpm`) con `db:start`, `db:stop`, `db:status`, `db:reset` y `db:token`; imagen de las pruebas alineada con la CLI (`postgres:17.12.0.006`). 61 tests en verde (60 + 1 E2E).

**Retrospectiva:** (1) el primer `db:start` con la CLI 3.5.0 descargó imágenes nuevas (≈15 min) y reveló que las pruebas usaban otra versión de Postgres: se alinearon; (2) la E2E con login real encontró dos fallos del seed de HU-00.02 (identidades no idempotentes y columnas de tokens en NULL que tumbaban Auth): sin E2E no se habrían visto; (3) la convención Conventional Commits en inglés se adoptó a mitad de iteración: algunos commits de rama mezclan español, pero el título del PR (squash) la cumple; (4) la CLI sugiere su "local stack" experimental (un proyecto por worktree, sin puertos fijos): queda como decisión del Product Owner; (5) el contenedor `vector` (solo logs) se reinicia en bucle, sin efecto.

## Iteración 4 · 2026-12-01 → 2026-12-02

**Objetivo:** cada petición trabaja solo con la academia validada (barreras B3 y B4). Primera iteración con el revisor de aislamiento obligatorio.

| HU | Tamaño | Sesiones estimadas | Sesiones reales | Migración | Estado |
|---|---|---|---|---|---|
| [HU-00.04](epic-00-api-foundations/hu-00-04-tenant-context-and-global-filter.md) Contexto del tenant y filtro global | M | 2–3 | 5 (propuesta · implementación · 3 correcciones del revisor) + 3 pasadas del revisor | Sí (solo la función) | Hecha |

**Revisión:** filtro de membresía en `/api/v1/tenants/{tenantId}` (404 indistinguibles, 403 `TENANT_SUSPENDED` solo para miembros) con la función `resolve_tenant_access` (`security definer`, `search_path = ''`); filtro global `Tenant` que falla cerrado; interceptor que asigna `TenantId` y rechaza cambios; `TenantId` como token de concurrencia en `UPDATE`/`DELETE`; regla `[Arq]` que prohíbe en `src/` asignar `TenantId`, moverlo con `ExecuteUpdate` o desactivar el filtro `Tenant`. 81 tests en verde.

**Retrospectiva:** (1) el revisor de aislamiento aportó lo que ni las pruebas ni la verificación vieron: en la segunda pasada encontró que la primera corrección del interceptor se saltaba armando la entidad con el `TenantId` propio y el id ajeno; (2) cada corrección pasa otra vez por el revisor: tres pasadas hasta APROBADO; (3) las notas para historias futuras (HU-00.05, HU-00.08) se escriben en la propia historia, que es la fuente; (4) para ahorrar tokens, los subagentes usan `token-efficiency` y entregan informes cortos.

## Iteración 5 · 2026-12-02

**Objetivo:** la base de datos aísla por sí misma (barreras B1 y B5): RLS con políticas por academia y por rol.

| HU | Tamaño | Sesiones estimadas | Sesiones reales | Migración | Estado |
|---|---|---|---|---|---|
| [HU-00.05](epic-00-api-foundations/hu-00-05-database-rls.md) Seguridad en la base: RLS | M | 2–3 | 3 (propuesta ≈2 min · implementación ≈8 min · ajuste ≈3 min) + E2E del orquestador + 1 pasada del revisor | Sí (funciones y políticas) | Hecha |

**Revisión:** políticas `to app_api` por operación en las 7 tablas (academia de la ruta + membresía ACTIVE; `using` y `with check` en `UPDATE`/`DELETE`); `resolve_tenant_access` con `auth.uid()`; contexto de sesión fijado y borrado por conexión; la API no arranca con `No Reset On Close`; E2E: la *anon key* no lee nada por REST y el login real funciona. 95 tests en verde (93 + 2 E2E).

**Retrospectiva:** (1) las condiciones que el revisor dejó en HU-00.04 llegaron escritas en la historia y se cumplieron a la primera: aprobado en una sola pasada; (2) el informe corto de los subagentes y `token-efficiency` redujeron el consumo (≈70k a 130k tokens por fase frente a 150k a 230k antes); (3) dos reglas de negocio de `tenant_members` quedaron anotadas en HU-01.05.

## Iteración 6 · 2026-12-02

**Objetivo:** todo cambio en tablas de academia queda en el historial y nada se borra físicamente por error.

| HU | Tamaño | Sesiones estimadas | Sesiones reales | Migración | Estado |
|---|---|---|---|---|---|
| [HU-00.10](epic-00-api-foundations/hu-00-10-audit-and-soft-delete.md) Auditoría y borrado lógico | M | 2–3 | 6 (propuesta · implementación · 4 rondas de correcciones) + E2E del orquestador + 5 revisiones de aislamiento (2 revisores) | Sí (permisos) | Hecha |

**Revisión:** historial automático que no se puede modificar ni borrar; borrado lógico; columnas sensibles ocultas; `tenant_members`, `tenant_invitations`, `tenant_branding` y `tenant_legal_profiles` entran en la barrera B4; `anon` y `authenticated` sin permisos sobre las tablas de `public`. 157 tests en verde (155 + 2 E2E).

**Retrospectiva:** (1) B4 no cubría cuatro tablas con `tenant_id` desde HU-00.04 y se había dado por completa: ahora una prueba recorre el modelo y lo impide; (2) la API podía vaciar tablas cambiando al rol `authenticated`: ni las pruebas ni cuatro revisiones lo habían demostrado, salió al comprobar una duda marcada como "no comprobado"; (3) los informes separan lo comprobado de lo supuesto; un revisor corrigió errores de su propio informe y por eso se usó otro; (4) el desarrollador acumuló ≈250k tokens en esta historia: el ahorro anotado en la iteración 5 no se mantuvo.

## Iteración 7 · desde 2026-12-02

**Objetivo:** el administrador de plataforma crea una academia con su owner desde Scalar.

| HU | Tamaño | Sesiones estimadas | Sesiones reales | Migración | Estado |
|---|---|---|---|---|---|
| [HU-01.01](epic-01-academies-members/hu-01-01-create-academy.md) Crear academia con su owner | M | 2–3 | 1 conversación (evaluación, propuesta e implementación; contexto resumido) | Sí (`platform_admins`, funciones y políticas) | Hecha |

**Revisión:** alta comprobada en la API y en la base, en una sola transacción y con historial; el administrador no obtiene acceso a las academias. Probado a mano con Supabase local.

## Iteración 8 · desde 2026-12-02

**Objetivo:** el usuario ve las academias a las que pertenece, con su rol.

| HU | Tamaño | Sesiones estimadas | Sesiones reales | Migración | Estado |
|---|---|---|---|---|---|
| [HU-01.02](epic-01-academies-members/hu-01-02-list-my-academies.md) Ver mis academias | S | 1 | 1 (misma conversación que HU-01.01) | Sí (función) | Hecha |

**Revisión:** lista acotada al usuario de la sesión, con una función sin parámetros. Probado a mano con Supabase local.

## Iteración 9 · desde 2026-12-02

**Objetivo:** el owner o el admin invita a su equipo por correo.

| HU | Tamaño | Sesiones estimadas | Sesiones reales | Migración | Estado |
|---|---|---|---|---|---|
| [HU-01.03](epic-01-academies-members/hu-01-03-invite-member.md) Invitar a un miembro | M | 2–3 | 1 conversación | Sí (índice y función) | Hecha |

**Revisión:** invitar, renovar y ver pendientes; el correo sale por SMTP y llega a Mailpit. Probado a mano con Supabase local. Antes se pasaron los comentarios del código a inglés (PR 22).

## Iteración 10 · desde 2026-12-03

**Objetivo:** el owner de una academia nueva recibe su invitación.

| HU | Tamaño | Sesiones estimadas | Sesiones reales | Migración | Estado |
|---|---|---|---|---|---|
| [HU-01.09](epic-01-academies-members/hu-01-09-send-owner-invitation.md) Enviar la invitación del owner | S | 1 | 1 (misma conversación que HU-01.03) | Sí (función) | Hecha |

**Revisión:** el administrador envía y reenvía la invitación sin obtener acceso a la academia. Probado a mano con Supabase local.

## Iteración 11 · desde 2026-12-03

**Objetivo:** que un invitado acepte su invitación.

| HU | Tamaño | Sesiones estimadas | Sesiones reales | Migración | Estado |
|---|---|---|---|---|---|
| [HU-01.04](epic-01-academies-members/hu-01-04-accept-invitation.md) Aceptar una invitación | M | 1 | 1 (misma conversación que HU-01.09) | Sí (función) | Hecha |

**Revisión:** el invitado entra a la academia con su enlace, una sola vez. Probado a mano con Supabase local.

## Iteración 12 · desde 2026-12-03

**Objetivo:** que el owner controle quién entra a su academia.

| HU | Tamaño | Sesiones estimadas | Sesiones reales | Migración | Estado |
|---|---|---|---|---|---|
| [HU-01.05](epic-01-academies-members/hu-01-05-disable-or-reactivate-member.md) Deshabilitar o reactivar un miembro | S | 1 | 1 (misma conversación que HU-01.04) | Sí (función, trigger y política) | Hecha |

**Revisión:** el owner ve a sus miembros y quita o devuelve el acceso; la academia nunca queda sin owner activo. Probado a mano con Supabase local.

## Iteración 13 · desde 2026-12-03

**Objetivo:** que el owner registre los datos legales de su academia.

| HU | Tamaño | Sesiones estimadas | Sesiones reales | Migración | Estado |
|---|---|---|---|---|---|
| [HU-01.07](epic-01-academies-members/hu-01-07-manage-legal-profile.md) Gestionar datos legales | S | 1 | 1 (misma conversación que HU-01.05) | Sí (trigger y políticas) | Hecha |

**Revisión:** el owner guarda los datos legales; no puede escribir el contrato firmado; dos guardados a la vez no se mezclan. Probado a mano con Supabase local.

## Iteración 14 · desde 2026-12-03

**Objetivo:** cerrar EP-01 (MVP).

**Revisión:** 22 pruebas de aceptación manuales con Supabase local: de la 1 a la 13 las hizo el Product Owner; de la 14 a la 22, Claude a pedido suyo. Todas bien, sin cambios de código. El Product Owner confirmó su revisión de permisos en los PR 23 a 27.
**Retrospectiva:** OpenSpec sigue, con artefactos cortos en las historias normales (ADR 0030).

## Iteración 15 · desde 2026-12-04

**Objetivo:** registrar un jugador con su acudiente principal.

| HU | Tamaño | Sesiones estimadas | Sesiones reales | Migración | Estado |
|---|---|---|---|---|---|
| [HU-02.01](epic-02-players-guardians/hu-02-01-register-player-with-guardian.md) Registrar jugador con su acudiente principal | M | 2 | 1 (misma conversación que EP-01) | Sí (cuatro tablas) | Hecha |

**Revisión:** jugador, acudiente y vínculo se guardan juntos, sin duplicados y sin datos personales en el historial. Probado a mano con Supabase local.

## Iteración 16 · desde 2026-12-04

**Objetivo:** dejar constancia de la autorización de datos.

| HU | Tamaño | Sesiones estimadas | Sesiones reales | Migración | Estado |
|---|---|---|---|---|---|
| [HU-02.02](epic-02-players-guardians/hu-02-02-register-data-consent.md) Registrar la autorización de datos | S | 1 | 1 (misma conversación que HU-02.01) | Sí (tabla, trigger y políticas) | Hecha |

**Revisión:** se registran, ven y revocan autorizaciones; una guardada no se puede cambiar ni borrar. Probado a mano con Supabase local.

## Iteración 17 · desde 2026-12-04

**Objetivo:** encontrar un jugador y ver su ficha.

| HU | Tamaño | Sesiones estimadas | Sesiones reales | Migración | Estado |
|---|---|---|---|---|---|
| [HU-02.08](epic-02-players-guardians/hu-02-08-search-players.md) Buscar y ver jugadores | S | 1 | 1 (misma conversación que HU-02.02) | Sí (una función) | Hecha |

**Revisión:** se busca por nombre sin tildes o por documento; VIEWER no ve documentos ni celulares. Probado a mano con Supabase local. Al correr las pruebas apareció un error de HU-02.02 (dos revocaciones con la misma hora), corregido en el PR 32.

## Iteración 18 · desde 2026-12-03

**Objetivo:** que un jugador pueda tener más de un acudiente.

| HU | Tamaño | Sesiones estimadas | Sesiones reales | Migración | Estado |
|---|---|---|---|---|---|
| [HU-02.03](epic-02-players-guardians/hu-02-03-link-additional-guardian.md) Vincular un acudiente adicional | S | 1 | 1 | No | Hecha |

**Revisión:** se vincula otro acudiente sin duplicar personas ni cambiar al principal. Probado a mano con Supabase local. Un vínculo equivocado no se puede quitar todavía: se agregó HU-02.09.

## Iteración 19 · desde 2026-12-03

**Objetivo:** cambiar el acudiente principal de un jugador.

| HU | Tamaño | Sesiones estimadas | Sesiones reales | Migración | Estado |
|---|---|---|---|---|---|
| [HU-02.04](epic-02-players-guardians/hu-02-04-change-primary-guardian.md) Cambiar el acudiente principal | S | 1 | 1 | Sí (una política) | Hecha |

**Revisión:** owner y admin cambian el principal y siempre queda uno solo, también con dos cambios a la vez. El historial ya dice qué vínculo cambió. Probado a mano con Supabase local. Un valor fuera de lista responde 400 sin decir el campo: se agregó HU-00.11.

## Iteración 20 · desde 2026-12-03

**Objetivo:** quitar un acudiente vinculado por error.

| HU | Tamaño | Sesiones estimadas | Sesiones reales | Migración | Estado |
|---|---|---|---|---|---|
| [HU-02.09](epic-02-players-guardians/hu-02-09-unlink-guardian.md) Quitar un acudiente de un jugador | S | 1 | 1 (misma conversación que HU-02.04) | Sí (una política y un permiso) | Hecha |

**Revisión:** owner y admin quitan un acudiente secundario sin autorizaciones vigentes; el vínculo queda completo en el historial. Quitar y hacer principal, o quitar y autorizar, a la vez, no dejan datos incoherentes. Probado a mano con Supabase local.

## Iteración 21 · desde 2026-12-04

**Objetivo:** corregir los datos de un jugador o un acudiente.

| HU | Tamaño | Sesiones estimadas | Sesiones reales | Migración | Estado |
|---|---|---|---|---|---|
| [HU-02.10](epic-02-players-guardians/hu-02-10-edit-person.md) Corregir los datos de una persona | S | 1 | 1 (misma conversación que HU-02.09) | No | Hecha |

**Revisión:** owner y admin corrigen nombres, documento, fecha, celular y correo; no se repiten documentos ni se vuelve menor a un acudiente. El historial solo muestra qué campos cambiaron. Probado a mano con Supabase local. Riesgo aceptado: un caso muy raro "a la vez" queda sin protección.

## Iteración 22 · desde 2026-12-04

**Objetivo:** distinguir a los jugadores que siguen en la academia.

| HU | Tamaño | Sesiones estimadas | Sesiones reales | Migración | Estado |
|---|---|---|---|---|---|
| [HU-02.12](epic-02-players-guardians/hu-02-12-change-player-status.md) Cambiar el estado de un jugador | S | 1 | 1 (misma conversación que HU-02.10) | Sí (una política) | Hecha |

**Revisión:** owner y admin ponen cualquier estado, también de vuelta a activo; queda en el historial. Probado a mano con Supabase local. Las reglas sobre inscripciones y mensualidades pasaron a HU-04.03 y HU-04.05.

## Iteración 23 · desde 2026-12-04

**Objetivo:** borrar a quien se registró por error.

| HU | Tamaño | Sesiones estimadas | Sesiones reales | Migración | Estado |
|---|---|---|---|---|---|
| [HU-02.11](epic-02-players-guardians/hu-02-11-delete-person.md) Borrar un jugador o un acudiente | M | 1 | 1 (misma conversación que HU-02.12) | Sí (una política) | Hecha |

**Revisión:** owner y admin borran un jugador o un acudiente; se borra la persona completa y sus datos se conservan. Al borrar un jugador se borran también los acudientes que quedan sin jugadores. No se borra a quien tiene autorizaciones vigentes, sigue vinculado o tiene el otro rol. Vincular un acudiente se protegió contra el borrado al mismo tiempo. Probado a mano con Supabase local. Las deudas y los pagos pasaron a HU-04.03 y HU-05.01. Con esto, EP-02 queda hecha en su parte MVP.

## Iteración 24 · desde 2026-12-04

**Objetivo:** tener la base de la app móvil con el sistema de diseño.

| HU | Tamaño | Sesiones estimadas | Sesiones reales | Migración | Estado |
|---|---|---|---|---|---|
| [HU-10.01](epic-10-mobile-foundations/hu-10-01-expo-project.md) Proyecto Expo con gluestack-ui v5 y NativeWind v5 | M | 1 | 1 | No | Hecha |

**Revisión:** la app abre con el tema del sistema de diseño (colores, Public Sans, espacios y radios) y el Product Owner la vio funcionando. Antes de proponer, una prueba rápida llevó a Expo SDK 58 y a NativeWind v5 en versión candidata fijada (ADR 0032, reemplaza a 0019); `lightningcss` queda fijado en 1.30.1 y ESLint en 9. Los paquetes `api-client` y `domain` se crearon vacíos. Lint impide que una feature importe otra. Pendiente aparte: pnpm 12 ya no lee `pnpm.onlyBuiltDependencies` del `package.json` de la raíz.

## Iteración 25 · desde 2026-12-04

**Objetivo:** que la app llame a la API con tipos generados y muestre errores claros.

| HU | Tamaño | Sesiones estimadas | Sesiones reales | Migración | Estado |
|---|---|---|---|---|---|
| [HU-10.02](epic-10-mobile-foundations/hu-10-02-mobile-api-client.md) Cliente de la API con TanStack Query | S | 1 | 1 | No | Hecha |
| [HU-10.04](epic-10-mobile-foundations/hu-10-04-mobile-error-handling.md) Manejo de errores | S | 1 | 1 (misma conversación que HU-10.02) | No | Hecha |

**Revisión:** el cliente del móvil sale del OpenAPI (`openapi-typescript` y `openapi-fetch`) y pone el token y la academia activa en cada llamada; CI falla si el cliente quedó desactualizado. Para que los tipos sirvan, la API documenta `code`, `traceId` y `errors` en todos sus errores (un solo esquema, `ApiProblem`) y ya no acepta números escritos como texto. La llamada real desde el celular se prueba cuando exista la sesión (HU-10.03). El 401 que cierra la sesión pasó a HU-10.03, que lo conecta. Los errores de la API se muestran en español según su `code` (39 mensajes revisados por el Product Owner); un código desconocido muestra el código de soporte, y los errores de validación se marcan en los campos del formulario.

**Retrospectiva:** (1) el Product Owner preguntó por el nombre `ApiProblem` y se entendió como un pedido de renombrarlo: se descartó; ante una pregunta, responder antes de cambiar; (2) Expo en una terminal no interactiva no dibuja el QR: se dibuja como texto en el chat con la dirección `exp://`; (3) las dos historias en ramas encadenadas sobre el PR de HU-10.01 obligan a actualizar la base al fusionar.

## Iteración 26 · desde 2026-12-05

**Objetivo:** iniciar y cerrar sesión desde el celular.

| HU | Tamaño | Sesiones estimadas | Sesiones reales | Migración | Estado |
|---|---|---|---|---|---|
| [HU-10.03](epic-10-mobile-foundations/hu-10-03-mobile-authentication.md) Autenticación con Supabase en el móvil | M | 1 | 1 | No | Hecha |

**Decisiones de la evaluación:** el registro sale de HU-10.03 y pasa a la nueva HU-10.07 (aceptar una invitación desde el móvil); la sesión se guarda en trozos en SecureStore; la llamada real del celular a la API se prueba aquí.

**Revisión:** en el iPhone (Expo Go) contra Supabase local, el login funciona y muestra los errores en español; la sesión se guarda en SecureStore (en trozos) y sobrevive a cerrar la app; «Salir» pide confirmación (nuevo tablero «25 · ¿Salir?» en los wireframes); la llamada real a `GET /api/v1/me/tenants` responde desde el celular con la API en `0.0.0.0:5080`. Un 401 cierra la sesión, borra la caché y vuelve al login con «Tu sesión terminó. Entra de nuevo». «Salir» queda en un inicio provisional hasta la pestaña Academia (HU-01.11). Se agregaron Zod y el campo de texto y la confirmación del sistema de diseño.

**Retrospectiva:** (1) la evaluación dijo que no había wireframe de login y sí existía («1 · Entrar»): revisar el lienzo completo antes de afirmar que algo falta; (2) el cliente de `openapi-fetch` guarda el `fetch` al crearse, así que en Jest el `fetch` simulado va en `jest.setup.js`; (3) las pruebas nuevas se corrieron después del código: se comprobó aparte que fallan sin él.

## Iteración 27 · desde 2026-12-05

**Objetivo:** elegir la academia, recordarla y ver su color.

| HU | Tamaño | Sesiones estimadas | Sesiones reales | Migración | Estado |
|---|---|---|---|---|---|
| [HU-10.05](epic-10-mobile-foundations/hu-10-05-mobile-tenant-context-and-branding.md) Contexto de academia y marca | M | 1 | 1 (misma conversación que HU-10.03) | No | Hecha |

**Decisiones de la evaluación:** "Cambiar de academia" va en Academia › Tu cuenta (wireframe 18) y, mientras tanto, en el inicio provisional; nuevo tablero «26 · Sin academia»; solo se aplican los cuatro colores probados (otro color → azul) y el seed pasa a esos colores; roles «Dueño», «Administrador», «Personal», «Solo consulta»; se entra con la academia guardada y se confirma en segundo plano. `MemberRole` vacío en el OpenAPI pasa a HU-00.12.

**Revisión:** en el iPhone con Supabase local: Gloria (dos academias) ve el selector con su rol y el color de cada academia; Ana (una) entra directo; Felipe (ninguna) ve «Aún no tienes una academia». La academia se recuerda al reabrir, se cambia con «Cambiar de academia» y su color (verde, morado) se aplica a los botones, también dentro de la confirmación y en modo oscuro; otro usuario no la hereda. El seed pasó a colores probados (Los Pumas verde, Tigres morado). «Salir» se volvió un componente compartido.

**Retrospectiva:** (1) la conversación siguió en la misma sesión que HU-10.03 a pedido del Product Owner; (2) `vars()` de NativeWind 5 rc.2 cambia los colores del tema en el celular, también dentro de un `Modal` (era la duda principal); (3) el Supabase falso de Jest pasó a `apps/mobile/test-support/` para compartirlo entre pruebas.

## Iteración 28 · desde 2026-12-05

**Objetivo:** que el invitado sin cuenta cree la suya desde la invitación y entre a la academia.

| HU | Tamaño | Sesiones estimadas | Sesiones reales | Migración | Estado |
|---|---|---|---|---|---|
| [HU-01.12](epic-01-academies-members/hu-01-12-join-with-invitation.md) Unirse con una invitación | M | 1 | 1 | Sí | Hecha |
| [HU-10.07](epic-10-mobile-foundations/hu-10-07-mobile-accept-invitation.md) Aceptar una invitación desde el móvil | M | 1 | — | No | Descartada |
| [HU-01.13](epic-01-academies-members/hu-01-13-web-join-with-invitation.md) Página web para unirse con una invitación | M | 1 | 1 | No | Hecha |

**Decisiones de la evaluación:** no hay registro abierto, las cuentas nacen solo de una invitación; el invitado elige su contraseña y el correo viene fijo de la invitación. La API crea la cuenta confirmada con la clave secreta de Supabase, solo en un adaptador (ADR 0033); después el móvil entra y acepta con HU-01.04. La vista previa dice si el correo ya tiene cuenta. Se cierra el registro público de Supabase (se comprobó que hoy acepta cuentas con la clave pública) y la contraseña mínima pasa a 8. HU-10.07 se parte: la API va en HU-01.12 y las pantallas siguen en HU-10.07; nueva HU-10.08 (recuperar la clave).

**Revisión:** pruebas de integración con un doble del puerto de cuentas (vista previa, unirse, 409, validación, perfil al aceptar, aislamiento y permisos de `preview_invitation`), prueba de arquitectura de la clave secreta y E2E en Supabase local: el registro público responde `signup_disabled`, y unirse con una invitación real (correo leído de Mailpit) permite entrar, aceptar y queda el perfil con nombre y celular; unirse otra vez responde 409. Sin pantallas: la prueba en el celular llega con HU-10.07.

**Retrospectiva:** (1) la evaluación encontró que Supabase aceptaba cuentas con la clave pública aunque la app no tuviera registro; (2) el flujo de invitación se rediseñó con el Product Owner (el invitado elige su contraseña) y la API se separó de las pantallas; (3) la prueba del seed contaba todos los perfiles: se acotó a los usuarios del seed.

**Decisiones de HU-10.07 (2026-12-05):** en la evaluación, pegar el enlace en la app resultó largo para el invitado (instalar, abrir, pegar, crear la cuenta). El Product Owner eligió que el enlace abra una página web mínima servida por la API (ADR 0034): ahí se une o escribe su clave, acepta y queda listo para entrar en la app. HU-10.07 queda descartada y la reemplaza HU-01.13 (delicada: seguridad). La página usa los estilos de la app; los enlaces de instalación son configurables y, mientras estén vacíos, pide el enlace al dueño de la academia. Pantallas 27 a 29 del canvas pasan a ser de la web; se quitó «Pegar enlace» y el botón «Actualizar» de «Sin academia». Se anota revisar ADR 0018 (Angular) al empezar la web.

## Iteración 29 · desde 2026-12-05

**Objetivo:** ver, buscar y corregir jugadores desde el celular.

| HU | Tamaño | Sesiones estimadas | Sesiones reales | Migración | Estado |
|---|---|---|---|---|---|
| [HU-02.15](epic-02-players-guardians/hu-02-15-search-and-player-file-screens.md) Pantallas de inicio, buscar y ficha del jugador | M | 1 | No registradas | No | Hecha |
| [HU-02.16](epic-02-players-guardians/hu-02-16-edit-player-and-add-guardian-screens.md) Pantallas de editar datos y agregar acudiente | S | 1 | No registradas | No | Hecha |

**Revisión:** el Product Owner probó las dos en su iPhone con Supabase local. Pidió el teclado de Buscar que se cierra, la ficha como la pantalla 5, las acciones del acudiente en su fila, el calendario para las fechas y «Editar datos» en lugar de «Corregir»; se hicieron antes de cerrar. Las dos se aceptaron sin registro de cada rol y modo.

**Retrospectiva:** (1) cada prueba en el celular abrió temas de otras historias (autorización de datos, fecha de ingreso, selector de documento): se trabajaba por partes; (2) el Product Owner cambió la forma de trabajar a flujos completos (ADR 0035) y aclaró el objetivo: aprender, portafolio y estar listo si aparece una academia; (3) los ajustes de diseño acordados el 2026-12-06 (botón «⋯», fechas «01-MAR-2015», «En la academia desde», documento en una línea, bandera con +57, «Cancelar» en Buscar) pasan al flujo de jugadores.

## Iteración 30 · 2026-12-06

**Objetivo:** gestionar la academia desde el celular (flujo Academia, ADR 0035): datos de la academia, datos legales, miembros, invitar y cancelar invitaciones.

| HU | Tamaño | Sesiones estimadas | Sesiones reales | Migración | Estado |
|---|---|---|---|---|---|
| [HU-01.11](epic-01-academies-members/hu-01-11-academy-screens.md) Pantallas de la academia: datos legales, miembros e invitar | M | 1 | No registradas | No | Hecha |
| [HU-01.10](epic-01-academies-members/hu-01-10-edit-academy-name.md) Cambiar el nombre de la academia | S | 1 | No registradas | Sí | Hecha |
| [HU-01.06](epic-01-academies-members/hu-01-06-revoke-invitation.md) Cancelar una invitación | S | 1 | No registradas | No | Hecha |

**Revisión:** primer flujo completo: concepto y bocetos aprobados, las tres historias propuestas juntas, una aprobación y código historia por historia en PR apilados (54, 55, 56). El Product Owner probó el flujo dos veces en su iPhone con Supabase local. Tras la primera prueba pidió ajustes que se hicieron primero en los bocetos y luego en las historias: azul para todas las academias hasta HU-08.01 (también en la página de invitación), celular con bandera en la página web, el rol sin «Tu rol:», listas blancas, un aviso después de cada acción, notas informativas con ícono, la voz de tú (6.5) y el owner como «Administrador(a) principal» en vez de «Dueño(a)». `tenant_branding.display_name` pasó a opcional para que el nombre nuevo se vea. Además: inventario de pruebas a mano ([6.3.1](../test-inventory.md), PR 57). 521 pruebas de integración, 66 de arquitectura, 54 unitarias y 13 del móvil en verde; las 6 E2E necesitan Supabase local.

**Retrospectiva:** (1) trabajar por flujo dejó probar todo junto en el celular, pero la prueba trajo cambios de diseño que tocaron las tres historias y la página de HU-01.13: los ajustes pasan primero por los bocetos y la historia; (2) los PR apilados obligan a pasar cada cambio de rama en rama (fusiones hacia arriba, sin reescribir historia); (3) el seed daba un nombre visible y un color a cada academia, y eso escondía el cambio de nombre y confundía el color: los datos de prueba deben parecerse a los reales; (4) una regla de arquitectura (`RawSqlRules`) descartó `for update` en HU-01.06: se usó `RepeatableRead` con reintento.

## Iteración 31 · desde 2026-12-06

**Objetivo:** buscar jugadores y acudientes y mantener su ficha al día desde el celular (flujo «Buscar y fichas», ADR 0035): ficha con datos personales y del jugador, acudientes, documentos de familias migrantes, posición, pie, género, carné de la liga y la autorización de datos registrada desde la ficha.

| HU | Tamaño | Sesiones estimadas | Sesiones reales | Migración | Estado |
|---|---|---|---|---|---|
| [HU-02.18](epic-02-players-guardians/hu-02-18-concurrent-registration-error.md) Corregir el error 500 al registrar el mismo jugador a la vez | S | 1 | 1 | No | Hecha |
| [HU-02.19](epic-02-players-guardians/hu-02-19-player-screens-design-adjustments.md) Ajustes de diseño de las pantallas de jugadores (nueva) | M | 1 | — | No | Hecha |
| [HU-02.13](epic-02-players-guardians/hu-02-13-documents-and-contact.md) Ampliar los documentos y el contacto de las personas | M | 1 | — | Sí | Hecha |
| [HU-02.14](epic-02-players-guardians/hu-02-14-search-and-view-guardians.md) Buscar y ver acudientes | M | 1 | — | No | Hecha |
| [HU-02.05](epic-02-players-guardians/hu-02-05-register-positions-and-foot.md) Registrar posiciones y pie dominante (pasa al MVP) | M | 1 | — | Sí | Hecha |
| [HU-02.20](epic-02-players-guardians/hu-02-20-gender-and-league-card.md) Registrar el género y el carné de la liga (nueva) | S | 1 | — | Sí | Hecha |
| [HU-02.21](epic-02-players-guardians/hu-02-21-register-consent-from-player-file.md) Registrar la autorización de datos desde la ficha (nueva) | S | 1 | — | No | Hecha |
| [HU-02.22](epic-02-players-guardians/hu-02-22-edit-guardian.md) Editar acudiente (nueva, de la prueba en el celular) | S | 1 | — | No | Hecha |

**Concepto y diseño:** el Product Owner revisó los bocetos del bloque «Buscar y fichas» (4, 5, 5b, 7, 7b, 8, 8b, 9, 10 y 11b) y pidió: la autorización como «Sí» o «No» sin aviso rojo y con un ícono para registrarla; la ficha en dos secciones (datos personales y datos del jugador) con «Editar» en cada una; el celular y el correo del jugador visibles; listas de selección en una hoja (con buscador si tienen más de 10 opciones) en lugar de pastillas, salvo la autorización; sin «(opcional)», los obligatorios con « *» y una nota; «Sin registrar» en gris para un dato vacío; las notas seguidas bajo un solo ícono; sin «Cancelar» en Buscar ni el aviso de autorización en cada fila (lo reemplaza el filtro «Sin autorización»); las iniciales cuando no hay foto. La inscripción (bocetos 11 a 13, HU-02.17 y su parte de HU-02.13) pasa al flujo siguiente. La foto del jugador (boceto 8c) queda dibujada para una historia posterior.

**Decisiones (2026-12-06):** HU-02.18 se reproduce primero con 20 repeticiones y, si es un bloqueo mutuo (`40P01`), entra en el reintento; buscar un acudiente por documento exacto solo para OWNER, ADMIN y STAFF (VIEWER → 403); el celular y el correo se cambian, nunca se vacían (sale el criterio 3 de HU-02.13); «En la academia desde» es `players.joined_at` y se puede editar; la fecha de nacimiento sigue obligatoria al inscribir; el género es opcional (Femenino, Masculino, Prefiere no decir); el carné de la liga tiene de 1 a 20 letras o números, sin exigir que sea único; la camiseta se queda con los grupos (EP-03); el pie dominante va en «Datos del jugador»; un opcional con valor siempre se valida; VIEWER no recibe los datos personales del jugador. La versión de la política en la autorización es un valor fijo «1.0» en `packages/domain` hasta resolver la sección 9 de open-questions.md (`tenant_legal_profiles.data_policy_version` existe pero no se expone).

**Propuesta:** los siete cambios de OpenSpec se propusieron juntos y el Product Owner los aprobó el 2026-12-06, después de revisar los códigos que se guardan en cada lista cerrada (por ejemplo, el género como `FEMALE`, `MALE` y `UNDISCLOSED`). Decisiones de diseño aprobadas con ellos: `ChangePlayerStatus` pasa a `UpdatePlayer` (misma ruta, roles y respuesta) para sumar los datos del jugador; `app_api` recibe `DELETE` en `player_positions`, segunda relación pura después de `guardian_links`.

**Orden:** HU-02.18 (solo API) → HU-02.19 (reorganiza las pantallas y la hoja de selección compartida) → HU-02.13 → HU-02.14 → HU-02.05 → HU-02.20 → HU-02.21, cada una con su rama y PR apilado sobre la anterior.

**Prueba en el celular (2026-12-07):** el Product Owner pidió y aprobó en los bocetos: celular «300 5550101»; documento con puntos solo al consultar; fecha de nacimiento DD/MM/AAAA en el campo y DD-MMM-AAAA en la ficha; fila de jugador «11 años (2015)» con etiqueta de estado solo si no está activo; fila de acudiente «Mamá de Tomás y Sofía»; letras solo con dos o más iniciales; inicio sin aviso de autorización; bloque con ícono y mensaje en listas y secciones sin elementos (boceto 24b). Entran en HU-02.19 y HU-02.14; el Product Owner aprobó la evaluación y el boceto, y se programaron; faltan la prueba en el celular, archivar y marcar como Hechas. Las gráficas del inicio van en una historia aparte.

**Segunda ronda en el celular (2026-12-07):** ficha del jugador y del acudiente en una columna, acudientes primero, títulos sin ícono, etiqueta del documento según su tipo, botones pequeños de llamar, WhatsApp y correo, y «Editar» al acudiente (HU-02.22). Falta que el Product Owner lo valide.

**HU-02.18 reabierta (2026-12-07):** la CI del PR 63 reprodujo el 500 con `40P01`. Las dos personas nuevas se insertan en el orden de sus ids, que no es fijo dentro del mismo milisegundo; el registro ahora reintenta también ante un bloqueo mutuo, mirando la excepción de origen, con dos pruebas que lo provocan a propósito.

**Cierre (2026-12-07):** el Product Owner probó el flujo en el celular y pidió fusionar. En la última ronda entraron las iniciales en la lista de jugadores y en su ficha, y los títulos de sección sin ícono en toda la app. Los siete cambios que faltaban se archivaron juntos en el último PR del flujo (#66), no en el de cada historia.

## Iteración 32 · desde 2026-12-08

**Objetivo:** que la academia defina lo que cobra (flujo «Conceptos y paquetes»): conceptos de cobro y paquetes de inscripción, desde el celular.

| HU | Tamaño | Sesiones estimadas | Sesiones reales | Migración | Estado |
|---|---|---|---|---|---|
| [HU-04.01](epic-04-concepts-enrollments/hu-04-01-manage-billing-concepts.md) Configurar conceptos de cobro | S | 1 | — | Sí | Hecha |
| [HU-04.02](epic-04-concepts-enrollments/hu-04-02-manage-enrollment-packages.md) Crear paquetes de inscripción | S | 1 | — | Sí | Hecha |

**Decisiones:** los precios van en pesos enteros, sin centavos, en conceptos y en los ítems de un paquete (la columna sigue siendo `numeric(12,2)`); los cargos y pagos seguirán la misma regla. Los criterios 3 y 4 de HU-04.01 (`CONCEPT_IN_USE`) se hicieron con HU-04.02.

**Cierre (2026-12-12):** el Product Owner probó el flujo en el celular. `Microsoft.Bcl.Cryptography` quedó fijada en 10.0.16 por una vulnerabilidad de la versión que traía `JwtBearer` (NU1903).

## Iteración 33 · desde 2026-12-12

**Objetivo:** inscribir a un jugador con su acudiente y su autorización desde el celular (flujo «Inscribir»). Historias: HU-02.23 (API) y HU-02.17 (pantallas).

**Concepto y diseño (aprobados el 2026-12-12):** dos pasos; el paquete y los cobros (HU-04.03) pasan al flujo 34. El celular del acudiente principal es obligatorio, también para un adulto que responde por sí mismo. Un jugador de 18 años o más da su propia autorización (bocetos 12d y 12e).

**Para continuar:** fusionar el PR de HU-04.09 (pide la revisión del Product Owner: dinero y permisos) y programar HU-04.10 en una conversación nueva. La prueba en el celular del flujo queda para después de HU-04.11; la migración `AddEnrollments` todavía no se ha aplicado en Supabase local.

**Cierre (2026-12-12):** el Product Owner probó el flujo y lo aprobó. Tras la primera prueba se ajustó al diseño: los datos opcionales se abren con enlaces cortos bajo su título (boceto 11d, que faltaba), y el tipo y el número de documento van en una fila en todos los formularios de personas.

## Iteración 34 · desde 2026-12-12

**Objetivo:** que todo jugador quede inscrito y con sus cobros (flujo «Inscripción»), desde el celular.

| HU | Tamaño | Sesiones estimadas | Sesiones reales | Migración | Estado |
|---|---|---|---|---|---|
| [HU-04.03](epic-04-concepts-enrollments/hu-04-03-enroll-player.md) Inscribir jugador | M | 2 | — | Sí | Hecha |
| [HU-04.09](epic-04-concepts-enrollments/hu-04-09-remove-enrollment-charges.md) Quitar cobros (nueva) | S | 1 | — | No | Hecha |
| [HU-04.10](epic-04-concepts-enrollments/hu-04-10-enrollment-screens.md) Pantallas de la ficha y «Sin cobros» (nueva) | M | 2 | — | No | Hecha |
| [HU-04.11](epic-04-concepts-enrollments/hu-04-11-register-and-enroll.md) Registrar e inscribir juntos (nueva) | M | 2 | — | Sí | Hecha |
| [HU-04.12](epic-04-concepts-enrollments/hu-04-12-enrollment-adjustments.md) Ajustes tras probar en el celular (nueva) | M | 1 | — | No | Hecha |

**Concepto y diseño (aprobados el 2026-12-12):** todo jugador queda inscrito; solo los cobros se pueden dejar para después. Bocetos 4, 4b, 5, 5c, 5d, 5e, 13 y 13c.

**Validado en el celular por el Product Owner el 2026-12-15 (HU-04.12, fusionada el 2026-12-14):** sin fallas. Se probó:
- [x] Criterios `[M]` 2, 4, 5, 6, 8 y 9 de la [historia](epic-04-concepts-enrollments/hu-04-12-enrollment-adjustments.md).
- [x] La tarjeta «Inscripción» con un paquete de nombre largo se ve del mismo tamaño.
- [x] El detalle de la inscripción muestra la carga hasta tener los datos.
- [x] En «Agregar acudiente», el documento del propio jugador avisa y no deja guardar.

## Iteración 35 · desde 2026-12-16

**Objetivo:** registrar los pagos tal como llegan y entregar un recibo (flujo «Pagos y recibo»), desde el celular.

| HU | Tamaño | Sesiones estimadas | Sesiones reales | Migración | Estado |
|---|---|---|---|---|---|
| [HU-05.01](epic-05-payments/hu-05-01-register-payment.md) Registrar pago | M | 2 | — | Sí | Hecha |
| [HU-05.02](epic-05-payments/hu-05-02-list-pending-charges.md) Consultar cobros y pagos | M | 2 | — | Sí | Hecha |
| [HU-05.03](epic-05-payments/hu-05-03-guardian-account-statement.md) Estado de cuenta del acudiente | M | 1 | — | No | Hecha |
| [HU-05.04](epic-05-payments/hu-05-04-reverse-payment.md) Revertir un pago | S | 1 | — | Sí | Hecha |
| [HU-00.13](epic-00-api-foundations/hu-00-13-concurrent-requests-and-plain-text.md) Responder bien a peticiones simultáneas y a textos inválidos (nueva, del diagnóstico del 2026-12-18) | M | 1 | — | No | Hecha |
| [HU-05.08](epic-05-payments/hu-05-08-cash-receipt.md) Recibo de caja en PDF (nueva) | M | 2 | — | Sí | Hecha |
| [HU-05.09](epic-05-payments/hu-05-09-charges-screens.md) Pantallas de cobros y estado de cuenta (nueva) | M | 2 | — | No | Hecha |
| [HU-05.10](epic-05-payments/hu-05-10-payment-screens.md) Pantallas de registrar pago, recibo y reversa (nueva) | M | 2 | — | No | Hecha |

**Concepto y diseño (aprobados el 2026-12-16):** sin saldo a favor; un pago puede cubrir a hermanos; 5 medios fijos y sin foto del comprobante; revierten solo owner y admin; recibo de caja con número consecutivo por academia y «Este documento no es factura de venta»; «Cobros» agrupado por acudiente, sin recordatorio masivo. HU-05.05 pasa a Post-MVP; HU-05.06 y HU-05.07 van en el flujo 37. Bocetos 5, 6, 6b, 10, 14, 14b, 15 y 15b a 15f.

**Evaluación técnica (aprobada el 2026-12-16):** STAFF puede modificar cobros pero no anularlos; contador de recibos por academia, sin saltos; `Idempotency-Key` como columna de `payments`; saldos y nombre de quien registra guardados al pagar; la deuda es del acudiente responsable; datos legales del recibo para cualquier miembro con una función de solo lectura; `v_account_statements` pasa a ser una consulta; el PDF lo genera la API cada vez que se pide, sin Storage. Verificado en Supabase local: hoy STAFF no puede modificar `charges` (0 filas) ni leer los datos legales. Decidido el 2026-12-16: sin datos legales el pago se registra, pero el recibo responde 409 `LEGAL_PROFILE_REQUIRED`; el número de recibo lleva el prefijo fijo «RC» («RC-000124», bocetos 15c a 15f); el PDF (`receipt-RC-000124.pdf`) no se guarda y usa los datos vigentes de la academia, sin copia en el pago; lleva dirección, municipio y contacto de la academia, documento del pagador y valor en letras en mayúsculas («CIEN MIL PESOS M/CTE») (boceto 15g); la API tiene la lista DIVIPOLA y rechaza códigos que no existen; el logo llega con HU-08.01. Pendiente: revisión del recibo por un contador y licencia de QuestPDF.

## Iteración 37 · desde 2026-12-18

**Objetivo:** que owner y admin vean en el inicio cómo va la academia (flujo «Cartera e inicio»), desde el celular.

| HU | Tamaño | Sesiones estimadas | Sesiones reales | Migración | Estado |
|---|---|---|---|---|---|
| [HU-05.07](epic-05-payments/hu-05-07-monthly-collections.md) Recaudo del mes | M | 2 | — | No | Hecha |

**Evaluación técnica y diseño (aprobados el 2026-12-18):** el número grande es todo lo recibido en el mes; el porcentaje mide solo los cobros que vencen en el mes; lo vencido de antes va aparte; el recaudo es para owner y admin; VIEWER ve solo activos y nuevos. Va antes que el flujo 36: el porcentaje será fiable desde HU-04.05, cuando las mensualidades se generen solas. HU-05.06 sigue en Post-MVP. Bocetos 3, 3b y 3c.

**Validado en el celular por el Product Owner el 2026-12-19.**

## Próximos flujos (ADR 0035)

| Iteración | Flujo | Historias |
|---|---|---|
| 32 | **Conceptos y paquetes**: lo que la academia cobra, antes de inscribir (decidido el 2026-12-08) | HU-04.01 y HU-04.02 |
| 33 | **Inscribir**: jugador, acudiente (con el celular obligatorio del principal) y autorización | HU-02.17 y la parte de inscribir de HU-02.13 |
| Después | Foto del jugador: primer archivo que sube la app (almacenamiento por academia; pregunta legal sobre la imagen de un menor) | Historia nueva |
| 34 | **Inscripción** (decidido el 2026-12-12): inscribir, asignar y quitar cobros | HU-04.03, HU-04.09 a HU-04.11 |
| Ahora | **Panel del operador** (web, ADR 0036; concepto y bocetos W1 a W6 aprobados el 2026-12-15) | HU-01.14 a HU-01.16, HU-11.01 a HU-11.04, HU-11.07, HU-11.08 |
| 35 | **Pagos y recibo** (EP-05): el recibo reemplaza por ahora a la factura electrónica | HU-05.01 a HU-05.04, HU-05.08 a HU-05.10 |
| 36 | **Mensualidades y cobros sueltos** | HU-04.04 a HU-04.06 |
| 37 | **Cartera e inicio** | HU-05.06, HU-05.07 y lo que defina su concepto |
| Después | Comprobante de inscripción en PDF, enviado al acudiente al celular o al correo (idea del 2026-12-12; depende del canal de envío de EP-07 y del texto de la autorización) | Historia nueva |
| Después | Facturación electrónica (EP-06); autorización de datos y preguntas legales (sección 9 de open-questions.md) | — |
