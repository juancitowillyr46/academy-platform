-- RLS of public.package_items (barrier B5). Re-runnable. Policies only for app_api: anon/authenticated (Supabase REST API) see nothing.
-- Every academy row requires: the academy of the route (app.tenant_id) AND an ACTIVE membership of the session user (auth.uid()).
-- Without a user or app.tenant_id the comparison is null: zero rows (fails closed).
-- OWNER, ADMIN and STAFF read; OWNER and ADMIN insert, update and delete, a pure relation (HU-04.02). VIEWER sees nothing.

drop policy if exists package_items_select on public.package_items;
create policy package_items_select on public.package_items for select to app_api
  using (tenant_id = nullif(current_setting('app.tenant_id', true), '')::uuid and public.has_role(tenant_id, array['OWNER','ADMIN','STAFF']));

drop policy if exists package_items_insert on public.package_items;
create policy package_items_insert on public.package_items for insert to app_api
  with check (tenant_id = nullif(current_setting('app.tenant_id', true), '')::uuid and public.has_role(tenant_id, array['OWNER','ADMIN']));

drop policy if exists package_items_update on public.package_items;
create policy package_items_update on public.package_items for update to app_api
  using (tenant_id = nullif(current_setting('app.tenant_id', true), '')::uuid and public.has_role(tenant_id, array['OWNER','ADMIN']))
  with check (tenant_id = nullif(current_setting('app.tenant_id', true), '')::uuid and public.has_role(tenant_id, array['OWNER','ADMIN']));

drop policy if exists package_items_delete on public.package_items;
create policy package_items_delete on public.package_items for delete to app_api
  using (tenant_id = nullif(current_setting('app.tenant_id', true), '')::uuid and public.has_role(tenant_id, array['OWNER','ADMIN']));
