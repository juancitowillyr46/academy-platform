-- HU-01.01: academy creation by the platform admin. The only one app_api executes.
-- Repeats the API's check in the database: the session user (auth.uid()) must be in platform_admins.
-- Returns NOT_PLATFORM_ADMIN (writing nothing) or the result of create_tenant.
create or replace function public.create_platform_tenant(
  p_tenant_id uuid, p_owner_id uuid, p_name text, p_slug text, p_business_type text, p_owner_email text, p_token_hash text, p_request_id text)
returns text
language plpgsql
volatile
security definer
set search_path = ''
as $$
begin
  if not exists (select 1 from public.platform_admins a where a.user_id = (select auth.uid())) then
    return 'NOT_PLATFORM_ADMIN';
  end if;

  return public.create_tenant(p_tenant_id, p_owner_id, p_name, p_slug, p_business_type, p_owner_email, p_token_hash, p_request_id);
end
$$;

-- The grant to app_api is in roles/app_api.sql.
revoke all on function public.create_platform_tenant(uuid, uuid, text, text, text, text, text, text) from public, anon, authenticated, service_role;
