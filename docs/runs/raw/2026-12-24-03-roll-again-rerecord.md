# The roll-again recording, made again after the wording fix

Captured in Git Bash with `2>&1 | tee`, as docs/runs/README.md says. The answers `again` then `save` were piped from a file. Exit code 0, first attempt.
`<scratch>` stands for the run's temporary folder. The transcript is
`NpcForge.Tests/Fixtures/roll-again.jsonl`, and `docs/runs/2026-12-24-03-replay-and-roll-again-rerecord.md` sums it up.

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
[skill] <scratch>\wt\NpcForge.Console\bin\Debug\net10.0\skills\npc-writer\SKILL.md + tones/Heartfelt.md (7687 chars, ddc444e2)
[loop] turn 1: 1 tool call(s), history 3, 2113 in / 886 out
[tool] lookup_archetype {"occupation":"innkeeper"}
[tool]   A typical innkeeper is busy, watchful, and knows everyone's business.
[loop] turn 2: 0 tool call(s), history 5, 3027 in / 2923 out
## Nell Farrow

### Who they are
- Comes across as: world-weary
- Habit: tilts their head when listening
- Weakness: cannot bear being left out
- Wrong about: thinks all adventurers know one another

### Read it to the table
> In a major-city inn, a middle-aged human woman with one half of her hair pale blond and the other dark brown listens with her head tilted. She welcomes you with the worn patience of someone who has seen many long days, but still makes room for you. “Come in, if you need a place to sit.”

### First meeting
- **You ask for a room or a meal.** She offers both for the inn’s usual charge. “There’s a quiet table free, too, if that would help.”
- **You pause at the door.** She makes space at the counter and asks, “Would you like something warm?”

### Where they stand
She knows only that you want the name of a fence, not why. She won’t give it: she wants to keep a secret buried.

### How they seem, and what is underneath
**On the surface:** Kind, tired, and patient with strangers.  
**Underneath:** She hopes to be included, and feels the sting when people treat her like she doesn’t belong.

### What wins them over
She starts **Unwilling**; no roll works until something earns her trust.

- **You speak honestly and treat her as a person, not just a source.** She gives you the fence’s name. “Please use it carefully. That’s all I’m asking.”
- **You show that you’ll keep someone safe.** She gives you the fence’s name. “I’m trusting you with this. Please don’t make me wish I hadn’t.”

### What shuts them down
- **You press her for the name before winning her over.** She gently turns the question aside. “I hear you. I can’t give you that name.”
- **You press her about how she lost a tooth.** She looks away. “I don’t talk about that. Please.”

### Lines for anywhere
- **An odd question:** “You know the other adventurers, then?”
- **An awkward silence:** “You don’t have to fill the quiet. I can sit with it.”
- **Ending the conversation:** “All right. I hope you find what you need.”

### Afterwards
- **The players didn’t get it:** She leaves a cup of water where they can reach it.
- **They made an enemy:** She turns the spare chair toward another guest.

### Checks and results
- **Insight:** She seems more hurt than angry when excluded, and listens more closely when treated as part of the conversation.
Keep this character? Type save, again (new dice, same scene) or leave.
[app] openai gpt-6-luna
[app] brief {"setting":"an inn in a major city","playersWant":"the name of a fence","difficulty":"Wall","occupation":"innkeeper","characterWants":"to get out of an unpleasant responsibility","obstacle":"Wont","attitude":"frightened","mannerism":"smiles at the wrong moments","weakness":"is easily distracted by gossip","willNotDiscuss":"how much money they have","wrongAbout":"thinks ignoring a problem usually makes it go away","tone":"Serious","race":"goblin","nameLetter":"T","nameSyllables":"2","familyLetter":"P","gender":"Male","age":"Old","look":"multiple scars or tattoos"}
[skill] <scratch>\wt\NpcForge.Console\bin\Debug\net10.0\skills\namer\SKILL.md (1182 chars, 777095a4)
[loop] turn 1: 1 tool call(s), history 3, 422 in / 31 out
[tool] give_name {"syllables":["Tob","bin"],"family":"Piketooth"}
[tool]   Accepted: Tobbin Piketooth.
[loop] turn 2: 0 tool call(s), history 5, 472 in / 9 out
[app] name Tobbin Piketooth (T, 2, P)
[skill] <scratch>\wt\NpcForge.Console\bin\Debug\net10.0\skills\npc-writer\SKILL.md + tones/Serious.md (7650 chars, d6730c7b)
[loop] turn 1: 1 tool call(s), history 3, 2098 in / 36 out
[tool] lookup_archetype {"occupation":"innkeeper"}
[tool]   A typical innkeeper is busy, watchful, and knows everyone's business.
[loop] turn 2: 0 tool call(s), history 5, 2162 in / 3377 out
## Tobbin Piketooth

### Who they are
- Comes across as: frightened
- Habit: smiles at the wrong moments
- Weakness: is easily distracted by gossip
- Wrong about: thinks ignoring a problem usually makes it go away

### Read it to the table
> In an inn in a major city, an old male goblin stands behind the counter, several scars crossing his cheeks and hands. He watches you carefully, glancing toward the door; a brief smile appears at a moment that does not call for one. “What do you need?”

### First meeting
- **You ask for a room or a meal.** He names what the inn can provide and points to the posted rate. “A room is available. The rate is on the board.”
- **You mention a rumor.** He catches on despite himself, leaning in before he remembers to be cautious. “Wait—who told you that?”

### Where they stand
Once you ask for a fence’s name, he understands what you want. He could give it, but won’t: he believes doing so would keep him tied to an unpleasant responsibility and whatever consequences follow. He hopes refusing will make the problem pass.

### How they seem, and what is underneath
**On the surface:** Controlled and watchful, with a smile that sometimes lands at the wrong moment.  
**Underneath:** He is frightened of being pulled further into something he wants to escape.

### What wins them over
He starts **Unwilling**; no roll works until you give him a credible reason to believe you will take the responsibility off his hands.

- **You accept responsibility for what follows and promise to keep him out of it.** He watches your face, then gives you the fence’s name. “You carry it from here. Don’t bring my name into it.”
- **You show him that refusing will not make the problem go away, and offer a concrete way to leave him uninvolved.** His smile fades; he listens, but wants to know what you will do next. “Tell me how this ends without coming back to my door.”

### What shuts them down
- **You press him about how much money he has.** His expression closes; he refuses to discuss it. “That isn’t part of this.”
- **You demand the name without addressing what it could cost him.** He ends the conversation and tells you to leave him alone. “No. You’ve heard my answer.”

### Lines for anywhere
- **An odd question:** **You ask about city gossip.** He is briefly distracted, then looks wary again. “What have you heard today?”
- **An awkward silence:** **You let the silence sit.** He gives a strained smile and looks toward the door. “Are we done?”
- **Ending the conversation:** **You turn to go.** He lets you leave without another word.

### Afterwards
- **They didn’t get it:** He gives no name, and refuses to discuss the matter with them again, even if they return.
- **They made an enemy:** He refuses them lodging or service on any later visit.

### Checks and results
- **Insight:** He is frightened. When the request comes up, his smile arrives too quickly and his eyes keep returning to the door.
Keep this character? Type save, again (new dice, same scene) or leave.
[app] saved as 1 in <scratch>/roll-again.save.json
```
