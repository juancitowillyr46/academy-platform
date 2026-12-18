-- RLS of public.receipt_counters (barrier B5). Re-runnable. Policies only for app_api: anon/authenticated (Supabase REST API) see nothing.
-- Every academy row requires: the academy of the route (app.tenant_id) AND an ACTIVE membership of the session user (auth.uid()).
-- Without a user or app.tenant_id the comparison is null: zero rows (fails closed).
-- One row per academy with its last receipt number (HU-05.01). OWNER, ADMIN and STAFF take the next number when registering
-- a payment. VIEWER sees nothing. No delete.

drop policy if exists receipt_counters_select on public.receipt_counters;
create policy receipt_counters_select on public.receipt_counters for select to app_api
  using (tenant_id = nullif(current_setting('app.tenant_id', true), '')::uuid and public.has_role(tenant_id, array['OWNER','ADMIN','STAFF']));

drop policy if exists receipt_counters_insert on public.receipt_counters;
create policy receipt_counters_insert on public.receipt_counters for insert to app_api
  with check (tenant_id = nullif(current_setting('app.tenant_id', true), '')::uuid and public.has_role(tenant_id, array['OWNER','ADMIN','STAFF']));

drop policy if exists receipt_counters_update on public.receipt_counters;
create policy receipt_counters_update on public.receipt_counters for update to app_api
  using (tenant_id = nullif(current_setting('app.tenant_id', true), '')::uuid and public.has_role(tenant_id, array['OWNER','ADMIN','STAFF']))
  with check (tenant_id = nullif(current_setting('app.tenant_id', true), '')::uuid and public.has_role(tenant_id, array['OWNER','ADMIN','STAFF']));
