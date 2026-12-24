# The replay recording, made again after the wording fix

Captured in Git Bash with `2>&1 | tee`, as docs/runs/README.md says. The answer `save` was piped from a file. Exit code 0, first attempt.
`<scratch>` stands for the run's temporary folder. The transcript is
`NpcForge.Tests/Fixtures/replay.jsonl`, and `docs/runs/2026-12-24-03-replay-and-roll-again-rerecord.md` sums it up.

```text
[app] recording to <scratch>\wt\NpcForge.Tests\Fixtures\replay.jsonl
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
[loop] turn 1: 1 tool call(s), history 3, 2113 in / 35 out
[tool] lookup_archetype {"occupation":"innkeeper"}
[tool]   A typical innkeeper is busy, watchful, and knows everyone's business.
[loop] turn 2: 0 tool call(s), history 5, 2176 in / 3213 out
## Nell Farrow

### Who they are
- Comes across as: world-weary
- Habit: tilts their head when listening
- Weakness: cannot bear being left out
- Wrong about: thinks all adventurers know one another

### Read it to the table
> The inn is busy, tucked into a major city’s steady rush. Behind the counter, a middle-aged human woman has hair split neatly down the middle: pale blond on one side, deep brown on the other. She listens to the room with a tired patience, tilting her head as you approach. “Come in. Have you eaten?”

### First meeting
- **Ask for food or a room.** She makes sure they know what the inn offers and its usual price, and finds them a place to sit. “Take your time looking over the menu; there’s no hurry.”
- **Say you’re adventurers.** She tilts her head, taking it for granted they know one another. “You all travel together, then?”

### Where they stand
She understands you want the name of a fence, but not why you want it. She will not help because she is trying to keep a secret buried.

### How they seem, and what is underneath
**On the surface:** Kind, tired, and careful to make room for people.  
**Underneath:** Keeping the secret buried matters to her, and the effort weighs on her.

### What wins them over
She starts **Unwilling**; no roll works until you give her a reason to trust you with the secret.

- **Tell her honestly why you need the name.** She believes you and tells you the fence’s name. “Please keep this between us.”
- **Treat her as a person, not an obstacle.** She lets a little weariness show and gives you a grateful nod. “Thank you for asking me, not just pushing.”

### What shuts them down
- **Press her about how she lost a tooth.** She looks away and gives a kind, firm refusal. “I don’t talk about that. Please.”
- **Treat the secret carelessly or threaten to drag it into the open.** Her warmth goes still. “Please don’t turn something I’m trying to protect into a thing you can simply take.”

### Lines for anywhere
- **An odd question:** “You’re all adventurers, yes? I thought you’d have met before.”
- **An awkward silence:** “If there’s something I ought to know, I’d rather hear it from you.”
- **Ending the conversation:** “I’m sorry. That’s all I can give you tonight.”

### Afterwards
- **They didn’t get it:** She quietly leaves them a place to sit, but says nothing more about the fence.
- **They made an enemy:** She stops checking whether they need anything.

### Checks and results
- **Insight:** Her tiredness gives way to concern when you mention the fence; it points to something she is trying to keep hidden.
Keep this character? Type save, again (new dice, same scene) or leave.
[app] saved as 1 in <scratch>/replay.save.json
```
