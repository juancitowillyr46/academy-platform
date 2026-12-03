-- HU-01.07: the API never writes the signed agreement (dpa_*); the operator records it with another database user. Re-runnable.
--   AP003: app_api tried to write dpa_accepted_version or dpa_accepted_at.
-- session_user too: `set role` or a security definer function does not skip the rule.
create or replace function public.guard_tenant_legal_profile()
returns trigger
language plpgsql
volatile
set search_path = ''
as $$
begin
  if 'app_api' in (session_user, current_user) and (
    (tg_op = 'INSERT' and (new.dpa_accepted_version is not null or new.dpa_accepted_at is not null))
    or (tg_op = 'UPDATE' and (new.dpa_accepted_version is distinct from old.dpa_accepted_version or new.dpa_accepted_at is distinct from old.dpa_accepted_at))
  ) then
    raise exception 'Only the operator records the signed agreement.' using errcode = 'AP003';
  end if;

  return new;
end
$$;

revoke all on function public.guard_tenant_legal_profile() from public, anon, authenticated, service_role;

drop trigger if exists guard_tenant_legal_profile on public.tenant_legal_profiles;
create trigger guard_tenant_legal_profile before insert or update on public.tenant_legal_profiles
  for each row execute function public.guard_tenant_legal_profile();
