-- HU-01.05: name and email of the given users, only if they are members of the academy of the session.
-- security definer: RLS hides other people's profiles and app_api cannot read auth.users. Read only.
-- The academy comes from app.tenant_id and the caller from auth.uid(), never from a parameter; only OWNER and ADMIN get an answer.
-- Empty search_path: every object is qualified. Without a profile, full_name is null.
create or replace function public.tenant_member_identities(p_user_ids uuid[])
returns table (user_id uuid, full_name text, email text)
language sql
stable
security definer
set search_path = ''
as $$
  select m.user_id, p.full_name, u.email
  from public.tenant_members m
  join auth.users u on u.id = m.user_id
  left join public.profiles p on p.id = m.user_id
  where m.tenant_id = nullif(current_setting('app.tenant_id', true), '')::uuid
    and public.has_role(m.tenant_id, array['OWNER','ADMIN'])
    and m.user_id = any (p_user_ids)
$$;

-- Supabase grants EXECUTE by default: it is removed from everyone. The grant to app_api is in roles/app_api.sql.
revoke all on function public.tenant_member_identities(uuid[]) from public, anon, authenticated, service_role;
