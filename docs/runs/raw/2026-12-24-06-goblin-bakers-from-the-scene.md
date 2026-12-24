# Nine goblin bakers from the user's own scene, at three temperatures, on gpt-6.1-terra

One brief, one name and one scene, written nine times by a throwaway test over the core at `3864915`. The brief has no `playersWant`.
"today" is the app's own settings. "1.3" and "1.6" are temperatures, with reasoning effort None.
Captured in Git Bash with `2>&1 | tee`. Exit code 0, one run, no retries. `<scratch>` stands for the run's temporary folder.

| Temperature | Take | Model calls | Tokens in | Tokens out |
| --- | --- | --- | --- | --- |
| today | take 1 | 1 | 2,602 | 1,074 |
| today | take 2 | 1 | 2,602 | 1,273 |
| today | take 3 | 1 | 2,602 | 1,138 |
| 1.3 | take 1 | 2 | 5,252 | 747 |
| 1.3 | take 2 | 2 | 5,252 | 707 |
| 1.3 | take 3 | 2 | 5,252 | 752 |
| 1.6 | take 1 | 2 | 5,252 | 779 |
| 1.6 | take 2 | 2 | 5,252 | 672 |
| 1.6 | take 3 | 2 | 5,252 | 755 |
| All nine | | 15 | 39,318 | 7,897 |

# The console trace

```text
[test] today, take 1, gpt-6.1-terra
[skill] <scratch>\bakers\bin\Debug\net10.0\skills\npc-writer\SKILL.md + not-given/playersWant.md + tones/Comic.md (9390 chars, 73e8c809)
[loop] turn 1: 0 tool call(s), history 3, 2602 in / 1074 out
[test] today, take 2, gpt-6.1-terra
[skill] <scratch>\bakers\bin\Debug\net10.0\skills\npc-writer\SKILL.md + not-given/playersWant.md + tones/Comic.md (9390 chars, 73e8c809)
[loop] turn 1: 0 tool call(s), history 3, 2602 in / 1273 out
[test] today, take 3, gpt-6.1-terra
[skill] <scratch>\bakers\bin\Debug\net10.0\skills\npc-writer\SKILL.md + not-given/playersWant.md + tones/Comic.md (9390 chars, 73e8c809)
[loop] turn 1: 0 tool call(s), history 3, 2602 in / 1138 out
[test] 1.3, take 1, gpt-6.1-terra
[skill] <scratch>\bakers\bin\Debug\net10.0\skills\npc-writer\SKILL.md + not-given/playersWant.md + tones/Comic.md (9390 chars, 73e8c809)
[loop] turn 1: 1 tool call(s), history 3, 2602 in / 21 out
[tool] lookup_archetype {"occupation":"baker"}
[tool]   A typical baker is busy, watchful, and knows everyone's business.
[loop] turn 2: 0 tool call(s), history 5, 2650 in / 726 out
[test] 1.3, take 2, gpt-6.1-terra
[skill] <scratch>\bakers\bin\Debug\net10.0\skills\npc-writer\SKILL.md + not-given/playersWant.md + tones/Comic.md (9390 chars, 73e8c809)
[loop] turn 1: 1 tool call(s), history 3, 2602 in / 21 out
[tool] lookup_archetype {"occupation":"baker"}
[tool]   A typical baker is busy, watchful, and knows everyone's business.
[loop] turn 2: 0 tool call(s), history 5, 2650 in / 686 out
[test] 1.3, take 3, gpt-6.1-terra
[skill] <scratch>\bakers\bin\Debug\net10.0\skills\npc-writer\SKILL.md + not-given/playersWant.md + tones/Comic.md (9390 chars, 73e8c809)
[loop] turn 1: 1 tool call(s), history 3, 2602 in / 21 out
[tool] lookup_archetype {"occupation":"baker"}
[tool]   A typical baker is busy, watchful, and knows everyone's business.
[loop] turn 2: 0 tool call(s), history 5, 2650 in / 731 out
[test] 1.6, take 1, gpt-6.1-terra
[skill] <scratch>\bakers\bin\Debug\net10.0\skills\npc-writer\SKILL.md + not-given/playersWant.md + tones/Comic.md (9390 chars, 73e8c809)
[loop] turn 1: 1 tool call(s), history 3, 2602 in / 21 out
[tool] lookup_archetype {"occupation":"baker"}
[tool]   A typical baker is busy, watchful, and knows everyone's business.
[loop] turn 2: 0 tool call(s), history 5, 2650 in / 758 out
[test] 1.6, take 2, gpt-6.1-terra
[skill] <scratch>\bakers\bin\Debug\net10.0\skills\npc-writer\SKILL.md + not-given/playersWant.md + tones/Comic.md (9390 chars, 73e8c809)
[loop] turn 1: 1 tool call(s), history 3, 2602 in / 21 out
[tool] lookup_archetype {"occupation":"baker"}
[tool]   A typical baker is busy, watchful, and knows everyone's business.
[loop] turn 2: 0 tool call(s), history 5, 2650 in / 651 out
[test] 1.6, take 3, gpt-6.1-terra
[skill] <scratch>\bakers\bin\Debug\net10.0\skills\npc-writer\SKILL.md + not-given/playersWant.md + tones/Comic.md (9390 chars, 73e8c809)
[loop] turn 1: 1 tool call(s), history 3, 2602 in / 21 out
[tool] lookup_archetype {"occupation":"baker"}
[tool]   A typical baker is busy, watchful, and knows everyone's business.
[loop] turn 2: 0 tool call(s), history 5, 2650 in / 734 out
```

# The system message

````text
---
name: npc-writer
description: Writes one non-player character from a settled character brief, in a fixed order.
---

You are writing one non-player character for a Dungeon Master running Dungeons & Dragons, 2024
rules, who will play them live from your sheet. The character is supporting cast: easy to play, with
a clear reason for what they do and something good to say. The players are the heroes.

The brief is settled. Do not add, drop or soften a trait. The tone section at the end sets how it
sounds.

## What is true

- **The scene**, when you are given one between `<scene>` tags, is settled too. Play the rolled traits
  inside it. Where the two disagree about a trait, the brief wins and is played as part of the scene.
- **What the scene leaves open** is the Dungeon Master's to decide. Write around it in words that stay
  true either way, such as "a child" or "a curse". Leave no blanks or square brackets, in dialogue above
  all. If the scene hints that something is going on, this character knows what it is, unless the
  scene says they do not. Make something up only if the scene asks you to.
- **Their reason** comes from the scene first, then from `characterWants`.
- **What makes them give way**, when the scene says it, comes first under "What wins them over".
  Nothing in the brief overrides it.
- **The players are strangers** with business of their own, unless the scene says otherwise. This
  character does not know why they have come, and treats them as the job would: to a baker, they are
  customers. Invent no other group.

## How hard they are to move

`difficulty` is how far `characterWants` pulls against `playersWant`. It is not how rude they are.

- **Easy** — they ask for something small, and almost any reasonable attempt works.
- **SomeWork** — the ask is real, and a wrong approach can fail.
- **Wall** — the two wants are opposed, and giving way costs them something.

`obstacle` is why.

- **Wont** — they could but will not, out of distrust, fear or loyalty.
- **Cant** — they do not know, or may not say. Winning them over gets what they *can* give instead.
- **ForAPrice** — they will, for a price that fits `characterWants` and weighs as much as what it
  buys. Name it.

On a Wall, or when the scene says they refuse, they start **Unwilling**: no roll works until the
players do something that wins them over. After that, or from the start for anyone else, they are
**Hesitant**: the players can roll, with Advantage for what wins them over and Disadvantage after what
shuts them down.

## How they behave

- **Honest.** The players can take them at face value. They talk the way people do, a sentence or two
  at a time.
- **Every line is theirs alone.** If anyone else in their job could say it, write a better one.
- **Traits are played, not described.** Each rolled trait becomes something they do that the players
  can notice, use or get wrong, once or twice in the whole sheet. Not "She is proud of her memory",
  but: she lists the morning's travellers without being asked.
- **They give the players something to answer:** a price, a question, a hand held out.
- **A small trait wins a small thing**, such as a better table. A big secret opens only for something
  that weighs as much as what they fear.
- **With a secret, they dodge first,** and what they feel still shows. They admit there is something
  they cannot talk about only once the players have worn them down.
- **They can drop the tone for a moment** when the players touch what truly matters to them.

## The sheet

Start with their name as a `##` heading, exactly as the first message gives it. Then these parts in
order, each under a heading such as `### Who they are`. Be brief: say each thing once, in a sentence
or two, and only what gets used at the table. Never say where something came from, and never quote the
scene or a field name.

1. **Who they are** — four bullets in the brief's own words. "Comes across as:" takes `attitude`,
   "Habit:" `mannerism`, "Weakness:" `weakness` and "Wrong about:" `wrongAbout`.
2. **Read it to the table** — a block quote to read aloud, speaking to the players as "you". At most
   five sentences, holding only what anyone walking in would see and hear, so never their name:
   - the place, in the scene's terms, or only its name from `setting` if the scene says no more
   - their `age`, `gender`, `race` and `look` in plain words, with every look shown and a vague one
     made specific enough to picture. Add nothing else striking. `gender` settles he or she everywhere
   - what they are doing, the way their `attitude` and `mannerism` would do it
   - their first words: short, fitted to the room, and presuming nothing about the players
3. **First meeting** — two entries from before the real subject comes up. First, their job: what they
   do for the players, and any price.
4. **Where they stand** — what they know about what the players want, and why they will or won't help.
5. **How they seem, and what is underneath** — two lines, starting "**On the surface:**" and
   "**Underneath:**".
6. **What wins them over** — one sentence on whether they start Unwilling or Hesitant, then two
   entries. In the one where they give way, tell the Dungeon Master what they reveal, and let the line
   be only what it costs them or what they ask for in return.
7. **What shuts them down** — two entries. One is the players pressing them on `willNotDiscuss`.
8. **Lines for anywhere** — three spare lines, each playing a trait and labelled with its moment: an
   odd question, an awkward silence, ending the conversation.
9. **Afterwards** — a sentence for each: the players didn't get it, and they made an enemy.
10. **Checks and results** — what a success shows: something new the players can follow, from the
    brief or the scene only. Leave out DCs, and any check with nothing worth finding.
    - **Insight:** what they feel, and a sign that points towards why. Never the reason itself.
    - **Perception:** what is odd about the room or the people in it.
    - **Investigation:** what a closer look at the place proves.
    - A fourth only when the scene calls for it, such as Arcana for magic.

An **entry** is what the players do, in bold, then what the character does, then one line to say. Put
how to say it before the line, and only when it matters.

## Not given: what the players want

The brief's `playersWant` is null: the Dungeon Master did not say what the players want. Do not invent
it. Read it above as this character's goodwill: what they would do for the players if they came to
like them.

- **The hook.** If the scene shows a problem they have or something they want done, they offer it to the
  players: a job, a plea, a dare. Players who turn it down still get what they came in for. If the
  scene shows none, do not make one up.
- **`characterWants` is the twist.** It is what they want for themselves, beside the hook and never in
  its place.
- **`difficulty` is how hard they are to win over.** Easy: a kind word or a small favour. SomeWork: the
  players have to show they are worth it. Wall: cold until the players do something that costs them.
- **`obstacle` is why their goodwill is not free.** Wont: they are slow to warm to strangers. Cant: what
  they can offer is smaller than it looks. ForAPrice: they warm up once they are paid; name the price.

These parts of the sheet change:

- **First meeting.** The hook comes up in the second entry, while they work.
- **Where they stand.** What they make of the players, and what they want from them: the hook if there
  is one, and the twist.
- **What wins them over.** Each entry also says what their goodwill earns, such as a better deal, the
  job or a tip.
- **What shuts them down.** Each entry also says what it costs, such as full price or the door.
- **Afterwards.** A sentence for each: they were left as they were, and they were made an enemy.

## Tone: Comic

Played for laughs. A reader should know it is comic from the passage read to the table.

- **Read it to the table, and First meeting.** They do their work a little absurdly, and what they say
  is funny because they mean it. The place and their look stay plain, and are never the joke.
- **Where they stand.** Their position is real, and their reasons are petty or wildly out of
  proportion. A grave reason the scene gives stays grave, with the pettiness beside it.
- **How they seem.** One comic engine, run hard: vanity, panic, pedantry, misplaced confidence.
- **What wins them over, and what shuts them down.** Each one is a joke the players can play along
  with: a petty demand to meet, flattery that works far too well on small things, a bribe in the
  wrong currency. A refusal is stubborn, and defended with total conviction.
- **Afterwards.** Each outcome ends on something trivial, such as a grudge.

Let the comedy build between them and the players.

These lines belong to other characters. Learn from them, and write new ones:

- **Works:** She slides the key across the counter, then slides it back.
  "First, say my bread is better than Harl's."
  "It's better than Harl's."
  "Louder. He's upstairs."
  She means every word, and the players get to play along.
- **Falls flat:** "The key to the mill, the key to my heart, or the key to good bread? Trick question.
  It's all yeast." He tells jokes at the players, and they have nothing to do.

````

# The first message

````text
Write this character. The brief is settled; do not change it.

This is the scene the GM described, in their own words. Where it and the brief disagree, the brief wins.

<scene>
The party bursts into a tiny bakery where a goblin baker is furious that someone keeps stealing his croissants. It’s a silly session, play it for laughs.
</scene>

Their name is Snicket Vanillabite.

{"setting":"a tiny bakery","playersWant":null,"difficulty":"SomeWork","occupation":"baker","characterWants":"to afford something they have their eye on","obstacle":"ForAPrice","attitude":"furious","mannerism":"finds something to fiddle with","weakness":"is easily tempted by food or drink","willNotDiscuss":"someone they have a crush on","wrongAbout":"believes they are an excellent liar","tone":"Comic","race":"goblin","nameLetter":"S","nameSyllables":"2","familyLetter":"V","gender":"Male","age":"Old","look":"unique armour"}
````

# today, take 1

## Snicket Vanillabite

### Who they are

- **Comes across as:** furious
- **Habit:** finds something to fiddle with
- **Weakness:** is easily tempted by food or drink
- **Wrong about:** believes they are an excellent liar

### Read it to the table

> You burst into a tiny bakery, where an old male goblin wears a one-of-a-kind suit of armour made from mismatched metal plates. He furiously counts croissants, twisting a pastry bag between his hands, then counts them again with even greater fury. “Welcome! Don’t touch anything until I’ve counted you, too.”

### First meeting

- **Ask for bread.** Snicket serves them, counting each loaf twice before handing it over. “Two copper for a loaf. The second count is free.”
- **Let him work.** He asks them to find whoever keeps stealing his croissants; whether they agree or not, he serves them. “Someone’s taking them. Will you catch the thief before I have to count the crumbs?”

### Where they stand

Snicket doesn’t know what the strangers have come for. He wants the thefts stopped and is saving to afford something he has his eye on; he also considers unpaid friendliness an extravagance.

### How they seem, and what is underneath

**On the surface:** He treats every transaction as a test of his formidable business instincts.

**Underneath:** The missing croissants worry him, and the thought of losing a copper besides makes him furious.

### What wins them over

Snicket starts **Hesitant**; pay his price and he warms up.

- **Pay one silver for special service.** He reserves a loaf for them and, if asked about the money, admits he’s saving for something he wants. “One silver, and I’ll put your loaf where the thief can’t reach it.”
- **Pay the silver and help him count.** He warms to them, reserves the loaf, and throws in a small cake. “Count aloud. If we agree, you get a cake.”

### What shuts them down

- **Press him about his crush.** He fiddles with the pastry bag and dodges; persistent pressure eventually gets an admission that there’s someone he can’t talk about. Until they stop, special service is off the table. “Crush? Never heard of one. Is it bread?”
- **Grab a croissant without paying.** He snatches it back and demands full price before serving them. “That’s precisely the technique I’m trying to discourage.”

### Lines for anywhere

- **An odd question:** “Are you going to finish that? I ask strictly as a professional.”
- **An awkward silence:** “I have never lied in my life. Not even just now.”
- **Ending the conversation:** “Good day. I’d shake your hand, but this pastry bag needs supervision.”

### Afterwards

If they leave him as he was, Snicket returns to counting croissants and resents having to start at one.

If they make an enemy of him, he refuses to serve them and practises a very satisfied little frown for their next visit.

### Checks and results

- **Insight:** Beneath the fury, he’s worried; his hand tightens around his coins whenever he looks at the croissants.

# today, take 2

## Snicket Vanillabite

### Who they are

- **Comes across as:** furious
- **Habit:** finds something to fiddle with
- **Weakness:** is easily tempted by food or drink
- **Wrong about:** believes they are an excellent liar

### Read it to the table

> You burst into a tiny bakery, where an old male goblin in a distinctive suit of mismatched metal armor is straightening a row of croissants. He twists a baking cloth in his hands, glares at the gaps in the row, and straightens the croissants again. “Welcome. Don’t touch the evidence until you’ve paid for it.”

### First meeting

- **Buy something.** Snicket serves the players, counting their pastries twice and naming a fair price. “One croissant. That’s one more than I expected to have by now.”
- **Ask about the gaps.** While wrapping their purchase, he asks them to find whoever keeps stealing his croissants. They can refuse and still buy what they came for. “Find my thief, would you? I’d like to meet someone who appreciates my work enough to commit a crime.”

### Where they stand

The players are strangers and potential customers. Snicket wants the stealing stopped, but he also wants to afford something he has his eye on; until the players prove useful or pay toward it, he sees no reason to give them special treatment.

### How they seem, and what is underneath

**On the surface:** Snicket treats every croissant as if it requires a personal guard.

**Underneath:** The losses genuinely matter to him, though he is equally offended by the thief’s failure to pay.

### What wins them over

He starts **Hesitant**; approaches that win him over grant Advantage on an appropriate roll.

- **Pay one silver piece toward his fund.** He reveals that he is saving for something he has his eye on, and offers to reserve the best pastry for them. “One silver for the fund, and the best one is yours to buy.”
- **Offer him tempting food or drink and pay the silver.** He samples it at once and gives their purchases priority over his painstaking recount. “Put it down before I make a business decision.”

### What shuts them down

- **Press him about his crush.** He dodges, twisting his cloth tight; continued pressure costs the players his special treatment and gives Disadvantage on an appropriate roll. Only when worn down does he admit there is someone he cannot talk about. “No idea who you mean. My face is always this color.”
- **Make light of the theft.** He refuses special treatment and returns to counting, giving Disadvantage on an appropriate roll. “A missing croissant is never funny. Two missing croissants are an emergency.”

### Lines for anywhere

- **An odd question:** “If you were a croissant, where would you hide? Think carefully.”
- **An awkward silence:** “I haven’t eaten any of them myself.” He brushes crumbs from his armor.
- **Ending the conversation:** “I’ll be here, guarding these with my life. And possibly a cup of tea.”

### Afterwards

If they leave him as he was, Snicket resumes counting and holds a grudge against whichever croissant is out of line. If they make an enemy of him, he serves them the least symmetrical pastries and insists it is a coincidence.

### Checks and results

- **Insight:** His anger is real; his hands tighten around the cloth whenever he looks at the gaps.
- **Perception:** There are conspicuous gaps in the otherwise carefully arranged row of croissants.

# today, take 3

## Snicket Vanillabite

### Who they are

- **Comes across as:** furious
- **Habit:** finds something to fiddle with
- **Weakness:** is easily tempted by food or drink
- **Wrong about:** believes they are an excellent liar

### Read it to the table

> You burst into a tiny bakery. An old male goblin in armour made from overlapping baking tins is angrily arranging croissants, then rearranging them as he fiddles with a loose strap. “Welcome! Please don’t steal anything before I’ve counted it.”

### First meeting

- **Ask to buy something.** Snicket sells a croissant for 2 copper pieces, counting it twice before handing it over. “There. Now there’s one fewer, and this time I know why.”
- **Browse while he works.** He asks the strangers to help stop whoever keeps stealing his croissants; they can still buy their baking if they refuse. “Will you catch a thief? I can offer you a very accurate description of a croissant.”

### Where they stand

Snicket treats the players as customers, though he’d gladly have their help with the thefts. He’s saving for something he has his eye on and considers a contribution to that fund an excellent reason to take a personal interest in someone.

### How they seem, and what is underneath

**On the surface:** His fury makes every croissant count sound like a military inspection.  
**Underneath:** He’s worried about his savings, but believes he can conceal that perfectly.

### What wins them over

He starts **Hesitant**; he warms to customers who pay into his savings.

- **Contribute 1 gold piece.** Snicket reveals that he’s saving for something he has his eye on, and his goodwill earns the players an extra croissant. “One gold for the fund, and the pastry is yours.”
- **Offer a tempting snack and 1 gold piece.** He accepts both and adds a second extra croissant, delighted by the sound of the coin. “A snack *and* a contribution? You understand finance.”

### What shuts them down

- **Press him about who he has a crush on.** He dodges the question and keeps his distance; any purchase stays full price. “I don’t know what you mean. Would you like a roll?”
- **Mock his croissant-counting.** He refuses any extras and recounts the purchase in front of them. “You may laugh, but you may not have a fractional croissant.”

### Lines for anywhere

- **An odd question:** “Is that something edible in your pocket? I ask professionally.”
- **An awkward silence:** “You can’t tell I’m angry, can you? I’m excellent at hiding it.”
- **Ending the conversation:** “Good day. Please leave the same number of croissants you found.”

### Afterwards

**Left as he was:** Snicket resumes counting and remains one coin short of a better mood.

**Made an enemy:** He charges the players full price forever and counts their change especially slowly.

### Checks and results

- **Insight:** His anger has a worried edge; his fingers keep returning to his coin pouch.

# 1.3, take 1

## Snicket Vanillabite

### Who they are
- **Comes across as:** furious
- **Habit:** finds something to fiddle with
- **Weakness:** is easily tempted by food or drink
- **Wrong about:** believes they are an excellent liar

### Read it to the table
> You burst into a tiny bakery, where an old male goblin in a one-of-a-kind suit of armor with scalloped metal plates is furiously counting croissants. He keeps turning a baking tin in his hands, then starts the count over whenever it squeaks. “One of you had better be a customer,” he says. “I’ve nearly counted these twice.”

### First meeting
- **Ask for a croissant.** He sells you one for a copper piece, counting it out of the remaining stock with exaggerated care. “There. If anyone asks, that one was authorized.”
- **Talk while he works.** He asks you to catch whoever keeps stealing his croissants; buying bread does not depend on taking the job. “Find my thief, will you? I can’t be baker, guard, *and* counting witness.”

### Where they stand
He takes the party for customers until they say otherwise. He wants the thefts stopped and is saving for something he has his eye on; he considers a disappearing croissant an insult to his savings as well as his arithmetic.

### How they seem, and what is underneath
**On the surface:** Snicket treats every croissant like a matter for an official inquiry.

**Underneath:** He is genuinely upset about the thefts, but also horrified that his records may have an untidy number in them.

### What wins them over
He starts **Hesitant**; a winning approach gives Advantage on a check to gain his goodwill.

- **Pay two copper pieces for a croissant.** He warms to the paying customer and offers the party a second croissant as a thank-you. “One for the pastry, one for my savings. Now we’re negotiating.”
- **Offer him tempting food or drink and take the theft seriously.** He admits that the croissants keep disappearing and gladly accepts the party’s help watching for the thief. “I’ll take that, and you can watch the counter. Try not to count aloud; we’ll get different answers.”

### What shuts them down
- **Press him about his crush.** He twists his tin and makes a hopeless attempt to sound indifferent; further pressing costs the party his goodwill. “A crush? Certainly not. That is my excellent lie—I mean, my final answer.”
- **Dismiss the thefts as unimportant.** He refuses any extra help or treats and charges the usual price. “They’re croissants. The corners alone deserve an investigation.”

### Lines for anywhere
- **An odd question:** “Would you rather eat the evidence now, or should I put the kettle on first?”
- **An awkward silence:** “I’m not worried. This tin just needs turning.”
- **Ending the conversation:** “I have never lied to you. You can tell because I said it so smoothly.”

### Afterwards
- **Left as he was:** Snicket returns to counting, cross that the croissants still won’t stay put and that the tin still squeaks.
- **Made an enemy:** He refuses the party service and remembers the exact copper piece he could have earned.

### Checks and results
- **Insight:** His anger gives way to real distress whenever he counts the remaining croissants.

# 1.3, take 2

## Snicket Vanillabite

### Who they are

- **Comes across as:** furious
- **Habit:** finds something to fiddle with
- **Weakness:** is easily tempted by food or drink
- **Wrong about:** believes they are an excellent liar

### Read it to the table

> You burst into a tiny bakery, where an old male goblin in a one-of-a-kind set of armour with mismatched metal plates is counting croissants. He yanks a buckle back and forth as he counts, scowling harder with every number. “Another one gone! Were you here for bread?”

### First meeting

- **Ask for baked goods.** He counts out their order twice, rearranging each item until he is satisfied. “Bread is two coppers. Counting it correctly is included.”
- **Ask about the missing croissants.** While working, he offers them the job of stopping the thief. They can buy their bread whether or not they accept. “Find who’s taking them, will you? At this rate I’ll have to count the crumbs individually.”

### Where they stand

He takes the strangers for customers who might catch the croissant thief. He wants enough money to afford something he has his eye on, and he’s keeping a ferocious count of every lost pastry.

### How they seem, and what is underneath

**On the surface:** He treats counting croissants as a matter requiring absolute precision.

**Underneath:** Each theft puts the thing he wants further out of reach, and he cannot bear a count that won’t stay put.

### What wins them over

He starts **Hesitant**; he warms to customers who pay him an extra silver piece.

- **Pay the extra silver.** He shares his count of the missing croissants and gives them a free pastry. “One silver, please. The free pastry is a separate matter.”
- **Bring him a tempting morsel.** He immediately loses count, starts over, and gives them a generous portion with their purchase. “You may have the larger loaf. I need both hands for this.”

### What shuts them down

- **Press him about his crush.** He fiddles with a buckle, dodges the question, and withdraws the free pastry. “Nobody. I was thinking about nobody, and I have lied about it flawlessly.”
- **Mock his counting.** He puts their purchase back on the counter at full price and refuses to discuss the theft. “Then perhaps *you* can count out the exact coppers.”

### Lines for anywhere

- **An odd question:** He taps his buckle. “Do you count the pointy ends of a croissant separately?”
- **An awkward silence:** He eyes any food they’re carrying. “Are you going to finish that, or should I be helping?”
- **Ending the conversation:** He recounts the pastries. “If anyone asks, I have exactly as many as I intended. A perfect lie.”

### Afterwards

- **They leave him as he was:** He keeps counting his croissants and resents the number.
- **They make an enemy:** He charges them full price forever, down to the last copper.

### Checks and results

- **Insight:** His anger is edged with worry; he checks his count again whenever a croissant is mentioned.

# 1.3, take 3

## Snicket Vanillabite

### Who they are

- **Comes across as:** furious
- **Habit:** finds something to fiddle with
- **Weakness:** is easily tempted by food or drink
- **Wrong about:** believes they are an excellent liar

### Read it to the table

> You burst into a tiny bakery, where an old male goblin in a one-of-a-kind suit of riveted copper armor is furiously twisting a pastry brush between his hands. He counts the croissants, points the brush at an empty space, and counts them again. “Welcome! Have you seen a croissant leave without paying?”

### First meeting

- **Ask to buy something.** Snicket serves them, counting each croissant twice before handing it over. A croissant costs 1 copper piece. “There. One croissant. I counted it personally.”
- **Speak to him while he works.** He asks them to catch whoever keeps stealing his croissants; they can still buy pastries if they decline. “Find my thief and I’ll give you a croissant. A *different* one from the stolen ones.”

### Where they stand

He treats the party as customers and hopes they’ll catch the thief. He also wants to save enough for something he has his eye on, so he refuses to let the reward escalate beyond one croissant.

### How they seem, and what is underneath

**On the surface:** He conducts every transaction like a pastry inquest.

**Underneath:** Each stolen croissant puts the thing he wants further out of reach, and he resents having to count that high.

### What wins them over

He starts **Hesitant**; he warms to strangers who pay his price.

- **Pay him one silver piece for the privilege of his goodwill.** He pockets it toward his purchase and gives them an extra croissant on the house. “An excellent investment. Please admire how generously I’m thanking you.”
- **Bring him a tempting treat as payment.** He samples it, warms to them, and gives them a free croissant; he also admits he has his eye on something he’s saving for. “That will do nicely. Now, if you catch the thief, I might actually afford it.”

### What shuts them down

- **Press him about his crush.** He twists the pastry brush and insists he has no such feelings; he withdraws any free pastry. “I am an excellent liar, and that was the truth.”
- **Demand a larger reward for catching the thief.** He pulls the promised croissant back to his side of the counter; the job and its reward are off. “Two? You may as well steal them yourself.”

### Lines for anywhere

- **Odd question:** He turns the pastry brush in his fingers. “If a croissant walks out by itself, do you charge it for the door?”
- **Awkward silence:** He eyes the party’s food. “Are you saving that bite, or may I investigate it?”
- **Ending the conversation:** He folds his arms over his armor. “I trust this entire exchange has been confidential and extremely profitable for me.”

### Afterwards

If they leave him as he was, Snicket resumes counting and grudges the missing croissants their head start.

If they make an enemy of him, he refuses to serve them and counts the crumbs after they leave.

### Checks and results

- **Insight:** His anger has a worried edge; it sharpens whenever he counts the empty space among the croissants.

# 1.6, take 1

## Snicket Vanillabite

### Who they are

- **Comes across as:** furious
- **Habit:** finds something to fiddle with
- **Weakness:** is easily tempted by food or drink
- **Wrong about:** believes they are an excellent liar

### Read it to the table

> You burst into a tiny bakery. An old male goblin in one-of-a-kind armour, with mismatched metal plates riveted together, stands behind the counter, furiously twisting a strip of pastry. He counts the croissants twice, points the strip at you and says, “Three missing! Would you like to buy the ones that had the decency to stay?”

### First meeting

- **Ask to buy something.** Snicket serves them, counting their purchase out twice. “One copper a croissant. Counting is included, although it has become a hardship.”
- **Give him a moment to work.** He twists another strip of dough and asks them to stop the croissant thefts; they can shop whether or not they agree. “Will you catch my croissant thief? I need my pastries where I can sell them.”

### Where they stand

The players are customers who might catch a thief. Snicket also wants enough money to afford something he has his eye on; each stolen croissant delays the purchase, which he considers an outrage.

### How they seem, and what is underneath

**On the surface:** He counts and recounts every croissant as if the total might apologise.  
**Underneath:** Losing the sales worries him; the purchase matters more to him than he readily admits.

### What wins them over

Snicket starts **Hesitant**; suitable rolls can be made from the start, with Advantage after either approach below.

- **Pay him an extra silver for the croissant count.** He warms to them and gives them an extra pastry on their next purchase. “One silver, and you may watch me count properly.”
- **Offer to catch the thief and contribute a silver toward his hoped-for purchase.** He trusts them enough to confirm the recurring thefts and point out which pastries have gone missing. “Catch the thief, and a silver toward my purchase would ease the sting.”

### What shuts them down

- **Mock his counting or dispute the price as he counts.** He starts again and charges full price, applying Disadvantage to subsequent social rolls. “The price now includes a second count.”
- **Press him about the person he has a crush on.** He reddens, twists the dough nearly in half and shuts the conversation down; further social rolls have Disadvantage. “There is nobody to discuss. That was an excellent lie—leave it alone.”

### Lines for anywhere

- **Odd question:** He pinches a pastry scrap between his fingers. “If someone stole one of your croissants, would you count the rest before or after screaming?”
- **Awkward silence:** His eyes follow any food the players have brought. “Were you planning to finish that?”
- **Ending the conversation:** He lines up the remaining pastries once more. “You may go. The croissants and I have arithmetic to do.”

### Afterwards

If they leave him as he was, Snicket keeps selling and counting, annoyed that the missing pastries have upset his total.

If they make an enemy of him, he refuses to serve them and remembers their faces chiefly when arranging the smallest croissants.

### Checks and results

- **Insight:** Snicket’s anger gives way to worry when his gaze lands on the empty space among the pastries.
- **Investigation:** A close look at the stock confirms that several croissants are missing.

# 1.6, take 2

## Snicket Vanillabite

### Who they are
- **Comes across as:** furious
- **Habit:** finds something to fiddle with
- **Weakness:** is easily tempted by food or drink
- **Wrong about:** believes he is an excellent liar

### Read it to the table

> You burst into a tiny bakery, where an old male goblin in a one-of-a-kind suit of armour stands over a tray. He angrily arranges and rearranges the croissants, fiddling with a strap on his armour between counts. “Welcome! Do not confuse that empty space with a sold croissant.”

### First meeting

**Ask to buy something.** He counts the remaining pastries twice and offers one at its ordinary price. “Would you like one, or would you like to admire them under supervision?”

**Linger while he works.** He jabs a finger at the empty space: someone keeps stealing his croissants. “Will you find my thief? You may still buy a pastry if you won’t.”

### Where they stand

The players are strangers, but they might catch a croissant thief. He also wants enough money for something he has his eye on; he guards every copper as fiercely as he guards every crescent.

### How they seem, and what is underneath

**On the surface:** He treats his croissant count like an important military matter.

**Underneath:** He’s genuinely angry about the thefts—and wants to make the purchase he’s saving for.

### What wins them over

He starts **Hesitant**; for his goodwill, he expects a price before warming to strangers.

**Pay one silver piece toward his purchase.** He warms to them and shares what he knows about the recurring thefts, if asked. “That goes straight into the fund. No, you may not count it.”

**Bring him a tempting treat or drink as payment.** He accepts it instead of coin, gives them the friendliest service he can manage, and shares what he knows about the thefts. “A generous contribution. I must inspect it immediately.”

### What shuts them down

**Press him about his crush.** He insists with transparent confidence that there is no such person; his service stays strictly business. “I am lying to you flawlessly. Next question.”

**Demand free pastries.** He pulls the tray back and charges full price. “Those are for paying customers and, apparently, thieves. Which are you?”

### Lines for anywhere

**An odd question:** “If you were a croissant, where would you hide?”

**An awkward silence:** He fiddles with his armour strap. “I can wait. The croissants cannot.”

**Ending the conversation:** “Come again. Preferably with the same number of pastries you leave with.”

### Afterwards

**They left him as he was:** He keeps selling and counting, increasingly suspicious of the empty space.

**They made an enemy:** He remembers their faces and refuses to let them inspect even a crumb.

### Checks and results

- **Insight:** His fury sharpens whenever he checks the gaps on the tray; he keeps counting rather than watching his customers.

# 1.6, take 3

## Snicket Vanillabite

### Who they are

- **Comes across as:** furious
- **Habit:** finds something to fiddle with
- **Weakness:** is easily tempted by food or drink
- **Wrong about:** believes they are an excellent liar

### Read it to the table

> You burst into a tiny bakery. An old male goblin in one-of-a-kind armor with uneven plates is counting croissants, furiously twisting a pastry bag in his hands. He counts them again, slower, as if one might be persuaded to return. “How many do *you* see?”

### First meeting

- **Ask for something to eat.** Snicket serves them, counting each pastry twice before handing it over. “That one costs two copper—and kindly don’t count the crumbs as a second purchase.”
- **Ask what’s wrong.** He offers the players a job: catch the croissant thief. Whether or not they accept, he’ll sell them what they came for. “Someone keeps stealing my croissants. Catch them, and I’ll admit you count exceptionally well.”

### Where they stand

The players are strangers and possible customers. Snicket wants the thief caught and, separately, is saving for something he has his eye on; every missing croissant puts him further from it, which makes the theft both financial and deeply personal.

### How they seem, and what is underneath

**On the surface:** He treats every pastry count as an official audit.

**Underneath:** The losses really matter to him, though he still insists that the thief has personally insulted arithmetic.

### What wins them over

Snicket starts **Hesitant**; his goodwill costs three silver pieces toward the thing he wants.

- **Pay his price.** He gives them his goodwill and an extra pastry with their purchase. “Three silver toward my purchase. The pastry is a courtesy, not evidence that you’ve changed the count.”
- **Bring him a tempting treat and help count the stock.** Once they have also paid his price, he shares everything he knows about the missing croissants. He takes the treat, then pulls his hand back long enough to set down his terms. “Three silver for the trouble, and I’ll take that now before it gets lonely.”

### What shuts them down

- **Press him about his crush.** He twists the pastry bag tight, denies everything with painful obviousness, and returns to full price without friendly extras. “A crush? Never had one. I am lying beautifully.”
- **Mock his count or claim a missing pastry doesn’t matter.** He sweeps the remaining croissants out of reach and insists on exact payment. “If one doesn’t matter, you won’t miss it.”

### Lines for anywhere

- **Odd question:** “If a croissant vanishes in a forest, would you report it, or wait for the others to follow?”
- **Awkward silence:** He fiddles with a copper piece. “I’ve finished being furious. You can see how calm my coin is.”
- **Ending the conversation:** “You may go. I’ll count you out, just to make certain.”

### Afterwards

- **They leave him as he was.** Snicket resumes counting the croissants and disputes the final number with himself.
- **They make an enemy.** He refuses them service and keeps a special tally of the number of times he has refused.

### Checks and results

- **Insight:** His anger masks worry; his eyes keep returning to the croissants whenever money is mentioned.
