# EP-00 — Fundaciones técnicas (API)

**Estado:** En curso · **Prioridad:** MVP · **Esfuerzo:** 8 M (+ HU-00.08, HU-00.09, HU-00.11, HU-00.13)

**Descripción**
Dejar lista la base técnica, segura y verificable, para construir las funcionalidades.
- **Incluye:** solución modular, base de datos local con seed, autenticación, contexto del tenant, RLS, convenciones, Scalar, auditoría y borrado lógico, suite de aislamiento.
- **No incluye:** worker separado. El despliegue (HU-00.08) se hace después de EP-06.

**Criterios de aceptación**
- Un token de Supabase local permite llamar a un endpoint protegido desde Scalar.
- Las cinco barreras (B1 a B5) tienen al menos una prueba automática que pasa.
- CI ejecuta build, pruebas, escáner de secretos y verificación del OpenAPI en cada PR.
- Todo cambio queda con quién y cuándo (`created_by`, `updated_by`, `audit_logs`), y nada se borra físicamente por error.

**Contrato de la épica**

| Método | Ruta | Propósito |
|---|---|---|
| GET | `/health/db` | Estado de la base de datos |
| GET | `/dev/me` | Claims del token (solo Development) |
| GET | `/openapi/v1.json` · `/scalar` | Documentación (no en Production) |

| HU | Título | Prioridad | Tamaño | Depende de | Estado |
|---|---|---|---|---|---|
| [HU-00.01](hu-00-01-modular-solution.md) | Repositorio y solución con estructura modular | MVP | M | — | Hecha |
| [HU-00.02](hu-00-02-local-database-and-seed.md) | Base de datos local, núcleo del modelo y seed | MVP | M | HU-00.01 | Hecha |
| [HU-00.03](hu-00-03-supabase-authentication.md) | Autenticación con Supabase (B2) | MVP | M | HU-00.02 | Hecha |
| [HU-00.04](hu-00-04-tenant-context-and-global-filter.md) | Contexto del tenant y filtro global (B3, B4) | MVP | M | HU-00.03 | Hecha |
| [HU-00.05](hu-00-05-database-rls.md) | Seguridad en la base: RLS (B1, B5) | MVP | M | HU-00.04 | Hecha |
| [HU-00.06](hu-00-06-cross-cutting-conventions.md) | Convenciones transversales de datos y API | MVP | M | HU-00.01 | Hecha |
| [HU-00.07](hu-00-07-interactive-docs-and-contract.md) | Documentación interactiva y contrato versionado | MVP | M | HU-00.06 | Hecha |
| [HU-00.10](hu-00-10-audit-and-soft-delete.md) | Auditoría y borrado lógico | MVP | M | HU-00.05, HU-00.06 | Hecha |
| [HU-00.08](hu-00-08-pilot-deployment.md) | Despliegue del piloto en VPS Hostinger + Dokploy | MVP | M | EP-06 | Pendiente |
| [HU-00.09](hu-00-09-isolation-suite.md) | Suite de aislamiento completa | MVP | M | EP-06 | Pendiente |
| [HU-00.11](hu-00-11-invalid-list-value-field.md) | Indicar el campo de un valor fuera de lista | MVP | S | HU-00.06 | Pendiente |
| [HU-00.12](hu-00-12-openapi-enum-values.md) | Documentar los valores de las listas cerradas en el OpenAPI | MVP | S | HU-00.07 | Pendiente |
| [HU-00.13](hu-00-13-concurrent-requests-and-plain-text.md) | Responder bien a peticiones simultáneas y a textos inválidos | MVP | M | HU-02.10, HU-02.11, HU-05.04 | Pendiente |

Cada historia con criterios tiene su archivo en esta carpeta (enlazado en la tabla). El estado vive solo en esta tabla.
