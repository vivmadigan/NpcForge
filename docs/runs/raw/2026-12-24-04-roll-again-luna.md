# The roll-again recording, on gpt-6-luna, not kept as a fixture

Captured in Git Bash with `2>&1 | tee`, as docs/runs/README.md says. The answers `again` then `save` were piped from a file. Exit code 0, first attempt.
`<scratch>` stands for the run's temporary folder. Made at `84b7233`. Tokens: 10,554 in / 6,384 out.
`docs/runs/2026-12-24-04-replay-and-roll-again-rerecord.md` sums it up.

```text
[app] recording to <scratch>\wt\NpcForge.Tests\Fixtures\roll-again.jsonl
[app] dice: seed 1
[app] openai gpt-6-luna
[app] brief {"setting":"an inn in a major city","playersWant":"the name of a fence","difficulty":"Wall","occupation":"innkeeper","characterWants":"to keep a secret buried","obstacle":"Wont","attitude":"world-weary","mannerism":"tilts their head when listening","weakness":"cannot bear being left out","willNotDiscuss":"how they lost a tooth","wrongAbout":"thinks all adventurers know one another","tone":"Heartfelt","race":"human","nameLetter":"N","nameSyllables":"1","familyLetter":"F","gender":"Female","age":"MiddleAged","look":"unusual hair colour: two colours, half light and half dark"}
[skill] <scratch>\wt\NpcForge.Console\bin\Debug\net10.0\skills\namer\SKILL.md (1182 chars, 777095a4)
[loop] turn 1: 1 tool call(s), history 3, 421 in / 28 out
[tool] give_name {"syllables":["Nell"],"family":"Farrow"}
[tool]   Accepted: Nell Farrow.
[loop] turn 2: 0 tool call(s), history 5, 467 in / 8 out
[app] name Nell Farrow (N, 1, F)
[skill] <scratch>\wt\NpcForge.Console\bin\Debug\net10.0\skills\npc-writer\SKILL.md + tones/Heartfelt.md (7544 chars, 5b0a00d0)
[loop] turn 1: 1 tool call(s), history 3, 2078 in / 51 out
[tool] lookup_archetype {"occupation":"innkeeper"}
[tool]   A typical innkeeper is busy, watchful, and knows everyone's business.
[loop] turn 2: 0 tool call(s), history 5, 2157 in / 2692 out
## Nell Farrow

### Who they are
- Comes across as: world-weary
- Habit: tilts their head when listening
- Weakness: cannot bear being left out
- Wrong about: thinks all adventurers know one another

### Read it to the table
> In an inn in a major city, a middle-aged human woman tends the counter. Her hair is split neatly in two colours, pale blond on one side and dark brown on the other. She sets a cup down with care and tilts her head to listen. “Sit a moment, if you like. What can I bring you?”

### First meeting
- **You ask for a room or a meal.** She makes sure you have what you need, then names the inn’s posted price. “There, take your time with it.”
- **You say you’re adventurers.** She tilts her head. “You know the others in the trade, surely. Anyone you’ve met lately?”

### Where they stand
She understands you want the name of a fence. She won’t give it: she wants to keep a secret buried.

### How they seem, and what is underneath
**On the surface:** Kind, tired, and quietly attentive.  
**Underneath:** The secret weighs on her; she fears what might happen if it comes to light.

### What wins them over
She starts **Unwilling**; no roll works until the players show they are keeping someone safe.

- **You tell her honestly what you need and respect her boundary.** She offers a fresh cup and gives you time to speak. “You don’t have to make a case to sit here a while.”
- **You show her you’re keeping someone safe.** She gives you the fence’s name. “Please use it to keep them safe. That’s all I ask.”

### What shuts them down
- **You press her about how she lost a tooth.** She looks away. “I can’t talk about that. Could we leave it there?”
- **You’re cruel, or careless with what she loves.** She closes off and keeps the secret buried. “No. I can’t help you with this. Please let it be.”

### Lines for anywhere
- **An odd question:** “You all know one another, don’t you? That’s how adventurers work?”
- **An awkward silence:** “If there’s something you want to say, I’d rather not be the last to know.”
- **Ending the conversation:** “I’ve said what I can. Let me at least send you off with something warm.”

### Afterwards
- **The players didn’t get it:** She leaves a cup of water within reach, but keeps the name to herself.
- **They made an enemy:** She no longer keeps a place for them at the table.

### Checks and results
- **Insight:** Her refusal comes with unease, not a bargaining edge; she seems afraid of what the name might set in motion.
Keep this character? Type save, again (new dice, same scene) or leave.
[app] openai gpt-6-luna
[app] brief {"setting":"an inn in a major city","playersWant":"the name of a fence","difficulty":"Wall","occupation":"innkeeper","characterWants":"to get out of an unpleasant responsibility","obstacle":"Wont","attitude":"frightened","mannerism":"smiles at the wrong moments","weakness":"is easily distracted by gossip","willNotDiscuss":"how much money they have","wrongAbout":"thinks ignoring a problem usually makes it go away","tone":"Serious","race":"goblin","nameLetter":"T","nameSyllables":"2","familyLetter":"P","gender":"Male","age":"Old","look":"multiple scars or tattoos"}
[skill] <scratch>\wt\NpcForge.Console\bin\Debug\net10.0\skills\namer\SKILL.md (1182 chars, 777095a4)
[loop] turn 1: 1 tool call(s), history 3, 422 in / 30 out
[tool] give_name {"syllables":["Tuk","kin"],"family":"Pike"}
[tool]   Accepted: Tukkin Pike.
[loop] turn 2: 0 tool call(s), history 5, 470 in / 20 out
[app] name Tukkin Pike (T, 2, P)
[skill] <scratch>\wt\NpcForge.Console\bin\Debug\net10.0\skills\npc-writer\SKILL.md + tones/Serious.md (7650 chars, d6730c7b)
[loop] turn 1: 1 tool call(s), history 3, 2097 in / 317 out
[tool] lookup_archetype {"occupation":"innkeeper"}
[tool]   A typical innkeeper is busy, watchful, and knows everyone's business.
[loop] turn 2: 0 tool call(s), history 5, 2442 in / 3238 out
## Tukkin Pike

### Who they are
- Comes across as: frightened
- Habit: smiles at the wrong moments
- Weakness: is easily distracted by gossip
- Wrong about: thinks ignoring a problem usually makes it go away

### Read it to the table
> You are in an inn in a major city. An old goblin man, marked by several pale scars across his face and hands, watches you from behind the counter. He gives you a small, misplaced smile, then waits without looking away. “What do you need?”

### First meeting
- **You ask for a room or a meal.** He gives you the rates and waits for your choice. “Rooms and meals are paid for. What do you need?”
- **You mention a piece of city gossip.** His attention slips from the business at hand; he leans in despite himself. “That’s not what I heard. Who told you?”

### Where they stand
He understands that you want the name of a fence. He will not give it while he expects to be held responsible for sending strangers there; he wants the burden of that decision off his shoulders.

### How they seem, and what is underneath
**On the surface:** Careful and watchful, with a smile that appears at the wrong moments.  
**Underneath:** He is afraid of the consequences if the name leads to trouble, and wants someone else to carry the responsibility.

### What wins them over
He starts **Unwilling**; this is a Wall, and no roll works until you give him a reason to believe you will carry the consequences.

- **You ask what it would take.** He keeps his voice low and makes the condition plain. “If this goes wrong, you came by that name without me.”
- **You accept responsibility and agree not to identify him as your source.** He gives you the fence’s name, then watches to see if you keep your word. “Don’t put my name in it.”

### What shuts them down
- **You press him about how much money he has.** His smile disappears. He refuses to answer and ends the conversation. “That isn’t your business.”
- **You threaten him or demand the name again after he refuses.** He steps back from the counter and shuts down the conversation. “Bring this to my door again, and you won’t be served here.”

### Lines for anywhere
- **An odd question:** “Who told you that? I heard a different version.”
- **An awkward silence:** He smiles briefly, then looks toward the door. “That’s all I can say.”
- **Ending the conversation:** He turns back to his work as if the matter has passed. “There’s nothing more to discuss.”

### Afterwards
- **The players didn’t get it:** He withholds the name and will refuse them service if they return.
- **They made an enemy:** He remembers the pressure they put on him and will refuse them service if they return.

### Checks and results
- **Insight:** His misplaced smile fades whenever the fence’s name comes up; he seems afraid of being connected to whatever follows.
- **Perception:** He keeps checking who might overhear when the conversation turns to the fence.
Keep this character? Type save, again (new dice, same scene) or leave.
[app] saved as 1 in <scratch>/roll-again.save.json
```
