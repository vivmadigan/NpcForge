import { execFileSync } from 'node:child_process';
import { postgresContainer } from '../playwright.config';

// The container is removed here by name, because on Windows stopping a `docker run` leaves its container running
// (ADR-021 decision 9). With -v, or the image's own volume stays behind.
export default function globalTeardown() {
  execFileSync('docker', ['rm', '-f', '-v', postgresContainer]);
}
