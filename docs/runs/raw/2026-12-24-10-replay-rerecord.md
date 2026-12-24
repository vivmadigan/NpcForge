# The replay recording, made again with "The job", "Show it" and temperature 1.6

Captured in Git Bash with `2>&1 | tee`, as docs/runs/README.md says. The answer `save` was piped from a file. Exit code 0, first attempt.
Recorded at `10f3c55` on gpt-6.1-terra, clean tree, built with `dotnet build --no-incremental`. The writer's calls are sent temperature 1.6 with thinking off.
`<scratch>` stands for the run's temporary folder. Tokens: 5,442 in / 799 out. At $1 in and $5 out per million tokens, that is $0.0094. The transcript is `NpcForge.Tests/Fixtures/replay.jsonl`.

```text
[app] recording to <scratch>\rec\NpcForge.Tests\Fixtures\replay.jsonl
[app] dice: seed 1
[app] openai gpt-6.1-terra
[app] brief {"setting":"an inn in a major city","playersWant":"the name of a fence","difficulty":"Wall","occupation":"innkeeper","characterWants":"to keep a secret buried","obstacle":"Wont","attitude":"world-weary","mannerism":"tilts their head when listening","weakness":"cannot bear being left out","willNotDiscuss":"how they lost a tooth","wrongAbout":"thinks all adventurers know one another","tone":"Heartfelt","race":"human","nameLetter":"N","nameSyllables":"1","familyLetter":"F","gender":"Female","age":"MiddleAged","look":"unusual hair colour: two colours, half light and half dark"}
[skill] <scratch>\rec\NpcForge.Console\bin\Debug\net10.0\skills\namer\SKILL.md (1182 chars, 777095a4)
[loop] turn 1: 1 tool call(s), history 3, 421 in / 28 out
[tool] give_name {"syllables":["Nell"],"family":"Frost"}
[tool]   Accepted: Nell Frost.
[loop] turn 2: 0 tool call(s), history 5, 466 in / 7 out
[app] name Nell Frost (N, 1, F)
[skill] <scratch>\rec\NpcForge.Console\bin\Debug\net10.0\skills\npc-writer\SKILL.md + tones/Heartfelt.md (8263 chars, a6eb3302)
[loop] turn 1: 1 tool call(s), history 3, 2253 in / 21 out
[tool] lookup_archetype {"occupation":"innkeeper"}
[tool]   A typical innkeeper is busy, watchful, and knows everyone's business.
[loop] turn 2: 0 tool call(s), history 5, 2302 in / 743 out
## Nell Frost

### Who they are

- **Comes across as:** world-weary
- **Habit:** tilts their head when listening
- **Weakness:** cannot bear being left out

  **Show it:** Nell sets a cup down at the next table as a quiet conversation starts. She lingers with the pot in her hand, then walks on when nobody includes her.

- **Wrong about:** thinks all adventurers know one another

### Read it to the table

> You step into an inn in a major city. Behind the bar, a middle-aged human woman with hair pale on one side and dark on the other carefully wipes down a cup. She looks tired, but gives you a warm smile and sets the cup where you can reach it. She tilts her head, ready to listen. “Welcome in. What can I get you?”

### First meeting

- **Ask for food, drink, or a room.** Nell tends to their order with care and names the price before taking payment. “Come sit down. I’ll get that for you.”
- **Talk with her.** She leans in and tilts her head, glad to be included. “Do tell me the rest. I like to know how a story ends.”

### Where they stand

Nell knows the name of a fence, but won’t share it. She wants to keep a secret buried and fears what revealing the name might set loose; until the players raise it, she doesn’t know what business brought them here.

### How they seem, and what is underneath

**On the surface:** She is kind, even when she looks tired.

**Underneath:** She is afraid the secret won’t stay buried.

### What wins them over

She starts **Unwilling**: no roll can get her to share the name until the players have found a convincing way to keep safe whoever could be hurt by its being known. Then she becomes **Hesitant**; honesty and treating her as a person grant Advantage, while an approach that shuts her down imposes Disadvantage.

- **Include her honestly in conversation.** She relaxes and gives them a little more of her time. “Thank you for telling me.”
- **Find a convincing way to keep the person at risk safe.** Once they have worn her down, she admits there is something she cannot talk about; satisfied that the person will be safe, she reveals the fence’s name. “Please keep them safe, as you promised.”

### What shuts them down

- **Press her about how she lost a tooth.** She stops touching the gap with her tongue and turns back to her work. “I don’t talk about that. Can we leave it?”
- **Treat her cruelly or dismiss the danger to the person at risk.** She listens without interrupting, then shakes her head. “I can’t help with that. Please don’t ask me again.”

### Lines for anywhere

- **An odd question:** “Do you know the other adventurers, then? I thought you all knew one another.”
- **An awkward silence:** “You needn’t talk, if you’re tired. I can bring you some water.”
- **Ending the conversation:** “I’ll leave you to it. Thank you for the company.”

### Afterwards

**They didn’t get it:** Nell keeps a seat free for them.

**They made an enemy:** She removes their cups as soon as they’re finished.

### Checks and results

- **Insight:** Nell is afraid; her hand tightens around a cup when the fence’s name is mentioned.
Keep this character? Type save, again (new dice, same scene) or leave.
[app] saved as 1 in <scratch>/replay.save.json
```
