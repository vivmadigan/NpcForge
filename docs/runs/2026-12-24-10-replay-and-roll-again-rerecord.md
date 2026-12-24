# Run 10 — 2026-12-24 — the replay and roll-again recordings, made again for ADR-024

| | |
| --- | --- |
| Model | openai / `gpt-6.1-terra`: namer and writer. The writer at temperature 1.6 with thinking off |
| Answers | `--setting "an inn in a major city" --want "the name of a fence" --difficulty Wall --occupation innkeeper`; no scene |
| Dice | `--seed 1` |
| Commit | Recorded at `10f3c55` on `claude/the-job-17981281898666`, clean tree, built with `dotnet build --no-incremental` |
| Namer skill | 1182 chars, `777095a4`, every character |
| Writer skill | `SKILL.md + tones/Heartfelt.md`, 8263 chars, `a6eb3302`, for both Nells. `SKILL.md + tones/Serious.md`, 8369 chars, `34c4bca6`, for Tigrik |
| Tokens | Replay: 5,442 in / 799 out. Roll-again: 10,932 in / 1,489 out, after an unused try of 8,641 / 1,505. About 4.4 cents in all |
| Attempts | Replay one, roll-again two. In the first try the writer skipped `lookup_archetype`, so the tests could not use it |
| Saves | Scratch `NPCFORGE_CHARACTERS` files, never `characters.json` |
| Pastes | `raw/2026-12-24-10-replay-rerecord.md` and `raw/2026-12-24-10-roll-again-rerecord.md`, which also holds the unused try |

**The headline: all three characters have a "Show it" moment under the weakness, and none has "The job",
because this innkeeper asks the players for nothing.** The paid tests of the job itself are
`raw/2026-12-24-08-the-job-three-characters.md` and `raw/2026-12-24-09-show-the-weakness.md`.

## What the sheets show

- **"Show it" gives the weakness away without naming it.** Nell Frost lingers with the pot and walks on when
  nobody includes her. Tigrik loses count of his coins when he overhears a hushed conversation.
- **No sheet has a square bracket, a field name or a quoted line from a tone file.**
- **Both Nells want somebody kept safe before they give the name,** as in run 04.

**Slips.**

- One of Tigrik's spare lines does not fit an odd question: "You hear someone's quarrelling? Who with?"
- Nell Frost "keeps a seat free for them", which is the Heartfelt file's own description. Run 04's did too.
- In both Nells' sheets the habit says "their" where the rest says "she". The skill asks for the brief's own
  words there.
