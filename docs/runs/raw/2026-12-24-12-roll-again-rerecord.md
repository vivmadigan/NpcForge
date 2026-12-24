# The roll-again recording, made again with "Show it" never saying the name

Captured in Git Bash with `2>&1 | tee`, as docs/runs/README.md says. The answers `again` then `save` were piped from a file. Exit code 0, first attempt.
Recorded at `59c15c1` on gpt-6.1-terra, clean tree but for the replay recording, made just before, built with `dotnet build --no-incremental`. The writer's calls are sent temperature 1.6 with thinking off.
`<scratch>` stands for the run's temporary folder. Tokens: 11,074 in / 1,492 out. At $1 in and $5 out per million tokens, that is $0.0185. The transcript is `NpcForge.Tests/Fixtures/roll-again.jsonl`.

```text
[app] recording to <scratch>\rec\NpcForge.Tests\Fixtures\roll-again.jsonl
[app] dice: seed 1
[app] openai gpt-6.1-terra
[app] brief {"setting":"an inn in a major city","playersWant":"the name of a fence","difficulty":"Wall","occupation":"innkeeper","characterWants":"to keep a secret buried","obstacle":"Wont","attitude":"world-weary","mannerism":"tilts their head when listening","weakness":"cannot bear being left out","willNotDiscuss":"how they lost a tooth","wrongAbout":"thinks all adventurers know one another","tone":"Heartfelt","race":"human","nameLetter":"N","nameSyllables":"1","familyLetter":"F","gender":"Female","age":"MiddleAged","look":"unusual hair colour: two colours, half light and half dark"}
[skill] <scratch>\rec\NpcForge.Console\bin\Debug\net10.0\skills\namer\SKILL.md (1182 chars, 777095a4)
[loop] turn 1: 1 tool call(s), history 3, 421 in / 28 out
[tool] give_name {"syllables":["Nell"],"family":"Farrow"}
[tool]   Accepted: Nell Farrow.
[loop] turn 2: 0 tool call(s), history 5, 467 in / 8 out
[app] name Nell Farrow (N, 1, F)
[skill] <scratch>\rec\NpcForge.Console\bin\Debug\net10.0\skills\npc-writer\SKILL.md + tones/Heartfelt.md (8366 chars, fed76a4e)
[loop] turn 1: 1 tool call(s), history 3, 2280 in / 21 out
[tool] lookup_archetype {"occupation":"innkeeper"}
[tool]   A typical innkeeper is busy, watchful, and knows everyone's business.
[loop] turn 2: 0 tool call(s), history 5, 2329 in / 707 out
## Nell Farrow

### Who they are

- **Comes across as:** world-weary
- **Habit:** tilts their head when listening
- **Weakness:** cannot bear being left out
  
  **Show it:**
  > As she wipes down the tables, she hears a low conversation nearby. Her cloth slows, and she glances over, waiting to be included.
- **Wrong about:** thinks all adventurers know one another

### Read it to the table

> In an inn in a major city, you see a middle-aged human woman with hair pale on one side and dark on the other. She sets out cups with care, moving slowly, and tilts her head toward you as you enter. Her tired face warms into a smile. “Come in. There’s room by the fire if you’d like it.”

### First meeting

- **Ask for food, drink or a room:** Nell explains what she has and the price before setting anything down.  
  “Tell me what you need, and we’ll see what suits.”

- **Settle in:** She makes sure they have somewhere comfortable to sit.  
  “That table gets a draught. You’re welcome to move nearer the fire.”

### Where they stand

Nell knows the fence’s name, but will not give it to strangers. She cares about keeping what she knows buried; sharing the name would cost her that secrecy.

### How they seem, and what is underneath

**On the surface:** Kind, though tired enough to let a pause run long.

**Underneath:** She is afraid of what might happen if her secret comes out.

### What wins them over

Nell starts **Unwilling**; no roll will move her until the players make the person at risk from her secret safe. She is then **Hesitant**.

- **Speak honestly and treat her as a person:** She offers a warmer seat or an extra cup of water, and an appropriate check has Advantage once she is Hesitant.  
  “Thank you for asking me straight.”

- **Keep the person at risk from her secret safe:** Nell reveals the fence’s name; use the name the DM has established.  
  “Please keep them safe. That’s what I ask.”

### What shuts them down

- **Press her about how she lost a tooth:** She turns her head away and goes back to work; further checks to persuade her have Disadvantage.  
  “I can’t talk about that. Could we leave it be?”

- **Act cruelly or carelessly toward the person at risk:** She withdraws her help; further checks to persuade her have Disadvantage.  
  “I don’t think you understand what’s at stake. Will you leave it alone?”

### Lines for anywhere

- **An odd question:** “You know the other adventurers in town, don’t you?”
- **An awkward silence:** “If there’s something you can tell me, I’d rather not be the only one left wondering.”
- **Ending the conversation:** “Rest while you can. The city will still be here in the morning.”

### Afterwards

**They didn’t get it:** Nell keeps a place by the fire open for them.

**They made an enemy:** Nell quietly clears their cups from the table.

### Checks and results

- **Insight:** Nell is frightened; her hand tightens around a cup when the fence comes up.
Keep this character? Type save, again (new dice, same scene) or leave.
[app] openai gpt-6.1-terra
[app] brief {"setting":"an inn in a major city","playersWant":"the name of a fence","difficulty":"Wall","occupation":"innkeeper","characterWants":"to get out of an unpleasant responsibility","obstacle":"Wont","attitude":"frightened","mannerism":"smiles at the wrong moments","weakness":"is easily distracted by gossip","willNotDiscuss":"how much money they have","wrongAbout":"thinks ignoring a problem usually makes it go away","tone":"Serious","race":"goblin","nameLetter":"T","nameSyllables":"2","familyLetter":"P","gender":"Male","age":"Old","look":"multiple scars or tattoos"}
[skill] <scratch>\rec\NpcForge.Console\bin\Debug\net10.0\skills\namer\SKILL.md (1182 chars, 777095a4)
[loop] turn 1: 1 tool call(s), history 3, 422 in / 65 out
[tool] give_name {"syllables":["Tar","nik"],"family":"Pox"}
[tool]   Accepted: Tarnik Pox.
[loop] turn 2: 0 tool call(s), history 5, 506 in / 8 out
[app] name Tarnik Pox (T, 2, P)
[skill] <scratch>\rec\NpcForge.Console\bin\Debug\net10.0\skills\npc-writer\SKILL.md + tones/Serious.md (8472 chars, 2df3abb0)
[loop] turn 1: 1 tool call(s), history 3, 2300 in / 21 out
[tool] lookup_archetype {"occupation":"innkeeper"}
[tool]   A typical innkeeper is busy, watchful, and knows everyone's business.
[loop] turn 2: 0 tool call(s), history 5, 2349 in / 634 out
## Tarnik Pox

### Who they are

- **Comes across as:** frightened
- **Habit:** smiles at the wrong moments
- **Weakness:** is easily distracted by gossip

  **Show it:**
  > He stops wiping a cup when a low conversation nearby turns to somebody’s business. He listens until the cup slips in his hand.

- **Wrong about:** thinks ignoring a problem usually makes it go away

### Read it to the table

> You enter an inn in a major city. An old male goblin wipes a cup carefully behind the bar; several scars cross his face. He watches you with a tight smile that arrives too soon and fades. “What will you have?”

### First meeting

- **Ask for a drink or a room:** He answers carefully and names the inn’s usual price.  
  “Ale or a bed?”
- **Ask an ordinary question:** He answers only what was asked, watching the room as he does.  
  “What do you need to know?”

### Where they stand

Tarnik knows the fence’s name but will not give it to strangers. Naming the fence could leave him facing the unpleasant responsibility he wants to escape.

### How they seem, and what is underneath

**On the surface:** He keeps his hands moving and his answers short.  
**Underneath:** He is frightened of the consequences of naming the fence and desperate to be free of the responsibility.

### What wins them over

He starts **Unwilling**; no roll can move him until the players offer a credible way to free him from the responsibility.

- **Offer to free him from the responsibility:** He listens closely. If their plan bears the risk for him, he becomes Hesitant; such an offer gives Advantage on the roll.  
  “How would you keep it from falling back on me?”
- **Follow through and ask for the name:** If they succeed, he quietly gives them the fence’s name.  
  “Make sure I’m free of it first.”

### What shuts them down

- **Press him about how much money he has:** His smile flashes, then disappears; he refuses further service. A subsequent roll has Disadvantage.  
  “You’re done asking about that.”
- **Demand the fence’s name without addressing the risk:** He puts down the cup and asks them to leave. A subsequent roll has Disadvantage.  
  “No. Take that question somewhere else.”

### Lines for anywhere

- **An odd question:** “Why ask me that?” His smile appears and vanishes.
- **An awkward silence:** “Leave it alone. It may pass.”
- **Ending the conversation:** “That’s enough for tonight.”

### Afterwards

- **They didn’t get it:** Tarnik continues to carry the responsibility and refuses their questions when they return.
- **They made an enemy:** He bars them from the inn, losing their custom rather than risking another conversation.

### Checks and results

- **Insight:** His tight smile falters at mention of the fence, showing fear beneath his controlled manner.
Keep this character? Type save, again (new dice, same scene) or leave.
[app] saved as 1 in <scratch>/out/roll-again.save.json
```
