# The roll-again recording, made again with "Show it" and the pitch as block quotes

Captured in Git Bash with `2>&1 | tee`, as docs/runs/README.md says. The answers `again` then `save` were piped from a file. Exit code 0, first attempt.
Recorded at `4ab6d89` on gpt-6.1-terra, clean tree but for the replay recording, made at the same time, built with `dotnet build --no-incremental`. The writer's calls are sent temperature 1.6 with thinking off.
`<scratch>` stands for the run's temporary folder. Tokens: 11,015 in / 1,484 out. At $1 in and $5 out per million tokens, that is $0.0184. The transcript is `NpcForge.Tests/Fixtures/roll-again.jsonl`.

```text
[app] recording to <scratch>\wt\NpcForge.Tests\Fixtures\roll-again.jsonl
[app] dice: seed 1
[app] openai gpt-6.1-terra
[app] brief {"setting":"an inn in a major city","playersWant":"the name of a fence","difficulty":"Wall","occupation":"innkeeper","characterWants":"to keep a secret buried","obstacle":"Wont","attitude":"world-weary","mannerism":"tilts their head when listening","weakness":"cannot bear being left out","willNotDiscuss":"how they lost a tooth","wrongAbout":"thinks all adventurers know one another","tone":"Heartfelt","race":"human","nameLetter":"N","nameSyllables":"1","familyLetter":"F","gender":"Female","age":"MiddleAged","look":"unusual hair colour: two colours, half light and half dark"}
[skill] <scratch>\wt\NpcForge.Console\bin\Debug\net10.0\skills\namer\SKILL.md (1182 chars, 777095a4)
[loop] turn 1: 1 tool call(s), history 3, 421 in / 28 out
[tool] give_name {"syllables":["Nell"],"family":"Foster"}
[tool]   Accepted: Nell Foster.
[loop] turn 2: 0 tool call(s), history 5, 466 in / 7 out
[app] name Nell Foster (N, 1, F)
[skill] <scratch>\wt\NpcForge.Console\bin\Debug\net10.0\skills\npc-writer\SKILL.md + tones/Heartfelt.md (8345 chars, 9b60be09)
[loop] turn 1: 1 tool call(s), history 3, 2274 in / 21 out
[tool] lookup_archetype {"occupation":"innkeeper"}
[tool]   A typical innkeeper is busy, watchful, and knows everyone's business.
[loop] turn 2: 0 tool call(s), history 5, 2323 in / 700 out
## Nell Foster

### Who they are

- **Comes across as:** world-weary
- **Habit:** tilts their head when listening
- **Weakness:** cannot bear being left out

  **Show it:**
  > While setting out cups, she hears a conversation drop to a murmur. Her hand pauses, and she leans a little closer before returning to the cups.
- **Wrong about:** thinks all adventurers know one another

### Read it to the table

> At the inn in the major city, a middle-aged human woman sets a cup on the table, then gently turns its handle outward. Her hair is split down the middle, light on one side and dark on the other. She looks tired, but when she hears you, she tilts her head and gives you a warm smile. “Welcome in. What can I get you?”

### First meeting

- **Ask for a room or a drink.** Nell sets out what is requested and takes the inn’s usual price. “Take your time getting settled.”
- **Tell her a little about yourselves.** She listens with her head tilted and makes room at the table. “There’s space here if you’d rather not stand.”

### Where they stand

Nell does not yet know the strangers want a fence’s name. She knows one, but will not share it: she is trying to keep a secret buried, and she cares about keeping the person bound up in it safe.

### How they seem, and what is underneath

**On the surface:** Kind, attentive, and tired enough to take a moment before answering.

**Underneath:** She is afraid someone will be hurt if her secret comes out.

### What wins them over

Nell starts **Unwilling**; no roll can move her until the players keep the person bound up in her secret safe. After that, she is **Hesitant**.

- **Offer her an honest account and include her.** She gives them a more comfortable place to sit. “Thank you for telling me. Let’s find you a quieter table.”
- **Keep that person safe.** Nell gives the fence’s name, though the players must persuade her while she is Hesitant. She asks them to protect the secret as well. “Please don’t tell anyone what I’ve kept hidden. Will you do that?”

### What shuts them down

- **Press her about how she lost her tooth.** Her hand rises to her mouth, and she turns back to her work. “I don’t want to talk about that. Could we leave it alone?”
- **Threaten the person connected to her secret.** She stops the conversation and remains unwilling to help. “I can’t help you with that. Will you leave them alone?”

### Lines for anywhere

- **An odd question:** “Are they adventurers too? You must know each other, then.”
- **An awkward silence:** “If there’s something I can help with, you can tell me.”
- **Ending the conversation:** “I’ll let you get on. You know where to find me.”

### Afterwards

**They didn’t get it:** Nell leaves their table set for their return.

**They made an enemy:** Nell clears their places and keeps her distance.

### Checks and results

- **Insight:** Her fear shows when a question about the fence makes her glance toward the door.
Keep this character? Type save, again (new dice, same scene) or leave.
[app] openai gpt-6.1-terra
[app] brief {"setting":"an inn in a major city","playersWant":"the name of a fence","difficulty":"Wall","occupation":"innkeeper","characterWants":"to get out of an unpleasant responsibility","obstacle":"Wont","attitude":"frightened","mannerism":"smiles at the wrong moments","weakness":"is easily distracted by gossip","willNotDiscuss":"how much money they have","wrongAbout":"thinks ignoring a problem usually makes it go away","tone":"Serious","race":"goblin","nameLetter":"T","nameSyllables":"2","familyLetter":"P","gender":"Male","age":"Old","look":"multiple scars or tattoos"}
[skill] <scratch>\wt\NpcForge.Console\bin\Debug\net10.0\skills\namer\SKILL.md (1182 chars, 777095a4)
[loop] turn 1: 1 tool call(s), history 3, 422 in / 29 out
[tool] give_name {"syllables":["Tik","ka"],"family":"Poggle"}
[tool]   Accepted: Tikka Poggle.
[loop] turn 2: 0 tool call(s), history 5, 470 in / 8 out
[app] name Tikka Poggle (T, 2, P)
[skill] <scratch>\wt\NpcForge.Console\bin\Debug\net10.0\skills\npc-writer\SKILL.md + tones/Serious.md (8451 chars, 8992694d)
[loop] turn 1: 1 tool call(s), history 3, 2295 in / 21 out
[tool] lookup_archetype {"occupation":"innkeeper"}
[tool]   A typical innkeeper is busy, watchful, and knows everyone's business.
[loop] turn 2: 0 tool call(s), history 5, 2344 in / 670 out
## Tikka Poggle

### Who they are

- **Comes across as:** frightened
- **Habit:** smiles at the wrong moments
- **Weakness:** is easily distracted by gossip  
  **Show it:**
  > While Tikka counts out change, a scrap of gossip carries from another table. His fingers stop over the coins, and he leans toward the voices.
- **Wrong about:** thinks ignoring a problem usually makes it go away

### Read it to the table

> In the inn, you see an old male goblin carefully wiping down the counter. Several pale scars cross his cheeks, and he watches the room as he works. His mouth twitches into a smile that disappears as quickly as it came. “What do you need?”

### First meeting

- **Ask for service:** He offers a drink or a bed at the usual price, keeping his answer to what was asked.  
  “Drink or room?”
- **Share a piece of gossip:** He pauses to hear it, then asks one guarded question.  
  “Who told you that?”

### Where they stand

He knows the fence’s name, but until the players ask, he does not know they want it. He fears that naming the fence will leave him trapped with an unpleasant responsibility—and exposed if he gets it wrong.

### How they seem, and what is underneath

**On the surface:** He keeps his voice steady, even when a frightened smile interrupts it.  
**Underneath:** He wants the responsibility off his hands and fears what speaking the name could bring.

### What wins them over

Tikka starts **Unwilling**; no roll can move him until the players credibly take the unpleasant responsibility off his hands, making him Hesitant. After that, a roll has Advantage for securing him against its return and Disadvantage after something that shuts him down.

- **Credibly take over the responsibility:** He agrees to consider telling them.  
  “Once you take it, it stays with you.”
- **Secure him against its return:** He gives them the fence’s name.  
  “Promise me this doesn’t come back to my door.”

### What shuts them down

- **Press him about how much money he has:** He closes the till and ends service; further pressing earns them no room or drink.  
  “You won’t see the inside of my till. Leave it.”
- **Threaten him for the name:** He refuses and orders them out, however much business he loses.  
  “Not another word. Get out.”

### Lines for anywhere

- **An odd question:** “Who else has heard that story?”
- **An awkward silence:** “Give it time. Things go quiet if you leave them alone.”
- **Ending the conversation:** He smiles, though his hand grips the edge of the counter. “That’s enough for tonight.”

### Afterwards

- **They didn’t get it:** Tikka keeps silent, and the responsibility remains his.
- **They made an enemy:** He bars them from the inn, even if it costs him their custom for good.

### Checks and results

- **Insight:** His fear sharpens when the fence’s name is mentioned; he glances toward the door as if expecting someone.
Keep this character? Type save, again (new dice, same scene) or leave.
[app] saved as 1 in <scratch>/roll-again.save.json
```
