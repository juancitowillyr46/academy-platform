-- RLS of public.payments (barrier B5). Re-runnable. Policies only for app_api: anon/authenticated (Supabase REST API) see nothing.
-- Every academy row requires: the academy of the route (app.tenant_id) AND an ACTIVE membership of the session user (auth.uid()).
-- Without a user or app.tenant_id the comparison is null: zero rows (fails closed).
-- OWNER, ADMIN and STAFF read and register (HU-05.01); OWNER and ADMIN update, only to reverse (HU-05.04, guard_payment).
-- VIEWER sees nothing. No delete: financial record.

drop policy if exists payments_select on public.payments;
create policy payments_select on public.payments for select to app_api
  using (tenant_id = nullif(current_setting('app.tenant_id', true), '')::uuid and public.has_role(tenant_id, array['OWNER','ADMIN','STAFF']));

drop policy if exists payments_insert on public.payments;
create policy payments_insert on public.payments for insert to app_api
  with check (tenant_id = nullif(current_setting('app.tenant_id', true), '')::uuid and public.has_role(tenant_id, array['OWNER','ADMIN','STAFF']));

drop policy if exists payments_update on public.payments;
create policy payments_update on public.payments for update to app_api
  using (tenant_id = nullif(current_setting('app.tenant_id', true), '')::uuid and public.has_role(tenant_id, array['OWNER','ADMIN']))
  with check (tenant_id = nullif(current_setting('app.tenant_id', true), '')::uuid and public.has_role(tenant_id, array['OWNER','ADMIN']));
