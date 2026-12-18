-- Each charge with what its CONFIRMED payments covered (HU-05.02, docs/data-model.md 5.7). Re-runnable.
-- security_invoker: the RLS of charges, billing_concepts, payments and payment_allocations applies to whoever reads the view.
-- Being overdue is not here: it depends on the date of the academy, which the query receives.

create or replace view public.v_charge_balances with (security_invoker = true) as
select c.id, c.tenant_id, c.player_id, c.responsible_guardian_id, b.category, c.description, c.period, c.amount,
  coalesce(p.paid, 0) as paid,
  c.amount - coalesce(p.paid, 0) as balance,
  c.due_date,
  case when c.status = 'PAID' then p.last_paid_on end as paid_on,
  c.status
from public.charges c
join public.billing_concepts b on b.tenant_id = c.tenant_id and b.id = c.concept_id
left join lateral (
  select sum(a.amount) as paid, max(pay.paid_on) as last_paid_on
  from public.payment_allocations a
  join public.payments pay on pay.tenant_id = a.tenant_id and pay.id = a.payment_id
  where a.tenant_id = c.tenant_id and a.charge_id = c.id and pay.status = 'CONFIRMED'
) p on true;
