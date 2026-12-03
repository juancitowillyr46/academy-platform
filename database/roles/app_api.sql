-- Rol con el que se conecta la API (docs/security.md 4.2): nunca postgres.
-- Idempotente. Se ejecuta DESPUÉS de las migraciones, con el usuario de migraciones (no app_api).
-- Una sola transacción: el permiso de audit_logs nunca queda a medias (el grant general de abajo le daría UPDATE hasta el revoke).
-- La contraseña no vive aquí: se asigna aparte (alter role app_api password '...') desde un secreto.

begin;

do $$
begin
  if not exists (select from pg_roles where rolname = 'app_api') then
    create role app_api login noinherit nobypassrls nosuperuser nocreatedb nocreaterole;
  end if;
end
$$;

grant authenticated to app_api;
grant usage on schema public to app_api;

-- Sin DELETE: las tablas con borrado lógico, financieras y legales nunca se borran (docs/data-model.md 5.2).
grant select, insert, update on all tables in schema public to app_api;
alter default privileges in schema public grant select, insert, update on tables to app_api;
-- Explícito (HU-00.10): ningún privilegio DELETE, ni heredado ni por defecto.
revoke delete on all tables in schema public from app_api;
alter default privileges in schema public revoke delete on tables from app_api;
-- audit_logs es inmutable (HU-00.10): el grant general de arriba no puede devolverle UPDATE.
revoke update, delete, truncate on table public.audit_logs from app_api;
-- HU-01.01: los administradores de plataforma no se crean ni cambian desde la API.
revoke insert, update, delete, truncate on table public.platform_admins from app_api;

-- Las tablas con RLS solo devuelven filas si hay políticas (database/policies/) y la sesión trae usuario y academia
-- (la API los fija por conexión). La base nunca se salta: app_api no es propietario.

-- B3 y B5 (HU-00.04, HU-00.05): funciones que la API y las políticas usan.
grant execute on function public.resolve_tenant_access(uuid) to app_api;
grant execute on function public.is_member(uuid) to app_api;
grant execute on function public.has_role(uuid, text[]) to app_api;
-- HU-01.01: alta de academia; create_tenant (interna) no se concede.
grant execute on function public.create_platform_tenant(uuid, uuid, text, text, text, text, text, text) to app_api;
-- HU-01.02: academias del usuario de la sesión.
grant execute on function public.list_my_tenants() to app_api;

-- B1 (HU-00.10): anon y authenticated (API REST de Supabase) no tienen ningún privilegio sobre public; RLS no frena TRUNCATE.
-- La migración RevokeClientRolePrivileges revoca también los privilegios por defecto; aquí se repite lo ya existente por si algo se creó después.
revoke all on all tables in schema public from anon, authenticated;
revoke all on all sequences in schema public from anon, authenticated;

commit;
