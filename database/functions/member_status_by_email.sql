-- HU-01.03: status (ACTIVE, DISABLED) of the member with that email in the academy of the session; null if there is none.
-- security definer: app_api cannot read auth.users. Read only.
-- The academy comes from app.tenant_id and the user from auth.uid(), never from a parameter; only OWNER and ADMIN get an answer.
-- Empty search_path: every object is qualified.
create or replace function public.member_status_by_email(p_email text)
returns text
language sql
stable
security definer
set search_path = ''
as $$
  select m.status
  from public.tenant_members m
  join auth.users u on u.id = m.user_id
  where m.tenant_id = nullif(current_setting('app.tenant_id', true), '')::uuid
    and public.has_role(m.tenant_id, array['OWNER','ADMIN'])
    and lower(u.email) = lower(p_email)
  order by m.status -- ACTIVE before DISABLED
  limit 1
$$;

-- Supabase grants EXECUTE by default: it is removed from everyone. The grant to app_api is in roles/app_api.sql.
revoke all on function public.member_status_by_email(text) from public, anon, authenticated, service_role;
