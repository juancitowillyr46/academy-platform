-- HU-01.02: academias ACTIVE donde el usuario de la sesión es miembro ACTIVE, con su rol y su marca. Solo lee.
-- security definer: esta consulta no tiene academia en la ruta y RLS la exige (app.tenant_id).
-- Sin parámetros: el usuario sale de auth.uid() (claims que fija la API por conexión), así que nadie puede pedir la lista de otro.
-- search_path vacío: todo objeto va cualificado. Sin marca, el nombre visible es el de la academia.
create or replace function public.list_my_tenants()
returns table (tenant_id uuid, name text, slug text, role text, display_name text, primary_color text)
language sql
stable
security definer
set search_path = ''
as $$
  select t.id, t.name, t.slug, m.role, coalesce(b.display_name, t.name), b.primary_color
  from public.tenant_members m
  join public.tenants t on t.id = m.tenant_id
  left join public.tenant_branding b on b.tenant_id = t.id
  where m.user_id = (select auth.uid()) and m.status = 'ACTIVE' and t.status = 'ACTIVE'
  order by coalesce(b.display_name, t.name), t.id
$$;

-- Supabase concede EXECUTE por defecto: se retira a todos. El grant a app_api va en roles/app_api.sql.
revoke all on function public.list_my_tenants() from public, anon, authenticated, service_role;
