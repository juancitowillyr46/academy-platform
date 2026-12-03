-- RLS of public.profiles (barrier B5). Re-runnable. Policies only for app_api: anon/authenticated (Supabase REST API) see nothing.
-- Every academy row requires: the academy of the route (app.tenant_id) AND an ACTIVE membership of the session user (auth.uid()).
-- Without a user or app.tenant_id the comparison is null: zero rows (fails closed).
-- Not academy-owned: each user reads and edits only their own row (does not depend on app.tenant_id). No insert/delete.

drop policy if exists profiles_select on public.profiles;
create policy profiles_select on public.profiles for select to app_api
  using (id = (select auth.uid()));

drop policy if exists profiles_update on public.profiles;
create policy profiles_update on public.profiles for update to app_api
  using (id = (select auth.uid()))
  with check (id = (select auth.uid()));
