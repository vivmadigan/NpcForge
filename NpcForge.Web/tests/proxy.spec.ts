import { createServer as createApi, type Server, type ServerResponse } from 'node:http';
import type { AddressInfo } from 'node:net';
import { createServer as createDevServer, type ViteDevServer } from 'vite';
import { expect, test } from './fixture';

// ADR-021 decision 8: the dev server must pass a roll's stream on as it comes, and a closed page must
// reach the API, where it cancels the roll. ADR-019 decision 4: an API that is cut off must end the
// page's answer. The project's own vite.config.ts in front of a server that sends one event, and then
// does only what the test says once the test has read it, so nothing here is timed.
const portOf = (server: { address(): unknown }) => (server.address() as AddressInfo).port;

// What came, or that nothing did, so a proxy that holds an event back fails on what it did and not on
// the test's time.
const within = <T>(wait: Promise<T>) =>
  Promise.race([wait, new Promise<string>((resolve) => setTimeout(resolve, 5000, 'nothing came'))]);

let api: Server;
let pages: ViteDevServer;
let toPage: ServerResponse;
let host: string | undefined;
let page: AbortController;
let next: () => Promise<string | undefined>;

test.beforeEach(async () => {
  api = createApi((request, response) => {
    host = request.headers.host;
    toPage = response;
    response.writeHead(200, { 'Content-Type': 'text/event-stream' });
    response.write('event: one\n\n');
  });
  await new Promise<void>((listening) => api.listen(0, listening));

  // The config reads API_HTTP as it loads. No dependency is bundled, so the dev server that is running
  // beside this one keeps its cache to itself.
  process.env.API_HTTP = `http://localhost:${portOf(api)}`;
  pages = await createDevServer({
    optimizeDeps: { noDiscovery: true },
    server: { port: 0 },
  });
  await pages.listen();

  page = new AbortController();
  const answer = fetch(`http://localhost:${portOf(pages.httpServer!)}/api/interviews/i1/characters`, {
    method: 'POST',
    signal: page.signal,
  }).then((response) => response.body!.pipeThrough(new TextDecoderStream()).getReader());
  next = async () => (await (await answer).read()).value;
});

test.afterEach(async () => {
  await pages?.close();
  api.closeAllConnections();
  api.close();
});

test('the dev server passes each event on as it comes, and a closed page reaches the API', async () => {
  expect(await within(next())).toBe('event: one\n\n');
  toPage.write('event: two\n\n');
  expect(await within(next())).toBe('event: two\n\n');
  const closed = new Promise<string>((resolve) => toPage.on('close', () => resolve('closed')));
  page.abort();
  expect(await within(closed)).toBe('closed');
});

// ADR-021 decision 3: the External ID sign-in builds the redirect_uri it sends Microsoft from the Host it is
// given, and Microsoft checks that address against the app registration. The API must see the page's own.
test('the dev server hands the API the address the page used', async () => {
  expect(await within(next())).toBe('event: one\n\n');
  expect(host).toBe(`localhost:${portOf(pages.httpServer!)}`);
});

test('an API that is cut off in the middle of its answer ends the one the page is reading', async () => {
  expect(await within(next())).toBe('event: one\n\n');
  toPage.destroy();
  const end = next().then(
    (value) => value ?? 'a whole answer',
    () => 'cut off',
  );
  expect(await within(end)).toBe('cut off');
});
