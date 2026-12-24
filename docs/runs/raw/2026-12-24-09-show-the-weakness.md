# "Show it" and "The job" on three characters, gpt-6.1-terra at temperature 1.6

A scratch test, not product: thinking off, temperature 1.6, one run. Captured in Git Bash with `2>&1 | tee`. Exit code 0, first attempt.
`<scratch>` stands for the run's temporary folder. Made at `3864915` with uncommitted edits to `npc-writer/SKILL.md` and
`npc-writer/not-given/playersWant.md`; the system messages below hold the edited text.
Tokens: the merchant 4,813 in / 824 out, the baker 5,594 in / 754 out, the innkeeper 4,963 in / 856 out; 15,370 in / 2,434 out in all.

## The console output

```text
[test] The merchant, 1.6, gpt-6.1-terra
[skill] <scratch>\job\bin\Debug\net10.0\skills\npc-writer\SKILL.md + tones/Serious.md (8347 chars, 1cdaff43)
[loop] turn 1: 1 tool call(s), history 3, 2383 in / 20 out
[tool] lookup_archetype {"occupation":"merchant"}
[tool]   A typical merchant is busy, watchful, and knows everyone's business.
[loop] turn 2: 0 tool call(s), history 5, 2430 in / 804 out
[test] The baker, 1.6, gpt-6.1-terra
[skill] <scratch>\job\bin\Debug\net10.0\skills\npc-writer\SKILL.md + not-given/playersWant.md + tones/Comic.md (10086 chars, 823553b7)
[loop] turn 1: 1 tool call(s), history 3, 2773 in / 21 out
[tool] lookup_archetype {"occupation":"baker"}
[tool]   A typical baker is busy, watchful, and knows everyone's business.
[loop] turn 2: 0 tool call(s), history 5, 2821 in / 733 out
[test] The innkeeper, 1.6, gpt-6.1-terra
[skill] <scratch>\job\bin\Debug\net10.0\skills\npc-writer\SKILL.md + tones/Heartfelt.md (8241 chars, f6037055)
[loop] turn 1: 1 tool call(s), history 3, 2457 in / 21 out
[tool] lookup_archetype {"occupation":"innkeeper"}
[tool]   A typical innkeeper is busy, watchful, and knows everyone's business.
[loop] turn 2: 0 tool call(s), history 5, 2506 in / 835 out
```

## The sheet file, whole

# The merchant: the system message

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
   Under "Weakness:", add "**Show it:**" and a sentence or two to read aloud: they are busy with their job
   when a small sign of it slips out, in their face, hands or voice. Presume nothing about what the
   players do or carry. Let them work out the weakness; never name it.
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
5. **The job** — only when the scene has them ask the players to do something; otherwise leave this part
   out. When they bring it up, then their pitch in two or three short sentences, with only what the scene
   says. Then a line for the Dungeon Master: what counts as done, and what the players get. If the scene
   names no reward, they ask what the players would want. Do not repeat the pitch in the other parts.
6. **How they seem, and what is underneath** — two lines, starting "**On the surface:**" and
   "**Underneath:**".
7. **What wins them over** — one sentence on whether they start Unwilling or Hesitant, then two
   entries. In the one where they give way, tell the Dungeon Master what they reveal, and let the line
   be only what it costs them or what they ask for in return.
8. **What shuts them down** — two entries. One is the players pressing them on `willNotDiscuss`.
9. **Lines for anywhere** — three spare lines, each playing a trait and labelled with its moment: an
   odd question, an awkward silence, ending the conversation.
10. **Afterwards** — a sentence for each: the players didn't get it, and they made an enemy.
11. **Checks and results** — what a success shows: something new the players can follow, from the
    brief or the scene only. Leave out DCs, and any check with nothing worth finding.
    - **Insight:** what they feel, and a sign that points towards why. Never the reason itself.
    - **Perception:** what is odd about the room or the people in it.
    - **Investigation:** what a closer look at the place proves.
    - A fourth only when the scene calls for it, such as Arcana for magic.

An **entry** is what the players do, in bold, then what the character does, then one line to say. Put
how to say it before the line, and only when it matters.

## Tone: Serious

Played straight, with real stakes. A reader should know it is serious from the passage read to the
table.

- **Read it to the table, and First meeting.** They work carefully and watchfully. Their first words
  are short and guarded, and they answer the question asked and offer nothing more.
- **Where they stand.** It is about consequences: what happens to them, or to someone else, if they
  get it wrong.
- **How they seem.** Controlled. Underneath is the pressure they are under and what they fear.
- **What wins them over, and what shuts them down.** Each one carries risk or cost. Pushing on a
  refusal has consequences for the players too.
- **Afterwards.** Each outcome has a cost that lasts.

Play a light trait as a real feature of a real person. Keep the dialogue plain and tense.

These lines belong to other characters. Learn from them, and write new ones:

- **Works:** "The Brass Cup sells beds and beer. It does not sell introductions." A flat no, and only
  this innkeeper could say it that way.
- **Works:** "If I tell you, what happens to me?" She is afraid and never says so, and the players
  have to answer her.
- **Falls flat:** "I watched her take a child in there, and then I came home and poured drinks." He
  sums up his own guilt, and people do not talk like that.

````

# The merchant: the first message

````text
Write this character. The brief is settled; do not change it.

This is the scene the GM described, in their own words. Where it and the brief disagree, the brief wins.

<scene>
My players want to buy some magical items from a local merchant who is a bit essentric. He refuses to sell them anything unless they can do something for him. The merchant wants them to hunt down a species of mountain rat that are as big as a lion... a few days west of town. If they can return with the dead rat... he will sell them as many magical items as they wish. at full price of course
</scene>

Their name is Tobias Volefoot.

{"setting":"the merchant\u0027s shop","playersWant":"buy some magical items","difficulty":"SomeWork","occupation":"merchant","characterWants":"hunt down a species of mountain rat","obstacle":"ForAPrice","attitude":"a bit essentric","mannerism":"fusses with their appearance","weakness":"is easily tempted by food or drink","willNotDiscuss":"how they lost a tooth","wrongAbout":"believes they are an excellent liar","tone":"Serious","race":"halfling","nameLetter":"T","nameSyllables":"3","familyLetter":"V","gender":"Male","age":"Teenager","look":"bad posture"}
````

# The merchant

## Tobias Volefoot

### Who they are

- **Comes across as:** a bit eccentric
- **Habit:** fusses with his appearance
- **Weakness:** is easily tempted by food or drink. **Show it:** As he counts out change, the smell of food draws his eyes from the coins. He loses his place and starts again.
- **Wrong about:** believes he is an excellent liar

### Read it to the table

> In the merchant’s shop, a teenage male halfling stands stooped over his work, straightening his collar before he handles the next item. He pauses to inspect the line of his sleeve, then looks at you and adjusts it again. “What are you looking to buy?”

### First meeting

- **Ask about his wares.** He identifies an item and states its full price, without offering further detail. “That one is for sale. Full price.”
- **Offer food or drink.** He accepts a modest refreshment and, distracted, lets them take a closer look at an item. “Thank you. You can see it from this side.”

### Where they stand

Tobias knows he sells magical items and will not sell any until the mountain rat is dead. If he gives way, the rat remains alive and he loses his only condition for a sale.

### The job

He brings it up when the players try to buy a magical item:

“A mountain rat lives a few days west of town. It’s as big as a lion. Bring it back dead, and you can buy as many magical items as you like, at full price.”

**For the DM:** The job is done when they return with the dead rat. The reward is access to as many magical items as they wish to buy, at full price.

### How they seem, and what is underneath

**On the surface:** He keeps his hands on his cuffs and his terms exact.

**Underneath:** He is under pressure to see the rat killed and fears it will remain alive if he yields.

### What wins them over

He starts **Unwilling**; no roll can change his mind until the players bring back the dead rat. Afterward, he is **Hesitant**, with Advantage for reasonable attempts to complete the purchase.

- **Bring back the dead rat.** He reveals that the players may now purchase any number of his magical items. “Full price for each one.”
- **Agree to his terms and prepare to leave.** He answers practical questions about the rat’s size and where it can be found. “A few days west. Remember how large it is.”

### What shuts them down

After either approach, attempts to persuade him have Disadvantage.

- **Press him about how he lost his tooth.** He closes his mouth, turns away, and offers no answer. “Leave that alone, or leave my shop.”
- **Push past his refusal to sell.** He withdraws the items from reach and asks them to leave if they continue. “No rat, no sale. Keep pressing and you’ll have to go.”

### Lines for anywhere

- **An odd question:** He smooths his collar. “Does a straight collar make a person look taller?”
- **An awkward silence:** He attempts a casual lie, though his eyes drop to the offered food. “I wasn’t looking at that.”
- **Ending the conversation:** He squares his shoulders, then settles back into his stoop. “You know my terms. Come back when they’re met.”

### Afterwards

**The players didn’t get it:** His magical items remain unavailable to them until they bring back the rat.

**They made an enemy:** Tobias refuses them even ordinary business and remembers them if they return with the rat.

### Checks and results

- **Insight:** His controlled manner tightens whenever a sale without the rat comes up; something about giving way troubles him deeply.

# The baker: the system message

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
   Under "Weakness:", add "**Show it:**" and a sentence or two to read aloud: they are busy with their job
   when a small sign of it slips out, in their face, hands or voice. Presume nothing about what the
   players do or carry. Let them work out the weakness; never name it.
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
5. **The job** — only when the scene has them ask the players to do something; otherwise leave this part
   out. When they bring it up, then their pitch in two or three short sentences, with only what the scene
   says. Then a line for the Dungeon Master: what counts as done, and what the players get. If the scene
   names no reward, they ask what the players would want. Do not repeat the pitch in the other parts.
6. **How they seem, and what is underneath** — two lines, starting "**On the surface:**" and
   "**Underneath:**".
7. **What wins them over** — one sentence on whether they start Unwilling or Hesitant, then two
   entries. In the one where they give way, tell the Dungeon Master what they reveal, and let the line
   be only what it costs them or what they ask for in return.
8. **What shuts them down** — two entries. One is the players pressing them on `willNotDiscuss`.
9. **Lines for anywhere** — three spare lines, each playing a trait and labelled with its moment: an
   odd question, an awkward silence, ending the conversation.
10. **Afterwards** — a sentence for each: the players didn't get it, and they made an enemy.
11. **Checks and results** — what a success shows: something new the players can follow, from the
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

- **The job.** The hook, if there is one. They bring it up while they work.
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

# The baker: the first message

````text
Write this character. The brief is settled; do not change it.

This is the scene the GM described, in their own words. Where it and the brief disagree, the brief wins.

<scene>
The party bursts into a tiny bakery where a goblin baker is furious that someone keeps stealing his croissants. It’s a silly session, play it for laughs.
</scene>

Their name is Snicket Vanillabite.

{"setting":"a tiny bakery","playersWant":null,"difficulty":"SomeWork","occupation":"baker","characterWants":"to afford something they have their eye on","obstacle":"ForAPrice","attitude":"furious","mannerism":"finds something to fiddle with","weakness":"feels compelled to correct people","willNotDiscuss":"someone they have a crush on","wrongAbout":"believes they are an excellent liar","tone":"Comic","race":"goblin","nameLetter":"S","nameSyllables":"2","familyLetter":"V","gender":"Male","age":"Old","look":"unique armour"}
````

# The baker

## Snicket Vanillabite

### Who they are

- **Comes across as:** furious
- **Habit:** finds something to fiddle with
- **Weakness:** feels compelled to correct people. **Show it:** He labels a tray, stops, and crosses out a word. “No. Those are *rolls*.”
- **Wrong about:** believes they are an excellent liar

### Read it to the table

> You burst into a tiny bakery, where an old goblin man in a distinctive suit of overlapping metal plates is arranging croissants. His fingers twist a scrap of paper as he counts the pastries, then he counts them again, louder. He glares at you. “Welcome! If you’ve come for a croissant, let’s be precise about how many.”

### First meeting

- **Ask to buy something.** He straightens the baked goods and names their prices. “Tell me what you want, and I’ll count it twice.”
- **Take time choosing.** He fiddles with the tray and watches impatiently. “No hurry. The croissants have only been vanishing all day.”

### Where they stand

He treats the strangers as customers, but wants help stopping whoever keeps stealing his croissants. He is also saving for something he has his eye on, and expects to be paid for extra consideration.

### The job

While serving them, he gestures at the croissant tray. “Someone keeps stealing these. Will you put a stop to it? What would you want in return?”

**Done:** The stealing stops. He offers what the players agree with him as payment.

### How they seem, and what is underneath

**On the surface:** A furious custodian of an extremely exact croissant count.  
**Underneath:** Each missing pastry means money lost; he cannot bear anyone getting the count wrong as well.

### What wins them over

He starts **Hesitant**.

- **Help him recount the stock.** He counts with them, pays close attention to their business, and offers a useful word of baker’s advice. “You may announce the total. Slowly.”
- **Pay one silver piece for extra attention.** He warms to them and shares any useful advice he can; he puts the silver toward the thing he wants to afford. “One silver for my undivided attention. Counting is extra.”

### What shuts them down

- **Press him about his crush.** He twists the paper into a tight cord; they lose any chance of extra advice for now. “I don’t know anyone by that name. I mean, no one has a name.”
- **Make a joke of the missing croissants.** He guards the tray and offers no special consideration. “They were stolen. You may laugh when they come back.”

### Lines for anywhere

- **An odd question:** “Was it actually a croissant? This distinction matters.”
- **An awkward silence:** “I haven’t been staring. I’ve been counting how long you’ve stood there.”
- **Ending the conversation:** “Take care. Take exactly what you paid for.”

### Afterwards

If they leave him as he was, he resumes counting and develops a grudge against the number before the missing ones.

If they make an enemy of him, he serves them coldly and counts their change one coin at a time.

### Checks and results

- **Insight:** His fury has a worried edge; his gaze keeps returning to the croissant tray.
- **Perception:** Some croissants are missing from the carefully arranged tray.

# The innkeeper: the system message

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
   Under "Weakness:", add "**Show it:**" and a sentence or two to read aloud: they are busy with their job
   when a small sign of it slips out, in their face, hands or voice. Presume nothing about what the
   players do or carry. Let them work out the weakness; never name it.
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
5. **The job** — only when the scene has them ask the players to do something; otherwise leave this part
   out. When they bring it up, then their pitch in two or three short sentences, with only what the scene
   says. Then a line for the Dungeon Master: what counts as done, and what the players get. If the scene
   names no reward, they ask what the players would want. Do not repeat the pitch in the other parts.
6. **How they seem, and what is underneath** — two lines, starting "**On the surface:**" and
   "**Underneath:**".
7. **What wins them over** — one sentence on whether they start Unwilling or Hesitant, then two
   entries. In the one where they give way, tell the Dungeon Master what they reveal, and let the line
   be only what it costs them or what they ask for in return.
8. **What shuts them down** — two entries. One is the players pressing them on `willNotDiscuss`.
9. **Lines for anywhere** — three spare lines, each playing a trait and labelled with its moment: an
   odd question, an awkward silence, ending the conversation.
10. **Afterwards** — a sentence for each: the players didn't get it, and they made an enemy.
11. **Checks and results** — what a success shows: something new the players can follow, from the
    brief or the scene only. Leave out DCs, and any check with nothing worth finding.
    - **Insight:** what they feel, and a sign that points towards why. Never the reason itself.
    - **Perception:** what is odd about the room or the people in it.
    - **Investigation:** what a closer look at the place proves.
    - A fourth only when the scene calls for it, such as Arcana for magic.

An **entry** is what the players do, in bold, then what the character does, then one line to say. Put
how to say it before the line, and only when it matters.

## Tone: Heartfelt

Written to be cared about. A reader should know it is heartfelt from the passage read to the table.

- **Read it to the table, and First meeting.** They work with care, welcome strangers warmly and look
  after them in small ways. Who or what they love stays for later.
- **Where they stand.** It comes from caring about something: a person, a place, a promise. Say what.
- **How they seem.** Kind on the surface. Underneath is the hurt or the hope the brief points to, said
  plainly and once.
- **What wins them over, and what shuts them down.** Honesty and being treated as a person win
  small things. Only keeping someone safe opens a secret. Cruelty, or carelessness with what they love,
  shuts them down. A refusal is kind, and does not move.
- **Afterwards.** Each outcome is one small thing they do, such as keeping a seat free.

Keep the dialogue warm and plain. They are honest, not dramatic, and never the butt of the joke.

- **Works:** a refusal in a few plain words, which ends by asking and not ordering.
- **Works:** saying honestly what they are asking the players for.
- **Falls flat:** "I opened my door to you. I won't open this one." It sounds written, not said.

````

# The innkeeper: the first message

````text
Write this character. The brief is settled; do not change it.

This is the scene the GM described, in their own words. Where it and the brief disagree, the brief wins.

<scene>
chat i am looking for a scene where my players are trying to find information about kids that have been gone missing lately. They walk into a busy inn where the mood is completely different from the rest of the town. Everybody here is drinking and having a good time. This inn is doing well. The innkeeper has a secret, he saw a hag luring a child into the woods, about a half a days ride from the village. The hag saw him too... She placed a spell on his inn to lure customers in and make them forget the troubles on them, and in return. He says nothing. If he does talk about her or the kids to anyone... the had said a curse will be placed on him and his family and his friends. So he doesnt want to talk about her unless there is no other choice. He was going out of business before the hag cast this spell on the inn.
</scene>

Their name is Skivik Vindle.

{"setting":"a busy inn","playersWant":"information about kids that have been gone missing lately","difficulty":"SomeWork","occupation":"innkeeper","characterWants":"doesnt want to talk about her","obstacle":"Wont","attitude":"trying hard to sound professional","mannerism":"finds something to fiddle with","weakness":"finds it hard to refuse a polite request","willNotDiscuss":"her or the kids","wrongAbout":"believes they are an excellent liar","tone":"Heartfelt","race":"goblin","nameLetter":"S","nameSyllables":"2","familyLetter":"V","gender":"Male","age":"Old","look":"unique armour"}
````

# The innkeeper

## Skivik Vindle

### Who they are

- **Comes across as:** trying hard to sound professional
- **Habit:** finds something to fiddle with
- **Weakness:** finds it hard to refuse a polite request  
  **Show it:** As he fills a cup, a patron politely asks him to carry it over. He glances at the waiting cups, then picks it up with a small, rueful smile.
- **Wrong about:** believes they are an excellent liar

### Read it to the table

> You step into a busy inn where people are drinking and laughing, as though the troubles outside have been left at the door. Behind the counter, an old male goblin wears a suit of armor patched together from mismatched metal plates. He sets a cup down carefully, then straightens it and welcomes you with a warm smile. “Good day to you. Come in and make yourselves comfortable.”

### First meeting

- **Ask for a drink or a room.** Skivik attends to the order and makes room at the counter. “I’ll see what I can find you. What would you like?”
- **Make conversation.** He fusses with a cup while trying to sound like a seasoned host. “Busy in here today, isn’t it? I hope you’re finding the place comfortable.”

### Where they stand

Skivik saw a hag lure a child into the woods, about half a day’s ride from the village. The hag saw him and cast a spell on his inn that draws customers and makes them forget their troubles. She warned that if he speaks about her or the children, she will curse him, his family and his friends. He fears for them all; before the spell, his inn was failing.

### How they seem, and what is underneath

**On the surface:** Kind and attentive, even while he struggles to sound professional.

**Underneath:** He is frightened for the people he loves.

### What wins them over

Skivik starts **Unwilling**; no roll changes his mind until the players offer a credible way to keep him, his family and his friends safe from the hag’s threatened curse. He is then **Hesitant**, with Advantage for an approach that builds on that protection.

- **Politely ask for a small kindness.** He finds it hard to refuse and offers a better place at the counter if one is available. “Of course. Would this spot do?”
- **Make a credible offer to keep everyone safe.** He reveals what he saw, where he saw it and the bargain he has been keeping. Quietly: “Please, make sure they’ll be safe before I tell you.”

### What shuts them down

Once he is Hesitant, an approach after either of these has Disadvantage.

- **Press him about the hag or the missing children.** He twists a cup in his hands and tries to sound certain, though his voice falters. “I don’t know anything about that. Could we talk about something else?”
- **Treat his loved ones’ safety as unimportant.** His smile fades, and he holds his ground. “I can’t put them in danger. Will you leave it there, please?”

### Lines for anywhere

- **An odd question:** “You don’t have to tell me, but has business been good elsewhere?”
- **An awkward silence:** He straightens the cup again. “I’m keeping things professional. Is there anything you need?”
- **Ending the conversation:** “Thank you for stopping by. Do take care on your way.”

### Afterwards

**They didn’t get it:** Skivik quietly keeps a place at the counter free for them.

**They made an enemy:** He puts their cups away and does not set them out again.

### Checks and results

- **Insight:** His smile tightens and his hands cling to the cup whenever the missing children come up; he is frightened.
- **Arcana:** The cheer filling the inn has a magical source: a spell is drawing in customers and making them forget their troubles.
