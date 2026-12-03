// Prints to standard output ONLY the access_token (JWT) of a local seed user, to paste it as Bearer in Scalar.
// Usage: corepack pnpm db:token <email> [password]   (default seed password: Test1234!)
// Requires local Supabase running (`corepack pnpm db:start`) and the seed loaded (`corepack pnpm db:reset`).
// The anon key is read from the pinned CLI (`supabase status -o env`); it is not stored in the repository.
import { spawnSync } from 'node:child_process';

const [email, password = 'Test1234!'] = process.argv.slice(2);
const apiUrl = process.env.SUPABASE_URL ?? 'http://127.0.0.1:54321';

function fail(message) {
  console.error(`db:token: ${message}`);
  process.exit(1);
}

if (!email) {
  fail('provide a user email. Example: corepack pnpm db:token ana.owner@test.com');
}

// shell: true to resolve `supabase` (node_modules/.bin, which pnpm adds to PATH) on Windows (.cmd) too.
const status = spawnSync('supabase status -o env', { encoding: 'utf8', shell: true });
const anonKey = /^ANON_KEY="?([^"\r\n]+)"?/m.exec(status.stdout ?? '')?.[1];
if (status.status !== 0 || !anonKey) {
  fail('Local Supabase is not running or did not respond. Open Docker Desktop and run: corepack pnpm db:start');
}

let response;
try {
  response = await fetch(`${apiUrl}/auth/v1/token?grant_type=password`, {
    method: 'POST',
    headers: { apikey: anonKey, 'Content-Type': 'application/json' },
    body: JSON.stringify({ email, password }),
  });
} catch {
  fail(`could not connect to ${apiUrl}. Is local Supabase running (corepack pnpm db:start)?`);
}

const body = await response.json().catch(() => ({}));
if (!response.ok || !body.access_token) {
  fail(`sign-in for ${email} failed (${response.status}): ${body.msg ?? body.error_description ?? 'check the email and that the seed is loaded (corepack pnpm db:reset)'}`);
}

process.stdout.write(`${body.access_token}\n`);
