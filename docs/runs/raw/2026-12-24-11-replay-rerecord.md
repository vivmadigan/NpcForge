# The replay recording, made again with "Show it" and the pitch as block quotes

Captured in Git Bash with `2>&1 | tee`, as docs/runs/README.md says. The answer `save` was piped from a file. Exit code 0, first attempt.
Recorded at `4ab6d89` on gpt-6.1-terra, clean tree, built with `dotnet build --no-incremental`. The writer's calls are sent temperature 1.6 with thinking off.
`<scratch>` stands for the run's temporary folder. Tokens: 5,484 in / 760 out. At $1 in and $5 out per million tokens, that is $0.0093. The transcript is `NpcForge.Tests/Fixtures/replay.jsonl`.

```text
[app] recording to <scratch>\wt\NpcForge.Tests\Fixtures\replay.jsonl
[app] dice: seed 1
[app] openai gpt-6.1-terra
[app] brief {"setting":"an inn in a major city","playersWant":"the name of a fence","difficulty":"Wall","occupation":"innkeeper","characterWants":"to keep a secret buried","obstacle":"Wont","attitude":"world-weary","mannerism":"tilts their head when listening","weakness":"cannot bear being left out","willNotDiscuss":"how they lost a tooth","wrongAbout":"thinks all adventurers know one another","tone":"Heartfelt","race":"human","nameLetter":"N","nameSyllables":"1","familyLetter":"F","gender":"Female","age":"MiddleAged","look":"unusual hair colour: two colours, half light and half dark"}
[skill] <scratch>\wt\NpcForge.Console\bin\Debug\net10.0\skills\namer\SKILL.md (1182 chars, 777095a4)
[loop] turn 1: 1 tool call(s), history 3, 421 in / 28 out
[tool] give_name {"syllables":["Nell"],"family":"Fletcher"}
[tool]   Accepted: Nell Fletcher.
[loop] turn 2: 0 tool call(s), history 5, 466 in / 7 out
[app] name Nell Fletcher (N, 1, F)
[skill] <scratch>\wt\NpcForge.Console\bin\Debug\net10.0\skills\npc-writer\SKILL.md + tones/Heartfelt.md (8345 chars, 9b60be09)
[loop] turn 1: 1 tool call(s), history 3, 2274 in / 21 out
[tool] lookup_archetype {"occupation":"innkeeper"}
[tool]   A typical innkeeper is busy, watchful, and knows everyone's business.
[loop] turn 2: 0 tool call(s), history 5, 2323 in / 704 out
## Nell Fletcher

### Who they are

- **Comes across as:** world-weary
- **Habit:** tilts their head when listening
- **Weakness:** cannot bear being left out

  **Show it:**
  > Nell pauses while wiping a table as a conversation at the next one drops to a murmur. Her smile fades, and she wipes the same spot again.

- **Wrong about:** thinks all adventurers know one another

### Read it to the table

> You enter an inn in the major city, where a middle-aged human woman is setting the tables with care. Her hair is divided into two colors: one half pale blond, the other dark brown. She looks tired as she turns toward you, but her smile is warm and she tilts her head to listen. “Come in. Can I get you something?”

### First meeting

- **Ask for food, drink, or a room:** Nell offers what the inn has and tells you the price before serving you. “Shall I find you somewhere comfortable?”
- **Stay and talk:** She makes time between tasks, glad of company. “Are there friends of yours in the city?”

### Where they stand

Nell knows the fence’s name, but she won’t give it to strangers: keeping it buried is how she means to keep the fence safe. She knows nothing about the players’ reasons for asking.

### How they seem, and what is underneath

**On the surface:** She is kind, even when she is tired.  
**Underneath:** She is afraid that giving up the name will put someone in danger.

### What wins them over

Nell starts **Unwilling**; no roll can change her mind until the players show her that the fence will be safe.

- **Show how you’ll keep the fence safe:** Nell becomes **Hesitant** and can reveal the name if persuaded. “Please take care that nobody gets hurt.”
- **Speak honestly and ask after her:** She offers a little more time and attention, with Advantage on an appropriate check. “I can sit with you a while. What would you like to know?”

### What shuts them down

- **Press her about the tooth she lost:** Her hand rises to her mouth; further social checks are at Disadvantage. “I’m not ready to talk about that. Could we leave it be?”
- **Treat the fence’s safety carelessly:** Nell’s warmth doesn’t disappear, but her answer holds; further social checks are at Disadvantage. “I can’t help with that. Please don’t ask me again.”

### Lines for anywhere

- **An odd question:** “You’re adventurers, aren’t you? Which of the others do you know?”
- **An awkward silence:** “I don’t mind sitting quietly. I’d rather not be sent away, though.”
- **Ending the conversation:** “It’s been a long day, but I’m glad you stopped to talk.”

### Afterwards

- **The players didn’t get the name:** Nell keeps a seat free for them.
- **They made an enemy:** Nell clears that seat away.

### Checks and results

- **Insight:** When the fence comes up, Nell’s fingers tighten around her cloth; she is frightened for someone.
- **Perception:** Nell keeps glancing toward the murmuring table as she works; she wants to be included in the conversation.
Keep this character? Type save, again (new dice, same scene) or leave.
[app] saved as 1 in <scratch>/replay.save.json
```
