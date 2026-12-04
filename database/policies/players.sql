-- RLS of public.players (barrier B5). Re-runnable. Policies only for app_api: anon/authenticated (Supabase REST API) see nothing.
-- Every academy row requires: the academy of the route (app.tenant_id) AND an ACTIVE membership of the session user (auth.uid()).
-- Without a user or app.tenant_id the comparison is null: zero rows (fails closed).
-- Members read; OWNER, ADMIN and STAFF write (HU-02.01). OWNER and ADMIN update (HU-02.12).

drop policy if exists players_select on public.players;
create policy players_select on public.players for select to app_api
  using (tenant_id = nullif(current_setting('app.tenant_id', true), '')::uuid and public.is_member(tenant_id));

drop policy if exists players_insert on public.players;
create policy players_insert on public.players for insert to app_api
  with check (tenant_id = nullif(current_setting('app.tenant_id', true), '')::uuid and public.has_role(tenant_id, array['OWNER','ADMIN','STAFF']));

drop policy if exists players_update on public.players;
create policy players_update on public.players for update to app_api
  using (tenant_id = nullif(current_setting('app.tenant_id', true), '')::uuid and public.has_role(tenant_id, array['OWNER','ADMIN']))
  with check (tenant_id = nullif(current_setting('app.tenant_id', true), '')::uuid and public.has_role(tenant_id, array['OWNER','ADMIN']));
