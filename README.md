# NpcForge

Writes non-player characters for tabletop roleplaying games. You describe the scene, dice settle
who the character is, and a model writes them: who they are, where they stand, what would move
them, and what they do after the players leave.

A .NET 10 console app over one core library that a website will call the same way. It is also
where I practise directing AI agents well;
[AGENTS.md](AGENTS.md) says how work is done here.

## Why

A chat window is a poor place to write game dialogue, for two reasons:

- **The model never has enough context.** The setting, the situation and the character have to be
  retyped every time, so they arrive thin and inconsistent.
- **The model invents the same people over and over.** Ask it for an interesting trait and you get
  one of about four answers, forever.

Better prompting fixes neither. The facts need to live where the app can look them up, and the
random part needs to happen in code, where the model cannot reach it.

**The core principle: the model never guesses. It is either told or it rolls.** The model does the
writing. The dice give the variety.

## How it works

1. You give four answers: where we are, what the players want, how hard it should be, and who the
   character is (an innkeeper by default).
2. The app's dice roll up a **character brief**: what the character wants, what kind of
   obstacle they are, an attitude, a mannerism, a weakness, something they will not talk about,
   and one thing they are wrong about. The rolls stay inside what the difficulty allows, so a wall
   does not come out cheerfully helpful. It also rolls how they look: a gender, an age, and one
   thing that stands out, such as a scar or copper-red hair, unless your scene says.
3. The model gets the brief as settled fact, plus writing guidance, and writes the character in a
   fixed order:
   - **Their name**, as the namer gave it.
   - **Who they are.** How they come across, a habit, a weakness and one thing they are wrong
     about, as the dice rolled them. The weakness comes with a moment to read aloud that hints at it.
   - **Read it to the table.** A few sentences to read aloud as the party walks in: the room from
     your scene, how they look, what they are doing, and the first thing they say.
   - **First meeting.** What they say and do before the real subject comes up, starting with their job.
   - **Where they stand** on what the players want.
   - **The job**, when your scene has them ask the players for something: their pitch, what counts as
     done and what the players get.
   - **How they seem, and what is underneath.**
   - **What wins them over.** Two things that make them more willing to help, each with a line to say.
   - **What shuts them down.** Two things that make them less willing, each with a line.
   - **Lines for anywhere.** Three spare lines, for an odd question, a silence or a goodbye.
   - **Afterwards.** What they do if the players did not get what they wanted, or made an enemy.
   - **Checks and results.** What Insight, Perception or Investigation shows.
4. You choose what to keep. After each character the app asks: `save` keeps it, brief and text
   together, under the next number; `again` rolls new dice for the same scene and writes a new
   character; `leave` ends the run with nothing saved. `--list` shows every save, and
   `--load <number>` prints one back.

**What wins them over comes from the brief and the scene.** Left alone, a model offers bribe,
persuade and intimidate in every scene. Tied to the brief, it gets specific: a man who will not talk
because he is afraid of being seen to take a side can be moved by being offered cover, or a version of
events he can deny later.

## Difficulty

Difficulty is the friction between two wants, the players' and the character's.

- **Easy.** The character still asks for something, but almost any reasonable attempt clears it.
- **Some work.** The ask is real. A wrong approach can fail.
- **A wall.** The character's want runs directly against the players'.

A second roll stops every hard character coming out stubborn: they **won't** (distrust, fear,
loyalty to someone else), they **can't** (they do not know, or may not say), or they will **for a
price** (coin, a favour, a problem solved first). Three different scenes at the same difficulty.

## Run it

Needs the .NET 10 SDK and an OpenAI or Anthropic API key. `dotnet test` and the website also need Docker
running.

```
dotnet user-secrets set "OpenAI:ApiKey" "<your key>" --project NpcForge.Console
dotnet build
dotnet test
dotnet run --project NpcForge.Console
dotnet run --project NpcForge.Console -- --setting "an isolated farm on a dangerous border" --occupation farmer --want "passage" --difficulty SomeWork
dotnet run --project NpcForge.Console -- --list
dotnet run --project NpcForge.Console -- --load 1
```

Flags: `--provider openai|anthropic`, `--model <id>`, `--setting`, `--want`,
`--difficulty Easy|SomeWork|Wall`, `--occupation`, `--list`, `--load <number>`, and for the free
replay `--seed`, `--record`, `--recording` and `--provider replay`.

With no answer flag (`--setting`, `--want`, `--difficulty`, `--occupation`) and no `--load`, the app
greets you and waits for the scene, typed in one go and ended with Enter. A model reads it and
records only what your words say. You then see every field with its label: *my words* (a span you
typed), *inferred* (a difficulty or obstacle read from your words, shown beside them), *rolled* (the
dice pick it) or *default* (a required field you did not mention). Nothing is rolled until you type
`yes`; anything else stops the run. Any answer flag skips the interview, and each answer flag has a
default. A flag the app does not know, or one with no value, stops the run before anything is paid for.
A run calls a real model and costs money, capped at 200,000 tokens per session, roll agains
included; at the cap the run stops with `[app] stopped` and saves nothing. `dotnet test`, `--list`
and `--load` call no model and need no key. `NPCFORGE_OFFLINE=1`
makes the app refuse OpenAI and Anthropic outright. A replay or a recording run saves to a temp file,
named on its `[app] saved as` line, so it never touches `characters.json`.

The character is printed on stdout. A trace on stderr shows each step: `[app]` the dice and the
rolled brief, `[skill]` the writing guidance used, `[loop]` each model turn, `[tool]` each tool call
and its answer. The interview's greeting, confirmation and question are on stderr too, so stdout stays the
character alone.

## Status

Works end to end on OpenAI and Anthropic, from the console. The website runs on my machine, where each
person signs in through Microsoft Entra External ID and keeps their own characters. A free run is on the
stand-in model, and signs in through a stand-in or through External ID. On a paid model, what each person and everyone together may spend is capped in
dollars each month. You describe a scene, the interview asks only for a missing place or role, the dice settle the brief, a
namer names the character inside its dice, and a writer writes a sheet with a passage to
read to your players. Then you save it, roll again for the same scene, or leave.
`dotnet run --project NpcForge.AppHost` starts the website; the console's `--list` and `--load` open
any of its own saves for free, and `--lab` compares writers side by side or blind. A recorded run replays the
whole app in the free tests, so a change can be checked without paying.

Next: better NPC writing and the deploy, so friends can use it, then editing a saved character.
What each epic proved is in [docs/architecture.md](docs/architecture.md) "How it was built", and what
comes next is in [ROADMAP.md](ROADMAP.md).

## Out of scope, for now

- Anything tied to a specific campaign, factions and their politics included
- Tracking how a character feels about the players over time
- Use during a live session

The app has no world to ask about. Local trouble ("does not deal with the thieves' guild") has to
arrive with the setting, or the model invents it. That is the seam where a real campaign would
plug in later.

## More

- [AGENTS.md](AGENTS.md): how work is done here
- [ROADMAP.md](ROADMAP.md): what is next
- [docs/architecture.md](docs/architecture.md): how it fits together
- [docs/decisions/](docs/decisions/INDEX.md): why it is shaped this way
