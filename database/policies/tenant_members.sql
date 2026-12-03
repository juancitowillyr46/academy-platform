-- RLS of public.tenant_members (barrier B5). Re-runnable. Policies only for app_api: anon/authenticated (Supabase REST API) see nothing.
-- Every academy row requires: the academy of the route (app.tenant_id) AND an ACTIVE membership of the session user (auth.uid()).
-- Without a user or app.tenant_id the comparison is null: zero rows (fails closed).
-- An ADMIN neither creates nor touches OWNER (cannot promote themselves). No delete: it is disabled (status DISABLED).

drop policy if exists tenant_members_select on public.tenant_members;
create policy tenant_members_select on public.tenant_members for select to app_api
  using (tenant_id = nullif(current_setting('app.tenant_id', true), '')::uuid and public.is_member(tenant_id));

drop policy if exists tenant_members_insert on public.tenant_members;
create policy tenant_members_insert on public.tenant_members for insert to app_api
  with check (tenant_id = nullif(current_setting('app.tenant_id', true), '')::uuid and (public.has_role(tenant_id, array['OWNER']) or (public.has_role(tenant_id, array['ADMIN']) and role <> 'OWNER')));

drop policy if exists tenant_members_update on public.tenant_members;
create policy tenant_members_update on public.tenant_members for update to app_api
  using (tenant_id = nullif(current_setting('app.tenant_id', true), '')::uuid and (public.has_role(tenant_id, array['OWNER']) or (public.has_role(tenant_id, array['ADMIN']) and role <> 'OWNER')))
  with check (tenant_id = nullif(current_setting('app.tenant_id', true), '')::uuid and (public.has_role(tenant_id, array['OWNER']) or (public.has_role(tenant_id, array['ADMIN']) and role <> 'OWNER')));
