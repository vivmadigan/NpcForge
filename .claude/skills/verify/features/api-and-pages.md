# The API and the pages

The website is `NpcForge.Api`, a minimal API over the same core, and `NpcForge.Web`'s pages, which call it for everything. The API lists and loads saves and runs the forge's interview, roll and save. Here it runs on the stand-in model, so nothing costs money, and on a Postgres container of its own, so the owner's saves are never read or written.

## Sub-features

- `api-alone` starts the API on a port and a Postgres container of its own and lists the saves it seeded.
- `api-paid-refused` refuses a paid provider by name and starts nothing.
- `apphost-up` starts the database, the API at 5180, the dashboard and the pages through the AppHost, and the pages reach the API.
- `apphost-held` refuses to start while a fixed port is held, and leaves the holder alone.
- `servers-stop` ends the recorded tree and leaves no process of it, no listener and no container.

## How to get to it (user POV)

- Run `dotnet run --project NpcForge.AppHost`. It starts the database, the API and the pages, and prints the dashboard's address. This is the owner's path, on the owner's saves, and it is paid once the forge page sends a scene unless the stand-in is set.
- Run `$V api start`, or `$V apphost start`, which are the free paths behind the fences in `../SKILL.md`. Stop them with `$V api stop` and `$V apphost stop`.

## Driving it with npcforge-verify

Preconditions:

- `dotnet build` succeeded just now and `$V doctor` prints no `FAIL`, which includes Docker and the Api's and the AppHost's builds. Both servers start with `--no-build`.
- For `apphost start`, nothing listens on 5180, 15180, 19180 or 20180. For the pages, `NpcForge.Web/node_modules` exists, or the first start installs it and may run past its wait.
- `$V start` ran, so `$D` exists. A server is stopped in the run directory that started it.

- **Paid refused.** Run `$V api start --provider openai`. Exit `64`, and the line `verify: refused: --provider openai could reach a paid model. The api runs on the stand-in only`. `ls "$D/api.pid"` finds nothing.
- **Start the API.** Run `$V api start --seed 14`. Exit `0` within a few seconds, with `[verify] api ready after N tries: http://localhost:54xx`. `$D` holds `api.cmd` (the command and its environment), `api.log`, `api.pid`, `api.ports`, `api.postgres` (the container's name), `api.tree` and `api.url`.
- **List.** Run `U=$(cat "$D/api.url"); curl --max-time 2 -s "$U/api/saves"`. A JSON array. `curl ... | grep -o '"number"' | wc -l` equals `grep -c '^  "[0-9]*": {' NpcForge.Web/src/madeUp/saves.json`, 16 on the made-up saves.
- **It reads the run's database.** Run `docker exec "$(cat "$D/api.postgres")" psql -U postgres -d npcforge -c "update saves set brief = replace(brief, 'innkeeper', 'tampered') where number = 1"`, which prints `UPDATE 1`. The next listing shows `"occupation":"tampered"` in row 1.
- **One save, and one never saved.** `curl -s -o /dev/null -w '%{http_code}' "$U/api/saves/1"` prints `200`, and for `99` prints `404`, with the body `No save numbered 99.`
- **The stand-in answers.** `curl --max-time 20 -s -X POST -H 'Content-Type: application/json' -d '{"scene":"a tired innkeeper"}' "$U/api/interviews"` returns `"kind":"question"` and costs nothing.
- **The roll streams.** With `I` the `interview` of that answer, post `{"text":"an inn"}` then `{"text":"fence"}` to `$U/api/interviews/$I/answers`. `curl --max-time 20 -sN -X POST "$U/api/interviews/$I/characters"` prints `event: step` three times, `rolling`, `naming` and `writing`, then one `event: result` with `"kind":"written"`.
- **The database stops.** Run `docker stop "$(cat "$D/api.postgres")"`, then `curl --max-time 20 -s -o /dev/null -w '%{http_code}' "$U/api/saves"`. It prints `500`, and `grep -A1 'Server.Kestrel\[13\]' "$D/api.log"` shows the host's `An unhandled exception was thrown by the application.`
- **Stop the API.** Run `$V api stop`. Exit `0`, a `running before` line that names the API and its `dotnet`, and `ok:   api stopped. Running after: none`. `netstat -ano | grep LISTENING | grep ":$(cat "$D/api.ports") "` prints nothing, `api.pid` is gone, and `docker ps -a` names no `npcforge-verify` container.
- **Start the AppHost.** Run `$V apphost start --seed 14`. Exit `0` in about twenty seconds, with the API ready at `http://localhost:5180` and `pages ready: http://localhost:N`, N being the port Aspire chose, also in `$D/apphost.pages`. `curl -s "$(cat "$D/apphost.url")/api/saves"` and the same on `$(cat "$D/apphost.pages")` both print `[]`, an empty database, so the pages' proxy reaches the API.
- **Held port.** With the AppHost up, run `$V start`, which warns that the AppHost is still recorded in the old directory, then `$V apphost start`. Exit `64`, with `refused: port 5180 is held by pid N (dcp.exe), which this run did not start`. The first AppHost still answers on 5180. Put `NPCFORGE_VERIFY_DIR` back to the old directory to stop it.
- **Stop the AppHost.** Run `$V apphost stop`. The `running before` line lists the AppHost, DCP, the dashboard, the API and node, then `Running after: none`. `netstat -ano | grep LISTENING | grep -E ':(5180|15180|19180|20180) '` prints nothing. `docker ps -a` and `docker volume ls` show what they showed before the start.
- **Proof.** `$D` holds each server's `.cmd`, `.log`, `.pid` while it runs, `.tree` (every process the tree held, with its start time), `.ports` and `.url`.

## Gotchas

- Stop a server with `$V ... stop`, never with `taskkill` or `timeout` on the root alone. The AppHost starts DCP detached, so DCP, the dashboard, the API and Vite are not its children, and an AppHost ended by `timeout` once left them running until a `git worktree remove` failed.
- List listeners with `netstat -ano`, not `netstat -ano -p tcp`. The pages' Vite binds `[::1]` alone, and `-p tcp` shows IPv4 only, so it hides a held port.
- Under the AppHost the API runs in Development and can read the owner's user secrets. The stand-in and `NPCFORGE_OFFLINE=1` are the two stops that keep it free. The API alone runs with `--no-launch-profile`, so it is Production.
- A stop with the wrong run directory finds nothing. `NPCFORGE_VERIFY_DIR` names the directory that started the server.
- Not mapped. The browser tests (`npm --prefix NpcForge.Web test`) start their own API, dev server and Postgres on 5381 to 5383, which this skill never uses. Whether a page reads well is *needs my eyes*.
