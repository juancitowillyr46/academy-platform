-- Barrier B5 (docs/security.md 4.1): is the session user an ACTIVE member of the academy?
-- The user comes from auth.uid() (claims the API sets per connection), never from a parameter.
-- security definer: tenant_members has RLS and that table's policy also calls these functions.
-- Empty search_path: every object is qualified.
create or replace function public.is_member(p_tenant_id uuid)
returns boolean
language sql
stable
security definer
set search_path = ''
as $$
  select exists (
    select 1 from public.tenant_members m
    where m.tenant_id = p_tenant_id and m.user_id = (select auth.uid()) and m.status = 'ACTIVE'
  )
$$;

-- ACTIVE member with any of the given roles (OWNER, ADMIN, STAFF, VIEWER).
create or replace function public.has_role(p_tenant_id uuid, p_roles text[])
returns boolean
language sql
stable
security definer
set search_path = ''
as $$
  select exists (
    select 1 from public.tenant_members m
    where m.tenant_id = p_tenant_id and m.user_id = (select auth.uid()) and m.status = 'ACTIVE' and m.role = any (p_roles)
  )
$$;

revoke all on function public.is_member(uuid) from public, anon, authenticated, service_role;
revoke all on function public.has_role(uuid, text[]) from public, anon, authenticated, service_role;
