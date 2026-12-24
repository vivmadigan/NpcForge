# Merchant from the user's scene, 2026-12-24

A throwaway test at commit 3864915, on gpt-6.1-terra. One roll, written twice: "today" is the app's
normal settings, and "1.6" is temperature 1.6 with thinking off. Same brief, scene and name.

# Console output

````text
[app] dice: random
[skill] <scratch>\merchant\bin\Debug\net10.0\skills\scene-interviewer\SKILL.md (5888 chars, 777e1db2)
[loop] turn 1: 6 tool call(s), history 3, 1708 in / 520 out
[tool] record_answer {"field":"playersWant","value":"buy some magical items","quote":"My players want to buy some magical items from a local merchant"}
[tool]   Recorded playersWant = "buy some magical items" (the GM's words).
[tool] record_answer {"field":"occupation","value":"merchant","quote":"a local merchant who is a bit essentric"}
[tool]   Recorded occupation = "merchant" (the GM's words).
[tool] record_answer {"field":"attitude","value":"a bit essentric","quote":"a local merchant who is a bit essentric"}
[tool]   Recorded attitude = "a bit essentric" (the GM's words).
[tool] record_answer {"field":"obstacle","value":"ForAPrice","quote":"He refuses to sell them anything unless they can do something for him."}
[tool]   Rejected: the quote for obstacle must be one sentence of at most 12 words. Quote only the words that say it.
[tool] record_answer {"field":"characterWants","value":"hunt down a species of mountain rat","quote":"The merchant wants them to hunt down a species of mountain rat"}
[tool]   Recorded characterWants = "hunt down a species of mountain rat" (the GM's words).
[tool] record_answer {"field":"gender","value":"Male","quote":"He refuses to sell them anything unless they can do something for him."}
[tool]   Rejected: the quote for gender must be one sentence of at most 12 words. Quote only the words that say it.
[loop] turn 2: 2 tool call(s), history 10, 2397 in / 84 out
[tool] record_answer {"field":"obstacle","value":"ForAPrice","quote":"He refuses to sell them anything unless they can do something for him"}
[tool]   Rejected: the quote for obstacle must be one sentence of at most 12 words. Quote only the words that say it.
[tool] record_answer {"field":"gender","value":"Male","quote":"He refuses to sell them anything"}
[tool]   Recorded gender = "Male" (inferred).
[loop] turn 3: 1 tool call(s), history 13, 2536 in / 94 out
[tool] record_answer {"field":"obstacle","value":"ForAPrice","quote":"refuses to sell them anything unless they can do something for him"}
[tool]   Recorded obstacle = "ForAPrice" (inferred).
[loop] turn 4: 0 tool call(s), history 15, 2653 in / 6 out
[interview] Done.
Describe the scene in one go: where the players are, who they meet, what they want from that person, and anything you already know about them. Press Enter when you are done.
> 
Your scene does not say this, and the dice cannot pick it:
  setting: Where the players meet this character, such as an inn in a major city
> 
Here is the character so far. Nothing is rolled until you say yes.

  setting: the merchant's shop   [my words]
    typed when asked

  playersWant: buy some magical items   [my words]
    from "My players want to buy some magical items from a local merchant"
    in   "My players want to buy some magical items from a local merchant who is a bit essentric."

  occupation: merchant   [my words]
    from "a local merchant who is a bit essentric"
    in   "My players want to buy some magical items from a local merchant who is a bit essentric."

  difficulty: [rolled]
    nothing recorded, so the dice pick it after your yes

  characterWants: hunt down a species of mountain rat   [my words]
    from "The merchant wants them to hunt down a species of mountain rat"
    in   "The merchant wants them to hunt down a species of mountain rat that are as big as a lion... a few days west of town."

  obstacle: ForAPrice   [inferred]
    from "refuses to sell them anything unless they can do something for him"
    in   "He refuses to sell them anything unless they can do something for him."

  attitude: a bit essentric   [my words]
    from "a local merchant who is a bit essentric"
    in   "My players want to buy some magical items from a local merchant who is a bit essentric."

  mannerism: [rolled]
    nothing recorded, so the dice pick it after your yes

  weakness: [rolled]
    nothing recorded, so the dice pick it after your yes

  willNotDiscuss: [rolled]
    nothing recorded, so the dice pick it after your yes

  wrongAbout: [rolled]
    nothing recorded, so the dice pick it after your yes

  tone: [rolled]
    nothing recorded, so the dice pick it after your yes

  race: [rolled]
    nothing recorded, so the dice pick it after your yes

  nameLetter: [rolled]
    nothing recorded, so the dice pick it after your yes

  nameSyllables: [rolled]
    nothing recorded, so the dice pick it after your yes

  familyLetter: [rolled]
    nothing recorded, so the dice pick it after your yes

  gender: Male   [inferred]
    from "He refuses to sell them anything"
    in   "He refuses to sell them anything unless they can do something for him."

  age: [rolled]
    nothing recorded, so the dice pick it after your yes

  look: [rolled]
    nothing recorded, so the dice pick it after your yes

Roll this character? Type yes to roll it. Anything else stops without rolling. 
[app] openai gpt-6.1-terra
[app] brief {"setting":"the merchant\u0027s shop","playersWant":"buy some magical items","difficulty":"SomeWork","occupation":"merchant","characterWants":"hunt down a species of mountain rat","obstacle":"ForAPrice","attitude":"a bit essentric","mannerism":"fusses with their appearance","weakness":"is easily tempted by food or drink","willNotDiscuss":"how they lost a tooth","wrongAbout":"believes they are an excellent liar","tone":"Serious","race":"halfling","nameLetter":"T","nameSyllables":"3","familyLetter":"V","gender":"Male","age":"Teenager","look":"bad posture"}
[app] scene sent (393 chars)
[skill] <scratch>\merchant\bin\Debug\net10.0\skills\namer\SKILL.md (1182 chars, 777095a4)
[loop] turn 1: 1 tool call(s), history 3, 530 in / 106 out
[tool] give_name {"syllables":["To","bi","as"],"family":"Volefoot"}
[tool]   Accepted: Tobias Volefoot.
[loop] turn 2: 0 tool call(s), history 5, 655 in / 10 out
[app] name Tobias Volefoot (T, 3, V)
[skill] <scratch>\merchant\bin\Debug\net10.0\skills\npc-writer\SKILL.md + tones/Serious.md (7650 chars, d6730c7b)
[loop] turn 1: 1 tool call(s), history 3, 2214 in / 42 out
[tool] lookup_archetype {"occupation":"merchant"}
[tool]   A typical merchant is busy, watchful, and knows everyone's business.
[loop] turn 2: 0 tool call(s), history 5, 2283 in / 1147 out
[test] 1.6, gpt-6.1-terra
[skill] <scratch>\merchant\bin\Debug\net10.0\skills\npc-writer\SKILL.md + tones/Serious.md (7650 chars, d6730c7b)
[loop] turn 1: 1 tool call(s), history 3, 2214 in / 20 out
[tool] lookup_archetype {"occupation":"merchant"}
[tool]   A typical merchant is busy, watchful, and knows everyone's business.
[loop] turn 2: 0 tool call(s), history 5, 2261 in / 703 out
````

# The interview screen

````text
Describe the scene in one go: where the players are, who they meet, what they want from that person, and anything you already know about them. Press Enter when you are done.
> 
Your scene does not say this, and the dice cannot pick it:
  setting: Where the players meet this character, such as an inn in a major city
> 
Here is the character so far. Nothing is rolled until you say yes.

  setting: the merchant's shop   [my words]
    typed when asked

  playersWant: buy some magical items   [my words]
    from "My players want to buy some magical items from a local merchant"
    in   "My players want to buy some magical items from a local merchant who is a bit essentric."

  occupation: merchant   [my words]
    from "a local merchant who is a bit essentric"
    in   "My players want to buy some magical items from a local merchant who is a bit essentric."

  difficulty: [rolled]
    nothing recorded, so the dice pick it after your yes

  characterWants: hunt down a species of mountain rat   [my words]
    from "The merchant wants them to hunt down a species of mountain rat"
    in   "The merchant wants them to hunt down a species of mountain rat that are as big as a lion... a few days west of town."

  obstacle: ForAPrice   [inferred]
    from "refuses to sell them anything unless they can do something for him"
    in   "He refuses to sell them anything unless they can do something for him."

  attitude: a bit essentric   [my words]
    from "a local merchant who is a bit essentric"
    in   "My players want to buy some magical items from a local merchant who is a bit essentric."

  mannerism: [rolled]
    nothing recorded, so the dice pick it after your yes

  weakness: [rolled]
    nothing recorded, so the dice pick it after your yes

  willNotDiscuss: [rolled]
    nothing recorded, so the dice pick it after your yes

  wrongAbout: [rolled]
    nothing recorded, so the dice pick it after your yes

  tone: [rolled]
    nothing recorded, so the dice pick it after your yes

  race: [rolled]
    nothing recorded, so the dice pick it after your yes

  nameLetter: [rolled]
    nothing recorded, so the dice pick it after your yes

  nameSyllables: [rolled]
    nothing recorded, so the dice pick it after your yes

  familyLetter: [rolled]
    nothing recorded, so the dice pick it after your yes

  gender: Male   [inferred]
    from "He refuses to sell them anything"
    in   "He refuses to sell them anything unless they can do something for him."

  age: [rolled]
    nothing recorded, so the dice pick it after your yes

  look: [rolled]
    nothing recorded, so the dice pick it after your yes

Roll this character? Type yes to roll it. Anything else stops without rolling. 
````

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

# The first message

````text
Write this character. The brief is settled; do not change it.

This is the scene the GM described, in their own words. Where it and the brief disagree, the brief wins.

<scene>
My players want to buy some magical items from a local merchant who is a bit essentric. He refuses to sell them anything unless they can do something for him. The merchant wants them to hunt down a species of mountain rat that are as big as a lion... a few days west of town. If they can return with the dead rat... he will sell them as many magical items as they wish. at full price of course
</scene>

Their name is Tobias Volefoot.

{"setting":"the merchant\u0027s shop","playersWant":"buy some magical items","difficulty":"SomeWork","occupation":"merchant","characterWants":"hunt down a species of mountain rat","obstacle":"ForAPrice","attitude":"a bit essentric","mannerism":"fusses with their appearance","weakness":"is easily tempted by food or drink","willNotDiscuss":"how they lost a tooth","wrongAbout":"believes they are an excellent liar","tone":"Serious","race":"halfling","nameLetter":"T","nameSyllables":"3","familyLetter":"V","gender":"Male","age":"Teenager","look":"bad posture"}
````

# today

## Tobias Volefoot

### Who they are

- **Comes across as:** a bit essentric
- **Habit:** fusses with their appearance
- **Weakness:** is easily tempted by food or drink
- **Wrong about:** believes they are an excellent liar

### Read it to the table

> In the merchant’s shop, a teenage halfling stands with his shoulders hunched. He straightens one cuff, then the other, watching you as he works. “What do you need?”

### First meeting

- **Ask about his wares.** Tobias answers the question and gives the full price of anything asked about, without offering a sale. “That’s the full price.”
- **Offer him food or drink.** He hesitates, then accepts a taste and brushes his clothes clean afterward. “Thank you. I’ll have a little.”

### Where they stand

Tobias knows the players want magical items. He wants a dead mountain rat first; if he sells before they bring one back, he has no assurance they will hunt it.

### How they seem, and what is underneath

**On the surface:** Controlled, he adjusts his collar before answering.

**Underneath:** He wants the rat badly and fears the hunters will take their purchases and leave the job undone.

### What wins them over

Tobias starts **Unwilling**; no roll will persuade him to sell before the players bring back a dead rat.

- **Bring back a dead mountain rat.** He gives way, becoming Hesitant, and offers to sell as many magical items as they wish at full price. “Full price for each. Which do you want?”
- **Share something good to eat or drink.** He becomes more accommodating about answering ordinary questions and gives the players Advantage on a relevant check, but does not waive the rat. “All right. What did you want to know?”

### What shuts them down

- **Press him to sell before the hunt.** He stops discussing individual purchases; further checks to persuade him have Disadvantage until they bring the rat. “No rat, no sale.”
- **Press him about his missing tooth.** He covers his mouth and dodges; if pressed further, he admits there is something he cannot discuss and ends the conversation. “That’s not shop business.”

### Lines for anywhere

- **An odd question:** “Do you know whether a mountain rat eats its food whole?”
- **An awkward silence:** “My collar’s straight, isn’t it?”
- **Ending the conversation:** “I’ve told you everything.” He glances away, plainly believing the lie has landed.

### Afterwards

**The players didn’t get it:** Tobias keeps the magical items off limits until they return with the rat.

**They made an enemy:** He refuses them business even if they later return ready to pay.

### Checks and results

- **Insight:** When his missing tooth comes up, Tobias’s composure tightens; his hand moves toward his mouth. A less personal subject may keep him talking.

# 1.6

## Tobias Volefoot

### Who they are

- **Comes across as:** a bit essentric
- **Habit:** fusses with their appearance
- **Weakness:** is easily tempted by food or drink
- **Wrong about:** believes they are an excellent liar

### Read it to the table

> In the merchant’s shop, a teenage male halfling stands hunched behind the counter. He straightens his clothing with deliberate care, then checks the fold again as you approach. He watches you closely.
>
> “What do you need?”

### First meeting

- **Ask about his trade.** Tobias offers to show you his magical wares, carefully setting each item back after inspection. “Look as long as you need.”
- **Ask a question about an item.** He answers only what you ask, tugging a crease out of his sleeve. “What do you want to know?”

### Where they stand

Tobias knows the visitors want to buy magical items. He will not sell them until they bring him a dead mountain rat, a creature as big as a lion found a few days west of town. They must face that danger before he will agree to a sale.

### How they seem, and what is underneath

**On the surface:** Controlled and particular, he keeps straightening his clothes while watching the counter.

**Underneath:** The rat matters enough to hold up every sale; he is under pressure to get one, and fears letting the matter go.

### What wins them over

He starts **Unwilling**; no roll will change his mind about selling until the players bring him the dead rat. Once they do, he is **Hesitant**, with Advantage for an appealing offer and Disadvantage after an approach that shuts him down.

- **Bring back a dead mountain rat.** Tobias confirms they may buy as many magical items as they wish, all at full price. “The rat first. Then you pay for each item.”
- **Offer good food or drink while discussing the hunt.** He is visibly tempted, and will share the direction and rough distance again while they discuss how to find the rat. “Set it down there. A few days west, remember.”

### What shuts them down

- **Press him to sell before the rat is brought back.** He puts the wares away and ends the negotiation for now; the players lose access to the items until they return with the rat. “I’ve named the price for opening the sale.”
- **Press him about how he lost a tooth.** His hand goes to his mouth; he cuts the conversation short and will not entertain further questions that day. “Not that. Leave it.”

### Lines for anywhere

- **An odd question:** “Would you eat a rat that size, if it were cooked properly?”
- **An awkward silence:** He smooths his collar. “It sits straight. I meant to wear it like this.”
- **Ending the conversation:** “Bring what I asked for, and bring coin.”

### Afterwards

- **The players didn’t get it:** Tobias keeps his wares off limits until they return with the rat.
- **They made an enemy:** Tobias refuses them entry to his shop, leaving its magical wares beyond their reach.

### Checks and results

- **Insight:** Tobias is tense when the rat is mentioned; his fingers tighten on his clothing before he answers.
