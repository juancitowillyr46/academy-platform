-- RLS of public.guardian_links (barrier B5). Re-runnable. Policies only for app_api: anon/authenticated (Supabase REST API) see nothing.
-- Every academy row requires: the academy of the route (app.tenant_id) AND an ACTIVE membership of the session user (auth.uid()).
-- Without a user or app.tenant_id the comparison is null: zero rows (fails closed).
-- Members read; OWNER, ADMIN and STAFF insert (HU-02.01); OWNER and ADMIN update (HU-02.04) and delete (HU-02.09).

drop policy if exists guardian_links_select on public.guardian_links;
create policy guardian_links_select on public.guardian_links for select to app_api
  using (tenant_id = nullif(current_setting('app.tenant_id', true), '')::uuid and public.is_member(tenant_id));

drop policy if exists guardian_links_insert on public.guardian_links;
create policy guardian_links_insert on public.guardian_links for insert to app_api
  with check (tenant_id = nullif(current_setting('app.tenant_id', true), '')::uuid and public.has_role(tenant_id, array['OWNER','ADMIN','STAFF']));

drop policy if exists guardian_links_update on public.guardian_links;
create policy guardian_links_update on public.guardian_links for update to app_api
  using (tenant_id = nullif(current_setting('app.tenant_id', true), '')::uuid and public.has_role(tenant_id, array['OWNER','ADMIN']))
  with check (tenant_id = nullif(current_setting('app.tenant_id', true), '')::uuid and public.has_role(tenant_id, array['OWNER','ADMIN']));

drop policy if exists guardian_links_delete on public.guardian_links;
create policy guardian_links_delete on public.guardian_links for delete to app_api
  using (tenant_id = nullif(current_setting('app.tenant_id', true), '')::uuid and public.has_role(tenant_id, array['OWNER','ADMIN']));
