# Writer rewrite, test 2: the bakery

Commit `8a1b899`. Captured in Git Bash with the character (stdout) and the trace (stderr) in separate
files, so this record keeps each stream whole but not how the two interleaved. `<scratch>` stands for
the run's temporary folder. The scene, `yes` and `save` were piped from a file. Exit code 0.
`docs/runs/2026-12-24-01-writer-rewrite-checks.md` sums it up.

## The input

```text
The party bursts into a tiny bakery where a goblin baker is furious that someone keeps stealing his croissants. It’s a silly session, play it for laughs.
yes
save
```

## The character

```text
## Snikkit Vanillatooth

### Who they are

- **Comes across as:** furious
- **Habit:** finds something to fiddle with
- **Weakness:** is easily tempted by food or drink
- **Wrong about:** believes they are an excellent liar

### Read it to the table

> You burst into a tiny bakery. An old goblin man wearing armour made from fitted baking tins is furiously counting spaces on a tray, twisting a pastry brush in his hands as he does. He looks up. “If you’re here for croissants, join the investigation.”

### First meeting

Snikkit eyes strangers suspiciously, then offers them the tray to inspect as though it were an official document.

- **Ask about baking.** He straightens the brush’s bristles. “How many layers do you think a croissant should have? Choose carefully.”
- **Offer him a snack.** He reaches for it before remembering his fury. “Is that for me? I can be angry while eating.”

### Where they stand

He doesn’t know why the strangers have come. Someone keeps stealing his croissants, and he wants them caught; he also wants three silver pieces toward something he has his eye on.

### How they seem, and what is underneath

**On the surface:** A furious baker conducting the world’s most exacting pastry investigation.

**Underneath:** He genuinely wants the thefts stopped—and takes his baking very seriously.

### What wins them over

He starts **Hesitant**; paying his price warms him up.

- **Pay three silver pieces.** He pockets them and offers his goodwill and help with the investigation. “Excellent. Now we can afford to concentrate.”
- **Help him earn three silver pieces.** He counts the money twice, then gives the same goodwill and help. “You have a talent for justice and arithmetic.”
- **Praise his pastry.** He offers a closer look at the empty tray, though the price for his goodwill remains. “You may inspect it. You clearly know what’s missing.”

### What shuts them down

- **Call the theft trivial.** He pulls the tray away; further appeals have Disadvantage. “Then perhaps you can explain the empty spaces to my oven.”
- **Press him about someone he fancies.** He dodges and fiddles with his armour; further appeals have Disadvantage. “I discuss pastry here. My lies, incidentally, are excellent.” If worn down, he admits there’s someone he won’t discuss.

### Lines for anywhere

- “Keep talking. I can adjust this buckle and listen with equal fury.”
- “What’s in that cup? No, don’t tell me—let me taste it.”
- “I’m very good at lying. You can trust me on that.”

### Afterwards

- **Left as he was:** Snikkit resumes counting the gaps and becomes annoyed when the brush interrupts him.
- **Made an enemy:** He remembers the party as pastry sympathizers and refuses to compliment their snacks.

### Checks and results

The DM sets the DCs.

- **Insight:** His anger is real, but a mention of a particular person makes him abruptly protective of his privacy.
- **Perception:** There are conspicuous empty spaces on the croissant tray.
- **Investigation:** A closer look confirms pastry flakes in those spaces; it doesn’t establish who took the croissants.
```

## The trace

```text
[app] dice: seed 7
Describe the scene in one go: where the players are, who they meet, what they want from that person, and anything you already know about them. Press Enter when you are done.
> [skill] <scratch>\new\NpcForge.Console\bin\Debug\net10.0\skills\scene-interviewer\SKILL.md (5888 chars, 777e1db2)
[loop] turn 1: 6 tool call(s), history 3, 1655 in / 261 out
[tool] record_answer {"field":"setting","value":"a tiny bakery","quote":"The party bursts into a tiny bakery where a goblin baker"}
[tool]   Recorded setting = "a tiny bakery" (the GM's words).
[tool] record_answer {"field":"occupation","value":"baker","quote":"a goblin baker is furious"}
[tool]   Recorded occupation = "baker" (the GM's words).
[tool] record_answer {"field":"race","value":"goblin","quote":"a goblin baker is furious"}
[tool]   Recorded race = "goblin" (the GM's words).
[tool] record_answer {"field":"attitude","value":"furious","quote":"a goblin baker is furious"}
[tool]   Recorded attitude = "furious" (the GM's words).
[tool] record_answer {"field":"gender","value":"Male","quote":"a goblin baker is furious that someone keeps stealing his croissants"}
[tool]   Recorded gender = "Male" (inferred).
[tool] record_answer {"field":"tone","value":"Comic","quote":"It\u2019s a silly session, play it for laughs."}
[tool]   Recorded tone = "Comic" (inferred).
[loop] turn 2: 0 tool call(s), history 10, 2046 in / 6 out
[interview] Done.

Here is the character so far. Nothing is rolled until you say yes.

  setting: a tiny bakery   [my words]
    from "The party bursts into a tiny bakery where a goblin baker"
    in   "The party bursts into a tiny bakery where a goblin baker is furious that someone keeps stealing his croissants."

  playersWant: [not given]
    nothing recorded, so the character is written around winning their goodwill

  occupation: baker   [my words]
    from "a goblin baker is furious"
    in   "The party bursts into a tiny bakery where a goblin baker is furious that someone keeps stealing his croissants."

  difficulty: [rolled]
    nothing recorded, so the dice pick it after your yes

  characterWants: [rolled]
    nothing recorded, so the dice pick it after your yes

  obstacle: [rolled]
    nothing recorded, so the dice pick it after your yes

  attitude: furious   [my words]
    from "a goblin baker is furious"
    in   "The party bursts into a tiny bakery where a goblin baker is furious that someone keeps stealing his croissants."

  mannerism: [rolled]
    nothing recorded, so the dice pick it after your yes

  weakness: [rolled]
    nothing recorded, so the dice pick it after your yes

  willNotDiscuss: [rolled]
    nothing recorded, so the dice pick it after your yes

  wrongAbout: [rolled]
    nothing recorded, so the dice pick it after your yes

  tone: Comic   [inferred]
    from "It’s a silly session, play it for laughs"
    in   "It’s a silly session, play it for laughs."

  race: goblin   [my words]
    from "a goblin baker is furious"
    in   "The party bursts into a tiny bakery where a goblin baker is furious that someone keeps stealing his croissants."

  nameLetter: [rolled]
    nothing recorded, so the dice pick it after your yes

  nameSyllables: [rolled]
    nothing recorded, so the dice pick it after your yes

  familyLetter: [rolled]
    nothing recorded, so the dice pick it after your yes

  gender: Male   [inferred]
    from "a goblin baker is furious that someone keeps stealing his croissants"
    in   "The party bursts into a tiny bakery where a goblin baker is furious that someone keeps stealing his croissants."

  age: [rolled]
    nothing recorded, so the dice pick it after your yes

  look: [rolled]
    nothing recorded, so the dice pick it after your yes

Roll this character? Type yes to roll it. Anything else stops without rolling. [app] openai gpt-6.1-terra
[app] brief {"setting":"a tiny bakery","playersWant":null,"difficulty":"SomeWork","occupation":"baker","characterWants":"to afford something they have their eye on","obstacle":"ForAPrice","attitude":"furious","mannerism":"finds something to fiddle with","weakness":"is easily tempted by food or drink","willNotDiscuss":"someone they have a crush on","wrongAbout":"believes they are an excellent liar","tone":"Comic","race":"goblin","nameLetter":"S","nameSyllables":"2","familyLetter":"V","gender":"Male","age":"Old","look":"unique armour"}
[app] scene sent (153 chars)
[skill] <scratch>\new\NpcForge.Console\bin\Debug\net10.0\skills\namer\SKILL.md (1182 chars, 777095a4)
[loop] turn 1: 1 tool call(s), history 3, 475 in / 32 out
[tool] give_name {"syllables":["Snik","kit"],"family":"Vanillatooth"}
[tool]   Accepted: Snikkit Vanillatooth.
[loop] turn 2: 0 tool call(s), history 5, 529 in / 11 out
[app] name Snikkit Vanillatooth (S, 2, V)
[skill] <scratch>\new\NpcForge.Console\bin\Debug\net10.0\skills\npc-writer\SKILL.md + not-given/playersWant.md + tones/Comic.md (8987 chars, 74623749)
[loop] turn 1: 0 tool call(s), history 3, 2505 in / 1151 out
Keep this character? Type save, again (new dice, same scene) or leave.
[app] saved as 1 in <scratch>/bakery.json
```
