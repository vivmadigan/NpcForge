# AGENTS.md

NpcForge writes non-player characters for tabletop roleplaying games. Dice settle who the
character is; a model writes them. A .NET console app that calls one core library in-process.

## Why this repo exists

Two goals:

1. **A real product.** A GM describes a scene and gets back a character whose variety comes from
   dice, with what wins them over, what shuts them down and what happens afterwards, all from the
   brief. `README.md` says what and why.
2. **A practice ground for AI engineering.** I am the architect. I set the task, the constraints
   and what done looks like, make the decisions, and judge the evidence. Agents write the code.
   The skill I am practising is directing agents well and knowing what to check.

Steps 1 to 8 were typed by hand, to learn how an agent loop, tools and MCP fit together. That
phase is over. Do not hand me sketches to type. ADR-006 records the change.

## How we work

**Work is described as epics: Goal, Constraints, Done when.** `ROADMAP.md` holds them, with a
template. A task I hand over in chat has the same three parts. I describe what I want; you, with
pstack, decide how to build it.
- "Done when" is something you can check: a command, a test, a file. Anything only I can judge
  ("does this read as comic?") is marked *needs my eyes*, and you list it for me at the end. So is
  any change to what I see or how I start the app, such as console output or a Visual Studio launch
  profile, even when a test covers it.
- Work until "Done when" holds, then report the evidence: what you ran and what it showed. A clean
  build is not evidence that it works. For a new test, show it fail with the code it guards removed.
  A PR also shows its headline claim fail with the change reverted: the test that proves the PR's
  point goes red on master's version of the code the PR changed. In epic 14, master's made-up
  `api.ts` still passed the saved page's tests, so those tests did not prove the page called the API.
- If an epic or task is ambiguous, or a constraint blocks it, stop and ask. Do not widen the scope.
- When an epic is done, in its last PR: add what it proved to the build history table in
  `docs/architecture.md`, the project's one history; shrink the epic to one line under "Done" in
  `ROADMAP.md` that names its records; bring the map in `docs/architecture.md` and README's
  "Status" (what works now and what is next, in a few sentences) into line with the code; and write
  a lesson for each dead end the epic hit. The map holds what an agent cannot find by looking: a new
  part or how parts connect, a rule across parts and its reason, or a gotcha. For a test's cases, a
  config value, a count or a version, it names the file that holds them.

**Ceremony matches risk.**

| The change | What it needs |
| --- | --- |
| Easy to undo, and covered by tests | Do it. Report the evidence. |
| Changes what a model is offered (a tool's name, description or schema, or the roll's fields the interview reads), the save format, or a recorded decision | A design check first (pstack `architect` or `interrogate`), then an ADR |
| Costs money: any run against a real model | Ask first, with the command and why |
| Commits on your own branch, pushing that branch, opening a PR | Do it. One branch per task, never `master`. The PR is where I review |
| Merging, landing a stack, tags, anything on `master` | I do these. Never merge or land unless I ask in so many words |

**Branches and PRs.** pstack's coding agents start their branches from GitHub's `master`, not the
local one, so I push `master` before handing over a task. A PR targets `master`, says how the change
was proved, and is opened ready for review. I review it and merge it on GitHub.

**My saves.** `NpcForge.Console/characters.json` is the console's, and uncommitted changes to it are
characters from my own runs. Replays, recordings and tests save to temp files; for any other console run
of yours, set `NPCFORGE_CHARACTERS` to a scratch file, so anything in `characters.json` is mine. When you
find them, commit them on the branch you are working on, in a commit of their own (`chore(saves): ...`),
and mention it in the PR. Never revert, reset or overwrite them. The site's saves are in Postgres. Mine are
in the Docker volume `npcforge-postgres`: never remove it, and set `NPCFORGE_SCRATCH=1` for any AppHost run
of yours.

**Tooling.** [pstack](https://github.com/michael-denyer/pstack-claude) is a workflow plugin: its
`poteto-mode` skill routes any task that touches more than one file, involves a design choice, or
is a bug of unknown cause. Its `architect` skill settles a design before code, and `interrogate`
has several models try to break a diff. It is enabled for this repo in `.claude/settings.json`,
and its commands carry the prefix `/pstack:`. `docs/pstack.md` says how to use it here. Without
it, do the same by hand: check the design before coding, and have a fresh subagent review the diff.

To iterate, use `/goal <the epic's Done when>, or stop after N turns`, with N = 6 unless the epic
says otherwise. Always give a stop clause, as the app's own loop has a turn cap.

**Never use Fable** (`fable`, `claude-fable-*`) for anything: not as a subagent, a review panel
member or a judge. It is outside the budget. Use `opus` for the hardest judgement, `sonnet` for
implementation and `haiku` for cheap checks. pstack's defaults name Fable; the model sheet at
`~/.claude/pstack-models.md` overrides them, and a hook refuses any agent started on Fable.

**Record what was learned, once.**
- A decision with reasoning worth keeping: a new ADR in `docs/decisions/` and a line in its
  INDEX. Records are never edited; a new one supersedes an old one.
- A problem that took a dead end to solve: a lesson in `docs/lessons/` and a line in its INDEX.
- Anything else: nowhere, unless the next agent would get it wrong without it.

## Rules that must not break

- **The roll is never shown to the model.** The app rolls and puts the brief in the first message.
  Roll, save, load and list are plain core methods, never an `AIFunction` in a tool list. The
  writer's one tool is `Archetypes.Lookup`. A tool the model can see is a tool it can skip.
  (`CharacterRun.WriterTools`)
- **The core never writes to the console or reads stdin; the banned list holds it.** Stdout is the
  answer. The core hands each trace line to the run's `IRunReport`, and each front end says where the
  lines go: the console to stderr.
- **One core, called in-process.** `NpcForge.Core` holds every rule the front ends share: the dice,
  the brief, the namer, the writer, the interview and the save rules. The console calls it
  in-process, and so does the website's API (`NpcForge.Api`, epic 14). The core references only .NET and
  `Microsoft.Extensions.AI.Abstractions`: no front end, no model vendor, no MCP, and it reads no file
  but the bundled skills, through `SkillFiles`. `CoreReferenceTests` and the core's
  `BannedSymbols.txt` hold this. Widening either needs an ADR. (ADR-014, ADR-016.)
- **The model never guesses. It is either told or it rolls.** Variety comes from the dice, never
  from asking the model to invent.
- **Never parse the model's prose.** Its markup differs by model. Code checks only structured data:
  the brief, the save file, and the arguments of a tool call.
- **`NpcForge.Core/skills/npc-writer/SKILL.md` is product, not documentation.** It is what the
  model is told. Changing it changes the app's behaviour, so treat it like code.
- **No XML comment may contain `--`** (`.csproj`, `.props`, `.slnx`). The project stops loading
  (lesson 003).

## Code

- Plain over clever. Readable in six months by someone who did not write it.
- Modern C# where it names things, not where it only compresses.
- No abstraction until there are two things to abstract, with one exception: a port, an interface
  the core declares because what is behind it lives outside the process. There are two,
  `IChatClient` (the model) and `ICharacterStore` (one person's saves), and each new one needs an ADR
  and a second implementation that passes the same tests. Dice, the clock and skill text are not ports.
  `IToolSource` is the loop's seam, and `IRunReport` is where a run's trace and its steps go. Both are
  seams inside the process, not ports.
- One core, the adapters two front ends share, and front ends around them. An adapter one front end
  uses stays in that front end. A rule both front ends need goes in `NpcForge.Core`; an adapter to
  the outside world that both need goes in `NpcForge.Adapters`, which references the core and the
  vendor packages and never a front end (`NpcForge.Console`, `NpcForge.Api`, `NpcForge.Web`).
  No Domain and Application split, no use-case handlers, no mediator. Inside the core, folders follow
  the domain: `Brief`, `Interview`, `Writing`, `Loop`, `Saves`. (ADR-014, ADR-019)
- `NpcForge.Web` is the website's pages: Vite, React and TypeScript, with npm. A page gets data only
  through `src/api.ts`, never from `madeUp/` (ADR-017).
- No host or DI container in the console. `Program.cs` wires things by hand so the order of events
  stays readable: connect, roll, run, ask, save. ADR-014 keeps this. Only the website's API has a host
  and DI, since epic 14 (ADR-019).
- Why-comments, not what-comments: a comment says which rule a line keeps. Keep them: never run
  pstack's `/no-comments` or its `comment-sicko` agent here
  (`.agents/playbooks/npcforge-keep-why-comments.md`). Comments that mention "step N" mean the build
  history table in `docs/architecture.md`.

## Vocabulary

- A **character brief** is the settled list of traits. Not a seed.
- **Rolling up a character** is producing that brief.
- **What wins them over** is what makes a character more willing to help. Not a lever.
- **What shuts them down** is what makes them less willing. Not an anti-lever.

## Build and run

```
dotnet build
dotnet test                                        # free: no model calls; needs Docker; about 30 s
dotnet test --filter "Category!=Process&Category!=Database"   # the fast part: starts no console and no container; about 10 s
dotnet run --project NpcForge.Console -- --load 3  # no model call, no API key needed
dotnet run --project NpcForge.Console -- --list    # no model call: every save, one row each
dotnet run --project NpcForge.Console              # paid: OpenAI, default model
dotnet run --project NpcForge.Console -- --provider anthropic --model claude-opus-5   # paid
dotnet run --project NpcForge.AppHost              # starts Postgres, NpcForge.Api and the pages; needs Docker; the dashboard's address is in its output; free, on the stand-in model and the stand-in sign-in (below)
dotnet run --project NpcForge.AppHost --launch-profile external-id   # the same, signing in through my External ID tenant; still free, on the stand-in model
npm --prefix NpcForge.Web start                    # the pages alone, at localhost:5173; installs first; every call needs the API at localhost:5180, and a page shows its failure state without it
npm --prefix NpcForge.Web test                     # free: type check, then the browser tests on their own API, on the stand-in model and a Postgres container, and dev server; needs the .NET SDK and Docker; first run downloads Chromium
npm --prefix NpcForge.Web run screenshots          # free: rewrites docs/design/epic-13/*.png; npm test never does
```

- `--seed <n>` fixes the dice. `--record <file>`, which needs `--seed`, also writes a paid run to a
  file, and `--provider replay --recording <file>` answers from that file for free.
  `docs/runs/README.md` has both commands for the replay fixture.
- A run that writes a character asks `Keep this character? Type save, again (new dice, same scene) or
  leave.` after showing it. Only `save` writes to the save file, and `again` rolls a new character for
  the same answers with the run's one set of dice. Piped input answers it: a test or a script ends its input with
  `save`, and an input that ends first saves nothing (`[app] not saved: end of input`).
- API keys are user-secrets on the console project: `OpenAI:ApiKey` and `Anthropic:ApiKey`. The API
  carries the same user-secrets id, so a Development run of it finds the same keys.
- A build fails while the app is running or paused in the debugger: it locks `NpcForge.Console.dll`.
  The same holds for `NpcForge.Api.dll` while the AppHost or `npm test` has the API up.
- `npm --prefix NpcForge.Web test` starts a Postgres container, builds and starts `NpcForge.Api` on it,
  seeds it from `src/madeUp/saves.json`, and starts its own dev server. It reuses no server already
  running, so it fails if something holds its ports (5381 to 5383). Its first run waits for a cold .NET
  build. `dotnet test` still never starts Node.
- `dotnet test`, `npm test`, `npm run screenshots` and the AppHost need Docker running, and a machine's
  first run pulls the Postgres image. Without Docker the Database tests fail and are never skipped. Remove a
  container by its name with `docker rm -f -v`, because without `-v` the volume the image made stays behind.
- Each PR runs the free suites on GitHub, on Linux (`.github/workflows/checks.yml`): `dotnet test`, and
  `npm --prefix NpcForge.Web test` for the pages. They do not replace the runs on Windows, because only
  Windows checks the rule that a saves path names its drive. `global.json` keeps both on SDK 10.
- The API refuses to start without the database its connection string `npcforge` names, without a
  sign-in, and with a paid model beside the stand-in sign-in (ADR-021). `NPCFORGE_SIGN_IN` is `stand-in` or
  `external-id`, and External ID also needs `ExternalId:ClientSecret`, which is in the API's user secrets on my
  machine beside my address in `NPCFORGE_INVITED`. The AppHost sets the rest. On its own, the API needs
  `ConnectionStrings__npcforge`, `NPCFORGE_SIGN_IN=stand-in` and `NPCFORGE_PROVIDER=stand-in`, and it lets in
  the email addresses in `NPCFORGE_INVITED`. A run with no `NPCFORGE_INPUT_PRICE_PER_MILLION` and `NPCFORGE_OUTPUT_PRICE_PER_MILLION`
  has no monthly cap, which only the stand-in may run without; `MonthlyCapTests` gives its stand-in prices.
- The AppHost is free: it runs the stand-in model unless its environment names another. Its stand-in sign-in
  takes any name: `local` has the saves made before there was a sign-in, `friend` is the other one invited, and
  anybody else is not. A run of yours still sets `NPCFORGE_PROVIDER=stand-in`, `NPCFORGE_OFFLINE=1` and
  `NPCFORGE_SCRATCH=1` before `dotnet run --project NpcForge.AppHost`. The AppHost's environment passes through
  to the API, so the first two reach it. `NPCFORGE_SCRATCH` is the AppHost's own: the database starts empty and
  goes with its container. `NPCFORGE_SEED=<n>` fixes the dice. A run of yours with External ID also sets
  `ExternalId__ClientSecret=not-used`, which comes after the API's user secrets, so the API never redeems a code
  with my secret. It stops at Microsoft's sign-in page: no agent signs in, and only I sign in as myself.
- To change a table, edit `NpcForge.Api/SiteDb.cs`, then in Git Bash run `dotnet tool restore` once and
  `NPCFORGE_SIGN_IN=stand-in NPCFORGE_PROVIDER=stand-in ConnectionStrings__npcforge=Host=unused dotnet ef migrations add <Name> --project NpcForge.Api`.
  It reaches no database. The API applies a new migration when it next starts.
- The full suite takes about 30 s (27 to 31 s over three runs on 2026-11-29, once the Database tests
  started a container), and longer beside other work. A test that starts the console carries
  `[Trait("Category", "Process")]`, and one that needs Postgres `[Trait("Category", "Database")]`, or it
  hides in the fast part (`NpcForge.Tests/ConsoleProcess.cs`, `NpcForge.Tests/PostgresServer.cs`).
- Run each check once, at the cheapest level that proves it. Most of epic 14's test time went to
  repeats of a result already shown.
  - Between edits, run the fast part, one test class (`--filter`), or one spec with
    `npm --prefix NpcForge.Web test -- tests/<name>.spec.ts --project desktop`, which keeps the type
    check and leaves out the screenshots. After a comment-only edit outside `NpcForge.Core/skills/`,
    `dotnet build` or the two `tsc --noEmit` checks that `npm test` runs are enough. A docs edit needs
    neither.
  - A break-it's red run happens once. A test that fails on every run proves it in one; only a pass
    that might be flaky earns a loop.
  - A reviewer cites the builder's suite runs and spends its own runs on break-its of its own. The
    lead runs each full suite once, on the PR's final commit, before saying the task is done, and
    checks once, on the final history, that each commit builds and passes the fast part.
  - Three runs are enough to update a timing in a doc. Skip pstack's `benchmark-checklist` for that.

## Where things are

| | |
| --- | --- |
| `README.md` | What NpcForge is, and why it is shaped this way |
| `ROADMAP.md` | What's next, as epics, with a template for writing one |
| `NpcForge.Api/` | The website's API: a minimal API over the core. It signs people in through External ID, serves the saves, the interview, the roll and the save of a draft, and holds the database store, the stand-in model and the stand-in sign-in |
| `NpcForge.AppHost/` | Aspire's AppHost. `dotnet run --project NpcForge.AppHost` starts the database, the API and the pages |
| `NpcForge.Web/` | The website's pages: Vite, React, TypeScript and their Playwright tests. Both pages call the API for everything; `src/madeUp/` holds only the named states' data |
| `docs/architecture.md` | How it fits together, and behaviour worth knowing |
| `docs/decisions/` | ADRs. `INDEX.md` is the live list of every decision |
| `docs/lessons/` | Problems that took a dead end. `INDEX.md` is loaded into every session |
| `docs/runs/` | Records of paid runs: the evidence for anything about model behaviour |
| `docs/design/` | The website's sketch, a screenshot of each page state, and what the pages need from an API |
| `docs/pstack.md` | How to use the pstack workflow plugin in this repo |
| `.agents/playbooks/` | NpcForge's changes to pstack's playbooks |
| `.github/workflows/` | What GitHub runs on each PR: the free .NET suite and the pages' suite, on Linux |
| `.claude/skills/verify/` | How an agent drives the app and proves a change, for free |
