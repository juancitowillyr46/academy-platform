-- Barrera B3 (docs/security.md 4.1): membresía del usuario en una academia y estado de la academia.
-- B3 lee la membresía antes de conocer la academia de la sesión (app.tenant_id aún no está fijado), así que esta función
-- security definer (propiedad de quien migra, que no está sujeto a RLS) hace la lectura: devuelve a lo sumo UNA fila sobre el par (tenant, usuario), nunca listas.
--
-- HU-00.05: el usuario es el de la sesión (auth.uid(), con los claims del JWT que fija la API por conexión);
-- la función no recibe usuario, así que no puede consultar la membresía de otro.
--
-- search_path vacío: todo objeto va cualificado (public.*) y no hay nada que un esquema anterior pueda suplantar;
-- uuid, text y los operadores son de pg_catalog, que siempre se resuelve.
--
-- Fila vacía: la academia no existe. member_* nulos: el usuario no es miembro. La API trata ambos casos,
-- y el de miembro DISABLED, igual: 404.
drop function if exists public.resolve_tenant_access(uuid, uuid);

create or replace function public.resolve_tenant_access(p_tenant_id uuid)
returns table (tenant_status text, member_id uuid, member_role text, member_status text)
language sql
stable
security definer
set search_path = ''
as $$
  select t.status, m.id, m.role, m.status
  from public.tenants t
  left join public.tenant_members m on m.tenant_id = t.id and m.user_id = (select auth.uid())
  where t.id = p_tenant_id
$$;

-- Supabase concede EXECUTE por defecto a anon/authenticated: se retira. El grant a app_api va en roles/app_api.sql.
revoke all on function public.resolve_tenant_access(uuid) from public, anon, authenticated, service_role;
