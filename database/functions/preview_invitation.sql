-- HU-01.12: preview of an invitation without a session (to join or to sign in and accept). Read only.
-- security definer: there is no user or academy in the session, so RLS hides the invitation. Empty search_path: everything is qualified.
-- Returns VALID with the academy (branding name and color), the role, the invited email and whether that email has an account;
-- or, with the other columns null, INVITATION_EXPIRED (expired, revoked, used or unknown) or TENANT_SUSPENDED.
-- Never returns the token or its hash.
create or replace function public.preview_invitation(p_token_hash text)
returns table (result text, academy_name text, primary_color text, role text, email text, has_account boolean)
language plpgsql
stable
security definer
set search_path = ''
as $$
#variable_conflict use_column
declare
  v_invitation public.tenant_invitations;
  v_tenant public.tenants;
begin
  select i.* into v_invitation
  from public.tenant_invitations i
  where i.token_hash = p_token_hash and i.accepted_at is null and i.revoked_at is null and i.expires_at > now();
  if not found then
    return query select 'INVITATION_EXPIRED', null::text, null::text, null::text, null::text, null::boolean;
    return;
  end if;

  select t.* into v_tenant from public.tenants t where t.id = v_invitation.tenant_id;
  if v_tenant.status <> 'ACTIVE' then
    return query select 'TENANT_SUSPENDED', null::text, null::text, null::text, null::text, null::boolean;
    return;
  end if;

  return query
  select 'VALID', coalesce(b.display_name, v_tenant.name), b.primary_color, v_invitation.role, v_invitation.email,
         exists (select 1 from auth.users u where lower(u.email) = lower(v_invitation.email))
  from (select 1) one
  left join public.tenant_branding b on b.tenant_id = v_tenant.id;
end
$$;

-- Supabase grants EXECUTE by default: it is removed from everyone. The grant to app_api is in roles/app_api.sql.
revoke all on function public.preview_invitation(text) from public, anon, authenticated, service_role;
