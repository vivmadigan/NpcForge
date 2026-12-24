# Writer rewrite, test 2: the inn

Commit `8a1b899`. Captured in Git Bash with the character (stdout) and the trace (stderr) in separate
files, so this record keeps each stream whole but not how the two interleaved. `<scratch>` stands for
the run's temporary folder. The scene, `yes` and `save` were piped from a file. Exit code 0.
`docs/runs/2026-12-24-01-writer-rewrite-checks.md` sums it up.

## The input

```text
chat i am looking for a scene where my players are trying to find information about kids that have been gone missing lately. They walk into a busy inn where the mood is completely different from the rest of the town. Everybody here is drinking and having a good time. This inn is doing well. The innkeeper has a secret, he saw a hag luring a child into the woods, about a half a days ride from the village. The hag saw him too... She placed a spell on his inn to lure customers in and make them forget the troubles on them, and in return. He says nothing. If he does talk about her or the kids to anyone... the had said a curse will be placed on him and his family and his friends. So he doesnt want to talk about her unless there is no other choice. He was going out of business before the hag cast this spell on the inn.
yes
save
```

## The character

```text
## Snikko Vex

### Who they are

- **Comes across as:** trying hard to sound professional
- **Habit:** finds something to fiddle with
- **Weakness:** is easily tempted by food or drink
- **Wrong about:** believes they are an excellent liar

### Read it to the table

> You enter a busy inn, full of drinking and laughter. An old male goblin in armor made from mismatched metal plates carefully sets a clean cup at an empty place. He straightens the cup twice, then looks up at you. “Welcome. Please, come in and sit down.”

### First meeting

Snikko welcomes strangers warmly, speaking with practiced formality and making sure they have somewhere to sit.

- **Ask about the inn.** He checks that your cup is clean. “We’ve been busy. I’m pleased to have a place ready for you.”
- **Offer him a taste of food or drink.** He accepts readily and finds you a better table. “Oh, that’s good. Would you be more comfortable over here?”

### Where they stand

Until the players tell him, Snikko doesn’t know they’re looking for missing children. He saw a hag lure a child into the woods, about half a day’s ride from the village. She saw him and enchanted his failing inn to draw customers and make them forget their troubles; she warned that speaking about her or the children would bring a curse on him, his family and his friends.

He refuses because he cares for them. He is also setting aside money for something he has his eye on, but it matters less to him than their safety.

### How they seem, and what is underneath

**On the surface:** Kind and determined to be a properly professional host.

**Underneath:** He is afraid for the people he loves.

### What wins them over

Snikko starts **Unwilling**; no roll can persuade him to speak until the players show him there is no other choice and offer a credible way to keep his family and friends safe, after which he becomes **Hesitant**.

- **Give him a reason to believe silence will put others in danger, and offer protection.** He admits he has been keeping something back, then shares what he saw if persuaded. “I saw where she took a child. It was in the woods, about half a day’s ride from the village.”
- **Speak honestly and treat him as a person.** Once he is Hesitant, he listens with gratitude; a relevant roll has Advantage. “Thank you for asking what this means for us.”

### What shuts them down

- **Threaten him or the people he loves.** He asks the players to leave, kindly but firmly. “Please go. I won’t help you hurt them.”
- **Press carelessly for answers before offering safety.** He fiddles with a cup and attempts a reassuring smile; once he is Hesitant, a relevant roll has Disadvantage. “Everything’s quite all right here. I’m sure of it.”

### Lines for anywhere

- “I’ll bring you another cup. This one has a chip.”
- “Is that something warm you’ve got there? I’d be glad of a taste.”
- “I can put that away for safekeeping. I’m very good at keeping things out of sight.”

### Afterwards

- **They didn’t get it:** He keeps their table clean, in case they return.
- **They made an enemy:** He quietly stops setting a place for them.

### Checks and results

The DM sets the DCs.

- **Insight:** Snikko is frightened; his composure falters when the conversation turns toward the town’s troubles.
- **Perception:** The inn’s cheerful patrons seem untouched by the worry elsewhere in town.
- **Investigation:** A closer look at the inn’s accounts shows that business was failing before its recent turnaround.
- **Arcana:** Magic in the inn draws customers and eases their troubles from their minds.
```

## The trace

```text
[app] dice: seed 7
Describe the scene in one go: where the players are, who they meet, what they want from that person, and anything you already know about them. Press Enter when you are done.
> [skill] <scratch>\new\NpcForge.Console\bin\Debug\net10.0\skills\scene-interviewer\SKILL.md (5888 chars, 777e1db2)
[loop] turn 1: 6 tool call(s), history 3, 1804 in / 964 out
[tool] record_answer {"field":"setting","value":"a busy inn","quote":"They walk into a busy inn where the mood is completely different"}
[tool]   Recorded setting = "a busy inn" (the GM's words).
[tool] record_answer {"field":"playersWant","value":"information about kids that have been gone missing lately","quote":"my players are trying to find information about kids that have been gone missing lately"}
[tool]   Rejected: the quote for playersWant must be one sentence of at most 12 words. Quote only the words that say it.
[tool] record_answer {"field":"occupation","value":"innkeeper","quote":"The innkeeper has a secret, he saw a hag luring a child"}
[tool]   Recorded occupation = "innkeeper" (the GM's words).
[tool] record_answer {"field":"obstacle","value":"Wont","quote":"he doesnt want to talk about her"}
[tool]   Recorded obstacle = "Wont" (inferred).
[tool] record_answer {"field":"willNotDiscuss","value":"her","quote":"he doesnt want to talk about her"}
[tool]   Recorded willNotDiscuss = "her" (the GM's words).
[tool] record_answer {"field":"gender","value":"Male","quote":"The innkeeper has a secret, he saw a hag luring a child"}
[tool]   Recorded gender = "Male" (inferred).
[loop] turn 2: 1 tool call(s), history 10, 2912 in / 43 out
[tool] record_answer {"field":"playersWant","value":"information about kids that have been gone missing lately","quote":"information about kids that have been gone missing lately"}
[tool]   Recorded playersWant = "information about kids that have been gone missing lately" (the GM's words).
[loop] turn 3: 0 tool call(s), history 12, 2987 in / 6 out
[interview] Done.

Here is the character so far. Nothing is rolled until you say yes.

  setting: a busy inn   [my words]
    from "They walk into a busy inn where the mood is completely different"
    in   "They walk into a busy inn where the mood is completely different from the rest of the town."

  playersWant: information about kids that have been gone missing lately   [my words]
    from "information about kids that have been gone missing lately"
    in   "chat i am looking for a scene where my players are trying to find information about kids that have been gone missing lately."

  occupation: innkeeper   [my words]
    from "The innkeeper has a secret, he saw a hag luring a child"
    in   "The innkeeper has a secret, he saw a hag luring a child into the woods, about a half a days ride from the village."

  difficulty: [rolled]
    nothing recorded, so the dice pick it after your yes

  characterWants: [rolled]
    nothing recorded, so the dice pick it after your yes

  obstacle: Wont   [inferred]
    from "he doesnt want to talk about her"
    in   "So he doesnt want to talk about her unless there is no other choice."

  attitude: [rolled]
    nothing recorded, so the dice pick it after your yes

  mannerism: [rolled]
    nothing recorded, so the dice pick it after your yes

  weakness: [rolled]
    nothing recorded, so the dice pick it after your yes

  willNotDiscuss: her   [my words]
    from "he doesnt want to talk about her"
    in   "So he doesnt want to talk about her unless there is no other choice."

  wrongAbout: [rolled]
    nothing recorded, so the dice pick it after your yes

  tone: [rolled]
    nothing recorded, so the dice pick it after your yes

  race: [rolled]
    nothing recorded, so the dice pick it after your yes

  nameLetter: [rolled]
    nothing recorded, so the dice pick it after your yes

  nameSyllables: [rolled]
    nothing recorded, so the dice pick it after your yes

  familyLetter: [rolled]
    nothing recorded, so the dice pick it after your yes

  gender: Male   [inferred]
    from "The innkeeper has a secret, he saw a hag luring a child"
    in   "The innkeeper has a secret, he saw a hag luring a child into the woods, about a half a days ride from the village."

  age: [rolled]
    nothing recorded, so the dice pick it after your yes

  look: [rolled]
    nothing recorded, so the dice pick it after your yes

Roll this character? Type yes to roll it. Anything else stops without rolling. [app] openai gpt-6.1-terra
[app] brief {"setting":"a busy inn","playersWant":"information about kids that have been gone missing lately","difficulty":"SomeWork","occupation":"innkeeper","characterWants":"to afford something they have their eye on","obstacle":"Wont","attitude":"trying hard to sound professional","mannerism":"finds something to fiddle with","weakness":"is easily tempted by food or drink","willNotDiscuss":"her","wrongAbout":"believes they are an excellent liar","tone":"Heartfelt","race":"goblin","nameLetter":"S","nameSyllables":"2","familyLetter":"V","gender":"Male","age":"Old","look":"unique armour"}
[app] scene sent (822 chars)
[skill] <scratch>\new\NpcForge.Console\bin\Debug\net10.0\skills\namer\SKILL.md (1182 chars, 777095a4)
[loop] turn 1: 1 tool call(s), history 3, 624 in / 30 out
[tool] give_name {"syllables":["Snik","ko"],"family":"Vex"}
[tool]   Accepted: Snikko Vex.
[loop] turn 2: 0 tool call(s), history 5, 674 in / 9 out
[app] name Snikko Vex (S, 2, V)
[skill] <scratch>\new\NpcForge.Console\bin\Debug\net10.0\skills\npc-writer\SKILL.md + tones/Heartfelt.md (7405 chars, 45358eb7)
[loop] turn 1: 0 tool call(s), history 3, 2249 in / 1247 out
Keep this character? Type save, again (new dice, same scene) or leave.
[app] saved as 1 in <scratch>/inn.json
```
