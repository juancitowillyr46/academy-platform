-- HU-05.01: a payment is historic; it only goes from CONFIRMED to REVERSED, once, with who, when and why (HU-05.04). Re-runnable.
--   AP007: anything else.
-- The audit columns may change: the interceptor stamps them and their foreign keys are "on delete set null".
create or replace function public.guard_payment()
returns trigger
language plpgsql
volatile
set search_path = ''
as $$
begin
  if (new.id, new.tenant_id, new.payer_guardian_id, new.amount, new.method, new.reference, new.paid_on, new.notes, new.receipt_number,
      new.registered_by_member_id, new.registered_by_name, new.pending_after, new.idempotency_key, new.request_hash, new.created_at)
     is distinct from
     (old.id, old.tenant_id, old.payer_guardian_id, old.amount, old.method, old.reference, old.paid_on, old.notes, old.receipt_number,
      old.registered_by_member_id, old.registered_by_name, old.pending_after, old.idempotency_key, old.request_hash, old.created_at)
     or ((new.status, new.reversed_at, new.reversed_by_member_id, new.reversed_by_name, new.reversal_reason)
         is distinct from
         (old.status, old.reversed_at, old.reversed_by_member_id, old.reversed_by_name, old.reversal_reason)
         and (old.status, new.status) is distinct from ('CONFIRMED', 'REVERSED')) then
    raise exception 'A payment only admits being reversed, once.' using errcode = 'AP007';
  end if;

  if old.status = 'CONFIRMED' and new.status = 'REVERSED'
     and (new.reversed_at is null or new.reversed_by_member_id is null or coalesce(btrim(new.reversal_reason), '') = '') then
    raise exception 'A reversal needs who, when and why.' using errcode = 'AP007';
  end if;

  return new;
end
$$;

revoke all on function public.guard_payment() from public, anon, authenticated, service_role;

drop trigger if exists guard_payment on public.payments;
create trigger guard_payment before update on public.payments
  for each row execute function public.guard_payment();
