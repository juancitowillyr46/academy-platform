# Academy Platform

Multi-tenant SaaS platform for football academies: players, guardians, enrollments, partial payments and e-invoicing.

> **Status:** specification phase; the .NET solution skeleton exists (EP-00). See [`docs/`](docs/README.md).

## Build and test (API)

Requires the .NET SDK pinned in [`global.json`](global.json) (10.0.400 or a later 10.0.x feature band).

```bash
dotnet build  apps/api/AcademyPlatform.slnx
dotnet test   apps/api/AcademyPlatform.slnx
dotnet format apps/api/AcademyPlatform.slnx --verify-no-changes
```

## What it does

- **Academies (tenants)** with their owner and staff, each one fully isolated from the others.
- **Players and guardians**, including data-processing consent for minors.
- **Enrollments and charges**: billing concepts, packages with promotional prices, automatic monthly fees.
- **Payments with partial allocations**: any linked guardian can pay one or several charges, fully or partially.
- **Account statements** and WhatsApp payment reminders.
- **Electronic invoicing** through an authorized provider.
- **Groups and training schedules**: venues and weekly schedule templates.

## Stack

| Layer | Technology |
|---|---|
| API | .NET 10, Minimal APIs, EF Core — modular monolith (hexagonal ports for internal services, vertical slices for use cases) |
| Background jobs | Hangfire (inside the API at first) |
| Database & auth | PostgreSQL on Supabase (Auth, Storage, Vault) with Row-Level Security |
| Mobile (MVP) | Expo (React Native), Expo Router, gluestack-ui v5, NativeWind v5, TanStack Query |
| Web (after the pilot) | Angular 22, PrimeNG 22, Tailwind CSS v4 |
| CI | GitHub Actions |

## Multi-tenancy in one paragraph

Shared database with `tenant_id` on every tenant table and five barriers: RLS enabled on every table (B1), Supabase JWT validation (B2), membership check for the `tenantId` in the route (B3), EF Core named query filter + `SaveChanges` interceptor (B4), and RLS policies per tenant and role (B5). A user from academy A gets `404` for anything that belongs to academy B.

## Repository layout

```
apps/api        .NET 10 API (AcademyPlatform.slnx)
apps/mobile     Expo app
apps/web        Angular app (after the pilot)
packages/       api-client (generated from OpenAPI) and domain (shared enums, error codes)
database/       RLS policies, views and functions (versioned SQL)
supabase/       local Supabase configuration
docs/           documentation (single source of truth): one file per topic, backlog/ with one file per epic, diagrams
```

## Documentation

Everything lives in **[`docs/`](docs/README.md)** (written in Spanish; start from its index): architecture decisions, security, data model and dictionary, conventions, epics and user stories with their API contracts, and open questions.

Epics are coded `EP-NN` and user stories `HU-NN.MM` (`NN` = epic), for example `HU-01.03`.

## Getting started

> Available once stories HU-00.01 and HU-00.02 are done.

Prerequisites: .NET 10 SDK, Docker Desktop, Node.js 22.20+ (24 LTS recommended) and the OpenSpec CLI (`npm install -g @fission-ai/openspec`). OpenSpec sends anonymous usage stats by default; we turn them off with `openspec config set telemetry.enabled false` (or `OPENSPEC_TELEMETRY=0`).

Do **not** install the Supabase CLI or pnpm globally: the Supabase CLI is a dev dependency of the repo (exact version in the root `package.json`) and pnpm comes with Node through Corepack (`packageManager` in `package.json`). Install the tools once with `corepack pnpm install`.

```bash
corepack pnpm install                           # once: installs the pinned Supabase CLI
corepack pnpm db:start                          # local Postgres, Auth, Storage, Studio, Mailpit (needs Docker Desktop running)
corepack pnpm db:reset                          # EF migrations + app_api role + seed on the local database (wipes the public schema)
dotnet build apps/api/AcademyPlatform.slnx
dotnet test  apps/api/AcademyPlatform.slnx
corepack pnpm db:stop                           # stops the containers; data is kept
```

Local Supabase (ports 54321 API/Auth, 54322 Postgres, 54323 Studio, 54324 Mailpit):

- **Turn on:** open Docker Desktop and wait until the engine is running, then `corepack pnpm db:start`. On a fresh clone the flow is `corepack pnpm install` → `corepack pnpm db:start` → `corepack pnpm db:reset`. `corepack pnpm db:status` shows the URLs and keys (the *anon key* is what the `[E2E]` tests read from `SUPABASE_ANON_KEY`).
- **Turn off:** `corepack pnpm db:stop`, or stop the `supabase_*_academy-platform` containers from Docker Desktop. If another local Supabase project is running, stop it first (the ports are the defaults).
Try the API from Scalar: `corepack pnpm db:start` → `corepack pnpm db:reset` → set the connection string in User Secrets (`dotnet user-secrets set "ConnectionStrings:Default" "<the string db:reset prints>" --project apps/api/src/Hosts/AcademyPlatform.Api`) → `dotnet run --project apps/api/src/Hosts/AcademyPlatform.Api` (Development, `http://localhost:5080`) → open `http://localhost:5080/scalar` → `corepack pnpm db:token ana.owner@test.com` (prints only the JWT; optional second argument: another password, default `Test1234!`) → paste it as the Bearer token in Scalar → `GET /dev/me`.

- Do not run `supabase db reset` on a database you want to keep.
- Details (corepack and pnpm, access URLs, where each setting lives, pinned image versions, the data volume): [`docs/architecture.md` section 3.7](docs/architecture.md#37-entorno-de-desarrollo-local).

Secrets (connection strings, provider keys) go in .NET User Secrets locally and in environment variables on the server. **Never commit secrets**; CI runs gitleaks on every push.

## How we work

- One user story = one pull request titled as a Conventional Commit in English, e.g. `feat(tenancy): invite a member by email (HU-01.03)` (branch `hu-NN-MM-<slug>`, same name as the story file), with code, tests, the regenerated `apps/api/openapi/v1.json` and the story's status updated in its epic's table.
- `main` is protected: merges only through pull requests with green CI.

## License

Not defined yet. Until a license is added, all rights are reserved.
