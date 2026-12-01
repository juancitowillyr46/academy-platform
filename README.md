# Academy Platform

Multi-tenant SaaS platform for football academies: players, guardians, enrollments, partial payments and e-invoicing.

> **Status:** specification phase. The first stories (E0 — technical foundations) are next. See [`docs/specification.md`](docs/specification.md).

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
docs/           specification.md (single source of truth) and diagrams
```

## Documentation

Everything lives in **[`docs/specification.md`](docs/specification.md)** (written in Spanish): architecture decisions, security, data model and dictionary, conventions, epics and user stories with their API contracts, and open questions.

## Getting started

> Available once stories E0-01 and E0-02 are done.

Prerequisites: .NET 10 SDK, Docker Desktop, Supabase CLI, Node.js LTS and pnpm.

```bash
supabase start                                  # local Postgres, Auth, Storage, Studio
dotnet build apps/api/AcademyPlatform.slnx
dotnet test  apps/api/AcademyPlatform.slnx
```

Secrets (connection strings, provider keys) go in .NET User Secrets locally and in environment variables on the server. **Never commit secrets**; CI runs gitleaks on every push.

## How we work

- One user story = one pull request titled `HU-x.y Title`, with code, tests, the regenerated `apps/api/openapi/v1.json` and the story's status updated in the specification.
- `main` is protected: merges only through pull requests with green CI.

## License

Not defined yet. Until a license is added, all rights are reserved.
