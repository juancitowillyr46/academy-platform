-- RLS of public.player_positions (barrier B5). Re-runnable. Policies only for app_api: anon/authenticated (Supabase REST API) see nothing.
-- Every academy row requires: the academy of the route (app.tenant_id) AND an ACTIVE membership of the session user (auth.uid()).
-- Without a user or app.tenant_id the comparison is null: zero rows (fails closed).
-- Members read; OWNER and ADMIN update and delete (HU-02.05): a pure relation, deleted for real and kept in audit_logs.
-- STAFF also inserts, to register a player with their positions (HU-02.23); the API gives them no other way to add one.

drop policy if exists player_positions_select on public.player_positions;
create policy player_positions_select on public.player_positions for select to app_api
  using (tenant_id = nullif(current_setting('app.tenant_id', true), '')::uuid and public.is_member(tenant_id));

drop policy if exists player_positions_insert on public.player_positions;
create policy player_positions_insert on public.player_positions for insert to app_api
  with check (tenant_id = nullif(current_setting('app.tenant_id', true), '')::uuid and public.has_role(tenant_id, array['OWNER','ADMIN','STAFF']));

drop policy if exists player_positions_update on public.player_positions;
create policy player_positions_update on public.player_positions for update to app_api
  using (tenant_id = nullif(current_setting('app.tenant_id', true), '')::uuid and public.has_role(tenant_id, array['OWNER','ADMIN']))
  with check (tenant_id = nullif(current_setting('app.tenant_id', true), '')::uuid and public.has_role(tenant_id, array['OWNER','ADMIN']));

drop policy if exists player_positions_delete on public.player_positions;
create policy player_positions_delete on public.player_positions for delete to app_api
  using (tenant_id = nullif(current_setting('app.tenant_id', true), '')::uuid and public.has_role(tenant_id, array['OWNER','ADMIN']));
