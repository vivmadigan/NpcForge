# The dev server's proxy leaves a page's answer open when the API is cut off after its first byte

- **Status:** active
- **Date:** 2026-11-29
- **Applies to:** `NpcForge.Web/vite.config.ts`, `NpcForge.Web/tests/proxy.spec.ts`, any answer that streams through the proxy · tags: web, vite, proxy, streaming, wait

## Symptom

In epic 6, once the roll streamed, an API that was killed in the middle of a roll left the page on
the black wait for ever. A read of the API itself failed with `terminated`. The same read through
Vite got nothing in 4 s: no error and no end.

## What did not work

- **`proxy.on('error', ...)` with the page's answer destroyed in it.** It hears a connection that is
  reset, as a killed API's is on Windows, so a check that only kills the API passes. A connection
  that is only closed raises no `error`, and the page's answer stays open.
- **The test that the proxy passes events on and that a closed page reaches the API.** It was green
  the whole time. Both are about a working API.
- **A check that stops the API before it answers.** Vite answers 502 until the first byte is out, so
  the page shows its failure state. Before the roll streamed, no byte was out until the end, so that
  check was enough.

## What worked

In `vite.config.ts`, the `/api` entry's `configure` listens for `proxyRes` and destroys the page's
answer when the API's closes before it is `complete`. The page's read then rejects, and `api.ts`
throws the fault it throws for no answer. `proxy.spec.ts` destroys the API's side after the test has
read one event, and expects the read to be `cut off`. Without the `configure` it is `nothing came`.

## Why it works here

Vite's proxy pipes the API's answer into the page's, and a pipe ends its target only when its source
ends. An answer that is cut off closes and never ends. `complete` is Node's own word for whether the
whole answer came, however the connection was lost.

## How to tell it is happening again

A wait that never ends after the API stops, with the API's own port refusing connections. A test of
a lost API that only cuts it off before its first byte.
