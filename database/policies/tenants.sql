-- RLS of public.tenants (barrier B5). Re-runnable. Policies only for app_api: anon/authenticated (Supabase REST API) see nothing.
-- Every academy row requires: the academy of the route (app.tenant_id) AND an ACTIVE membership of the session user (auth.uid()).
-- Without a user or app.tenant_id the comparison is null: zero rows (fails closed).
-- No insert/delete for app_api: creation and suspension are not done by a member of the academy.
-- Update (HU-01.10): only the OWNER of the route academy, and app_api may only change name, updated_at and updated_by (roles/app_api.sql).

drop policy if exists tenants_select on public.tenants;
create policy tenants_select on public.tenants for select to app_api
  using (id = nullif(current_setting('app.tenant_id', true), '')::uuid and public.is_member(id));

drop policy if exists tenants_update on public.tenants;
create policy tenants_update on public.tenants for update to app_api
  using (id = nullif(current_setting('app.tenant_id', true), '')::uuid and public.has_role(id, array['OWNER']))
  with check (id = nullif(current_setting('app.tenant_id', true), '')::uuid and public.has_role(id, array['OWNER']));
