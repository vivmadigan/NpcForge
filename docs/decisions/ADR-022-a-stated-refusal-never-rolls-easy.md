# ADR-022: A refusal the scene states never meets a rolled Easy

- **Status:** accepted
- **Date:** 2026-12-22
- **Supersedes:** no record whole. It amends ADR-010 decision 3, where a missing difficulty is rolled.

## Context

`Easy` means almost any reasonable attempt works. `Wont` means they could and they will not. The dice never
roll the two together, because a rolled `Easy` drops `Wont` from the obstacle table. That rule only covers a
rolled obstacle. When the scene states the refusal and gives no difficulty, the die could still roll `Easy`.

It did on 2026-12-22. The scene said an innkeeper keeps a secret because talking would bring a curse on his
family, and two of the three briefs rolled for it held `Easy` beside `Wont`. A writer cannot follow both.

This is not the only way a refusal can give in too soon. A small weakness, such as "finds it hard to refuse a
polite request", can still unlock a big secret. That belongs to the writer's instructions, not to this record.

## Options considered

- **A rolled `Easy` becomes `SomeWork`.** Only the clash changes. `SomeWork` comes up three times in four for
  a stated refusal, and `Wall` once in four, as before.
- **Read the die against the table without `Easy`.** It keeps the table's two to one between `SomeWork` and
  `Wall`. It also changes the difficulty of some rolls that never clashed.
- **Drop the stated refusal.** The scene would lose to a die, against ADR-007.
- **Tell the writer to sort it out.** The brief would still say two things, and the model would choose.

## Decision

When `obstacle` is handed in as `Wont` and the difficulty die rolls `Easy`, the roll is `SomeWork`. The die is
still cast in its place, so no other die moves. A handed-in `Easy` stays beside a handed-in `Wont`, because
then the GM said both.

## Why

The dice fill what the scene leaves open, and they must not contradict what it says. The nearest harder
difficulty is the smallest change that keeps that.

## Consequences

- A flag run is unchanged. No flag gives an obstacle, and its difficulty always has a value.
- The replay and roll-again recordings stand. Both hand in `Wall` and no obstacle.
- A seeded interview whose scene states a refusal rolls a different brief than before if its die gave `Easy`.
  What the character wants can change with it, because the wants table is read at the settled difficulty.
- `DiceOrderTests` holds the rule, and that no other die moves.
