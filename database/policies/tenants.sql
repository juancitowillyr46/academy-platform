-- RLS of public.tenants (barrier B5). Re-runnable. Policies only for app_api: anon/authenticated (Supabase REST API) see nothing.
-- Every academy row requires: the academy of the route (app.tenant_id) AND an ACTIVE membership of the session user (auth.uid()).
-- Without a user or app.tenant_id the comparison is null: zero rows (fails closed).
-- No insert/update/delete for app_api: creation and suspension are not done by a member of the academy.

drop policy if exists tenants_select on public.tenants;
create policy tenants_select on public.tenants for select to app_api
  using (id = nullif(current_setting('app.tenant_id', true), '')::uuid and public.is_member(id));
