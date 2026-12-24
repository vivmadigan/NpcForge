# Run 01 — 2026-12-24 — paid checks while the npc-writer skill was rewritten: three tests, six characters

| | |
| --- | --- |
| Model | openai / `gpt-6.1-terra`: interviewer, namer and writer |
| Scenes | The inn: an innkeeper who saw a hag take a child and is cursed if he tells. The bakery: a goblin baker whose croissants keep being stolen (ADR-010's scene). Each followed by `yes` and `save`, piped from a UTF-8 file in Git Bash; `It’s` arrived as typed |
| Dice | `--seed 7`, every run |
| Code | Old writer: `master` at `855e259`. New writer: branch `claude/project-thread-a6o4f4` at `15727f7` (test 1), `8a1b899` (test 2) and `918a9ef` (test 3) |
| Interviewer skill | 5888 chars, `777e1db2`, every run |
| Namer skill | 1182 chars, `777095a4`, every run |
| Saves | A scratch file, never `characters.json` |
| Full output | `raw/2026-12-24-01-writer-*.md`, one per run |

| Run | Commit | Writer skill | Tokens, whole run | Writer's last turn | Words | Raw file, after `2026-12-24-01-writer-` |
| --- | --- | --- | --- | --- | --- | --- |
| 1, inn, old writer | `855e259` | `SKILL.md + tones/Heartfelt.md`, 7850 chars, `227f5adf` | 13421 in / 1974 out | 2406 / 980 | 575 | `test-1-inn-old.md` |
| 1, inn, new writer | `15727f7` | `SKILL.md + tones/Heartfelt.md`, 7124 chars, `3f6281dc` | 12751 / 2006 | 2266 / 1195 | 676 | `test-1-inn-new.md` |
| 2, inn | `8a1b899` | `SKILL.md + tones/Heartfelt.md`, 7405 chars, `45358eb7` | 11250 / 2299 | 2249 / 1247 | 633 | `test-2-inn.md` |
| 2, bakery | `8a1b899` | `SKILL.md + not-given/playersWant.md + tones/Comic.md`, 8987 chars, `74623749` | 7210 / 1461 | 2505 / 1151 | 519 | `test-2-bakery.md` |
| 3, inn | `918a9ef` | `SKILL.md + tones/Heartfelt.md`, 7573 chars, `7f46a96d` | 11038 / 2025 | 2294 / 1080 | 670 | `test-3-inn.md` |
| 3, bakery | `918a9ef` | `SKILL.md + not-given/playersWant.md + tones/Comic.md`, 9246 chars, `51a7b2af` | 7301 / 1668 | 2568 / 1330 | 626 | `test-3-bakery.md` |

Each run was `NPCFORGE_CHARACTERS=<scratch> dotnet run --no-build --project NpcForge.Console --
--provider openai --model gpt-6.1-terra --seed 7 < <input file>`, with stdout and stderr sent to separate
files. All six exited 0. Words are `wc -w` over the character's text, Markdown marks included.

**The headline: the new sheet came out whole in all five runs of the new writer, with its ten parts in
order. The dialogue took longer. Test 2 fixed the repeated fidget at the inn and test 3 brought it back,
and in both the innkeeper gave way by reciting facts.**

**What these runs cannot show.**

- They were read openly, with the writer known, and not blind.
- Many changes went into the skill between tests, so no result can be pinned on one of them.
- It is one seed, two scenes and one run of each. The old writer wrote the inn only, so the bakery has
  nothing to be compared with.
- No run covers `4a29278`, the commit that answers test 3.

## Test 1: the old writer and the new one, same inn

The two briefs are identical:

```json
{"setting":"a busy inn","playersWant":"information about kids that have been gone missing lately","difficulty":"SomeWork","occupation":"innkeeper","characterWants":"to afford something they have their eye on","obstacle":"Wont","attitude":"trying hard to sound professional","mannerism":"finds something to fiddle with","weakness":"is easily tempted by food or drink","willNotDiscuss":"her or the kids","wrongAbout":"believes they are an excellent liar","tone":"Heartfelt","race":"goblin","nameLetter":"S","nameSyllables":"2","familyLetter":"V","gender":"Male","age":"Old","look":"unique armour"}
```

**What had changed since `master`.** The sheet has ten parts. It opens with four traits copied from the
brief, and gains a first meeting, spare lines and checks. "What wins them over" and "What shuts them
down" replace levers and anti-levers. The character starts Unwilling or Hesitant. The writer writes
around what the scene leaves open, where it used square brackets. The character is supporting cast, and
dodges before giving up a secret. Each tone file is rewritten, with example lines that work and that
fall flat.

**Observed.**

- **The new order held.** All ten parts, in order, with no source named after an entry. The old sheet
  names one after each lever ("— the scene", "`weakness`").
- **He dodges first and gives way for protection.** He starts Unwilling, and a credible way to keep his
  family safe is what moves him.
- **The old writer made up a child of his own** who needs a winter coat. The scene says only "his
  family". The new writer left what he has his eye on open.
- **Square brackets were not tested.** Neither sheet has any, the old one included.
- **One fidget, four times.** The buckle or the armour's fastenings are in the passage, a dodge, Insight
  and Perception.
- **Lines any innkeeper could say**, such as "Would a little more water help?"
- **Longer:** 676 words against 575, from a shorter skill.

## Test 2: the inn again, and the first bakery

The inn's brief is test 1's but for one field: the interviewer recorded `willNotDiscuss` as `her`. The
bakery's brief:

```json
{"setting":"a tiny bakery","playersWant":null,"difficulty":"SomeWork","occupation":"baker","characterWants":"to afford something they have their eye on","obstacle":"ForAPrice","attitude":"furious","mannerism":"finds something to fiddle with","weakness":"is easily tempted by food or drink","willNotDiscuss":"someone they have a crush on","wrongAbout":"believes they are an excellent liar","tone":"Comic","race":"goblin","nameLetter":"S","nameSyllables":"2","familyLetter":"V","gender":"Male","age":"Old","look":"unique armour"}
```

**What had changed since test 1.** Every line must be one that nobody else in their job could say. Each
trait has its own moment. The four traits are labelled. Each spare line shows a trait. A check must show
something new that the players can follow.

**Observed.**

- **The inn's fidget is down to two places**, a cup in the passage and in a dodge. The baker's is in
  five: his brush in three, his armour and its buckle.
- **The checks say something about the place.** The inn's accounts show it was failing, and its patrons
  are untouched by the town's worry.
- **He gives way in directions:** "It was in the woods, about half a day’s ride from the village."
- **The baker never sells anything.** He asks for help with the thefts, but his first line takes the
  players to be there for croissants.
- **Both sheets print "The DM sets the DCs."**, the skill's own note.
- **The owner's reading:** better, and the baker could be run as he is. The spare lines are generic, and
  the baker should be selling goods to players who came in for their own reasons.

## Test 3: the same two scenes

The bakery's brief is test 2's exactly. The inn's differs from test 1's in one field, and it matters:
**the interviewer recorded `characterWants` as `doesnt want to talk about her`**, from the scene's "he
doesnt want to talk about her". That is his refusal and not a want. It took the place of the rolled `to
afford something they have their eye on`, so this innkeeper had no small want to play, and his sheet is
not a like-for-like comparison with the other two. The interviewer's skill is the same in all six runs.

**What had changed since test 2.** The players have business of their own, and the character treats them
as the job would. The first meeting opens with the job and its price. The hook comes up during everyday
work. Each spare line is labelled with its moment. The line where they give way says what it costs them.
DCs are left out.

**Observed.**

- **The baker sells first.** A loaf is 2 copper, he asks for help while he counts, and players who
  refuse can still buy bread.
- **His spare lines are his:** "Please leave the number of croissants exactly as you found it." The
  innkeeper's are still loose: "Do you always ask your innkeeper things like that?"
- **He still gives way in facts:** "A hag led a child into the woods, half a day’s ride from the
  village." He then asks for his family to be kept safe.
- **Two checks show nothing.** Investigation "confirms that the goods on the tray are croissants", and
  at the inn that the tables are full of people drinking.
- **The inn's fidget is back**, a cup or his hands in five places. The baker's cloth is in four.
- **Both sheets grew:** the inn from 633 words to 670, the bakery from 519 to 626.
- **The headings are bold again**, as in test 1. Test 2's were plain.
- **The DC note is gone** from both.
- **The owner's reading:** much better, and the changes approved. `4a29278` was already on the branch by
  then, so this record cannot say which version was meant.

## Across the runs

- **`lookup_archetype` was called in both runs of test 1 and in none of the four after.** Neither
  writer skill mentions the tool, and why it stopped is not known. A re-recorded replay fixture is
  refused when the writer calls no tool (`README.md`, "The replay fixture"). That fixture uses another
  model, `gpt-6-luna`.
- **The interviewer varies on the same scene.** Three briefs came from four runs of the inn. It had 4,
  3, 1 and 5 quotes refused for running over 12 words, in run order, and none at the bakery. In the
  first run it tried `difficulty` as `Wall`, was refused for the quote's length and did not try again,
  so the dice settled SomeWork.
- **One seed gives one set of traits.** The innkeeper and the baker share the fidget, the weakness, the
  lying and the armour because seed 7 rolls them, not because the writer repeats itself.

## Left to judge

- Whether `4a29278` fixes what test 3 found: the facts in his giving-in line, the empty checks, the
  fidget and the length. It has not been run.
- Whether the new writer beats the old one read blind, over more seeds, scenes and tones. Nothing here
  tried Serious, or a scene that would have drawn square brackets from the old writer.
- Whether the comic lines are funny at the table, and whether the sheet is quick enough to run from.
  Both are the owner's call.
- The interviewer recording a refusal as a want. This branch does not touch it.
