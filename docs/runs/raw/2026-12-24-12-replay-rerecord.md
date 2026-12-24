# The replay recording, made again with "Show it" never saying the name

Captured in Git Bash with `2>&1 | tee`, as docs/runs/README.md says. The answer `save` was piped from a file. Exit code 0, first attempt.
Recorded at `59c15c1` on gpt-6.1-terra, clean tree, built with `dotnet build --no-incremental`. The writer's calls are sent temperature 1.6 with thinking off.
`<scratch>` stands for the run's temporary folder. Tokens: 5,494 in / 735 out. At $1 in and $5 out per million tokens, that is $0.0092. The transcript is `NpcForge.Tests/Fixtures/replay.jsonl`.

```text
[app] recording to <scratch>\rec\NpcForge.Tests\Fixtures\replay.jsonl
[app] dice: seed 1
[app] openai gpt-6.1-terra
[app] brief {"setting":"an inn in a major city","playersWant":"the name of a fence","difficulty":"Wall","occupation":"innkeeper","characterWants":"to keep a secret buried","obstacle":"Wont","attitude":"world-weary","mannerism":"tilts their head when listening","weakness":"cannot bear being left out","willNotDiscuss":"how they lost a tooth","wrongAbout":"thinks all adventurers know one another","tone":"Heartfelt","race":"human","nameLetter":"N","nameSyllables":"1","familyLetter":"F","gender":"Female","age":"MiddleAged","look":"unusual hair colour: two colours, half light and half dark"}
[skill] <scratch>\rec\NpcForge.Console\bin\Debug\net10.0\skills\namer\SKILL.md (1182 chars, 777095a4)
[loop] turn 1: 1 tool call(s), history 3, 421 in / 28 out
[tool] give_name {"syllables":["Nell"],"family":"Fletcher"}
[tool]   Accepted: Nell Fletcher.
[loop] turn 2: 0 tool call(s), history 5, 466 in / 7 out
[app] name Nell Fletcher (N, 1, F)
[skill] <scratch>\rec\NpcForge.Console\bin\Debug\net10.0\skills\npc-writer\SKILL.md + tones/Heartfelt.md (8366 chars, fed76a4e)
[loop] turn 1: 1 tool call(s), history 3, 2279 in / 21 out
[tool] lookup_archetype {"occupation":"innkeeper"}
[tool]   A typical innkeeper is busy, watchful, and knows everyone's business.
[loop] turn 2: 0 tool call(s), history 5, 2328 in / 679 out
## Nell Fletcher

### Who they are

- **Comes across as:** world-weary
- **Habit:** tilts their head when listening
- **Weakness:** cannot bear being left out

  **Show it:**
  > As she wipes down a table, a scrap of conversation drifts across the room. Her cloth slows, and she leans a little closer.

- **Wrong about:** thinks all adventurers know one another

### Read it to the table

> In the inn, a middle-aged human woman with hair half pale blond and half dark brown sets a clean cup on the counter for you. She looks tired, but makes sure the cup is steady before tilting her head to listen. “Welcome in. What can I get you?”

### First meeting

- **Ask for a drink.** She pours one carefully and offers a place to sit. “A copper for ale, and take whichever table suits you.”
- **Make friendly conversation.** She tilts her head and draws up a chair for you. “Have you seen any of the other adventurers lately? You all seem to find one another.”

### Where they stand

Nell knows the name of a fence, but she won’t give it to strangers: she cares about keeping a secret buried. She doesn’t know what business brings the players to her.

### How they seem, and what is underneath

**On the surface:** Nell is kind, even when she looks worn out.  
**Underneath:** She hopes the secret she’s protecting will stay buried.

### What wins them over

She starts **Unwilling**; no roll can change her mind until the players give her a convincing way to keep the secret safe. Then she becomes **Hesitant**, with Advantage for an approach that wins her over.

- **Speak honestly and include her in the conversation.** She pulls up a chair and gives the players time. “Thank you for telling me. What would you like to know?”
- **Show how the secret will be kept safe.** She reveals the fence’s name, but makes clear what she needs in return. “Please keep what I’ve told you to yourselves. Can you promise me that?”

### What shuts them down

- **Press her about how she lost a tooth.** She covers the gap for a moment, then returns to her work. “I’d rather leave that be. Could we talk about something else?”
- **Threaten her or treat the secret carelessly.** She sets down her cloth and refuses to discuss the fence. “I can’t help you with that. Would you please leave it alone?”

### Lines for anywhere

- **An odd question:** “Would your adventurer friends know about that, do you think?”
- **An awkward silence:** She tilts her head. “Did I miss something?”
- **Ending the conversation:** “It’s been a long day, but I’m glad you stopped a while.”

### Afterwards

If they didn’t get the name, Nell keeps a table ready in case they return.

If they made an enemy, she quietly puts their cups away.

### Checks and results

- **Insight:** Nell is anxious when the fence comes up; her hand pauses on the cup she’s cleaning whenever the players ask about the name.
Keep this character? Type save, again (new dice, same scene) or leave.
[app] saved as 1 in <scratch>/out/replay.save.json
```
