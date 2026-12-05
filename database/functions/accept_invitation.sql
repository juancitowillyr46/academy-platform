-- HU-01.04: the session user accepts an invitation: creates the membership and marks the invitation as used (and, HU-01.12, the profile).
-- The user is auth.uid() (claims the API sets per connection) and the email comes from auth.users, never from a parameter.
-- The academy and the role come from the invitation.
-- security definer: there is no academy in the route, so RLS hides the invitation. Empty search_path: everything is qualified.
-- Writes audit_logs (like create_tenant and renew_owner_invitation): same format as the interceptor, without the token hash.
-- Returns ACCEPTED, or (writing nothing) INVITATION_EXPIRED, EMAIL_NOT_CONFIRMED, INVITATION_EMAIL_MISMATCH, TENANT_SUSPENDED,
-- ALREADY_MEMBER or MEMBER_DISABLED. The order matters: only the owner of the email learns about the academy.
create or replace function public.accept_invitation(p_token_hash text, p_member_id uuid, p_request_id text)
returns table (result text, tenant_id uuid, name text, role text)
language plpgsql
volatile
security definer
set search_path = ''
as $$
#variable_conflict use_column
declare
  v_actor uuid := (select auth.uid());
  v_email text;
  v_tenant public.tenants;
  v_invitation public.tenant_invitations;
  v_accepted_at timestamptz;
  v_status text;
  v_member jsonb;
begin
  -- The lock makes a simultaneous accept wait until this one commits; then it finds the invitation already used.
  select i.* into v_invitation
  from public.tenant_invitations i
  where i.token_hash = p_token_hash and i.accepted_at is null and i.revoked_at is null and i.expires_at > now()
  for update;
  if not found then
    return query select 'INVITATION_EXPIRED', null::uuid, null::text, null::text;
    return;
  end if;

  select lower(u.email) into v_email from auth.users u where u.id = v_actor and u.email_confirmed_at is not null;
  if v_email is null then
    return query select 'EMAIL_NOT_CONFIRMED', null::uuid, null::text, null::text;
    return;
  end if;
  if v_email <> lower(v_invitation.email) then
    return query select 'INVITATION_EMAIL_MISMATCH', null::uuid, null::text, null::text;
    return;
  end if;

  select t.* into v_tenant from public.tenants t where t.id = v_invitation.tenant_id;
  if v_tenant.status <> 'ACTIVE' then
    return query select 'TENANT_SUSPENDED', null::uuid, null::text, null::text;
    return;
  end if;

  -- An existing membership is never changed: an invitation does not give back a removed access.
  insert into public.tenant_members as m (id, tenant_id, user_id, role, status, created_by, updated_by)
  values (p_member_id, v_tenant.id, v_actor, v_invitation.role, 'ACTIVE', v_actor, v_actor)
  on conflict (tenant_id, user_id) do nothing
  returning to_jsonb(m) into v_member;
  if v_member is null then
    select m.status into v_status from public.tenant_members m where m.tenant_id = v_tenant.id and m.user_id = v_actor;
    return query select case v_status when 'DISABLED' then 'MEMBER_DISABLED' else 'ALREADY_MEMBER' end, null::uuid, null::text, null::text;
    return;
  end if;

  -- HU-01.12: an account created by joining brings its name and phone in its metadata; the profile is created once.
  -- The user can change their own metadata with the public key: the name is trimmed and capped, an invalid phone stays null.
  insert into public.profiles (id, full_name, phone, created_by, updated_by)
  select v_actor, left(btrim(u.raw_user_meta_data ->> 'full_name'), 100),
         case when u.raw_user_meta_data ->> 'phone' ~ '^\+[0-9]{8,15}$' then u.raw_user_meta_data ->> 'phone' end,
         v_actor, v_actor
  from auth.users u
  where u.id = v_actor and coalesce(btrim(u.raw_user_meta_data ->> 'full_name'), '') <> ''
  on conflict (id) do nothing;

  update public.tenant_invitations i
  set accepted_at = now(), updated_at = now(), updated_by = v_actor
  where i.id = v_invitation.id
  returning i.accepted_at into v_accepted_at;

  insert into public.audit_logs (id, tenant_id, user_id, actor_type, action, entity, entity_id, changes, request_id, created_at)
  values
    (gen_random_uuid(), v_tenant.id, v_actor, 'USER', 'CREATE', 'tenant_members', p_member_id,
     jsonb_build_object('before', null, 'after', v_member - array['created_at', 'created_by', 'updated_at', 'updated_by']), p_request_id, now()),
    (gen_random_uuid(), v_tenant.id, v_actor, 'USER', 'UPDATE', 'tenant_invitations', v_invitation.id,
     jsonb_build_object('before', jsonb_build_object('accepted_at', null), 'after', jsonb_build_object('accepted_at', v_accepted_at)), p_request_id, now());

  return query select 'ACCEPTED', v_tenant.id, v_tenant.name, v_invitation.role;
end
$$;

-- Supabase grants EXECUTE by default: it is removed from everyone. The grant to app_api is in roles/app_api.sql.
revoke all on function public.accept_invitation(text, uuid, text) from public, anon, authenticated, service_role;
