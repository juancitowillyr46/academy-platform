-- RLS de public.audit_logs (barrera B5). Re-ejecutable. Políticas solo para app_api: anon/authenticated (API REST de Supabase) no ven nada.
-- Toda fila de academia exige: academia de la ruta (app.tenant_id) Y membresía ACTIVE del usuario de la sesión (auth.uid()).
-- Sin usuario o sin app.tenant_id la comparación da null: cero filas (falla cerrado).
-- Inmutable: sin update ni delete. Lee OWNER/ADMIN; escribe el interceptor en nombre de cualquier miembro de la ruta.

drop policy if exists audit_logs_select on public.audit_logs;
create policy audit_logs_select on public.audit_logs for select to app_api
  using (tenant_id = nullif(current_setting('app.tenant_id', true), '')::uuid and public.has_role(tenant_id, array['OWNER','ADMIN']));

drop policy if exists audit_logs_insert on public.audit_logs;
create policy audit_logs_insert on public.audit_logs for insert to app_api
  with check (tenant_id = nullif(current_setting('app.tenant_id', true), '')::uuid and public.is_member(tenant_id));
