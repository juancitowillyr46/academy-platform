-- HU-02.02: a saved consent does not change; only revoked_at is added, once. Re-runnable.
--   AP004: anything else (the API relies on it when two requests revoke at once).
-- The audit columns may change: the interceptor stamps them and their foreign keys are "on delete set null".
create or replace function public.guard_data_consent()
returns trigger
language plpgsql
volatile
set search_path = ''
as $$
begin
  if (new.id, new.tenant_id, new.subject_person_id, new.granted_by_person_id, new.purpose, new.policy_version, new.channel, new.evidence_path, new.granted_at, new.created_at)
     is distinct from
     (old.id, old.tenant_id, old.subject_person_id, old.granted_by_person_id, old.purpose, old.policy_version, old.channel, old.evidence_path, old.granted_at, old.created_at)
     or (old.revoked_at is not null and new.revoked_at is distinct from old.revoked_at) then
    raise exception 'A consent only admits its revocation date, once.' using errcode = 'AP004';
  end if;

  return new;
end
$$;

revoke all on function public.guard_data_consent() from public, anon, authenticated, service_role;

drop trigger if exists guard_data_consent on public.data_consents;
create trigger guard_data_consent before update on public.data_consents
  for each row execute function public.guard_data_consent();
