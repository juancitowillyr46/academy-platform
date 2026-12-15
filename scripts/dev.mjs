// Starts everything needed to try the app on a phone (docs/architecture.md 3.7):
//   1. Docker Desktop (opened if it is not running) and local Supabase
//   2. the API, listening on the network (port 5080)
//   3. Expo, pointed at this PC's Wi-Fi address (scan the QR code with Expo Go)
// Ctrl+C stops the API and Expo; Supabase stays up (`corepack pnpm db:stop`).
// Never resets the database and never touches the cloud project.
// Usage: corepack pnpm dev [expo arguments]   LAN_IP=<address> overrides the detected address.
// Requires Docker Desktop, the .NET SDK, the User Secrets of the API and a prepared database (`db:reset`).
import { spawn, spawnSync } from 'node:child_process';
import { closeSync, existsSync, openSync } from 'node:fs';
import { networkInterfaces, tmpdir } from 'node:os';
import { dirname, join } from 'node:path';
import { fileURLToPath } from 'node:url';

const root = join(dirname(fileURLToPath(import.meta.url)), '..');
const apiPort = 5080;
const supabasePort = 54321;
const apiLog = join(tmpdir(), 'academy-api.log');
const healthUrl = `http://127.0.0.1:${apiPort}/health/db`;

let api;

function fail(message) {
  console.error(`dev: ${message}`);
  stopApi();
  process.exit(1);
}

// shell: true resolves `supabase` and `corepack` (.cmd on Windows). Commands are fixed strings.
function run(command, options = {}) {
  return spawnSync(command, { cwd: root, encoding: 'utf8', shell: true, ...options });
}

function lanAddress() {
  if (process.env.LAN_IP) {
    return process.env.LAN_IP;
  }
  const candidates = Object.entries(networkInterfaces())
    // Virtual adapters (WSL, Hyper-V, Docker, VPN) are not reachable from the phone.
    .filter(([name]) => !/vEthernet|WSL|docker|VirtualBox|VMware|Tailscale|^(br-|veth|utun)/i.test(name))
    .flatMap(([name, addresses]) => addresses
      .filter((a) => a.family === 'IPv4' && !a.internal && !a.address.startsWith('169.254.'))
      .map((a) => ({ name, address: a.address })));
  const chosen = candidates.find((c) => /wi-?fi|wlan/i.test(c.name)) ?? candidates[0];
  return chosen?.address ?? fail('no network address found. Connect to the Wi-Fi or set LAN_IP.');
}

async function healthStatus() {
  try {
    return (await fetch(healthUrl, { signal: AbortSignal.timeout(2000) })).status;
  } catch {
    return 0;
  }
}

function stopApi() {
  if (!api || api.exitCode !== null) {
    return;
  }
  // `dotnet run` starts the API as a child process: stop the whole tree, only the one started here.
  if (process.platform === 'win32') {
    spawnSync('taskkill', ['/pid', String(api.pid), '/t', '/f'], { stdio: 'ignore' });
  } else {
    process.kill(-api.pid);
  }
}

if (await healthStatus() !== 0) {
  fail(`something already answers on port ${apiPort}. Stop that API first.`);
}
const address = lanAddress();

const dockerUp = () => run('docker info', { stdio: 'ignore' }).status === 0;

console.log('1/3 Starting local Supabase...');
if (!dockerUp()) {
  const desktop = join(process.env.ProgramFiles ?? 'C:\\Program Files', 'Docker', 'Docker', 'Docker Desktop.exe');
  if (process.platform !== 'win32' || !existsSync(desktop)) {
    fail('Docker is not running. Start it and try again.');
  }
  console.log('    Docker is not running: opening Docker Desktop (up to 3 minutes)...');
  spawn(desktop, { detached: true, stdio: 'ignore' }).unref();
  const dockerDeadline = Date.now() + 180_000;
  while (!dockerUp()) {
    if (Date.now() > dockerDeadline) {
      fail('Docker did not become ready in 3 minutes. Check Docker Desktop and try again.');
    }
    await new Promise((resolve) => setTimeout(resolve, 3000));
  }
}
// Right after Docker starts, its containers may still be coming up: retry for up to 2 minutes.
const supabaseDeadline = Date.now() + 120_000;
let started = run('supabase start', { stdio: ['ignore', 'ignore', 'pipe'] });
while (started.status !== 0 && Date.now() < supabaseDeadline) {
  await new Promise((resolve) => setTimeout(resolve, 5000));
  started = run('supabase start', { stdio: ['ignore', 'ignore', 'pipe'] });
}
if (started.status !== 0) {
  console.error(started.stderr);
  fail('Supabase did not start. If another local project is using the ports, stop it first.');
}
const status = run('supabase status -o env');
const anonKey = /^ANON_KEY="?([^"\r\n]+)"?/m.exec(status.stdout ?? '')?.[1];
if (status.status !== 0 || !anonKey) {
  fail('could not read the local anon key from `supabase status`.');
}

console.log(`2/3 Starting the API (log: ${apiLog})...`);
const log = openSync(apiLog, 'w');
api = spawn('dotnet', ['run', '--project', 'apps/api/src/Hosts/AcademyPlatform.Api', '--urls', `http://0.0.0.0:${apiPort}`], {
  cwd: root,
  stdio: ['ignore', log, log],
  detached: process.platform !== 'win32',
});
closeSync(log);
// Ctrl+C reaches Expo directly; this process waits for it to exit and then stops the API.
process.on('SIGINT', () => {});

const deadline = Date.now() + 180_000;
while (await healthStatus() !== 200) {
  if (api.exitCode !== null || Date.now() > deadline) {
    fail(`the API is not healthy. See ${apiLog}. New database? Run: corepack pnpm db:reset`);
  }
  await new Promise((resolve) => setTimeout(resolve, 1000));
}

console.log(`3/3 Starting Expo. The phone must be on the same network as ${address}.`);
const expo = spawn(['corepack pnpm start', ...process.argv.slice(2)].join(' '), {
  cwd: join(root, 'apps', 'mobile'),
  stdio: 'inherit',
  shell: true,
  env: {
    ...process.env,
    EXPO_PUBLIC_SUPABASE_URL: `http://${address}:${supabasePort}`,
    EXPO_PUBLIC_SUPABASE_ANON_KEY: anonKey,
    EXPO_PUBLIC_API_URL: `http://${address}:${apiPort}`,
  },
});
expo.on('exit', (code) => {
  stopApi();
  process.exit(code ?? 0);
});
