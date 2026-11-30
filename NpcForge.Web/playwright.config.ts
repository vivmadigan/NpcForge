import { defineConfig, devices } from '@playwright/test';

// ADR-017 decision 2, as ADR-019 decision 10 amends it: Chromium only, two widths, and the dev server
// `npm start` would run (without the install and the browser tab), now beside an API of its own.
// ADR-018 decision 8: every test and screenshot runs with less motion asked for, so the flame is held
// still and the contrast check and the screenshots are the same on every run. A test of the moving flame
// and the fade asks for normal motion itself.

// Ports of their own, never 5173 or the API's 5180, which are where `npm start` and the API's launch
// profile are, so a server the owner has running is never the one under test (lesson 018).
const apiPort = 5381;
const pagesPort = 5382;
const postgresPort = 5383;

// The API's command starts it, globalSetup seeds it and globalTeardown removes it, so every run starts on the
// seeded saves and reads nothing another run left.
export const postgresContainer = 'npcforge-browser-tests';

export default defineConfig({
  testDir: 'tests',
  // GitHub sets CI. A `test.only` left in a spec runs that test alone, so the pull request's check would
  // go green with every other test not run. While working, it stays allowed.
  forbidOnly: !!process.env.CI,
  globalSetup: './tests/globalSetup.ts',
  globalTeardown: './tests/globalTeardown.ts',
  webServer: [
    {
      name: 'API',
      // Postgres comes first, because the API does not start without it. `dotnet run` builds the API, so a
      // cold start waits for a restore and a compile, and a machine's first run also pulls the Postgres image.
      // The timeout allows for both. The database is this run's own, so a test that saves never reaches the
      // owner's saves.
      //
      // Nobody is signed in when Playwright asks whether the API is up, so the answer is a 401, and Playwright
      // counts any status under 404 as up. The API answers nothing until its migration has run, so by then the
      // table is there to seed.
      //
      // The forge's routes call a model, and the API carries the console's UserSecretsId, so a run in
      // Development would find the owner's real key (ADR-019, decision 6). Two stops keep every test
      // free: the stand-in is the model (decision 7), and NPCFORGE_OFFLINE refuses a paid provider if
      // the first stop is ever lost. The seed fixes the dice, so each interview names the same
      // characters in the same order on every run.
      command: `node tests/startPostgres.mjs ${postgresContainer} ${postgresPort} && dotnet run --project ../NpcForge.Api --no-launch-profile`,
      url: `http://localhost:${apiPort}/api/saves`,
      env: {
        ASPNETCORE_URLS: `http://localhost:${apiPort}`,
        ConnectionStrings__npcforge: `Host=127.0.0.1;Port=${postgresPort};Username=postgres;Database=npcforge`,
        NPCFORGE_SIGN_IN: 'stand-in',
        NPCFORGE_INVITED: 'local@example.com,friend@example.com',
        NPCFORGE_PROVIDER: 'stand-in',
        NPCFORGE_SEED: '14',
        NPCFORGE_OFFLINE: '1',
      },
      reuseExistingServer: false,
      timeout: 240_000,
    },
    {
      name: 'pages',
      // The last --port wins, as it does when Aspire starts the same script (ADR-019, "Context").
      command: `npm run dev -- --port ${pagesPort}`,
      url: `http://localhost:${pagesPort}`,
      env: { API_HTTP: `http://localhost:${apiPort}` },
      reuseExistingServer: false,
    },
  ],
  use: { baseURL: `http://localhost:${pagesPort}`, reducedMotion: 'reduce' },
  projects: [
    { name: 'phone', use: { ...devices['Desktop Chrome'], viewport: { width: 390, height: 844 } } },
    { name: 'desktop', use: { ...devices['Desktop Chrome'], viewport: { width: 1280, height: 800 } } },
  ],
});
