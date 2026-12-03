-- HU-01.05: rules of tenant_members that hold no matter who updates it. Re-runnable.
--   AP001: the academy would be left without an ACTIVE OWNER (the API answers LAST_OWNER).
--   AP002: a membership never changes its user or its academy.
-- security definer: it must see every owner and lock the academy row, whatever RLS allows the caller.
-- Empty search_path: every object is qualified.
create or replace function public.guard_tenant_member()
returns trigger
language plpgsql
volatile
security definer
set search_path = ''
as $$
begin
  if new.user_id <> old.user_id or new.tenant_id <> old.tenant_id then
    raise exception 'A membership keeps its user and its academy.' using errcode = 'AP002';
  end if;

  if old.role = 'OWNER' and old.status = 'ACTIVE' and (new.role <> 'OWNER' or new.status <> 'ACTIVE') then
    -- The lock puts simultaneous changes in line: the next query sees what the previous one committed.
    perform 1 from public.tenants t where t.id = old.tenant_id for no key update;
    if not exists (
      select 1 from public.tenant_members m
      where m.tenant_id = old.tenant_id and m.id <> old.id and m.role = 'OWNER' and m.status = 'ACTIVE'
    ) then
      raise exception 'An academy keeps at least one active owner.' using errcode = 'AP001';
    end if;
  end if;

  return new;
end
$$;

revoke all on function public.guard_tenant_member() from public, anon, authenticated, service_role;

drop trigger if exists guard_tenant_member on public.tenant_members;
create trigger guard_tenant_member before update on public.tenant_members
  for each row execute function public.guard_tenant_member();
