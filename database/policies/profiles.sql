-- RLS de public.profiles (barrera B5). Re-ejecutable. Políticas solo para app_api: anon/authenticated (API REST de Supabase) no ven nada.
-- Toda fila de academia exige: academia de la ruta (app.tenant_id) Y membresía ACTIVE del usuario de la sesión (auth.uid()).
-- Sin usuario o sin app.tenant_id la comparación da null: cero filas (falla cerrado).
-- No es de academia: cada usuario lee y edita solo su propia fila (no depende de app.tenant_id). Sin insert/delete.

drop policy if exists profiles_select on public.profiles;
create policy profiles_select on public.profiles for select to app_api
  using (id = (select auth.uid()));

drop policy if exists profiles_update on public.profiles;
create policy profiles_update on public.profiles for update to app_api
  using (id = (select auth.uid()))
  with check (id = (select auth.uid()));
