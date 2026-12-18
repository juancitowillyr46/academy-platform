-- HU-05.08: what a cash receipt shows of the academy of the session, only if it has legal data.
-- security definer: RLS hides tenant_legal_profiles from STAFF, who also hands out receipts. Read only; never the tax regime nor the agreements.
-- The academy comes from app.tenant_id and the caller from auth.uid(), never from a parameter; VIEWER gets no rows.
-- Empty search_path: every object is qualified.
create or replace function public.receipt_issuer()
returns table (display_name text, legal_name text, tax_id_type text, tax_id text, tax_id_dv text, address text, city_code text, phone text, email text, receipt_footer text)
language sql
stable
security definer
set search_path = ''
as $$
  select coalesce(b.display_name, t.name), l.legal_name, l.tax_id_type, l.tax_id, l.tax_id_dv, l.address, l.city_code, l.phone, l.email, b.receipt_footer
  from public.tenants t
  join public.tenant_legal_profiles l on l.tenant_id = t.id
  left join public.tenant_branding b on b.tenant_id = t.id
  where t.id = nullif(current_setting('app.tenant_id', true), '')::uuid
    and public.has_role(t.id, array['OWNER','ADMIN','STAFF'])
$$;

-- Supabase grants EXECUTE by default: it is removed from everyone. The grant to app_api is in roles/app_api.sql.
revoke all on function public.receipt_issuer() from public, anon, authenticated, service_role;
