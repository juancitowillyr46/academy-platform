-- Rol con el que se conecta la API (docs/security.md 4.2): nunca postgres.
-- Idempotente. Se ejecuta DESPUÉS de las migraciones, con el usuario de migraciones (no app_api).
-- La contraseña no vive aquí: se asigna aparte (alter role app_api password '...') desde un secreto.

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

-- Las tablas con RLS activada y sin políticas no devuelven filas a app_api (la base nunca la saltan: no es propietario).

-- B3 (HU-00.04): única lectura de membresía permitida a la API mientras no existan las políticas (HU-00.05).
grant execute on function public.resolve_tenant_access(uuid, uuid) to app_api;
