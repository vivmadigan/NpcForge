# The roll-again recording, made again for the new writer

Captured in Git Bash with `2>&1 | tee`, as docs/runs/README.md says. The answers `again` then `save` were piped from a file. Exit code 0, first attempt.
`<scratch>` stands for the run's temporary folder. The transcript is
`NpcForge.Tests/Fixtures/roll-again.jsonl`, and `docs/runs/2026-12-24-02-replay-and-roll-again-rerecord.md` sums it up.

```text
[app] recording to <scratch>\wt\NpcForge.Tests\Fixtures\roll-again.jsonl
[app] dice: seed 1
[app] openai gpt-6-luna
[app] brief {"setting":"an inn in a major city","playersWant":"the name of a fence","difficulty":"Wall","occupation":"innkeeper","characterWants":"to keep a secret buried","obstacle":"Wont","attitude":"world-weary","mannerism":"tilts their head when listening","weakness":"cannot bear being left out","willNotDiscuss":"how they lost a tooth","wrongAbout":"thinks all adventurers know one another","tone":"Heartfelt","race":"human","nameLetter":"N","nameSyllables":"1","familyLetter":"F","gender":"Female","age":"MiddleAged","look":"unusual hair colour: two colours, half light and half dark"}
[skill] <scratch>\wt\NpcForge.Console\bin\Debug\net10.0\skills\namer\SKILL.md (1182 chars, 777095a4)
[loop] turn 1: 1 tool call(s), history 3, 421 in / 28 out
[tool] give_name {"syllables":["Nell"],"family":"Fairchild"}
[tool]   Accepted: Nell Fairchild.
[loop] turn 2: 0 tool call(s), history 5, 467 in / 8 out
[app] name Nell Fairchild (N, 1, F)
[skill] <scratch>\wt\NpcForge.Console\bin\Debug\net10.0\skills\npc-writer\SKILL.md + tones/Heartfelt.md (7613 chars, f0c36c8d)
[loop] turn 1: 1 tool call(s), history 3, 2091 in / 812 out
[tool] lookup_archetype {"occupation":"innkeeper"}
[tool]   A typical innkeeper is busy, watchful, and knows everyone's business.
[loop] turn 2: 0 tool call(s), history 5, 2931 in / 2706 out
## Nell Fairchild

### Who they are
- Comes across as: world-weary
- Habit: tilts their head when listening
- Weakness: cannot bear being left out
- Wrong about: thinks all adventurers know one another

### Read it to the table
> In an inn in a major city, a middle-aged human woman watches the room with tired kindness. Her hair is split into two even halves, one pale blond and one deep brown. As you approach, she tilts her head to listen. “Evening. Can I get you a room or a meal?”

### First meeting
- **You ask for a room or a meal.** She makes sure you have what you need and quotes the inn’s usual price. “Come in out of the crush. What would suit you?”
- **You discuss your business among yourselves and leave her out.** She offers to give you privacy, but checks whether you still need her. “I can step away. Just let me know if I’m still useful.”

### Where they stand
She understands you want the name of a fence, but not why. She wants to keep the secret buried because she cares about protecting what it touches.

### How they seem, and what is underneath
**On the surface:** Kind, with the patience of someone who has spent a long time listening.  
**Underneath:** She is afraid that bringing the secret into the open will hurt what she is trying to protect.

### What wins them over
She starts **Unwilling**; no roll works until you give her a reason to trust you with the secret.

- **You’re honest about why you need the name and show you’ll keep someone safe.** She listens, then gives you the fence’s name. “It’s [the fence’s name]. Please keep it buried.”
- **You treat her like a person, not a lock to pick.** Her shoulders ease, though she still needs proof the secret won’t be spread. “Tell me what you’ll do with it. I need to know before I say it.”

### What shuts them down
- **You press her about how she lost a tooth.** She closes the subject gently and won’t be moved. “I don’t talk about that. Please.”
- **You treat the secret carelessly or make light of what it could put at risk.** She withdraws her offer. “I’m sorry. I can’t help you with this.”

### Lines for anywhere
- **An odd question:** “You all know one another from the road, don’t you?”
- **An awkward silence:** She tilts her head, waiting without rushing you. “Take your time.”
- **Ending the conversation:** “All right. I hope you find what you need, and that it brings you somewhere good.”

### Afterwards
- **The players didn’t get it:** She leaves a clean cup on the table in case they come back.
- **They made an enemy:** She keeps the door open to them as guests, but won’t offer them another confidence.

### Checks and results
- **Insight:** She seems worried when the request turns toward the fence’s name; the way she hesitates suggests the silence matters beyond this conversation.
Keep this character? Type save, again (new dice, same scene) or leave.
[app] openai gpt-6-luna
[app] brief {"setting":"an inn in a major city","playersWant":"the name of a fence","difficulty":"Wall","occupation":"innkeeper","characterWants":"to get out of an unpleasant responsibility","obstacle":"Wont","attitude":"frightened","mannerism":"smiles at the wrong moments","weakness":"is easily distracted by gossip","willNotDiscuss":"how much money they have","wrongAbout":"thinks ignoring a problem usually makes it go away","tone":"Serious","race":"goblin","nameLetter":"T","nameSyllables":"2","familyLetter":"P","gender":"Male","age":"Old","look":"multiple scars or tattoos"}
[skill] <scratch>\wt\NpcForge.Console\bin\Debug\net10.0\skills\namer\SKILL.md (1182 chars, 777095a4)
[loop] turn 1: 1 tool call(s), history 3, 422 in / 31 out
[tool] give_name {"syllables":["Tov","rik"],"family":"Piketooth"}
[tool]   Accepted: Tovrik Piketooth.
[loop] turn 2: 0 tool call(s), history 5, 473 in / 9 out
[app] name Tovrik Piketooth (T, 2, P)
[skill] <scratch>\wt\NpcForge.Console\bin\Debug\net10.0\skills\npc-writer\SKILL.md + tones/Serious.md (7576 chars, 83f16711)
[loop] turn 1: 1 tool call(s), history 3, 2077 in / 46 out
[tool] lookup_archetype {"occupation":"innkeeper"}
[tool]   A typical innkeeper is busy, watchful, and knows everyone's business.
[loop] turn 2: 0 tool call(s), history 5, 2151 in / 3002 out
## Tovrik Piketooth

### Who they are
- Comes across as: frightened
- Habit: smiles at the wrong moments
- Weakness: is easily distracted by gossip
- Wrong about: thinks ignoring a problem usually makes it go away

### Read it to the table
> In an inn in a major city, an old male goblin stands behind the counter, his face and hands marked by multiple scars. He watches you carefully, smiling at a moment that doesn’t call for it. “What do you need?”

### First meeting
- **You ask for a room or a meal.** He gives you the inn’s usual service and tells you its price. “A room or a meal?”
- **You mention a bit of gossip.** He turns his attention to you despite himself, then catches himself and looks back to the work at hand. “Who told you that?”

### Where they stand
Tovrik knows the name of a fence, but refuses to give it while he fears being tied to the consequences. He wants someone else to take the unpleasant responsibility now resting on him; he won’t help unless the players give him reason to believe they can keep the danger off him.

### How they seem, and what is underneath
**On the surface:** He stays watchful and answers only what he’s asked.  
**Underneath:** Fear is pressing him to let someone else carry the burden, but speaking could make things worse for him.

### What wins them over
Tovrik starts **Unwilling**; no roll works until the players give him reason to believe they’ll take the risk of his involvement off his hands.

- **You show you’ll accept the consequences and keep him out of it.** He gives you the fence’s name, quietly. “Don’t bring my name into it.”
- **You show you can take the responsibility from him without exposing him.** He gives you the fence’s name. “That’s all I can give you.”

### What shuts them down
- **You press him for the name without addressing what it could cost him.** He closes up and gives you nothing. “No.”
- **You ask how much money he has.** He stops answering and turns back to his work. “That’s not your business.”

### Lines for anywhere
- **An odd question:** He smiles at the wrong moment. “Why ask me that?”
- **An awkward silence:** Gossip catches his attention; he leans closer before remembering himself. “Go on.”
- **Ending the conversation:** He turns away, trying to leave the matter untouched. “We’re finished here.”

### Afterwards
- **The players didn’t get it:** The name stays withheld, and they leave without that lead.
- **They made an enemy:** Tovrik remembers the pressure and refuses to help them again; they lose a place to buy rooms or meals.

### Checks and results
- **Insight:** He is frightened; his misplaced smile returns when the players press for the name. They can tell that addressing what the answer might cost him may matter more than pressing harder.
Keep this character? Type save, again (new dice, same scene) or leave.
[app] saved as 1 in <scratch>/roll-again.save.json
```
