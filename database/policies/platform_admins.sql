-- RLS de public.platform_admins. Re-ejecutable. Políticas solo para app_api: anon/authenticated (API REST de Supabase) no ven nada.
-- No es de academia: cada usuario solo ve si él mismo es administrador de plataforma.
-- Sin insert/update/delete: el primer administrador se inserta directamente en la base (docs/security.md 4.3).

drop policy if exists platform_admins_select on public.platform_admins;
create policy platform_admins_select on public.platform_admins for select to app_api
  using (user_id = (select auth.uid()));
