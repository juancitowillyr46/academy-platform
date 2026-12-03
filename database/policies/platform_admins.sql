-- RLS of public.platform_admins. Re-runnable. Policies only for app_api: anon/authenticated (Supabase REST API) see nothing.
-- Not academy-owned: each user only sees whether they are a platform admin themselves.
-- No insert/update/delete: the first admin is inserted directly in the database (docs/security.md 4.3).

drop policy if exists platform_admins_select on public.platform_admins;
create policy platform_admins_select on public.platform_admins for select to app_api
  using (user_id = (select auth.uid()));
