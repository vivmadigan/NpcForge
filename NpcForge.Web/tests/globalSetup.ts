import { execFileSync } from 'node:child_process';
import { fileURLToPath } from 'node:url';
import { postgresContainer } from '../playwright.config';

// Playwright runs this once, after the API answers and before the first test, so the table is there to seed.
export default function globalSetup() {
  execFileSync('node', [fileURLToPath(new URL('./seedSaves.mjs', import.meta.url)), postgresContainer]);
}
