// Starts a Postgres container for a free run of the API, on a port of this machine alone, and ends once it
// answers (ADR-021 decision 9). The browser tests' API command runs it, in a process of its own, because
// Playwright loads playwright.config.ts again in every worker, and the verify skill's `api start` does.
import { execFileSync, spawnSync } from 'node:child_process';

const [, , container, port] = process.argv;
if (!port) throw new Error('Usage: node startPostgres.mjs <the container to start> <its port>');

const docker = (...args) => execFileSync('docker', args, { encoding: 'utf8' }).trim();

function isAlive(pid) {
  try {
    process.kill(pid, 0); // signal 0 sends nothing and only asks
    return true;
  } catch (fault) {
    return fault.code === 'EPERM';
  }
}

// A container of this name is another run's. Its label holds the process that run lives in. While that process
// is alive the run is, and removing its container would empty the database under its tests. A run that was
// killed, or whose servers did not start, leaves its container behind, and the next one clears it away.
const found = spawnSync('docker', ['inspect', '--format', '{{.Config.Labels.owner}}', container], { encoding: 'utf8' });
if (found.status === 0) {
  const owner = Number(found.stdout);
  if (isAlive(owner)) {
    console.error(`The container ${container} belongs to a run that is still going (process ${owner}). Let that run end first.`);
    process.exit(1);
  }
  docker('rm', '-f', '-v', container);
}

// The owner is this script's parent: the shell that then runs the API, for as long as the run lasts. Nothing
// outside this machine reaches the port, so there is no password to keep.
docker(
  'run', '-d', '--rm', '--name', container, '--label', `owner=${process.ppid}`,
  '-e', 'POSTGRES_HOST_AUTH_METHOD=trust', '-p', `127.0.0.1:${port}:5432`, 'postgres:16-alpine',
);

// Asked inside the container and over TCP. The image first runs a temporary server that answers on the socket
// alone, and from outside Docker's own proxy takes a connection before Postgres does.
const deadline = Date.now() + 60_000;
while (spawnSync('docker', ['exec', container, 'pg_isready', '-q', '-h', '127.0.0.1', '-U', 'postgres']).status !== 0) {
  if (Date.now() > deadline) throw new Error(`Postgres in ${container} did not answer within a minute.`);
}
