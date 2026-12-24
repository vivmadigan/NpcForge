# The replay recording, made again on gpt-6.1-terra

Captured in Git Bash with `2>&1 | tee`, as docs/runs/README.md says. The answer `save` was piped from a file. Exit code 0, first attempt.
`<scratch>` stands for the run's temporary folder. Tokens: 5,111 in / 1,236 out. The transcript is `NpcForge.Tests/Fixtures/replay.jsonl`.
`docs/runs/2026-12-24-04-replay-and-roll-again-rerecord.md` sums it up.

```text
[app] recording to <scratch>\wt\NpcForge.Tests\Fixtures\replay.jsonl
[app] dice: seed 1
[app] openai gpt-6.1-terra
[app] brief {"setting":"an inn in a major city","playersWant":"the name of a fence","difficulty":"Wall","occupation":"innkeeper","characterWants":"to keep a secret buried","obstacle":"Wont","attitude":"world-weary","mannerism":"tilts their head when listening","weakness":"cannot bear being left out","willNotDiscuss":"how they lost a tooth","wrongAbout":"thinks all adventurers know one another","tone":"Heartfelt","race":"human","nameLetter":"N","nameSyllables":"1","familyLetter":"F","gender":"Female","age":"MiddleAged","look":"unusual hair colour: two colours, half light and half dark"}
[skill] <scratch>\wt\NpcForge.Console\bin\Debug\net10.0\skills\namer\SKILL.md (1182 chars, 777095a4)
[loop] turn 1: 1 tool call(s), history 3, 421 in / 28 out
[tool] give_name {"syllables":["Nell"],"family":"Frost"}
[tool]   Accepted: Nell Frost.
[loop] turn 2: 0 tool call(s), history 5, 466 in / 7 out
[app] name Nell Frost (N, 1, F)
[skill] <scratch>\wt\NpcForge.Console\bin\Debug\net10.0\skills\npc-writer\SKILL.md + tones/Heartfelt.md (7544 chars, 5b0a00d0)
[loop] turn 1: 1 tool call(s), history 3, 2077 in / 42 out
[tool] lookup_archetype {"occupation":"innkeeper"}
[tool]   A typical innkeeper is busy, watchful, and knows everyone's business.
[loop] turn 2: 0 tool call(s), history 5, 2147 in / 1159 out
## Nell Frost

### Who they are

- **Comes across as:** world-weary
- **Habit:** tilts their head when listening
- **Weakness:** cannot bear being left out
- **Wrong about:** thinks all adventurers know one another

### Read it to the table

> In an inn in a major city, a middle-aged human woman tends the tables. Her hair is white on one side and black on the other. She looks tired, but she sets a chair right for you and tilts her head to listen. “Welcome. Can I get you something?”

### First meeting

- **Ask for food, drink, or a room.** Nell sees to it herself and gives the usual price. “Sit where you’re comfortable. I’ll bring it over.”
- **Mention adventuring.** She pulls up a chair, unwilling to miss the conversation. “You must know the other adventurers. Who have you met?”

### Where they stand

Nell knows the fence’s name, but means to keep it secret. She cares about keeping that confidence and will not give the name to strangers who might put the fence in danger.

### How they seem, and what is underneath

**On the surface:** Kind, attentive, and a little tired.

**Underneath:** She hopes she can keep someone safe by keeping quiet.

### What wins them over

Nell starts **Unwilling**; no roll can change her mind until the players win her over. She becomes **Hesitant** afterward.

- **Show how you will keep the fence safe, and make a costly commitment to it.** Nell gives the DM’s chosen name of the fence. “I need to know you’ll keep them safe. What are you willing to put at risk for that?”
- **Treat her honestly and include her in conversation.** Nell warms to the players and offers a small kindness, such as a better table; this gives Advantage on a later roll, but does not open the secret. “There’s a quieter place by the wall, if you’d like it.”

### What shuts them down

- **Press her about how she lost her tooth.** Nell closes her mouth and turns back to her work; further rolls have Disadvantage. “I’d rather not talk about that, if you don’t mind.”
- **Threaten the fence or treat their safety carelessly.** Nell refuses to discuss the name, and further rolls have Disadvantage. “I can’t help you with that. Will you leave it there?”

### Lines for anywhere

- **Ask an odd question.** She tilts her head. “That’s a new one on me. What made you ask?”
- **Fall into an awkward silence.** She lingers rather than leave herself out. “Have I missed something? You can tell me if I have.”
- **End the conversation.** She straightens the nearest chair. “All right. I’ll be here if you need anything.”

### Afterwards

**The players didn’t get it:** Nell leaves a seat free for them if they return.

**They made an enemy:** She quietly clears away the place she had set for them.

### Checks and results

- **Insight:** When the fence comes up, Nell’s tired expression tightens and her eyes flick toward the door; she is worried for someone.
Keep this character? Type save, again (new dice, same scene) or leave.
[app] saved as 1 in <scratch>/replay.save.json
```
