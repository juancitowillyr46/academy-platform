-- HU-01.02: ACTIVE academies where the session user is an ACTIVE member, with their role and brand. Read only.
-- security definer: this query has no academy in the route and RLS requires it (app.tenant_id).
-- No parameters: the user comes from auth.uid() (claims the API sets per connection), so nobody can ask for someone else's list.
-- Empty search_path: every object is qualified. Without a brand, the display name is the academy's name.
create or replace function public.list_my_tenants()
returns table (tenant_id uuid, name text, slug text, role text, display_name text, primary_color text)
language sql
stable
security definer
set search_path = ''
as $$
  select t.id, t.name, t.slug, m.role, coalesce(b.display_name, t.name), b.primary_color
  from public.tenant_members m
  join public.tenants t on t.id = m.tenant_id
  left join public.tenant_branding b on b.tenant_id = t.id
  where m.user_id = (select auth.uid()) and m.status = 'ACTIVE' and t.status = 'ACTIVE'
  order by coalesce(b.display_name, t.name), t.id
$$;

-- Supabase grants EXECUTE by default: it is removed from everyone. The grant to app_api is in roles/app_api.sql.
revoke all on function public.list_my_tenants() from public, anon, authenticated, service_role;
