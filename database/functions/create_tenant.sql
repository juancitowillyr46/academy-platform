-- HU-01.01: creates an academy with its owner in one operation. INTERNAL: app_api does not execute it; the caller decides the permission
-- (create_platform_tenant today; self-registration of HU-01.08 later).
-- The author is auth.uid() (claims the API sets per connection), never a parameter. The OWNER role is fixed.
-- security definer: whoever creates it is not a member of the academy, so RLS blocks writing it. Empty search_path: everything is qualified.
-- The only exception to "the interceptor writes audit_logs": the author is not a member and the insert policy would reject it.
-- Returns MEMBER_CREATED, INVITATION_CREATED or SLUG_TAKEN (writing nothing).
create or replace function public.create_tenant(
  p_tenant_id uuid, p_owner_id uuid, p_name text, p_slug text, p_business_type text, p_owner_email text, p_token_hash text, p_request_id text)
returns text
language plpgsql
volatile
security definer
set search_path = ''
as $$
declare
  v_actor uuid := (select auth.uid());
  v_email text := lower(p_owner_email);
  v_users uuid[];
  v_entity text;
  v_after jsonb;
begin
  insert into public.tenants (id, name, slug, business_type, status, created_by, updated_by)
  values (p_tenant_id, p_name, p_slug, p_business_type, 'ACTIVE', v_actor, v_actor)
  on conflict (slug) do nothing;
  if not found then
    return 'SLUG_TAKEN';
  end if;

  -- Only a confirmed email counts; if it matches more than one account, it is treated as no account.
  select array_agg(u.id) into v_users from auth.users u where lower(u.email) = v_email and u.email_confirmed_at is not null;

  if cardinality(v_users) = 1 then
    v_entity := 'tenant_members';
    insert into public.tenant_members as m (id, tenant_id, user_id, role, status, created_by, updated_by)
    values (p_owner_id, p_tenant_id, v_users[1], 'OWNER', 'ACTIVE', v_actor, v_actor)
    returning to_jsonb(m) into v_after;
  else
    v_entity := 'tenant_invitations';
    insert into public.tenant_invitations as i (id, tenant_id, email, role, token_hash, invited_by, expires_at, created_by, updated_by)
    values (p_owner_id, p_tenant_id, v_email, 'OWNER', p_token_hash, v_actor, now() + interval '7 days', v_actor, v_actor)
    returning to_jsonb(i) || jsonb_build_object('token_hash', '[REDACTED]') into v_after;
  end if;

  insert into public.audit_logs (id, tenant_id, user_id, actor_type, action, entity, entity_id, changes, request_id, created_at)
  select gen_random_uuid(), p_tenant_id, v_actor, case when v_actor is null then 'SYSTEM' else 'USER' end, 'CREATE', a.entity, a.entity_id,
         jsonb_build_object('before', null, 'after', a.after - array['created_at', 'created_by', 'updated_at', 'updated_by']), p_request_id, now()
  from (
    select 'tenants' as entity, t.id as entity_id, to_jsonb(t) as after from public.tenants t where t.id = p_tenant_id
    union all
    select v_entity, p_owner_id, v_after
  ) a;

  return case v_entity when 'tenant_members' then 'MEMBER_CREATED' else 'INVITATION_CREATED' end;
end
$$;

-- Supabase grants EXECUTE by default: it is removed from everyone. No grant to app_api.
revoke all on function public.create_tenant(uuid, uuid, text, text, text, text, text, text) from public, anon, authenticated, service_role;
