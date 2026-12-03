-- RLS de public.tenant_invitations (barrera B5). Re-ejecutable. Políticas solo para app_api: anon/authenticated (API REST de Supabase) no ven nada.
-- Toda fila de academia exige: academia de la ruta (app.tenant_id) Y membresía ACTIVE del usuario de la sesión (auth.uid()).
-- Sin usuario o sin app.tenant_id la comparación da null: cero filas (falla cerrado).
-- Una invitación OWNER solo la crea el alta de la academia (create_tenant): ningún miembro la crea, la cambia ni convierte otra en OWNER.
-- delete: reservado a OWNER y ADMIN; app_api no tiene el privilegio DELETE (la política es la segunda barrera).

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
