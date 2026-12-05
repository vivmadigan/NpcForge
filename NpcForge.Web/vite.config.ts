import { defineConfig } from 'vite';

// ADR-019 decision 8: a page calls /api on its own address, and the dev server forwards it to
// NpcForge.Api, so the page needs no API address and the API needs no CORS. The AppHost starts the
// pages with API_HTTP set to where it put the API, and Playwright sets it to its own API. With neither,
// as in `npm start`, it is the API's launch profile port. Nothing answers there unless the API runs, and
// each call then fails with the dev server's 502, which each page shows in its failure state.
export default defineConfig({
  server: {
    proxy: {
      '/api': {
        target: process.env.API_HTTP || 'http://localhost:5180',
        // ADR-021 decision 3: the API sees the address the page used, so the External ID sign-in sends Microsoft a
        // redirect_uri on the page's port and not the API's own. The sign-in builds it from the Host it is given, and
        // Microsoft checks it against the app registration, so a Host nobody registered ends on Microsoft's error page.
        changeOrigin: false,
        // ADR-019 decision 4: an API that gives no answer must end in the failure state. Once the first
        // byte is out, the proxy leaves the page's answer open when the API's is cut off, and a wait
        // would never end (lesson 023).
        configure: (proxy) =>
          proxy.on('proxyRes', (answer, _request, toPage) =>
            answer.on('close', () => {
              if (!answer.complete) toPage.destroy();
            }),
          ),
      },
    },
  },
});
