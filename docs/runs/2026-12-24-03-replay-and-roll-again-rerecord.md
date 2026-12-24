# Run 03 — 2026-12-24 — the replay and roll-again recordings, made again after the wording fix

| | |
| --- | --- |
| Model | openai / `gpt-6-luna`: namer and writer |
| Answers | `--setting "an inn in a major city" --want "the name of a fence" --difficulty Wall --occupation innkeeper`; no scene |
| Dice | `--seed 1` |
| Commit | `e793412` on `claude/project-thread-a6o4f4`, clean tree, built with `dotnet build --no-incremental` |
| Namer skill | 1182 chars, `777095a4`, every character |
| Writer skill | `SKILL.md + tones/Heartfelt.md`, 7687 chars, `ddc444e2`, for both Nells. `SKILL.md + tones/Serious.md`, 7650 chars, `d6730c7b`, for Tobbin |
| Tokens | Replay: 4 calls, 5,177 in / 3,284 out. Roll-again: 8 calls, 11,182 in / 7,298 out |
| Attempts | One each, two paid runs in all. Both exited 0 |
| Saves | Scratch `NPCFORGE_CHARACTERS` files, never `characters.json` |
| Pastes | `raw/2026-12-24-03-replay-rerecord.md` and `raw/2026-12-24-03-roll-again-rerecord.md` |

The commands are the two in `README.md`, with `--no-build`, and the two runs went side by side. The
flags, dice and rolled briefs are run 02's.

**The headline: both recordings replay, and the brackets, the field names, the name in the passage and
the empty check are gone. The copied example line is not: both Nells still say it, and one now says a
second one too.**

## The recordings

The free tests that replay them (`ReplayTests`, `RollAgainTests`, `KeepQuestionTests`,
`UnreadableSaveFileTests`), on `e793412`:

| Recordings | Result |
| --- | --- |
| Run 02's | 18 failed, 4 passed: "Model call 3 differs from the recording at line 21", the writer's first call |
| These | 22 passed |

The writer called `lookup_archetype` for all three characters.

## What had changed since run 02

The skill says to leave no blanks or square brackets, words the four trait labels so that no field name
sits beside one, and keeps the character's name out of the passage. Its closing line, never to reuse
the tone examples' words, is gone. Each tone file now says instead, above its examples, "These lines
belong to other characters. Learn from them, and write new ones".

## Slip by slip

Three characters in each run. The namer named both Nells Farrow this time, so they are told apart by
their recording.

| Slip | Run 02 | Run 03 | |
| --- | --- | --- | --- |
| Square brackets or blanks | 1 (Fairchild) | 0 | Better |
| Field names on the sheet | 4, on one sheet (Fenwick) | 0 | Better |
| The name inside the passage | 1 (Fenwick) | 0 | Better |
| Empty checks | 1 (Fenwick) | 0 | Better |
| Tone examples spoken word for word | 2 (both Nells) | 2 (both Nells) | The same |
| Tone examples spoken nearly word for word | 0 | 1 (Nell, replay) | Worse |
| The habit on one sheet, outside "Who they are" | Fenwick 4, Fairchild 2, Tovrik 3 | Nell, replay 2; Nell, roll-again 1; Tobbin 5 | Better for the Nells, worse for the goblin |
| Spare lines anybody could say, of nine | 6 | 3 | Better, by my reading |
| Spare lines with nothing to say | 0 | 1 (Tobbin) | Worse |
| Words | 542, 513, 496 | 469, 430, 529 | The Nells shorter, the goblin longer |

- **The line said word for word** is "I don’t talk about that. Please.", when asked about the tooth. All
  four Nells of the two runs say it. The Heartfelt example answers a question they refuse, which is what
  `willNotDiscuss` asks of every sheet.
- **The line said nearly word for word** is "Please don’t turn something I’m trying to protect into a
  thing you can simply take." The example has "I've tried". In run 02 Nell Fenwick's sheet used the same
  idea as what the players do, not as a line.
- **The goblin's habit** is his smile: in the passage, on the surface, when he is won over, in a silence
  and in Insight.
- **The three loose spare lines** are "I’m sorry. That’s all I can give you tonight.", "All right. I hope
  you find what you need." and "Are we done?" "Take your time" is still in a first meeting.

## What else got worse

- **The Nells give way too cheaply for a Wall.** Telling the first one honestly why they need the name
  is enough. The second gives it up in both of her entries, one of them for speaking honestly. The skill
  says a big secret opens only for something that weighs as much as what they fear. In run 02 both Nells
  gave the name for keeping someone safe.
- **Tobbin's spare lines lost their shape.** Each has a second bold label, what the players do, and
  "Ending the conversation" gives him no line.
- **The second Nell's Insight leads nowhere.** It is about being left out, and does not point towards
  the fence or the secret.

**What held.** All ten parts in order on every sheet, two entries where the skill asks for two, all three
Unwilling, no DCs.

## Left to judge

- Whether the copied line matters enough to change the wording again. Asking the model not to reuse the
  examples has now failed in two forms on `gpt-6-luna`. None of the inn sheets `gpt-6.1-terra` wrote in
  run 01 has the line. Taking that example out of the Heartfelt file, or using one that cannot answer
  the brief, is untested.
- Whether giving way this cheaply is the wording or chance. It is one run of each.
- Any change to the wording makes both recordings stale, and they are paid for again.
