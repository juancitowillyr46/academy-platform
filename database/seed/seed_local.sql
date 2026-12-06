-- Development seed. FICTITIOUS data only. Idempotent. Grows with each epic.
-- Loaded with a user not subject to RLS (the migrations one), never with app_api.
--
-- Users (fictitious development password: Test1234!)
--   1000...0001 Ana Restrepo   owner of Los Pumas
--   1000...0002 Elena Gómez    DISABLED member of Los Pumas
--   1000...0003 Diego Ramírez  coach (STAFF) of Los Pumas
--   1000...0004 Felipe Torres  user without an academy
--   1000...0005 Gloria Vélez   ADMIN of Los Pumas and OWNER of Tigres FC (two academies)
--   1000...0006 Hugo Medina    owner of Los Halcones (suspended tenant)
--   1000...0010 Paula Admin    platform admin, no academies

-- Columns shared by the supabase/postgres image (tests) and the full local stack (supabase start).
insert into auth.users (instance_id, id, aud, role, email, encrypted_password,
                        confirmation_token, recovery_token, email_change,
                        raw_app_meta_data, raw_user_meta_data, created_at, updated_at)
select '00000000-0000-0000-0000-000000000000', u.id, 'authenticated', 'authenticated', u.email,
       extensions.crypt('Test1234!', extensions.gen_salt('bf')),
       '', '', '',
       '{"provider":"email","providers":["email"]}'::jsonb, '{}'::jsonb, now(), now()
from (values
  ('10000000-0000-0000-0000-000000000001'::uuid, 'ana.owner@test.com'),
  ('10000000-0000-0000-0000-000000000002'::uuid, 'elena.disabled@test.com'),
  ('10000000-0000-0000-0000-000000000003'::uuid, 'diego.staff@test.com'),
  ('10000000-0000-0000-0000-000000000004'::uuid, 'felipe.noacademy@test.com'),
  ('10000000-0000-0000-0000-000000000005'::uuid, 'gloria.two@test.com'),
  ('10000000-0000-0000-0000-000000000006'::uuid, 'hugo.suspended@test.com'),
  ('10000000-0000-0000-0000-000000000010'::uuid, 'paula.platform@test.com')
) as u(id, email)
on conflict (id) do nothing;

-- Auth (GoTrue) does not accept NULL in its token columns: without this, login answers 500.
do $$
declare c text;
begin
  foreach c in array array['confirmation_token', 'recovery_token', 'email_change', 'email_change_token_new',
                          'email_change_token_current', 'phone_change', 'phone_change_token', 'reauthentication_token'] loop
    if exists (select 1 from information_schema.columns where table_schema = 'auth' and table_name = 'users' and column_name = c) then
      execute format('update auth.users set %I = coalesce(%I, '''') where id::text like ''10000000-0000-0000-0000-0000000000%%''', c, c);
    end if;
  end loop;
end $$;

-- Only in the full local stack (GoTrue creates its schema): confirmed email and identities, so users can sign in.
do $$
begin
  if exists (select from information_schema.columns
             where table_schema = 'auth' and table_name = 'users' and column_name = 'email_confirmed_at') then
    execute $q$update auth.users set email_confirmed_at = coalesce(email_confirmed_at, now())
               where id::text like '10000000-0000-0000-0000-0000000000%'$q$;
  end if;

  if to_regclass('auth.identities') is not null then
    execute $q$insert into auth.identities (id, user_id, provider_id, identity_data, provider, last_sign_in_at, created_at, updated_at)
               select u.id, u.id, u.id::text,
                      jsonb_build_object('sub', u.id::text, 'email', u.email, 'email_verified', true),
                      'email', now(), now(), now()
               from auth.users u
               where u.id::text like '10000000-0000-0000-0000-0000000000%'
               on conflict do nothing$q$;
  end if;
end
$$;

insert into public.tenants (id, name, slug, business_type, status, suspended_reason) values
  ('20000000-0000-0000-0000-000000000001', 'Academia Los Pumas',  'los-pumas',   'ACADEMY', 'ACTIVE',    null),
  ('20000000-0000-0000-0000-000000000002', 'Tigres FC',           'tigres-fc',   'ACADEMY', 'ACTIVE',    null),
  ('20000000-0000-0000-0000-000000000003', 'Academia Los Halcones', 'los-halcones', 'ACADEMY', 'SUSPENDED', 'Falta de pago de la suscripción')
on conflict (id) do nothing;

insert into public.profiles (id, full_name, phone, last_tenant_id) values
  ('10000000-0000-0000-0000-000000000001', 'Ana Restrepo',  '+573001110001', '20000000-0000-0000-0000-000000000001'),
  ('10000000-0000-0000-0000-000000000002', 'Elena Gómez',   '+573001110002', null),
  ('10000000-0000-0000-0000-000000000003', 'Diego Ramírez', '+573001110003', null),
  ('10000000-0000-0000-0000-000000000004', 'Felipe Torres', '+573001110004', null),
  ('10000000-0000-0000-0000-000000000005', 'Gloria Vélez',  '+573001110005', null),
  ('10000000-0000-0000-0000-000000000006', 'Hugo Medina',   '+573001110006', null),
  ('10000000-0000-0000-0000-000000000010', 'Paula Admin',   '+573001110010', null)
on conflict (id) do nothing;

insert into public.platform_admins (user_id) values
  ('10000000-0000-0000-0000-000000000010')
on conflict (user_id) do nothing;

insert into public.tenant_members (id, tenant_id, user_id, role, status) values
  ('30000000-0000-0000-0000-000000000001', '20000000-0000-0000-0000-000000000001', '10000000-0000-0000-0000-000000000001', 'OWNER', 'ACTIVE'),
  ('30000000-0000-0000-0000-000000000002', '20000000-0000-0000-0000-000000000001', '10000000-0000-0000-0000-000000000003', 'STAFF', 'ACTIVE'),
  ('30000000-0000-0000-0000-000000000003', '20000000-0000-0000-0000-000000000001', '10000000-0000-0000-0000-000000000002', 'STAFF', 'DISABLED'),
  ('30000000-0000-0000-0000-000000000004', '20000000-0000-0000-0000-000000000001', '10000000-0000-0000-0000-000000000005', 'ADMIN', 'ACTIVE'),
  ('30000000-0000-0000-0000-000000000005', '20000000-0000-0000-0000-000000000002', '10000000-0000-0000-0000-000000000005', 'OWNER', 'ACTIVE'),
  ('30000000-0000-0000-0000-000000000006', '20000000-0000-0000-0000-000000000003', '10000000-0000-0000-0000-000000000006', 'OWNER', 'ACTIVE')
on conflict (id) do nothing;

-- Without display_name: the app shows the academy's name, so renaming it (HU-01.10) shows at once.
insert into public.tenant_branding (tenant_id, primary_color, secondary_color) values
  ('20000000-0000-0000-0000-000000000001', '#1E6B45', '#F2C200'),
  ('20000000-0000-0000-0000-000000000002', '#6D28D9', '#212529'),
  ('20000000-0000-0000-0000-000000000003', '#1C4E80', '#F2C200')
on conflict (tenant_id) do nothing;

insert into public.tenant_legal_profiles (tenant_id, legal_name, tax_id_type, tax_id, tax_id_dv, tax_regime, address, city_code, email) values
  ('20000000-0000-0000-0000-000000000001', 'Club Deportivo Los Pumas', 'NIT', '900000001', '2', 'NOT_VAT_RESPONSIBLE', 'Cra 10 # 20-30', '66001', 'facturacion@lospumas.test'),
  ('20000000-0000-0000-0000-000000000002', 'Club Tigres FC',           'NIT', '900000002', '1', 'NOT_VAT_RESPONSIBLE', 'Cl 5 # 6-7',      '66001', 'facturacion@tigres.test'),
  ('20000000-0000-0000-0000-000000000003', 'Club Los Halcones',        'NIT', '900000003', '7', 'NOT_VAT_RESPONSIBLE', 'Cl 8 # 9-10',     '66001', 'facturacion@halcones.test')
on conflict (tenant_id) do nothing;
