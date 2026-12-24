# ADR-023: The writer writes supporting cast for a Dungeon Master, on a new sheet

- **Status:** accepted
- **Date:** 2026-12-24
- **Supersedes:** no record whole. It amends the gaps the writer leaves in ADR-010 decision 5
  and ADR-011 decision 4, and the order of the sheet's parts in ADR-011 decision 4. The passage's other
  rules stand, except that the passage never holds their name, and nothing now says that their first words
  never say what they want. Decision 8 replaces the model in ADR-009's fifth owner's
  choice and ADR-021's default for the friends' model.

## Context

The owner read four versions of one innkeeper on 2026-12-22 and wrote down what helped at the table and
what did not. The sheets were hard to use in play: they named the brief's fields, quoted the scene back,
said where each lever came from and left gaps such as `[which child]`. The dialogue was uneven, the rolled
traits were described more than played, and a small weakness could unlock a big secret (ADR-022 leaves
that to the writer's instructions).

On 2026-12-24 the owner said what a good character is: supporting cast that is rich but never steals the
show, easy to play, honest, with reasons for their choices and some dialogue.

## Options considered

- **Add rules and examples to the old skill.** The first draft did. It came to nearly twice the length,
  and the owner asked to subtract before adding.
- **Split the guidance into more skills.** The writer needs all of it on every run, so a split would only
  add files.
- **Change one thing at a time, each judged blind.** This is the epic's plan, and it shows which change
  helped. The parts here lean on each other, because the sheet, the wording and the examples name one
  another.
- **Rewrite the skill whole, and shorter.** Chosen. The cost is that no run shows which change did what.

## Decision

1. **The writer writes for a Dungeon Master running Dungeons & Dragons, 2024 rules.** It uses the game's
   words where they help at the table (Unwilling, Hesitant, Advantage, Insight) and never sets a DC.
2. **`SKILL.md` holds what every character needs, and the tone file adds the flavour.** Examples,
   good and bad, are in the tone files, so one tone's lines never reach another. Heartfelt describes its
   good lines and does not quote them, because `gpt-6-luna` said the quoted ones word for word.
3. **"What wins them over" and "What shuts them down" replace levers and anti-levers**, and an entry no
   longer names where it came from.
4. **What the scene leaves open is written around**, in words that stay true either way, such as "a
   child". No square brackets. The writer still never fills the gap.
5. **The sheet has ten parts.** The four rolled traits come first, then the passage read to the table.
   "First meeting", "Lines for anywhere" and "Checks and results" are new. The line of history is gone,
   and so is the "Got it" ending. `SKILL.md` holds the parts and their rules.
6. **A rolled trait is something the character does, and a small trait wins a small thing.** A secret
   opens only for something that weighs as much as what they fear.
7. **They do their everyday job first.** The players came in for reasons of their own, so an offer of work
   comes up along the way.
8. **The default model is `gpt-6.1-terra`,** for the console, the site, paid runs and recordings. Its sheet
   was the owner's clear pick of the four read on 2026-12-22. `--model` and `NPCFORGE_MODEL` still name another.

## Why

A sheet is read in the middle of a game. What the Dungeon Master needs first is who this is and what to
say, so the traits open it and every reaction carries a line. Notes on sources and gaps in brackets were
for checking the model, not for playing the character.

Writing around a gap keeps the rule that the model never guesses. "A child" claims no more than the scene
does, and it can be read aloud.

## Consequences

- OpenAI lists `gpt-6.1-terra` at $1 per million input tokens and $5 per million output tokens (read
  2026-12-24), ten times `gpt-6-luna`. A site on a paid model must be given those two prices (ADR-021,
  decision 4). With the old ones it starts, and counts a tenth of what is spent. Measured on the same three
  characters, one costs about 1.1 cents against 0.2, because `gpt-6-luna` used three times the output tokens
  (`docs/runs/2026-12-24-04-luna-and-terra.md`). So the caps of $2 a person and $10 in all buy about a fifth
  of the characters they did.
- The writer copies the four traits from the brief. The app could fill them in, which would make them
  always right. That is a change of its own.
- Nothing on the sheet says which brief entry an entry came from, so a check that a sheet follows its
  brief is made by reading both.
- The replay and roll-again recordings hold the old instructions, so both are recorded again.
- A saved character keeps the sheet it was saved with. The website shows a sheet as Markdown and reads no
  heading, so no page changes.
- Three paid tests on 2026-12-24 are the evidence (`docs/runs/2026-12-24-01-writer-rewrite-checks.md`).
  They were read openly, on two scenes and one seed. The last wording changes came after them.
- A Neutral tone and a darker Serious are left for a change of their own.
