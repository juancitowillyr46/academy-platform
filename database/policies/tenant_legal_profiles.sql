-- RLS of public.tenant_legal_profiles (barrier B5). Re-runnable. Policies only for app_api: anon/authenticated (Supabase REST API) see nothing.
-- Every academy row requires: the academy of the route (app.tenant_id) AND an ACTIVE membership of the session user (auth.uid()).
-- OWNER and ADMIN read; only OWNER writes (HU-01.07).
-- Without a user or app.tenant_id the comparison is null: zero rows (fails closed).

drop policy if exists tenant_legal_profiles_select on public.tenant_legal_profiles;
create policy tenant_legal_profiles_select on public.tenant_legal_profiles for select to app_api
  using (tenant_id = nullif(current_setting('app.tenant_id', true), '')::uuid and public.has_role(tenant_id, array['OWNER','ADMIN']));

drop policy if exists tenant_legal_profiles_insert on public.tenant_legal_profiles;
create policy tenant_legal_profiles_insert on public.tenant_legal_profiles for insert to app_api
  with check (tenant_id = nullif(current_setting('app.tenant_id', true), '')::uuid and public.has_role(tenant_id, array['OWNER']));

drop policy if exists tenant_legal_profiles_update on public.tenant_legal_profiles;
create policy tenant_legal_profiles_update on public.tenant_legal_profiles for update to app_api
  using (tenant_id = nullif(current_setting('app.tenant_id', true), '')::uuid and public.has_role(tenant_id, array['OWNER']))
  with check (tenant_id = nullif(current_setting('app.tenant_id', true), '')::uuid and public.has_role(tenant_id, array['OWNER']));
