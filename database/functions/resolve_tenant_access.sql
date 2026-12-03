-- Barrier B3 (docs/security.md 4.1): a user's membership in an academy and the academy's status.
-- B3 reads the membership before the session's academy is known (app.tenant_id is not set yet), so this function,
-- security definer (owned by the migrator, who is not subject to RLS), does the read: at most ONE row for the (tenant, user) pair, never lists.
--
-- HU-00.05: the user is the session's (auth.uid(), with the JWT claims the API sets per connection);
-- the function takes no user, so it cannot look up someone else's membership.
--
-- Empty search_path: every object is qualified (public.*) and nothing can be shadowed by an earlier schema;
-- uuid, text and the operators belong to pg_catalog, which always resolves.
--
-- Empty row: the academy does not exist. Null member_*: the user is not a member. The API treats both cases,
-- and a DISABLED member, the same way: 404.
drop function if exists public.resolve_tenant_access(uuid, uuid);

create or replace function public.resolve_tenant_access(p_tenant_id uuid)
returns table (tenant_status text, member_id uuid, member_role text, member_status text)
language sql
stable
security definer
set search_path = ''
as $$
  select t.status, m.id, m.role, m.status
  from public.tenants t
  left join public.tenant_members m on m.tenant_id = t.id and m.user_id = (select auth.uid())
  where t.id = p_tenant_id
$$;

-- Supabase grants EXECUTE to anon/authenticated by default: it is removed. The grant to app_api is in roles/app_api.sql.
revoke all on function public.resolve_tenant_access(uuid) from public, anon, authenticated, service_role;
