-- HU-01.09: renews the pending OWNER invitation of an academy (new token, 7 days) so the platform admin can send it.
-- The author is auth.uid() (claims the API sets per connection), never a parameter, and must be in platform_admins.
-- security definer: the admin is not a member, so RLS hides the invitation. Empty search_path: everything is qualified.
-- With create_tenant, the only exceptions to "the interceptor writes audit_logs": same format, only the changed columns.
-- Returns NOT_PLATFORM_ADMIN, TENANT_NOT_FOUND, TENANT_SUSPENDED or NO_PENDING_INVITATION (writing nothing), or RENEWED with the data for the email.
create or replace function public.renew_owner_invitation(p_tenant_id uuid, p_token_hash text, p_request_id text)
returns table (result text, invitation_id uuid, email text, tenant_name text, expires_at timestamptz)
language plpgsql
volatile
security definer
set search_path = ''
as $$
#variable_conflict use_column
declare
  v_actor uuid := (select auth.uid());
  v_tenant public.tenants;
  v_before public.tenant_invitations;
  v_after public.tenant_invitations;
begin
  if not exists (select 1 from public.platform_admins a where a.user_id = v_actor) then
    return query select 'NOT_PLATFORM_ADMIN', null::uuid, null::text, null::text, null::timestamptz;
    return;
  end if;

  select t.* into v_tenant from public.tenants t where t.id = p_tenant_id;
  if not found then
    return query select 'TENANT_NOT_FOUND', null::uuid, null::text, null::text, null::timestamptz;
    return;
  end if;
  if v_tenant.status <> 'ACTIVE' then
    return query select 'TENANT_SUSPENDED', null::uuid, null::text, null::text, null::timestamptz;
    return;
  end if;

  -- The lock makes a simultaneous send wait until this one commits. Only create_tenant makes OWNER invitations: one per academy.
  select i.* into v_before
  from public.tenant_invitations i
  where i.tenant_id = p_tenant_id and i.role = 'OWNER' and i.accepted_at is null and i.revoked_at is null
  order by i.created_at desc
  limit 1
  for update;
  if not found then
    return query select 'NO_PENDING_INVITATION', null::uuid, null::text, null::text, null::timestamptz;
    return;
  end if;

  update public.tenant_invitations i
  set token_hash = p_token_hash, expires_at = now() + interval '7 days', updated_at = now(), updated_by = v_actor
  where i.id = v_before.id
  returning i.* into v_after;

  insert into public.audit_logs (id, tenant_id, user_id, actor_type, action, entity, entity_id, changes, request_id, created_at)
  values (gen_random_uuid(), p_tenant_id, v_actor, 'USER', 'UPDATE', 'tenant_invitations', v_after.id,
          jsonb_build_object(
            'before', jsonb_build_object('expires_at', v_before.expires_at, 'token_hash', '[REDACTED]'),
            'after', jsonb_build_object('expires_at', v_after.expires_at, 'token_hash', '[REDACTED]')),
          p_request_id, now());

  return query select 'RENEWED', v_after.id, v_after.email, v_tenant.name, v_after.expires_at;
end
$$;

-- Supabase grants EXECUTE by default: it is removed from everyone. The grant to app_api is in roles/app_api.sql.
revoke all on function public.renew_owner_invitation(uuid, text, text) from public, anon, authenticated, service_role;
