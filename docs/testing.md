# 6.3 Estrategia de pruebas

**Principio:** solo lo que puede romperse en silencio merece un test automatizado. Cada criterio de aceptación se marca según cómo se verifica.

**Inventario:** cada prueba está listada en [6.3.1](test-inventory.md) con su historia y criterio. Quien crea, renombra o borra una prueba actualiza su fila en el mismo commit.

| Marca | Tipo | Qué prueba | Base de datos |
|---|---|---|---|
| `[Unit]` | Unitaria | Una pieza aislada (conversor, interceptor, regla) | Ninguna |
| `[Arq]` | Arquitectura | Reglas de dependencias entre proyectos (NetArchTest) | Ninguna |
| `[Int]` | Integración | La API en memoria (`WebApplicationFactory`) con su configuración real, contra PostgreSQL real | PostgreSQL de prueba (Testcontainers) |
| `[E2E]` | Punta a punta | Lo que requiere los servicios de Supabase (Auth real, API REST con *anon key*) | Supabase local completo (`corepack pnpm db:start`) |
| `[V]` | Verificación ejecutable | Build, migraciones, escáner de secretos en CI | — |
| `[M]` | Revisión manual | Archivos, documentación, configuración inicial; una vez, en el PR | — |

**Base de datos de prueba**
- **Testcontainers** levanta un contenedor con la imagen `supabase/postgres` (incluye el esquema `auth` y los roles `authenticated` y `anon`), una vez por corrida.
- Sobre él se aplican: migraciones de EF Core → SQL de `database/` (funciones, políticas, vistas) → rol `app_api` → seed.
- La imagen no trae `auth.users.email_confirmed_at` (en Supabase la crea Auth): el fixture la agrega solo en la base de pruebas.
- Cada test crea sus propios datos con uuid nuevos (o usa el seed) para no depender de otros tests. Si hace falta limpiar entre tests: Respawn.
- **No se usan** EF Core InMemory ni SQLite (no tienen RLS, `check` ni el SQL real), ni la base de Supabase en la nube.

**Tokens en las pruebas**
- Integración: la API de prueba acepta tokens firmados con una llave de prueba; los tests generan tokens válidos, vencidos, alterados o de otro emisor. RLS funciona igual porque el interceptor usa el `sub` del usuario autenticado.
- E2E: tokens reales emitidos por Supabase Auth local.

**Proyectos**

```
tests/
├── AcademyPlatform.UnitTests/            → sin Docker
├── AcademyPlatform.Architecture.Tests/   → sin Docker
├── AcademyPlatform.Integration.Tests/    → Testcontainers (supabase/postgres)
└── AcademyPlatform.E2E.Tests/            → requiere `corepack pnpm db:start`; lee `SUPABASE_ANON_KEY` (la muestra `corepack pnpm db:status`) y opcionalmente `SUPABASE_URL`
```

Nombres de test que se leen como criterios: `MiembroDeshabilitado_RecibeNotFound`, `Rls_BlocksCrossTenantRead_WhenQueryFilterIsBypassed`.

**Comandos**

| Comando | Qué corre | Cuándo |
|---|---|---|
| `dotnet test --filter Category!=E2E` | Unit, arquitectura e integración | Siempre y en cada PR |
| `dotnet test --filter Category=E2E` | E2E | Antes de desplegar o en un paso aparte de CI |

**Pruebas del móvil (mínimas)**

Misma regla que la web: solo la lógica que puede romperse en silencio. Los criterios de aceptación los cubre la API; el cliente generado actúa como prueba de contrato.

| Tipo | Herramienta | Alcance | Cantidad |
|---|---|---|---|
| Unitarias | Jest (`jest-expo`) + React Native Testing Library | Redirecciones de sesión y academia, cliente de API (token + tenantId), traducción de errores, 401. Después, solo lógica de dinero (reparto de un pago) | 7 en EP-10 |
| De componente | — | No se hacen por defecto | 0 |
| E2E | Maestro | Solo los flujos que no pueden fallar en el piloto | 2 |

Flujos E2E del móvil:
1. **Humo de acceso:** login → selector de academia → inicio.
2. **Pago parcial:** registrar un pago aplicado a un cobro y ver el saldo actualizado.

Se ejecutan en un emulador contra la API y Supabase local; en CI, más adelante (requieren un emulador en el runner). Durante el piloto, antes de cada build de *preview*.

**Pruebas de la web:** se activan cuando se construya la web (después del piloto), con la política de abajo.

**Pruebas de la web (mínimas)**

Regla: en la web solo se prueba la lógica que puede romperse en silencio. Los criterios de aceptación ya los cubren los tests de la API, y el cliente generado desde el OpenAPI actúa como prueba de contrato (si la API cambia, la web no compila).

| Tipo | Herramienta | Alcance | Cantidad |
|---|---|---|---|
| Unitarias | Vitest | Guards, interceptores, traducción de errores. Fuera de EP-11, solo lógica de dinero (por ejemplo, el reparto de un pago) | 7 en EP-11; después, solo si la historia trae lógica de cálculo |
| De componente | — | No se hacen por defecto | 0 |
| E2E de interfaz | Playwright | Solo los flujos que no pueden fallar en el piloto | 2 |

Flujos E2E:
1. **Humo de acceso:** login → selector de academia → panel.
2. **Pago parcial:** registrar un pago aplicado a un cobro y ver el saldo actualizado en el estado de cuenta.

No se prueban: maquetado, clases de Tailwind, apariencia de PrimeNG, pantallas de solo lectura.

Organización: unitarias junto al archivo (`*.spec.ts`), HTTP simulado con `HttpTestingController`, `await fixture.whenStable()` (app sin zone.js). E2E en `apps/web/e2e/`, con selectores `data-testid` o por rol, sobre el seed de Supabase local. Unitarias en `web.yml`; E2E de Playwright en `e2e.yml`, junto con las E2E de la API.

**Integración continua (GitHub Actions)**
- El repositorio es **público**: los runners estándar de GitHub son gratis e ilimitados en repositorios públicos.
- `api.yml` (si cambia `apps/api/**` o `database/**`): build → unit + arquitectura + integración (runner `ubuntu-latest`, con Docker para Testcontainers).
- `mobile.yml` (si cambia `apps/mobile/**` o `packages/**`): typecheck, lint (incluye límites de importación), tests unitarios, verificación del cliente generado.
- `web.yml` (si cambia `apps/web/**` o `packages/**`; cuando exista la web): build, lint, tests unitarios.
- `security.yml` (siempre): gitleaks.
- `e2e.yml` al fusionar a `main` o a mano: `corepack pnpm install` (CLI de Supabase fijada), `corepack pnpm db:start`, seed, E2E.
- Caché de paquetes NuGet; `concurrency` para cancelar ejecuciones viejas; filtro de rutas para no correr tests si solo cambian `docs/**` o `*.md`.

**Consideraciones por ser un repositorio público**
- Ningún secreto en el código, el historial ni los workflows: gitleaks en CI y revisión en cada PR.
- La llave `service_role`, las credenciales de facturación y la llave de licencia de PrimeNG nunca se escriben en el repositorio (solo variables de entorno, Vault o secretos de GitHub).
- El seed y los ejemplos usan solo datos ficticios (`@test.com`, documentos inventados).
- No usar runners propios (self-hosted) en el repositorio público: un PR externo podría ejecutar código en esa máquina.
- Los workflows que corren con PRs de terceros no deben tener acceso a secretos (`pull_request`, no `pull_request_target`).
- Licencia del repositorio: definir cuál (o dejarlo sin licencia si no se quiere permitir su reutilización).
