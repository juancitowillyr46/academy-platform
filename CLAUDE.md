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

Stories are worked by flow (ADR 0035): first the concept and the design of every screen of the flow are approved, then all its stories are fixed and proposed together, then coded one after the other. The steps below apply to each story of the flow.

1. **Check it is ready:** it has acceptance criteria and a contract, its dependencies are Done, its tables exist in section 5.4 (`docs/data-model.md`). If not, stop and say what is missing.
2. **Evaluate, then propose (OpenSpec):** first the technical evaluation (see Iterations). Then `/openspec-propose` with the story file as input. The change is named like the story file (`openspec/changes/hu-NN-MM-<slug>/`): proposal, spec delta (one requirement and one scenario per criterion, with its marker `[Unit]`, `[Arq]`, `[Int]`, `[E2E]`), design (contract, files, migration) and tasks (tests first). Add the line `Cambio: openspec/changes/hu-NN-MM-<slug>` to the story file. Keep the artifacts of regular stories short, without repeating the story (ADR 0030); delicate ones stay complete. Run `openspec validate --strict`. Hand over the evaluation and the changes of the whole flow together and **wait for approval before writing any test or code** (ADR 0029, 0035).
3. **Apply:** `/openspec-apply-change`. Tests first, then the code until they pass. Keep tests minimal: only what the criteria ask for. Every test created, renamed or deleted updates its row in `docs/test-inventory.md` (6.3.1) by hand, in the same commit; no script generates it.
4. **Close:**
   - regenerate `apps/api/openapi/v1.json`;
   - apply the story's "Impacto en arquitectura / documentación" in the affected `docs/` files;
   - set the story's status to `Hecha` in its epic's table (`README.md` of the epic folder) (and in the table of section 7.2 when the epic status changes);
   - `/openspec-archive-change` as the last commit of the PR (updates `openspec/specs/`); in the story file, `Cambio:` becomes `Spec: openspec/specs/<capability>`;
   - branch named like the story file (`hu-NN-MM-<slug>`), PR titled as a Conventional Commit in English (`feat(auth): validate Supabase JWT (HU-00.03)`; the Spanish story title goes in the PR body), with the `[M]` criteria as a checklist.
- **Commits:** Conventional Commits in English (`<type>(<scope>): <description> (HU-NN.MM)`), see 6.1 "Commits y PR" in `docs/conventions.md`.
- **The story is the source.** If a criterion changes while proposing or implementing, fix the story file first, then the change. Never the other way round.
- OpenSpec project rules and context: `openspec/config.yaml`.

## Iterations

- No subagents: all the work happens in the main session, one flow at a time and its stories one after the other (ADR 0028, 0035). Process in section 7.1 (`docs/backlog/README.md`); record in `docs/backlog/iterations.md`.
- **Technical evaluation first:** before proposing or coding, inspect the story, code and database without changing them, test the important doubts leaving nothing behind, and give the Product Owner one page: what changes, what can fail, what was verified and what was not, and the decisions needed. **Stop for approval before proposing** if there is an important doubt or decision, or if the story touches security, isolation, money, permissions or sensitive data; otherwise continue with the proposal and ask for one approval of both. If something new appears later, stop and ask.
- Always separate what was verified from what is assumed. Never assume.
- From HU-00.04, check every branch touching the API, EF Core or `database/` against the 8 points in `.claude/agents/tenant-isolation-reviewer.md` before its PR. It is a self-review: for security, isolation, money, permissions or sensitive data, say so in the PR and ask the Product Owner to review too.
- Run `[E2E]` on local Supabase and stop it afterwards. Never touch the cloud project.
- Token use: new conversation per iteration, starting from `iterations.md`; filter outputs; batch corrections. Never reduce tests.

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
- Write code in its final form from the first delivery, not refactored later: check the diff against "Código terminado en la primera entrega" in 6.1 before the PR.

**Data**
- Table and column names in `snake_case`; `id uuid` (v7, generated in the API); money `numeric(12,2)` / `decimal`.
- Closed lists: C# enums (PascalCase) stored as `text` + `check` with **UPPER_SNAKE English codes** through `UpperSnakeEnumConverter<T>`.
- Audit: `created_by` / `updated_by` and `audit_logs` are written by the interceptor, never by hand. Only exceptions: the database functions `create_tenant` (HU-01.01), `renew_owner_invitation` (HU-01.09) and `accept_invitation` (HU-01.04), because their author is not yet a member of the academy.
- Soft delete (`deleted_at`, `deleted_by`) only on catalogs and people. Financial and legal records are **never deleted**: they are voided or reversed (`VOID`, `REVERSED`) or revoked/closed with a date. Unique indexes on soft-deleted tables are partial (`where deleted_at is null`).
- Dates and times are interpreted in the academy's time zone (`tenants.timezone`).

**API**
- Errors: Problem Details (RFC 9457) with `code` (UPPER_SNAKE) and `traceId`. No stack traces, SQL or internal names.
- JSON in camelCase; enums as `"PAST_DUE"`; ISO 8601 dates; ids as strings.
- Lists are paginated (`items`, `page`, `pageSize`, `totalCount`, `totalPages`; `pageSize` ≤ 100).
- `DELETE` exists only on catalogs and people (soft delete → `204`; in use → `409 *_IN_USE`) and on pure relations such as a guardian link (real delete, kept in `audit_logs` → `204`).
- `POST /payments` requires an `Idempotency-Key` header.
- The OpenAPI document is generated from code; never write it by hand.

**Security of a public repository**
- Never commit secrets: User Secrets locally, environment variables on the server, GitHub secrets in CI.
- Seed data is always fictitious.

## Language

- Code, comments (C#, SQL, scripts, configuration), script output, developer-only error messages, identifiers, commits, branch names and enum values: **English**.
- Documentation content in `docs/` and user-facing messages (mobile and web): **Spanish**. File names in `docs/`: English.

## Commands

Available once HU-00.01 and HU-00.02 are done:

```bash
supabase start
dotnet build apps/api/AcademyPlatform.slnx
dotnet test  apps/api/AcademyPlatform.slnx
```
