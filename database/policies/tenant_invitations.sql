-- RLS of public.tenant_invitations (barrier B5). Re-runnable. Policies only for app_api: anon/authenticated (Supabase REST API) see nothing.
-- Every academy row requires: the academy of the route (app.tenant_id) AND an ACTIVE membership of the session user (auth.uid()).
-- Without a user or app.tenant_id the comparison is null: zero rows (fails closed).
-- Only academy creation (create_tenant) makes an OWNER invitation: no member creates it, changes it or turns another into OWNER.
-- delete: reserved to OWNER and ADMIN; app_api lacks the DELETE privilege (the policy is the second barrier).

drop policy if exists tenant_invitations_select on public.tenant_invitations;
create policy tenant_invitations_select on public.tenant_invitations for select to app_api
  using (tenant_id = nullif(current_setting('app.tenant_id', true), '')::uuid and public.has_role(tenant_id, array['OWNER','ADMIN']));

drop policy if exists tenant_invitations_insert on public.tenant_invitations;
create policy tenant_invitations_insert on public.tenant_invitations for insert to app_api
  with check (tenant_id = nullif(current_setting('app.tenant_id', true), '')::uuid and public.has_role(tenant_id, array['OWNER','ADMIN']) and role <> 'OWNER');

drop policy if exists tenant_invitations_update on public.tenant_invitations;
create policy tenant_invitations_update on public.tenant_invitations for update to app_api
  using (tenant_id = nullif(current_setting('app.tenant_id', true), '')::uuid and public.has_role(tenant_id, array['OWNER','ADMIN']) and role <> 'OWNER')
  with check (tenant_id = nullif(current_setting('app.tenant_id', true), '')::uuid and public.has_role(tenant_id, array['OWNER','ADMIN']) and role <> 'OWNER');

drop policy if exists tenant_invitations_delete on public.tenant_invitations;
create policy tenant_invitations_delete on public.tenant_invitations for delete to app_api
  using (tenant_id = nullif(current_setting('app.tenant_id', true), '')::uuid and public.has_role(tenant_id, array['OWNER','ADMIN']) and role <> 'OWNER');
