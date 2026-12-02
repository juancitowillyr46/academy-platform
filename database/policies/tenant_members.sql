-- RLS de public.tenant_members (barrera B5). Re-ejecutable. Políticas solo para app_api: anon/authenticated (API REST de Supabase) no ven nada.
-- Toda fila de academia exige: academia de la ruta (app.tenant_id) Y membresía ACTIVE del usuario de la sesión (auth.uid()).
-- Sin usuario o sin app.tenant_id la comparación da null: cero filas (falla cerrado).
-- Un ADMIN no crea ni toca OWNER (no se asciende a sí mismo). Sin delete: se desactiva (status DISABLED).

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
