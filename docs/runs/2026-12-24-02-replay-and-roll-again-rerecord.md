# Run 02 — 2026-12-24 — the replay and roll-again recordings, made again for the new writer

| | |
| --- | --- |
| Model | openai / `gpt-6-luna`: namer and writer |
| Answers | `--setting "an inn in a major city" --want "the name of a fence" --difficulty Wall --occupation innkeeper`; no scene |
| Dice | `--seed 1` |
| Commit | `02c9536` on `claude/project-thread-a6o4f4`, clean tree, built with `dotnet build --no-incremental` |
| Namer skill | 1182 chars, `777095a4`, every character |
| Writer skill | `SKILL.md + tones/Heartfelt.md`, 7613 chars, `f0c36c8d`, for both Nells. `SKILL.md + tones/Serious.md`, 7576 chars, `83f16711`, for Tovrik |
| Tokens | Replay: 4 calls, 5,612 in / 2,962 out. Roll-again: 8 calls, 11,033 in / 6,642 out |
| Attempts | One each, two paid runs in all. Both exited 0 |
| Saves | Scratch `NPCFORGE_CHARACTERS` files, never `characters.json` |
| Pastes | `raw/2026-12-24-02-replay-rerecord.md` and `raw/2026-12-24-02-roll-again-rerecord.md` |

The commands are the two in `README.md`, with `--no-build`, and the two runs went side by side.

**The headline: both recordings replay. The writer called `lookup_archetype` for all three characters.
The new sheet holds on a second model, and it has slips to judge before the wording is called done.**

## The recordings

The free tests that replay them (`ReplayTests`, `RollAgainTests`, `KeepQuestionTests`,
`UnreadableSaveFileTests`), on `02c9536`:

| Recordings | Result |
| --- | --- |
| The old writer's | 18 failed, 4 passed: "Model call 3 differs from the recording at line 9", the writer's first call |
| These | 22 passed |

Line 1 of each file, the flags, is unchanged. The rolled briefs are those of the 2026-11-08 recording.

## The three characters

| Character | Recording | Dice | Writer's calls, in / out | Words |
| --- | --- | --- | --- | --- |
| Nell Fenwick | replay | seed 1's first roll: Heartfelt, human, world-weary, `to keep a secret buried`, Wont | 2091 / 514, 2633 / 2412 | 542 |
| Nell Fairchild | roll-again, first | the same | 2091 / 812, 2931 / 2706 | 513 |
| Tovrik Piketooth | roll-again, saved | seed 1's second roll: Serious, goblin, frightened, `to get out of an unpleasant responsibility`, Wont | 2077 / 46, 2151 / 3002 | 496 |

**What held.**

- All ten parts, in order, with plain headings and two entries in each part that asks for two.
- All three start Unwilling, as a Wall should, and none prints a DC.
- Nell Fenwick and Tovrik give way in a line about the cost, with the reveal told to the Dungeon Master
  beside it: "Please don’t make me wish I’d kept quiet." and "Don’t bring my name into it."
- All three are shorter than the 626 and 670 words of the day's third test. That was another model and
  other scenes, so the wording may not be the reason.

**What slipped.**

- **Both Nells say one of the tone file's example lines word for word:** "I don’t talk about that.
  Please.", when asked about the tooth. The skill says never to reuse the examples' words.
- **A square bracket is back.** Nell Fairchild gives way with "It’s [the fence’s name]. Please keep it
  buried." The skill asks for words that stay true either way, and for the reveal to be told outside the
  line.
- **Field names reach the sheet.** Nell Fenwick's four traits read "Comes across as (attitude)" and so
  on. The other two sheets have the labels alone.
- **An empty check is printed.** Nell Fenwick's Perception says that nothing "stands out as worth
  investigating". The skill says to leave such a check out.
- **One habit too often.** Nell Fenwick tilts her head in four places, where the skill asks for once or
  twice. Nell Fairchild does it in two.
- **The passage names a stranger.** "Behind the counter stands Nell", which the players could not know.
- **Loose lines.** "Take your time." and "I hope you find what you need." could be anybody's.

## Left to judge

- Whether the slips matter enough to change the wording. If it changes, both recordings go stale and are
  paid for again.
- Whether `02c9536` does better on the inn and bakery scenes of `2026-12-24-01-writer-rewrite-checks.md`.
  Neither has been run on it.
