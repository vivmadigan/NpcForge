# The console output

````text
[test] The merchant, 1.6, gpt-6.1-terra
[skill] <scratch>\job\bin\Debug\net10.0\skills\npc-writer\SKILL.md + tones/Serious.md (8069 chars, 041a0a43)
[loop] turn 1: 1 tool call(s), history 3, 2313 in / 20 out
[tool] lookup_archetype {"occupation":"merchant"}
[tool]   A typical merchant is busy, watchful, and knows everyone's business.
[loop] turn 2: 0 tool call(s), history 5, 2360 in / 710 out
[test] The baker, 1.6, gpt-6.1-terra
[skill] <scratch>\job\bin\Debug\net10.0\skills\npc-writer\SKILL.md + not-given/playersWant.md + tones/Comic.md (9808 chars, 6d971920)
[loop] turn 1: 1 tool call(s), history 3, 2704 in / 21 out
[tool] lookup_archetype {"occupation":"baker"}
[tool]   A typical baker is busy, watchful, and knows everyone's business.
[loop] turn 2: 0 tool call(s), history 5, 2752 in / 738 out
[test] The innkeeper, 1.6, gpt-6.1-terra
[skill] <scratch>\job\bin\Debug\net10.0\skills\npc-writer\SKILL.md + tones/Heartfelt.md (7963 chars, ddb8a63b)
[loop] turn 1: 1 tool call(s), history 3, 2385 in / 21 out
[tool] lookup_archetype {"occupation":"innkeeper"}
[tool]   A typical innkeeper is busy, watchful, and knows everyone's business.
[loop] turn 2: 0 tool call(s), history 5, 2434 in / 748 out
````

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

- **Comes across as:** a bit essentric
- **Habit:** fusses with their appearance
- **Weakness:** is easily tempted by food or drink
- **Wrong about:** believes they are an excellent liar

### Read it to the table

> In the merchant’s shop, a teenage halfling stands stooped behind the counter. He straightens his collar, watching you carefully, then leans forward again. “What are you looking for?”

### First meeting

- **Ask about his wares:** He tells you which items he has and their full prices, without offering to make a sale. “That one costs full price.”
- **Offer him something to eat or drink:** He accepts and lets you set it on the counter while you look. “All right. Put it there.”

### Where they stand

Tobias knows you want magical items. He refuses to sell until he has the dead mountain rat: a living one is as big as a lion, and he is not prepared to go after it himself.

### The job

When the sale comes up, he offers a bargain:

“Bring me a dead mountain rat. They’re a few days west of town, and they’re as big as a lion. Bring one back, and I’ll sell you as many magical items as you wish, at full price.”

A dead mountain rat completes the bargain. Tobias will then sell the characters as many magical items as they wish, at full price.

### How they seem, and what is underneath

**On the surface:** Controlled and watchful, he smooths his clothes whenever the bargain is questioned.  
**Underneath:** He wants the rat but fears facing an animal that size himself.

### What wins them over

Tobias starts **Unwilling**; no roll will move him until the characters bring back a dead mountain rat. Once they do, he is **Hesitant**, and they can roll; fitting approaches have Advantage, while approaches that shut him down impose Disadvantage.

- **Return with the dead mountain rat:** He gives way and confirms that his magical items are for sale. “Full price, for every one.”
- **Offer him tempting food or drink after completing the bargain:** He pauses to eat or drink, giving them his attention but not a discount. “You’ve earned a sale, not a cheaper one.”

### What shuts them down

- **Press him about his missing tooth:** He turns away, tugging his collar straight. Further pressing puts the sale at risk. “Leave my tooth out of this.”
- **Demand a sale without the rat:** He draws his hands off the counter and ends the negotiation. “No rat, no sale.”

### Lines for anywhere

- **An odd question:** “How big is it? You can’t judge a thing from its name.”
- **An awkward silence:** “I’m quite good at lying. That wasn’t one.” He hastily smooths his hair.
- **Ending the conversation:** “If you’re leaving that food, I’ll finish it.”

### Afterwards

- **They didn’t get it:** Tobias keeps the magical items off-limits until they bring him the rat.
- **They made an enemy:** Tobias remembers the trouble and refuses them further dealings.

### Checks and results

- **Insight:** Tobias is afraid; his eyes linger on the door when the mountain rat is mentioned.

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

{"setting":"a tiny bakery","playersWant":null,"difficulty":"SomeWork","occupation":"baker","characterWants":"to afford something they have their eye on","obstacle":"ForAPrice","attitude":"furious","mannerism":"finds something to fiddle with","weakness":"is easily tempted by food or drink","willNotDiscuss":"someone they have a crush on","wrongAbout":"believes they are an excellent liar","tone":"Comic","race":"goblin","nameLetter":"S","nameSyllables":"2","familyLetter":"V","gender":"Male","age":"Old","look":"unique armour"}
````

# The baker

## Snicket Vanillabite

### Who they are

- **Comes across as:** furious
- **Habit:** finds something to fiddle with
- **Weakness:** is easily tempted by food or drink
- **Wrong about:** believes they are an excellent liar

### Read it to the table

> You burst into a tiny bakery, where an old male goblin in a one-of-a-kind suit of armor stands behind the counter. He angrily twists a croissant tray back and forth. “Welcome. Do you intend to buy anything, or shall I count these again?”

### First meeting

- **Ask to buy something.** He serves the players and counts their payment twice, glaring at the pastries between counts. “That’s the usual price. I haven’t charged you for the counting.”
- **Ask what he recommends.** He points out a croissant while turning the tongs over and over. “Those are excellent. I know exactly how many are left.”

### Where they stand

He treats the strangers as customers, but he wants someone to stop the croissant thefts. He also wants enough money to afford something he has his eye on, and considers every missing croissant a personal setback to that plan.

### The job

He brings it up while serving them: “Someone keeps stealing my croissants. Will you catch them? And what would you want for doing it?”

**Done:** The players stop the croissant thief. Snicket offers no set reward, but asks what they want.

### How they seem, and what is underneath

**On the surface:** He conducts the bakery like an furious investigation, interrogating trays as readily as customers.

**Underneath:** The losses matter to him; he is trying to save up, and each stolen pastry sets him back.

### What wins them over

He starts **Hesitant**; pay him extra for the bakery goods and he warms up, with Advantage on an appropriate roll afterward.

- **Pay a generous tip toward his savings.** He pockets it, gives them a better deal on their next purchase and shows his gratitude. “Finally, someone respects the financial strain of baking under siege.”
- **Offer him tempting food or drink.** He samples it, softens and offers an extra pastry with their order. “For you, one extra. For me, another taste?”

### What shuts them down

- **Press him about his crush.** He fiddles with his tongs and refuses to discuss them; further purchases are full price. “I have no crush. That was an exceptionally convincing lie.”
- **Make light of the thefts.** He sets the tray down hard and withdraws any friendly discount. “Count them yourself. Slowly. Perhaps then you’ll understand.”

### Lines for anywhere

- **An odd question:** “Are you asking as a customer, or as someone with an unusual interest in croissants?”
- **An awkward silence:** “I could stop turning these tongs. I simply choose not to.”
- **Ending the conversation:** “If you see anyone eating a croissant, notice whether they look guilty. Then notice whether I still have my croissants.”

### Afterwards

**Left as he was:** He returns to guarding the pastries and counting his savings, then counts the pastries once more out of spite.

**Made an enemy:** He refuses to serve the party and keeps a tally of their visits, just in case they try to stand near the croissants.

### Checks and results

- **Insight:** He is genuinely upset; his eyes keep darting to the croissant tray.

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

{"setting":"a busy inn","playersWant":"information about kids that have been gone missing lately","difficulty":"SomeWork","occupation":"innkeeper","characterWants":"doesnt want to talk about her","obstacle":"Wont","attitude":"trying hard to sound professional","mannerism":"finds something to fiddle with","weakness":"is easily tempted by food or drink","willNotDiscuss":"her or the kids","wrongAbout":"believes they are an excellent liar","tone":"Heartfelt","race":"goblin","nameLetter":"S","nameSyllables":"2","familyLetter":"V","gender":"Male","age":"Old","look":"unique armour"}
````

# The innkeeper

## Skivik Vindle

### Who they are

- **Comes across as:** Trying hard to sound professional
- **Habit:** Finds something to fiddle with
- **Weakness:** Is easily tempted by food or drink
- **Wrong about:** Believes he is an excellent liar

### Read it to the table

> The busy inn is full of people drinking and having a good time, so different from the troubled town outside. An old goblin man in a suit of mismatched armor carefully wipes a clear place for you at the bar, then fusses with a buckle on his sleeve. He looks up with a warm, practiced smile. “Welcome. What can I get you?”

### First meeting

- **Order food or drink:** Skivik brings it over with care and makes sure you have somewhere to sit. “There you are. Shall I bring you anything else?”
- **Offer him a taste:** He accepts a good bite or a sip before remembering himself. “That’s lovely. I should let you enjoy the rest.”

### Where they stand

Skivik saw a hag lure a child into the woods, half a day’s ride from the village. The hag saw him and promised to curse him, his family and his friends if he spoke about her or the children; he keeps quiet because he loves them.

The hag’s spell filled his failing inn with customers and made them forget their troubles. He dodges questions about the missing children and believes he does it convincingly.

### How they seem, and what is underneath

**On the surface:** He is kind and careful to make his guests comfortable.

**Underneath:** He is frightened for the people he loves.

### What wins them over

Skivik starts **Unwilling**; no roll can make him speak until the players give him reason to believe they can keep him, his family and his friends safe. After that, he is **Hesitant**, and they can roll with Advantage for an approach that wins him over.

- **Treat him honestly as a person:** He eases out of his professional manner and offers a small kindness, but does not discuss the hag or the children. “You can sit here a while. Would you like some water?”
- **Offer credible protection for him and those he loves:** He reveals what he witnessed, where, and what the hag threatened, as well as the spell on the inn. “Please keep them safe. That’s all I ask.”

### What shuts them down

A roll after one of these approaches has Disadvantage if Skivik has become Hesitant.

- **Press him about the hag or the children:** He grips his sleeve buckle and tries a careful smile that does not settle. “I’m sorry, I can’t talk about that. Could we leave it there, please?”
- **Threaten him or the people he loves:** He stops smiling and moves away, without relenting. “Please don’t threaten them. I can’t help you.”

### Lines for anywhere

- **An odd question:** “Is that how you usually eat that? It smells very good.”
- **An awkward silence:** “There we are,” he says, straightening the same buckle again. “More comfortable now.”
- **Ending the conversation:** “Thank you for stopping in. I hope everything was to your satisfaction.”

### Afterwards

- **They didn’t get it:** He quietly keeps a seat free for them.
- **They made an enemy:** He removes that seat from the table before they return.

### Checks and results

- **Insight:** He is frightened; his gaze catches on his guests whenever the missing children come up.
