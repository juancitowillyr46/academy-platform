-- RLS de public.tenant_legal_profiles (barrera B5). Re-ejecutable. Políticas solo para app_api: anon/authenticated (API REST de Supabase) no ven nada.
-- Toda fila de academia exige: academia de la ruta (app.tenant_id) Y membresía ACTIVE del usuario de la sesión (auth.uid()).
-- Sin usuario o sin app.tenant_id la comparación da null: cero filas (falla cerrado).

drop policy if exists tenant_legal_profiles_select on public.tenant_legal_profiles;
create policy tenant_legal_profiles_select on public.tenant_legal_profiles for select to app_api
  using (tenant_id = nullif(current_setting('app.tenant_id', true), '')::uuid and public.is_member(tenant_id));

drop policy if exists tenant_legal_profiles_insert on public.tenant_legal_profiles;
create policy tenant_legal_profiles_insert on public.tenant_legal_profiles for insert to app_api
  with check (tenant_id = nullif(current_setting('app.tenant_id', true), '')::uuid and public.has_role(tenant_id, array['OWNER','ADMIN']));

drop policy if exists tenant_legal_profiles_update on public.tenant_legal_profiles;
create policy tenant_legal_profiles_update on public.tenant_legal_profiles for update to app_api
  using (tenant_id = nullif(current_setting('app.tenant_id', true), '')::uuid and public.has_role(tenant_id, array['OWNER','ADMIN']))
  with check (tenant_id = nullif(current_setting('app.tenant_id', true), '')::uuid and public.has_role(tenant_id, array['OWNER','ADMIN']));
