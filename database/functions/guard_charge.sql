-- HU-04.03: a charge is historic; only its status and void reason change. Re-runnable.
--   AP005: anything else.
--   AP006: a STAFF member voids a charge (HU-05.01: STAFF changes the status when registering a payment, but only OWNER and ADMIN void).
-- The audit columns may change: the interceptor stamps them and their foreign keys are "on delete set null".
create or replace function public.guard_charge()
returns trigger
language plpgsql
volatile
set search_path = ''
as $$
begin
  if (new.id, new.tenant_id, new.enrollment_id, new.enrollment_item_id, new.player_id, new.concept_id, new.responsible_guardian_id,
      new.description, new.period, new.amount, new.due_date, new.created_at)
     is distinct from
     (old.id, old.tenant_id, old.enrollment_id, old.enrollment_item_id, old.player_id, old.concept_id, old.responsible_guardian_id,
      old.description, old.period, old.amount, old.due_date, old.created_at) then
    raise exception 'A charge only admits a change of status and void reason.' using errcode = 'AP005';
  end if;

  if new.status = 'VOID' and old.status <> 'VOID' and public.has_role(new.tenant_id, array['STAFF']) then
    raise exception 'Only an owner or an admin voids a charge.' using errcode = 'AP006';
  end if;

  return new;
end
$$;

revoke all on function public.guard_charge() from public, anon, authenticated, service_role;

drop trigger if exists guard_charge on public.charges;
create trigger guard_charge before update on public.charges
  for each row execute function public.guard_charge();
