# Run 04 — 2026-12-24 — the replay and roll-again recordings, made again on gpt-6.1-terra

| | |
| --- | --- |
| Model | openai / `gpt-6.1-terra`: namer and writer. Runs 02 and 03 were `gpt-6-luna` |
| Answers | `--setting "an inn in a major city" --want "the name of a fence" --difficulty Wall --occupation innkeeper`; no scene |
| Dice | `--seed 1` |
| Commit | Recorded at `d90182c` on `claude/project-thread-a6o4f4`, clean tree, built with `dotnet build --no-incremental`. Tested and committed on `a057ebd`, which makes `gpt-6.1-terra` the app's default and leaves the skill alone |
| Namer skill | 1182 chars, `777095a4`, every character |
| Writer skill | `SKILL.md + tones/Heartfelt.md`, 7544 chars, `5b0a00d0`, for both Nells. `SKILL.md + tones/Serious.md`, 7650 chars, `d6730c7b`, for Tikrik |
| Tokens | Replay: 4 calls, 5,111 in / 1,236 out. Roll-again: 8 calls, 10,271 in / 2,175 out |
| Attempts | One each. Both exited 0. Two more paid runs, on `gpt-6-luna`, are below |
| Saves | Scratch `NPCFORGE_CHARACTERS` files, never `characters.json` |
| Pastes | `raw/2026-12-24-04-replay-rerecord.md` and `raw/2026-12-24-04-roll-again-rerecord.md`. The `gpt-6-luna` pair: `raw/2026-12-24-04-replay-luna.md` and `raw/2026-12-24-04-roll-again-luna.md` |

The commands are the two in `README.md`, with `--no-build`, one after the other. The dice and the rolled
briefs are run 03's.

**The headline: both recordings replay, and no character says a line from the tone files, old or new.
Both Nells give up the name only for somebody's safety. The refusal that replaced the copied line comes
out much the same on both models.**

## The recordings

The free tests that replay them (`ReplayTests`, `RollAgainTests`, `KeepQuestionTests`,
`UnreadableSaveFileTests`):

| Recordings | Result |
| --- | --- |
| Run 03's, at `84b7233` | 18 failed, 4 passed: "Model call 3 differs from the recording at line 113", the writer's first call |
| These, at `a057ebd` | 22 passed |

The writer called `lookup_archetype` for all three characters. In run 01 the same model skipped it for
four of the five characters it wrote with the new skill, so the next re-record may still miss it.

## What had changed since run 03

Only the Heartfelt file. Its two good lines are described where they were quoted: "a refusal in a few
plain words, which ends by asking and not ordering", and "saying honestly what they are asking the players
for". The line that falls flat is still quoted. Honesty now wins small things, and "only keeping someone
safe opens a secret".

## The two gpt-6-luna runs at 84b7233

Both recordings were made on `gpt-6-luna` first, and had finished and been paid for when the owner moved
the runs to `gpt-6.1-terra`. They are not fixtures. Replay took 5,121 tokens in / 3,981 out, and
roll-again 10,554 / 6,384. The wording, dice and answers are the Terra runs', so the pair compares the
models. Neither Nell says a removed line. Both say "I can’t talk about that. Could we leave it there?",
word for word, and both give the name only for keeping someone safe.

## Slip by slip

Three characters in each column. **The first three columns are `gpt-6-luna` and the last is
`gpt-6.1-terra`, so a difference between run 03 and the last column may be the model and not the
wording.** The two run 04 columns share one wording.

| Slip | Run 02, Luna | Run 03, Luna | Run 04, Luna | Run 04, Terra |
| --- | --- | --- | --- | --- |
| Square brackets or blanks | 1 | 0 | 0 | 0 |
| Field names on the sheet | 4, on one sheet | 0 | 0 | 0 |
| The name inside the passage | 1 | 0 | 0 | 0 |
| Empty checks | 1 | 0 | 0 | 0 |
| Tone examples spoken word for word | 2 | 2 | 0 | 0 |
| Tone examples spoken nearly word for word | 0 | 1 | 0 | 0 |
| A line both Nells say word for word | 1 | 1 | 1 | 0 |
| The habit on one sheet, outside "Who they are" | 4, 2, 3 | 2, 1, 5 | 1, 2, 5 | 2, 2, 4 |
| Spare lines anybody could say, of nine | 6 | 3 | 3 | 4 |
| Spare lines with nothing to say | 0 | 1 | 0 | 0 |
| Passage not in a block quote | 0 | 0 | 0 | 1 (Tikrik) |
| Words | 542, 513, 496 | 469, 430, 529 | 459, 465, 527 | 515, 454, 470 |

The spare lines are counted by my reading, and the rest from the text. The lines were checked against
every quoted line in the tone file each character was sent, "Falls flat" included, and against the
Heartfelt lines that were taken out.

## What Terra wrote

- **The Nells do not give the name away cheaply.** Nell Frost wants the fence kept safe and asks "What are
  you willing to put at risk for that?" Nell Fletcher wants her own safety, and still takes a roll.
  Honesty wins each of them a small kindness. In run 03 honesty alone won the name.
- **They share no line word for word, but the refusal has one shape.** Asked about the tooth, Nell
  Fletcher says "I’m sorry, but I can’t talk about that. Could we leave it?", nearly Luna's line. Nell
  Frost says "Will you leave it there?" about the fence. The description seems to lead both models to it.
- **The goblin's lines fit him.** "It may pass if no one stirs it up." plays what he is wrong about.

**What got worse, or is new.**

- Tikrik's passage is plain text and not a block quote.
- Tikrik still smiles in four places, where the skill asks for once or twice.
- Nell Fletcher's habit is "tilts her head", where the skill asks for the brief's own words, "their".
- Nell Frost's sheet says she gives "the DM’s chosen name of the fence". It is told to the Dungeon Master
  and not spoken, but it reads as a blank.
- The spare lines that end the conversation are the loosest: "All right. I’ll be here if you need
  anything."

**The same wording on Luna** had one slip the table leaves out: Tukkin's sheet says "this is a Wall", a
word from the brief.

**What held.** All ten parts in order on all six sheets, all six Unwilling, no DCs.

## Left to judge

- Which model reads better. The two run 04 pairs were made for the same dice and wording, and were read
  openly.
- Whether a refusal that always ends by asking matters, now that no two Terra characters share a line.
- Any change to the wording makes both recordings stale, and they are paid for again.
