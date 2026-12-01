# CLAUDE.md

Multi-tenant SaaS for football academies. Monorepo: `apps/api` (.NET 10), `apps/mobile` (Expo), `apps/web` (Angular, after the pilot), `packages/`, `database/`.

## Source of truth

- **`docs/specification.md`** is the single source of truth (in Spanish). It is long: **never read it whole**. Read only:
  - the user story you are working on (section 7), and
  - the sections that story cites (for example 5.4 for tables, 6.2 for API conventions).
- If the code and the specification disagree, stop and ask. Do not silently follow either one.
- Do not create other documentation files. Changes to docs go into `docs/specification.md`.

## Workflow for every user story

1. **Check it is ready:** it has acceptance criteria and a contract, its dependencies are Done, its tables exist in section 5.4. If not, stop and say what is missing.
2. **Plan (plan mode):** list the files to create or change, the migration, and one test per acceptance criterion with its marker (`[Unit]`, `[Arq]`, `[Int]`, `[E2E]`). Wait for approval.
3. **Tests first**, then the code until they pass. Keep tests minimal: only what the criteria ask for.
4. **Close:**
   - regenerate `apps/api/openapi/v1.json`;
   - apply the story's "Impacto en arquitectura / documentación" in `docs/specification.md`;
   - set the story's status to `Hecha`;
   - PR titled `HU-x.y Title`, with the `[M]` criteria as a checklist.

## Non-negotiable rules

**Multi-tenancy (barriers B1–B5)**
- The tenant comes **only** from the route: `/api/v1/tenants/{tenantId}/...`. Request DTOs never have a `tenantId` property.
- Another tenant's resource → `404`, never `403`. Suspended tenant → `403 TENANT_SUSPENDED`.
- EF Core named query filters: `Tenant` is never disabled outside the membership filter. `SoftDelete` may be disabled on its own.
- `TenantId` is assigned by the `SaveChanges` interceptor, never by feature code.
- Every table in `public` has RLS enabled; policies, views (`security_invoker = true`) and functions live in `database/` and ship through migrations.
- The API connects as `app_api` (no `bypassrls`). The Supabase `service_role` key never reaches a client app.
- Every new tenant endpoint gets an isolation test ("A cannot read or write B").

**Modules**
- A module never references another module's internals, only its `*.Contracts` project. Modules never reference `Providers.Supabase`. Architecture tests enforce this.
- Internal services (email, storage, invoicing, vault) are ports in `Shared.Contracts` with adapters in `Providers.*` or the module's `Adapters/`.

**Data**
- Table and column names in `snake_case`; `id uuid` (v7, generated in the API); money `numeric(12,2)` / `decimal`.
- Closed lists: C# enums (PascalCase) stored as `text` + `check` with **UPPER_SNAKE English codes** through `UpperSnakeEnumConverter<T>`.
- Audit: `created_by` / `updated_by` and `audit_logs` are written by the interceptor, never by hand.
- Soft delete (`deleted_at`, `deleted_by`) only on catalogs and people. Financial and legal records are **never deleted**: they are voided or reversed (`VOID`, `REVERSED`) or revoked/closed with a date. Unique indexes on soft-deleted tables are partial (`where deleted_at is null`).
- Dates and times are interpreted in the academy's time zone (`tenants.timezone`).

**API**
- Errors: Problem Details (RFC 9457) with `code` (UPPER_SNAKE) and `traceId`. No stack traces, SQL or internal names.
- JSON in camelCase; enums as `"PAST_DUE"`; ISO 8601 dates; ids as strings.
- Lists are paginated (`items`, `page`, `pageSize`, `totalCount`, `totalPages`; `pageSize` ≤ 100).
- `DELETE` exists only on catalogs and people (soft delete → `204`); in use → `409 *_IN_USE`.
- `POST /payments` requires an `Idempotency-Key` header.
- The OpenAPI document is generated from code; never write it by hand.

**Security of a public repository**
- Never commit secrets: User Secrets locally, environment variables on the server, GitHub secrets in CI.
- Seed data is always fictitious.

## Language

- Code, identifiers, commits, branch names and enum values: **English**.
- `docs/specification.md` and user-facing messages (mobile and web): **Spanish**.

## Commands

Available once E0-01 and E0-02 are done:

```bash
supabase start
dotnet build apps/api/AcademyPlatform.slnx
dotnet test  apps/api/AcademyPlatform.slnx
```
