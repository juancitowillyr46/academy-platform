// Deja la base LOCAL de Supabase lista desde cero (docs/architecture.md 3.7), sin `supabase db reset`:
//   1. borra y recrea el esquema `public` (el de la app; `auth` y `storage` de Supabase no se tocan)
//   2. aplica las migraciones de EF Core (usuario `postgres`, distinto de `app_api`)
//   3. aplica database/roles/app_api.sql y asigna la contraseña local de `app_api`
//   4. carga database/seed/seed_local.sql
// Solo actúa sobre el contenedor local `supabase_db_academy-platform` (encendido con `corepack pnpm db:start`).
// Node 22+, Docker y el SDK de .NET; no requiere `psql` ni la CLI de EF instalados en el sistema.
import { spawnSync } from 'node:child_process';
import { readFileSync } from 'node:fs';
import { dirname, join } from 'node:path';
import { fileURLToPath } from 'node:url';

const root = join(dirname(fileURLToPath(import.meta.url)), '..');
const container = 'supabase_db_academy-platform';
const appApiPassword = process.env.APP_API_PASSWORD ?? 'app_api_local_password';
const migrationsConnection = 'Host=127.0.0.1;Port=54322;Database=postgres;Username=postgres;Password=postgres';

if (!/^[A-Za-z0-9_]+$/.test(appApiPassword)) {
  fail('APP_API_PASSWORD solo puede tener letras, números y guion bajo.');
}

function fail(message) {
  console.error(`db:reset: ${message}`);
  process.exit(1);
}

function run(command, args, options = {}) {
  const result = spawnSync(command, args, { cwd: root, stdio: ['pipe', 'inherit', 'inherit'], encoding: 'utf8', ...options });
  if (result.error || result.status !== 0) {
    fail(`falló: ${command} ${args.join(' ')}`);
  }
}

function psql(sql) {
  run('docker', ['exec', '-i', container, 'psql', '-v', 'ON_ERROR_STOP=1', '-q', '-U', 'postgres', '-d', 'postgres', '-f', '-'], { input: sql });
}

const state = spawnSync('docker', ['inspect', '-f', '{{.State.Running}}', container], { encoding: 'utf8' });
if (state.status !== 0 || state.stdout.trim() !== 'true') {
  fail(`el contenedor ${container} no está encendido. Abre Docker Desktop y ejecuta: corepack pnpm db:start`);
}

console.log('1/4 Recreando el esquema public...');
psql(`
drop schema if exists public cascade;
create schema public;
grant usage on schema public to postgres, anon, authenticated, service_role;
-- Sin privilegios por defecto para anon ni authenticated (B1, HU-00.10): la API REST de Supabase no debe tocar las tablas de la app.
alter default privileges in schema public grant all on tables to postgres, service_role;
alter default privileges in schema public grant all on functions to postgres, service_role;
alter default privileges in schema public grant all on sequences to postgres, service_role;
`);

console.log('2/4 Aplicando las migraciones de EF Core...');
run('dotnet', ['tool', 'restore']);
run('dotnet', ['ef', 'database', 'update', '--project', 'apps/api/src/Hosts/AcademyPlatform.Api'], {
  env: { ...process.env, ConnectionStrings__Default: migrationsConnection },
});

console.log('3/4 Creando el rol app_api...');
psql(readFileSync(join(root, 'database', 'roles', 'app_api.sql'), 'utf8'));
psql(`alter role app_api password '${appApiPassword}';`);

console.log('4/4 Cargando el seed...');
psql(readFileSync(join(root, 'database', 'seed', 'seed_local.sql'), 'utf8'));

console.log('Listo. Cadena de la API (User Secrets): ' +
  `Host=127.0.0.1;Port=54322;Database=postgres;Username=app_api;Password=${appApiPassword}`);
