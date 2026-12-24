# ADR-024: The sheet hands over the job and shows the weakness

- **Status:** accepted
- **Date:** 2026-12-24
- **Supersedes:** no record whole. It amends ADR-023 decision 5: the sheet has eleven parts, not ten, and
  the four traits gain a moment to read aloud.

## Context

On 2026-12-24 the owner ran a scene of their own: a merchant who sells magical items only once the players
bring him a dead mountain rat. The sheet used the rat to refuse a sale, but gave no line in which he asks
for it. The skill had no place for a character's own request when the players' want is given. When it is
not given, nine goblin bakers all asked for help with a thief, and one of the nine named a reward.

The owner also said that a habit is easy to play and a weakness is not, because nothing shows it. They
asked for a moment to read aloud that hints at it.

## Options considered

For the job:

- **A line under "First meeting".** Shortest, but it mixes the everyday work with the request, and a Dungeon
  Master looks for the deal in the middle of a game.
- **A field in the brief, saved in the database.** Nothing reads it, and a value recorded from a scene is at
  most 12 words copied from one sentence, so the place and the deal would be lost.
- **A part of the sheet, only when the scene has a job.** Chosen.

For the weakness:

- **One more spare line.** It would be far from the trait it shows.
- **A moment under the trait itself.** Chosen.

## Decision

1. **"The job" follows "Where they stand",** only when the scene has the character ask the players to do
   something. It holds when they bring it up, a short pitch, what counts as done and what the players get.
2. **A reward comes from the scene.** Where the scene names none, the character asks what the players would
   want, because the model never guesses.
3. **"Show it" follows "Weakness":** a sentence or two to read aloud, in which a sign of it slips out while
   they work. It never names the weakness or the character, and presumes nothing about the players. Like
   the pitch in "The job", it is a block quote, as "Read it to the table" is, so whatever is read aloud
   looks the same.
4. **The job is not a field.** That waits for something that must act on jobs, such as a list of open ones.
5. **The writer runs at temperature 1.6 with thinking off,** on `gpt-6.1-terra` only. The interview and the
   namer keep the model's own settings, because they have to be right and not new. OpenAI's models refuse a
   temperature while they think. Another model may refuse a temperature at all, so it keeps its own settings.

## Why

Both parts give the Dungeon Master words for a moment they would otherwise make up. Players who notice the
weakness have also found a way to win the character over.

The owner read the merchant at the model's own settings and at 1.6, and preferred 1.6. It does not bring new
ideas: nine bakers from one brief all told the same joke at every setting. New ideas come from the dice.

## Consequences

- The sheet is a little longer. "The job" is left out where there is none.
- Both replay recordings were made again (`docs/runs/2026-12-24-10-replay-and-roll-again-rerecord.md`). Neither
  has a scene, so they do not show the job. The paid tests do.
- At 1.6 a sheet slips now and then. Of the ten read on 2026-12-24, one had muddled prices and one a grammar
  mistake. The four read at the model's own settings had neither.
- A temperature lab on `gpt-6.1-terra` compares its numbers with thinking off.
- The paid tests are in `docs/runs/raw/2026-12-24-06` to `-09`. They were read openly.
- A saved character keeps the sheet it was saved with.
