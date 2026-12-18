# Academy Platform — Documentación

> Documentación de trabajo que consolida lo definido en las sesiones de análisis (noviembre 2026).
> La carpeta `docs/` es la única fuente de verdad del proyecto.
>
> Estado: borrador v0.33 · Última actualización: 2026-12-04

## Índice

| Sección | Archivo | Contenido |
|---|---|---|
| 1 | [context.md](context.md) | Contexto y alcance: producto, usuarios, fuera de alcance |
| 2 | [decisions.md](decisions.md) | Decisiones de arquitectura (resumen de ADR) |
| 3 | [architecture.md](architecture.md) | Componentes, módulos, puertos, estructura del monorepo, reparto móvil/web, diagramas, entorno de desarrollo local (3.7) |
| 3.8 | [mobile-architecture.md](mobile-architecture.md) | Arquitectura y stack del móvil: componentes, flujo de una petición, navegación, sistema de diseño en el código, pruebas, distribución y estado por historia |
| 4 | [security.md](security.md) | Multi-tenancy (barreras B1–B5), usuarios y membresías, protección de datos, marca blanca |
| 5 | [data-model.md](data-model.md) | Diagrama, convenciones de tablas, diccionario de datos, reglas de integridad, listas cerradas, vistas |
| 6 | [conventions.md](conventions.md) | Convenciones de código .NET, API REST, frontend (Angular) y móvil (Expo) |
| 6.3 | [testing.md](testing.md) | Estrategia de pruebas y marcas de verificación |
| 6.3.1 | [test-inventory.md](test-inventory.md) | Inventario de pruebas: cada prueba con su suite, clase, historia y criterio |
| 7 | [backlog/README.md](backlog/README.md) | Cómo se trabaja el backlog (OpenSpec e iteraciones), orden de trabajo, estado de las épicas y un ejemplo de punta a punta (7.3) |
| 7 | [backlog/iterations.md](backlog/iterations.md) | Registro de iteraciones: objetivo, historias, sesiones estimadas y reales, revisión y retrospectiva |
| 7 | [backlog/epic-NN-*/](backlog/) | Una carpeta por épica: `README.md` con la épica y su tabla de historias, y un archivo por historia |
| 8 | Este archivo | Ubicación en el repositorio y códigos |
| 9 | [open-questions.md](open-questions.md) | Pendientes y preguntas abiertas |

Los números de sección se conservan en los encabezados de cada archivo, así que una referencia como "ver 5.4" sigue siendo válida: es la sección 5.4 de [data-model.md](data-model.md).

## Épicas

| Código | Épica | Archivo |
|---|---|---|
| EP-00 | Fundaciones técnicas (API) | [epic-00-api-foundations/](backlog/epic-00-api-foundations/README.md) |
| EP-01 | Academias, miembros y acceso | [epic-01-academies-members/](backlog/epic-01-academies-members/README.md) |
| EP-02 | Personas: jugadores y acudientes | [epic-02-players-guardians/](backlog/epic-02-players-guardians/README.md) |
| EP-03 | Grupos y horarios | [epic-03-groups-schedules/](backlog/epic-03-groups-schedules/README.md) |
| EP-04 | Conceptos e inscripciones | [epic-04-concepts-enrollments/](backlog/epic-04-concepts-enrollments/README.md) |
| EP-05 | Pagos y estado de cuenta | [epic-05-payments/](backlog/epic-05-payments/README.md) |
| EP-06 | Facturación electrónica | [epic-06-e-invoicing/](backlog/epic-06-e-invoicing/README.md) |
| EP-07 | Notificaciones | [epic-07-notifications/](backlog/epic-07-notifications/README.md) |
| EP-08 | Marca blanca | [epic-08-white-label/](backlog/epic-08-white-label/README.md) |
| EP-09 | Planes y suscripciones | [epic-09-plans-subscriptions/](backlog/epic-09-plans-subscriptions/README.md) |
| EP-10 | Fundaciones del móvil | [epic-10-mobile-foundations/](backlog/epic-10-mobile-foundations/README.md) |
| EP-11 | Fundaciones de la web | [epic-11-web-foundations/](backlog/epic-11-web-foundations/README.md) |

## 8. Ubicación en el repositorio

| Qué | Dónde |
|---|---|
| Documentación (decisiones, arquitectura, seguridad, modelo, convenciones, backlog, pendientes) | `docs/` (este índice + un archivo por tema) |
| Backlog: una carpeta por épica y un archivo por historia (el insumo de OpenSpec) | `docs/backlog/` |
| Cambios en curso y specs de lo construido (OpenSpec, ADR 0026) | `openspec/changes/` · `openspec/specs/` · reglas en `openspec/config.yaml` |
| Diagramas | `docs/diagrams/` |
| Reglas permanentes para el agente (resumen que apunta a los archivos de `docs/`) | `CLAUDE.md` en la raíz + `apps/api/CLAUDE.md` + `apps/mobile/CLAUDE.md` + `apps/web/CLAUDE.md` |
| Contrato de la API | `apps/api/openapi/v1.json` (generado) |
| Qué es y cómo levantarlo | `README.md` |

No se crean archivos de documentación fuera de esta estructura ni issues para el backlog: cada PR actualiza el archivo de su épica (estado de la historia) y los archivos de `docs/` que indiquen sus impactos.

### Códigos

| Elemento | Formato | Ejemplo |
|---|---|---|
| Épica | `EP-NN` | `EP-01` |
| Historia | `HU-NN.MM` (`NN` = épica, `MM` = historia) | `HU-01.03` |
| Carpeta de épica | `docs/backlog/epic-NN-<nombre-en-inglés>/` (con `README.md`) | `epic-01-academies-members/` |
| Archivo de historia | `hu-NN-MM-<slug-en-inglés>.md`, dentro de la carpeta de su épica | `hu-01-03-invite-member.md` |
| Rama | `hu-NN-MM-<slug-en-inglés>` (el mismo nombre que el archivo) | `hu-01-03-invite-member` |
| Título del PR y commits | Conventional Commits en inglés con el código al final (ver 6.1 "Commits y PR") | `feat(tenancy): invite a member by email (HU-01.03)` |

Reglas:
1. Un código no se reutiliza ni se renumera. Una historia descartada queda con estado `Descartada`.
2. Una historia nueva recibe el siguiente número libre de su épica, aunque se trabaje antes que otras.
3. El código identifica; el orden de trabajo vive en [backlog/README.md](backlog/README.md#72-resumen-y-orden-de-trabajo-backend).
4. Los nombres de archivo van en inglés; el contenido, en español.
5. El estado de una historia vive solo en la tabla de su épica (`README.md` de la carpeta); el archivo de la historia no lo repite.
6. Una historia que todavía es solo una fila de la tabla (*por refinar*) recibe su archivo al refinarse.

## Historial de versiones

- v0.2: diagrama del modelo, diccionario de datos con ejemplos, historias HU-00.01 a HU-00.07 detalladas.
- v0.3: estrategia de pruebas ([6.3](testing.md#63-estrategia-de-pruebas)); criterios de HU-00.01 a HU-00.07 marcados por tipo de verificación y con nombre de test; repositorio público.
- v0.4: monorepo (ADR 0016), PrimeNG + Tailwind (ADR 0017), estructura del proyecto ([3.4](architecture.md#34-estructura-del-proyecto-monorepo)), convenciones del frontend ([6.4](conventions.md#64-convenciones-del-frontend-angular)), habilitadores EP-11, EP-01 de punta a punta.
- v0.5: solución `.slnx`; web organizada en `features/` + `shared/`.
- v0.6: Angular 22 + PrimeNG 22 (licencia Community) + Tailwind CSS v4 (ADR 0018); especificaciones técnicas del frontend en 6.4.
- v0.7: pruebas mínimas de la web ([6.3](testing.md#63-estrategia-de-pruebas)).
- v0.8: app móvil con Expo en el MVP (ADR 0019, 0020); reparto móvil/web ([3.5](architecture.md#35-reparto-de-funcionalidades-móvil-y-web)); diagramas de componentes ([3.6](architecture.md#36-diagramas-de-componentes)); convenciones del móvil ([6.5](conventions.md#65-convenciones-del-móvil-expo--react-native)); habilitadores EP-10; pruebas mínimas del móvil; nuevo orden del MVP (API + móvil primero, web después del piloto).
- v0.9: lugares de entrenamiento y plantillas de horario (`venues`, `schedule_templates`, `schedule_template_slots`); regla tenant / sucursal / lugar (ADR 0021); HU-03.05 a HU-03.08; modelo de 33 tablas.
- v0.10: backlog con formato estándar (épica: descripción, criterios, contrato, estado, prioridad, esfuerzo; HU: descripción, criterios, contrato, notas, impactos); contrato como entregable de cada HU con OpenAPI versionado; orden de trabajo del backend; piloto en VPS Hostinger + Dokploy (ADR 0022), contratada al llegar a HU-00.08.
- v0.11: auditoría (`created_by`, `updated_by` y historial automático en `audit_logs`), borrado lógico (`deleted_at`, `deleted_by`) en catálogos y personas, separación estado de negocio / `is_active` / borrado ([5.2](data-model.md#52-convenciones-de-tablas), ADR 0023); HU-00.10.
- v0.12: nombre técnico `academy-platform` / `AcademyPlatform` (ADR 0024); el documento vive como `docs/specification.md`; sin archivos de documentación separados.
- v0.13: documentación dividida en un archivo por tema (`docs/`) y una épica por archivo (`docs/backlog/`); nombres de archivo en inglés; códigos `EP-NN` para épicas y `HU-NN.MM` para historias (antes `E0`, `E0-M`, `E0-W`, `HU-E0-01`, `HU-1.1`).
- v0.14: HU-01.08 Registrar mi academia (autorregistro, Post-MVP, depende de EP-09): flujo con Supabase Auth en dos pasos, primer lugar de entrenamiento opcional, prueba gratis (`trial_days`, `is_signup_default`, HU-09.06) y tabla `agreement_acceptances`; nuevos pendientes (privacidad de la plataforma, SMTP de Auth, slug, CAPTCHA).
- v0.15: slug generado por la API a partir del nombre (opcional para el operador en HU-01.01, automático en HU-01.08); SMTP de Auth resuelto en la nube (Mailpit en local).
- v0.16: reglas de diseño y estilo en 6.1 (ADR 0025): patrones que sí y que no, anatomía del slice, FluentValidation, analizadores y `dotnet format` (nuevo criterio en HU-00.01); Supabase local con puertos por defecto, un proyecto a la vez; HU-01.08 aclara módulos (Tenancy + `Platform.Contracts`).
- v0.17: 6.1 precisa repositorios: no genéricos ni por tabla; sí por agregado con justificación; consultas reutilizables como extensiones de `IQueryable`.
- v0.18: ejemplo de referencia de un slice en 6.1 (HU-03.05) y contraste con repositorio por agregado (HU-05.04).
- v0.19: 7.3 ejemplo de una HU de punta a punta (HU-04.04): plan, caso de uso en la API, contrato, móvil y cierre.
- v0.20: un archivo por historia (`docs/backlog/epic-NN-*/hu-NN-MM-<slug>.md`) y una carpeta por épica con su `README.md`; el estado vive solo en la tabla de la épica; ramas `hu-NN-MM-<slug>`.
- v0.21: OpenSpec para desarrollar cada historia (ADR 0026, reemplaza en parte a 0015): la historia es el insumo; `openspec/changes/` y `openspec/specs/`; reglas en `openspec/config.yaml`; flujo nuevo en `CLAUDE.md`, 7.1, 7.3 y la plantilla de PR.
- v0.22: iteraciones por objetivo con orquestador y subagentes (ADR 0027): `story-developer` y `tenant-isolation-reviewer` en `.claude/agents/`, reglas de paralelo y de Supabase local, `iterations.md` con la iteración 1 (HU-00.01, piloto).
- v0.23: 3.4 aclara que el proyecto `Worker` se crea cuando Hangfire salga de la API; `api.yml` corre en todos los PR (check obligatorio `build-test` en `main`).
- v0.24: 3.7 Entorno de desarrollo local: corepack y pnpm, comandos de Supabase local, accesos, dónde se configura cada cosa, versiones de imágenes fijadas y volumen de datos.
- v0.25: Conventional Commits en inglés para commits y títulos de PR (6.1 "Commits y PR").
- v0.26: HU-00.10 cerrada (historial, borrado lógico, B4 en las tablas de Tenancy, permisos de `anon` y `authenticated` retirados); notas en HU-00.08, HU-00.09, HU-01.02 y HU-01.04.
- v0.27: sin subagentes y con evaluación técnica antes de programar (ADR 0028, reemplaza a 0027).
- v0.28: se mantiene OpenSpec, con una aprobación normal y dos en temas delicados (ADR 0029, cambia en parte a 0028).
- v0.29: EP-01 cerrada en su parte MVP; OpenSpec con artefactos cortos en las historias normales (ADR 0030).
- v0.31: sistema de diseño del móvil en 6.5 (estilo flat; colores claros y oscuros con contraste calculado; tipografía, espacios, componentes y sus estados; modo oscuro que sigue al celular; azul por defecto y colores de marca blanca probados), HU-10.01, HU-10.05 y EP-08; nombre comercial propuesto: PlayerTech. Historias de pantallas HU-01.11, HU-02.15, HU-02.16 y HU-02.17; HU-01.10, HU-02.13 y HU-02.14 suman su parte de pantalla (cada historia nueva es de punta a punta); EP-10 pasa primero en el orden de iteraciones. HU-01.06 (cancelar una invitación) pasa al MVP y la búsqueda de jugadores muestra si falta la autorización (HU-02.15).
- v0.30: la academia se gestiona desde el móvil y el operador no gestiona academias (ADR 0031, reemplaza a 0020); HU-01.10 (cambiar el nombre de la academia) y HU-02.13 (PPT, PEP, documento extranjero y contacto opcional).
- v0.32: Expo SDK 58 y NativeWind v5 en versión candidata fijada (ADR 0032, reemplaza a 0019); HU-10.01 crea vacíos `packages/api-client` y `packages/domain`, y su tema incluye tipografía, espacios y radios.
- v0.33: arquitectura y stack del móvil en un archivo propio ([3.8](mobile-architecture.md)), con diagramas de componentes, del flujo de una petición, del sistema de diseño y de la distribución.
- v0.34: las cuentas nacen solo de una invitación: registro público de Supabase Auth cerrado y la API crea la cuenta al unirse, con la clave secreta solo en un adaptador (ADR 0033, HU-01.12); HU-10.08 (recuperar la clave).
- v0.35: el enlace de invitación abre una página web mínima servida por la API, con los estilos de la app (ADR 0034, HU-01.13); HU-10.07 descartada.
- v0.36: inventario de pruebas ([6.3.1](test-inventory.md)), actualizado a mano en el mismo commit que crea, renombra o borra una prueba.
- v0.37: recibo de caja en PDF (HU-05.08) con QuestPDF ([ADR 0037](decisions.md)); versión, uso y licencia en [3.1](architecture.md#questpdf-versión-uso-y-licencia).
