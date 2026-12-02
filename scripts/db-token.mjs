// Imprime en la salida estándar SOLO el access_token (JWT) de un usuario del seed local, para pegarlo como Bearer en Scalar.
// Uso: corepack pnpm db:token <correo> [contraseña]   (contraseña por defecto del seed: Test1234!)
// Requiere Supabase local encendido (`corepack pnpm db:start`) y el seed cargado (`corepack pnpm db:reset`).
// La anon key se lee de la CLI fijada (`supabase status -o env`); no se guarda en el repositorio.
import { spawnSync } from 'node:child_process';

const [email, password = 'Test1234!'] = process.argv.slice(2);
const apiUrl = process.env.SUPABASE_URL ?? 'http://127.0.0.1:54321';

function fail(message) {
  console.error(`db:token: ${message}`);
  process.exit(1);
}

if (!email) {
  fail('indica el correo del usuario. Ejemplo: corepack pnpm db:token ana.owner@test.com');
}

// shell: true para resolver `supabase` (node_modules/.bin, que pnpm agrega al PATH) también en Windows (.cmd).
const status = spawnSync('supabase', ['status', '-o', 'env'], { encoding: 'utf8', shell: true });
const anonKey = /^ANON_KEY="?([^"\r\n]+)"?/m.exec(status.stdout ?? '')?.[1];
if (status.status !== 0 || !anonKey) {
  fail('Supabase local no está encendido o no respondió. Abre Docker Desktop y ejecuta: corepack pnpm db:start');
}

let response;
try {
  response = await fetch(`${apiUrl}/auth/v1/token?grant_type=password`, {
    method: 'POST',
    headers: { apikey: anonKey, 'Content-Type': 'application/json' },
    body: JSON.stringify({ email, password }),
  });
} catch {
  fail(`no se pudo conectar con ${apiUrl}. ¿Está encendido Supabase local (corepack pnpm db:start)?`);
}

const body = await response.json().catch(() => ({}));
if (!response.ok || !body.access_token) {
  fail(`el inicio de sesión de ${email} falló (${response.status}): ${body.msg ?? body.error_description ?? 'revisa el correo y que el seed esté cargado (corepack pnpm db:reset)'}`);
}

process.stdout.write(`${body.access_token}\n`);
