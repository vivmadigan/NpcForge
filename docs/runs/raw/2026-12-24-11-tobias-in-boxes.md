# Tobias again, with "Show it" and the pitch as block quotes

One scratch run of the writer alone, not product: the brief and the name were fixed, so nothing was rolled and the namer did not run. Captured in Git Bash with `2>&1 | tee`. Exit code 0, first attempt.
Made at `4ab6d89` on gpt-6.1-terra, clean tree, with the app's own settings: temperature 1.6 with thinking off.
`<scratch>` stands for the run's temporary folder. Tokens: 4,869 in / 812 out. At $1 in and $5 out per million tokens, that is $0.0089.
"Show it" is a block quote inside the "Weakness:" bullet, and the pitch under "The job" is a block quote.

## The scene

My players want to buy some magical items from a local merchant who is a bit essentric. He refuses to sell them anything unless they can do something for him. The merchant wants them to hunt down a species of mountain rat that are as big as a lion... a few days west of town. If they can return with the dead rat... he will sell them as many magical items as they wish. at full price of course

## The brief

The name was given as Tobias Volefoot.

```json
{"setting":"the merchant\u0027s shop","playersWant":"buy some magical items","difficulty":"SomeWork","occupation":"merchant","characterWants":"hunt down a species of mountain rat","obstacle":"ForAPrice","attitude":"a bit essentric","mannerism":"fusses with their appearance","weakness":"is easily tempted by food or drink","willNotDiscuss":"how they lost a tooth","wrongAbout":"believes they are an excellent liar","tone":"Serious","race":"halfling","nameLetter":"T","nameSyllables":"3","familyLetter":"V","gender":"Male","age":"Teenager","look":"bad posture"}
```

## The trace and the sheet

```text
[skill] <scratch>\job\bin\Debug\net10.0\skills\npc-writer\SKILL.md + tones/Serious.md (8451 chars, 8992694d)
[loop] turn 1: 1 tool call(s), history 3, 2411 in / 20 out
[tool] lookup_archetype {"occupation":"merchant"}
[tool]   A typical merchant is busy, watchful, and knows everyone's business.
[loop] turn 2: 0 tool call(s), history 5, 2458 in / 792 out
## Tobias Volefoot

### Who they are

- **Comes across as:** a bit essentric
- **Habit:** fusses with their appearance
- **Weakness:** is easily tempted by food or drink

  **Show it:**

  > As he counts coins, Tobias catches the smell of a hot meal. His hand pauses over the money, and his eyes follow it a moment too long.

- **Wrong about:** believes they are an excellent liar

### Read it to the table

> In the merchant’s shop, a teenage halfling works behind the counter, his shoulders hunched forward. He straightens his collar, then watches you while carefully arranging the goods. “What do you need?”

### First meeting

- **Ask to see his goods.** He watches while they look, straightening his sleeve. “Look, if you like.”
- **Ask an ordinary question about an item.** He answers what he can, without volunteering anything else. “Which one?”

### Where they stand

Tobias does not know what the strangers have come for until they tell him. If they want magic items, he knows that sending them after the rat puts their lives at risk; selling them anything before they return would cost him his leverage.

### The job

When the players ask to buy magic items, he makes his offer:

> “Bring me a dead mountain rat from a few days west of town. They’re as big as lions. Then you can buy as many magic items as you wish, at full price.”

A dead rat of that species counts as done; Tobias then sells them as many magic items as they wish at full price.

### How they seem, and what is underneath

**On the surface:** He keeps his voice controlled, even while repeatedly smoothing his collar.

**Underneath:** He wants the rat enough to hold firm, but fears what might happen to people hunting it.

### What wins them over

He starts **Unwilling**; no roll works until the players return with the dead rat. Then he is **Hesitant**: the players can roll, with Advantage for an approach that wins him over.

- **Return with the dead rat.** He gives way and makes his magic items available at their full prices. “Full price, as agreed.”
- **Offer food or drink.** He accepts despite trying not to appear interested, and gives them a little more time to examine an item. “Leave it there. You can look a little longer.”

### What shuts them down

- **Press him about his missing tooth.** His hand goes to his mouth; he stops the conversation and orders them out if they continue. “Not that. Ask again and we’re done.”
- **Push for a sale before bringing the rat.** He covers the item they want and refuses to negotiate; further pressure risks ending their visit. “No rat, no sale.”

After an approach that shuts him down, subsequent checks are at Disadvantage.

### Lines for anywhere

- **An odd question:** He smooths his collar. “Do I look like someone who’d lie about a rat?”
- **An awkward silence:** “I’ve no interest in your lunch.” His eyes linger on it.
- **Ending the conversation:** He straightens his sleeve. “You know where the rat is. Decide whether that’s enough.”

### Afterwards

**They didn’t get it:** Tobias keeps his magic items, and the party’s business with him remains unfinished.

**They made an enemy:** He refuses them entry thereafter, cutting them off from his goods.

### Checks and results

- **Insight:** Tobias is uneasy; he glances west when the hunt is mentioned, then quickly adjusts his collar.
- **Perception:** He reaches for the goods the players are discussing, ready to cover them if pressed for a sale.
```
