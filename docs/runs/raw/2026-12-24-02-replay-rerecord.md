# The replay recording, made again for the new writer

Captured in Git Bash with `2>&1 | tee`, as docs/runs/README.md says. The answer `save` was piped from a file. Exit code 0, first attempt.
`<scratch>` stands for the run's temporary folder. The transcript is
`NpcForge.Tests/Fixtures/replay.jsonl`, and `docs/runs/2026-12-24-02-replay-and-roll-again-rerecord.md` sums it up.

```text
[app] recording to <scratch>\wt\NpcForge.Tests\Fixtures\replay.jsonl
[app] dice: seed 1
[app] openai gpt-6-luna
[app] brief {"setting":"an inn in a major city","playersWant":"the name of a fence","difficulty":"Wall","occupation":"innkeeper","characterWants":"to keep a secret buried","obstacle":"Wont","attitude":"world-weary","mannerism":"tilts their head when listening","weakness":"cannot bear being left out","willNotDiscuss":"how they lost a tooth","wrongAbout":"thinks all adventurers know one another","tone":"Heartfelt","race":"human","nameLetter":"N","nameSyllables":"1","familyLetter":"F","gender":"Female","age":"MiddleAged","look":"unusual hair colour: two colours, half light and half dark"}
[skill] <scratch>\wt\NpcForge.Console\bin\Debug\net10.0\skills\namer\SKILL.md (1182 chars, 777095a4)
[loop] turn 1: 1 tool call(s), history 3, 421 in / 28 out
[tool] give_name {"syllables":["Nell"],"family":"Fenwick"}
[tool]   Accepted: Nell Fenwick.
[loop] turn 2: 0 tool call(s), history 5, 467 in / 8 out
[app] name Nell Fenwick (N, 1, F)
[skill] <scratch>\wt\NpcForge.Console\bin\Debug\net10.0\skills\npc-writer\SKILL.md + tones/Heartfelt.md (7613 chars, f0c36c8d)
[loop] turn 1: 1 tool call(s), history 3, 2091 in / 514 out
[tool] lookup_archetype {"occupation":"innkeeper"}
[tool]   A typical innkeeper is busy, watchful, and knows everyone's business.
[loop] turn 2: 0 tool call(s), history 5, 2633 in / 2412 out
## Nell Fenwick

### Who they are
- Comes across as (attitude): world-weary
- Habit (mannerism): tilts their head when listening
- Weakness (weakness): cannot bear being left out
- Wrong about (wrongAbout): thinks all adventurers know one another

### Read it to the table
> The inn is busy with the noise of a major city beyond its doors. Behind the counter stands Nell, a middle-aged human woman with hair split evenly between pale gold and dark brown. She listens with a weary patience, head tilted, as she sets out clean cups. “Welcome in. Can I get you something to eat or a place to rest?”

### First meeting
- **You ask for food or a room.** She sees to it at the inn’s usual price, then makes sure you have what you need. “Here you are. Take your time.”
- **You make small talk.** She tilts her head, listening closely. “You adventurers all know one another, don’t you? Which of you has been in this city longest?”

### Where they stand
She knows you want the name of a fence. She won’t give it up: she’s trying to keep a secret buried, and giving the name risks bringing it back into the open.

### How they seem, and what is underneath
**On the surface:** Kind, though tired, and glad to see you fed and settled.  
**Underneath:** Keeping the secret buried has worn her down, but she is still holding on.

### What wins them over
She starts **Unwilling**; no roll works until the players earn her trust by being honest, treating her as a person, or showing they mean to keep someone safe.

- **You tell her plainly why you need the name and show you’ll take care with it.** She listens, head tilted, then asks you to show her you mean what you say. “I need to know someone won’t be hurt by this.”
- **You show her someone will be kept safe.** She gives you the fence’s name, though it costs her to speak it. “Please don’t make me wish I’d kept quiet.”

### What shuts them down
- **You press her about how she lost a tooth.** She looks away and won’t answer. “I don’t talk about that. Please.”
- **You treat what she’s protecting as something you can simply take.** She gently ends the conversation. “No. I can’t help you with this.”

### Lines for anywhere
- **An odd question:** “You’ve all met before, then? I’m trying to keep up.”
- **An awkward silence:** She tilts her head, waiting a moment before she speaks. “You don’t have to fill every quiet space.”
- **Ending the conversation:** She gathers the cups and gives you a small, tired smile. “I hope you find what you need.”

### Afterwards
- **The players didn’t get it:** She leaves a clean cup at their table in case they want to stay a little longer.
- **They made an enemy:** She remembers their faces and quietly stops saving them a place.

### Checks and results
- **Insight:** She’s afraid of what speaking the name might stir up; her hands still when you ask about the fence.
- **Perception:** Nothing in the room or the people in it stands out as worth investigating.
Keep this character? Type save, again (new dice, same scene) or leave.
[app] saved as 1 in <scratch>/replay.save.json
```
