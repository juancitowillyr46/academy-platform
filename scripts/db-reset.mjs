// Prepares the LOCAL Supabase database from scratch (docs/architecture.md 3.7), without `supabase db reset`:
//   1. drops and recreates the `public` schema (the app's; Supabase's `auth` and `storage` are untouched)
//   2. applies the EF Core migrations (user `postgres`, different from `app_api`)
//   3. applies database/roles/app_api.sql and sets the local password of `app_api`
//   4. loads database/seed/seed_local.sql
// Only acts on the local container `supabase_db_academy-platform` (started with `corepack pnpm db:start`).
// Node 22+, Docker and the .NET SDK; needs neither `psql` nor the EF CLI installed on the system.
import { spawnSync } from 'node:child_process';
import { readFileSync } from 'node:fs';
import { dirname, join } from 'node:path';
import { fileURLToPath } from 'node:url';

const root = join(dirname(fileURLToPath(import.meta.url)), '..');
const container = 'supabase_db_academy-platform';
const appApiPassword = process.env.APP_API_PASSWORD ?? 'app_api_local_password';
const migrationsConnection = 'Host=127.0.0.1;Port=54322;Database=postgres;Username=postgres;Password=postgres';

if (!/^[A-Za-z0-9_]+$/.test(appApiPassword)) {
  fail('APP_API_PASSWORD may only contain letters, numbers and underscores.');
}

function fail(message) {
  console.error(`db:reset: ${message}`);
  process.exit(1);
}

function run(command, args, options = {}) {
  const result = spawnSync(command, args, { cwd: root, stdio: ['pipe', 'inherit', 'inherit'], encoding: 'utf8', ...options });
  if (result.error || result.status !== 0) {
    fail(`failed: ${command} ${args.join(' ')}`);
  }
}

function psql(sql) {
  run('docker', ['exec', '-i', container, 'psql', '-v', 'ON_ERROR_STOP=1', '-q', '-U', 'postgres', '-d', 'postgres', '-f', '-'], { input: sql });
}

const state = spawnSync('docker', ['inspect', '-f', '{{.State.Running}}', container], { encoding: 'utf8' });
if (state.status !== 0 || state.stdout.trim() !== 'true') {
  fail(`the container ${container} is not running. Open Docker Desktop and run: corepack pnpm db:start`);
}

console.log('1/4 Recreating the public schema...');
psql(`
drop schema if exists public cascade;
create schema public;
grant usage on schema public to postgres, anon, authenticated, service_role;
-- No default privileges for anon or authenticated (B1, HU-00.10): the Supabase REST API must not touch the app tables.
alter default privileges in schema public grant all on tables to postgres, service_role;
alter default privileges in schema public grant all on functions to postgres, service_role;
alter default privileges in schema public grant all on sequences to postgres, service_role;
`);

console.log('2/4 Applying the EF Core migrations...');
run('dotnet', ['tool', 'restore']);
run('dotnet', ['ef', 'database', 'update', '--project', 'apps/api/src/Hosts/AcademyPlatform.Api'], {
  env: { ...process.env, ConnectionStrings__Default: migrationsConnection },
});

console.log('3/4 Creating the app_api role...');
psql(readFileSync(join(root, 'database', 'roles', 'app_api.sql'), 'utf8'));
psql(`alter role app_api password '${appApiPassword}';`);

console.log('4/4 Loading the seed...');
psql(readFileSync(join(root, 'database', 'seed', 'seed_local.sql'), 'utf8'));

console.log('Done. API connection string (User Secrets): ' +
  `Host=127.0.0.1;Port=54322;Database=postgres;Username=app_api;Password=${appApiPassword}`);
