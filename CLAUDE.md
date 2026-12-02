# CLAUDE.md

Multi-tenant SaaS for football academies. Monorepo: `apps/api` (.NET 10), `apps/mobile` (Expo), `apps/web` (Angular, after the pilot), `packages/`, `database/`.

## Source of truth

- **`docs/`** is the single source of truth (in Spanish). Start from the index, `docs/README.md`. Do not read every file: read only
  - the file of the user story you are working on (`docs/backlog/epic-NN-*/hu-NN-MM-*.md`) and, if needed, its epic (`README.md` in the same folder), and
  - the sections that story cites. Section numbers are kept inside each file, for example 5.4 (tables) in `docs/data-model.md`, 6.2 (API conventions) in `docs/conventions.md`.
- Codes: epics `EP-NN`, user stories `HU-NN.MM` (`NN` = epic). Codes are never reused or renumbered.
- If the code and the documentation disagree, stop and ask. Do not silently follow either one.
- Do not create documentation files outside the structure listed in `docs/README.md`. File names in English, content in Spanish.

## Workflow for every user story

1. **Check it is ready:** it has acceptance criteria and a contract, its dependencies are Done, its tables exist in section 5.4 (`docs/data-model.md`). If not, stop and say what is missing.
2. **Propose (OpenSpec):** `/openspec-propose` with the story file as input. The change is named like the story file (`openspec/changes/hu-NN-MM-<slug>/`): proposal, spec delta (one requirement and one scenario per criterion, with its marker `[Unit]`, `[Arq]`, `[Int]`, `[E2E]`), design (contract, files, migration) and tasks (tests first). Add the line `Cambio: openspec/changes/hu-NN-MM-<slug>` to the story file. Run `openspec validate --strict`. **Wait for approval of the change.**
3. **Apply:** `/openspec-apply-change`. Tests first, then the code until they pass. Keep tests minimal: only what the criteria ask for.
4. **Close:**
   - regenerate `apps/api/openapi/v1.json`;
   - apply the story's "Impacto en arquitectura / documentación" in the affected `docs/` files;
   - set the story's status to `Hecha` in its epic's table (`README.md` of the epic folder) (and in the table of section 7.2 when the epic status changes);
   - `/openspec-archive-change` as the last commit of the PR (updates `openspec/specs/`); in the story file, `Cambio:` becomes `Spec: openspec/specs/<capability>`;
   - branch named like the story file (`hu-NN-MM-<slug>`), PR titled as a Conventional Commit in English (`feat(auth): validate Supabase JWT (HU-00.03)`; the Spanish story title goes in the PR body), with the `[M]` criteria as a checklist.
- **Commits:** Conventional Commits in English (`<type>(<scope>): <description> (HU-NN.MM)`), see 6.1 "Commits y PR" in `docs/conventions.md`.
- **The story is the source.** If a criterion changes while proposing or implementing, fix the story file first, then the change. Never the other way round.
- OpenSpec project rules and context: `openspec/config.yaml`.

## Iterations and agents (orchestrator)

- Iterations are goal-based and recorded in `docs/backlog/iterations.md`; process in section 7.1 (`docs/backlog/README.md`).
- The main session is the **orchestrator**: it computes the frontier (ready stories whose dependencies are merged) and launches one `story-developer` subagent per story, each in its own git worktree (`.claude/agents/`).
- Subagents stop after each phase (PROPOSE, IMPLEMENT) and on any doubt; the orchestrator relays questions to the Product Owner. A subagent never assumes.
- At most **2** stories in progress; only **one** with a migration at a time.
- The orchestrator owns push, PRs, the merge queue (one at a time; others update from `main` and regenerate the OpenAPI), the epic status tables and `[E2E]` runs.
- From HU-00.04, run `tenant-isolation-reviewer` on every branch touching the API, EF Core or `database/` before opening its PR.
- Token use (section 7.1): start a new conversation per iteration from `iterations.md`; batch all findings into one correction round; record subagent token counters per phase.
- Review by risk: high (security, isolation, money, permissions, sensitive data) = reviewer on the design before coding and on the code; normal (other API, EF Core or `database/` changes) = code only; low = no reviewer. Never reduce tests. Re-review any fix to an isolation failure.
- Subagents never run `supabase start|stop|db reset` and never touch the cloud project.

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

**Code design**
- Follow section 6.1 in `docs/conventions.md`: the patterns we use and do not use, the anatomy of a slice, FluentValidation for request shape, `Result` for business rules.
- No new abstraction (interface, repository, base class, helper) without a reason listed in 6.1.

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
- Documentation content in `docs/` and user-facing messages (mobile and web): **Spanish**. File names in `docs/`: English.

## Commands

Available once HU-00.01 and HU-00.02 are done:

```bash
supabase start
dotnet build apps/api/AcademyPlatform.slnx
dotnet test  apps/api/AcademyPlatform.slnx
```
