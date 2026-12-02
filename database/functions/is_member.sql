-- Barrera B5 (docs/security.md 4.1): ¿el usuario de la sesión es miembro ACTIVE de la academia?
-- El usuario sale de auth.uid() (claims que fija la API por conexión), nunca de un parámetro.
-- security definer: tenant_members tiene RLS y la política de esa tabla también llama a estas funciones.
-- search_path vacío: todo objeto va cualificado.
create or replace function public.is_member(p_tenant_id uuid)
returns boolean
language sql
stable
security definer
set search_path = ''
as $$
  select exists (
    select 1 from public.tenant_members m
    where m.tenant_id = p_tenant_id and m.user_id = (select auth.uid()) and m.status = 'ACTIVE'
  )
$$;

-- Miembro ACTIVE con alguno de los roles dados (OWNER, ADMIN, STAFF, VIEWER).
create or replace function public.has_role(p_tenant_id uuid, p_roles text[])
returns boolean
language sql
stable
security definer
set search_path = ''
as $$
  select exists (
    select 1 from public.tenant_members m
    where m.tenant_id = p_tenant_id and m.user_id = (select auth.uid()) and m.status = 'ACTIVE' and m.role = any (p_roles)
  )
$$;

revoke all on function public.is_member(uuid) from public, anon, authenticated, service_role;
revoke all on function public.has_role(uuid, text[]) from public, anon, authenticated, service_role;
