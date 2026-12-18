-- Role the API connects with (docs/security.md 4.2): never postgres.
-- Idempotent. Runs AFTER the migrations, with the migrations user (not app_api).
-- A single transaction: the audit_logs permission is never half applied (the general grant below would give it UPDATE until the revoke).
-- The password does not live here: it is set separately (alter role app_api password '...') from a secret.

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

-- No DELETE: soft-deleted, financial and legal tables are never deleted from (docs/data-model.md 5.2).
grant select, insert, update on all tables in schema public to app_api;
alter default privileges in schema public grant select, insert, update on tables to app_api;
-- Explicit (HU-00.10): no DELETE privilege, inherited or by default.
revoke delete on all tables in schema public from app_api;
alter default privileges in schema public revoke delete on tables from app_api;
-- audit_logs is immutable (HU-00.10): the general grant above must not give UPDATE back.
revoke update, delete, truncate on table public.audit_logs from app_api;
revoke update, delete, truncate on table public.payment_allocations from app_api;
-- HU-01.01: platform admins are neither created nor changed from the API.
revoke insert, update, delete, truncate on table public.platform_admins from app_api;
-- HU-02.09: guardian_links is a pure relation, deleted for real (docs/data-model.md 5.2); its policy allows only OWNER and ADMIN.
grant delete on table public.guardian_links to app_api;
-- HU-02.05: player_positions is a pure relation too; its policy allows only OWNER and ADMIN.
grant delete on table public.player_positions to app_api;
-- HU-04.02: package_items too; its policy allows only OWNER and ADMIN.
grant delete on table public.package_items to app_api;
-- HU-01.10: in tenants the API only renames the academy; the general grant above must not give back the other columns.
revoke update on table public.tenants from app_api;
grant update (name, updated_at, updated_by) on table public.tenants to app_api;

-- Tables with RLS only return rows if there are policies (database/policies/) and the session carries user and academy
-- (the API sets them per connection). The database is never bypassed: app_api is not the owner.

-- B3 and B5 (HU-00.04, HU-00.05): functions used by the API and the policies.
grant execute on function public.resolve_tenant_access(uuid) to app_api;
grant execute on function public.is_member(uuid) to app_api;
grant execute on function public.has_role(uuid, text[]) to app_api;
-- HU-01.01: academy creation; create_tenant (internal) is not granted.
grant execute on function public.create_platform_tenant(uuid, uuid, text, text, text, text, text, text) to app_api;
-- HU-01.02: academies of the session user.
grant execute on function public.list_my_tenants() to app_api;
-- HU-01.03: membership status by email, in the academy of the session.
grant execute on function public.member_status_by_email(text) to app_api;
-- HU-01.09: the platform admin sends the OWNER invitation.
grant execute on function public.renew_owner_invitation(uuid, text, text) to app_api;
-- HU-01.04: an invited user accepts the invitation.
grant execute on function public.accept_invitation(text, uuid, text) to app_api;
-- HU-01.12: preview of an invitation without a session (to join or to accept).
grant execute on function public.preview_invitation(text) to app_api;
-- HU-01.05: names and emails of the members, in the academy of the session.
grant execute on function public.tenant_member_identities(uuid[]) to app_api;
-- HU-05.08: what a receipt shows of the academy of the session.
grant execute on function public.receipt_issuer() to app_api;
-- HU-02.08: searching and sorting by name.
grant execute on function public.normalize_search(text) to app_api;

-- B1 (HU-00.10): anon and authenticated (Supabase REST API) have no privilege on public; RLS does not stop TRUNCATE.
-- The RevokeClientRolePrivileges migration also revokes the default privileges; what already exists is repeated here in case something was created later.
revoke all on all tables in schema public from anon, authenticated;
revoke all on all sequences in schema public from anon, authenticated;

commit;
