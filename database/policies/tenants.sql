-- RLS de public.tenants (barrera B5). Re-ejecutable. Políticas solo para app_api: anon/authenticated (API REST de Supabase) no ven nada.
-- Toda fila de academia exige: academia de la ruta (app.tenant_id) Y membresía ACTIVE del usuario de la sesión (auth.uid()).
-- Sin usuario o sin app.tenant_id la comparación da null: cero filas (falla cerrado).
-- Sin insert/update/delete para app_api: el alta y la suspensión no las hace un miembro de la academia.

drop policy if exists tenants_select on public.tenants;
create policy tenants_select on public.tenants for select to app_api
  using (id = nullif(current_setting('app.tenant_id', true), '')::uuid and public.is_member(id));
