# Temperature lab B: the goblin baker on Terra

The console trace, then the lab's whole sheet. Lab A is `2026-12-24-05-temperature-lab-a.md`: nine
characters needed two runs, because the lab's estimate for nine is over its session cap.

- **Model:** `gpt-6.1-terra`
- **Commit:** `3864915`, plus the uncommitted edit to `NpcForge.Console/Lab.cs` below
- **`default`** sends what a normal run sends: no temperature and no reasoning setting. **`1`** and **`1.3`**
  send that temperature with reasoning set to `None`. The namer runs once, on the default settings.
- `<scratch>` stands for the run's temporary folder. The answer `yes` was piped in.

```text
echo yes | NPCFORGE_CHARACTERS=<scratch file> dotnet run --no-build --project NpcForge.Console -- --lab temperature=default,1,1.3 --repeat 1 --seed 7 --provider openai --model gpt-6.1-terra --setting "a tiny bakery" --want "to find out who is stealing the croissants" --occupation baker --difficulty SomeWork --tone Comic --out <scratch>/lab-b 2>&1 | tee <scratch>/lab-b.txt
```

## Tokens

Added up from the trace, which lists the characters in the sheet's order.

| Character | Calls | In | Out |
| --- | --- | --- | --- |
| the name (shared) | 2 | 894 | 39 |
| default, take 1 | 2 | 4362 | 1008 |
| 1, take 1 | 2 | 4338 | 613 |
| 1.3, take 1 | 2 | 4338 | 727 |

## The edit to Lab.cs

```diff
--- a/NpcForge.Console/Lab.cs
+++ b/NpcForge.Console/Lab.cs
@@ -87,6 +87,7 @@ public sealed record LabPlan(string Axis, IReadOnlyList<LabVariant> Variants)
         var seen = new HashSet<float>();
         var variants = values.Select(value =>
         {
+            if (value.Equals("default", StringComparison.OrdinalIgnoreCase)) return new LabVariant("default", null, null);
             if (!float.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out var t)
                 || !float.IsFinite(t) || t < 0)
                 throw new ArgumentException($"--lab temperature needs numbers of 0 or more, and '{value}' is not one.");
@@ -332,7 +333,10 @@ public static class Lab
             // A copy per variant, so a temperature never leaks into the next.
             var variantOptions = options.Clone();
             if (item.Variant.Temperature is { } temperature)
+            {
                 variantOptions.Temperature = temperature;
+                variantOptions.Reasoning = new ReasoningOptions { Effort = ReasoningEffort.None };
+            }
 
             var writer = new WriterInput(item.BriefJson, null, item.Variant.SkillDir ?? WriterInput.DefaultSkillDir, name);
             try
```

## The console trace

```text
[app] dice: seed 7
[lab] 3 characters (3 variants x 1 take), written by gpt-6.1-terra.
[lab] About 93,410 tokens, against the session cap of 200,000. The cap stops the lab if it runs over.
Run this lab? Type yes to run it. Anything else stops before any model call.
[skill] <scratch>\wt\NpcForge.Console\bin\Debug\net10.0\skills\namer\SKILL.md (1182 chars, 777095a4)
[loop] turn 1: 1 tool call(s), history 3, 422 in / 30 out
[tool] give_name {"syllables":["Snik","kit"],"family":"Vex"}
[tool]   Accepted: Snikkit Vex.
[loop] turn 2: 0 tool call(s), history 5, 472 in / 9 out
[app] name Snikkit Vex (S, 2, V)
[skill] <scratch>\wt\NpcForge.Console\bin\Debug\net10.0\skills\npc-writer\SKILL.md + tones/Comic.md (7814 chars, 8104cb00)
[loop] turn 1: 1 tool call(s), history 3, 2145 in / 45 out
[tool] lookup_archetype {"occupation":"baker"}
[tool]   A typical baker is busy, watchful, and knows everyone's business.
[loop] turn 2: 0 tool call(s), history 5, 2217 in / 963 out
[skill] <scratch>\wt\NpcForge.Console\bin\Debug\net10.0\skills\npc-writer\SKILL.md + tones/Comic.md (7814 chars, 8104cb00)
[loop] turn 1: 1 tool call(s), history 3, 2145 in / 21 out
[tool] lookup_archetype {"occupation":"baker"}
[tool]   A typical baker is busy, watchful, and knows everyone's business.
[loop] turn 2: 0 tool call(s), history 5, 2193 in / 592 out
[skill] <scratch>\wt\NpcForge.Console\bin\Debug\net10.0\skills\npc-writer\SKILL.md + tones/Comic.md (7814 chars, 8104cb00)
[loop] turn 1: 1 tool call(s), history 3, 2145 in / 21 out
[tool] lookup_archetype {"occupation":"baker"}
[tool]   A typical baker is busy, watchful, and knows everyone's business.
[loop] turn 2: 0 tool call(s), history 5, 2193 in / 706 out
[lab] written to <scratch>/lab-b
exit: 0
```

## The sheet

# Lab: temperature

## The brief, the same for every character

```json
{"setting":"a tiny bakery","playersWant":"to find out who is stealing the croissants","difficulty":"SomeWork","occupation":"baker","characterWants":"to afford something they have their eye on","obstacle":"ForAPrice","attitude":"trying hard to sound professional","mannerism":"finds something to fiddle with","weakness":"is easily tempted by food or drink","willNotDiscuss":"someone they have a crush on","wrongAbout":"believes they are an excellent liar","tone":"Comic","race":"goblin","nameLetter":"S","nameSyllables":"2","familyLetter":"V","gender":"Male","age":"Old","look":"unique armour"}
```

## default, take 1

`[skill] <scratch>\wt\NpcForge.Console\bin\Debug\net10.0\skills\npc-writer\SKILL.md + tones/Comic.md (7814 chars, 8104cb00)`

## Snikkit Vex

### Who they are

- **Comes across as:** trying hard to sound professional
- **Habit:** finds something to fiddle with
- **Weakness:** is easily tempted by food or drink
- **Wrong about:** believes they are an excellent liar

### Read it to the table

> In a tiny bakery, an old male goblin in a suit of overlapping copper scales arranges pastries. He straightens one, fiddles with a scale on his armor, then straightens the pastry again. “Welcome to the establishment,” he says. “Please allow me a moment to finish the inspection.”

### First meeting

- **Ask to buy a pastry.** He serves one for two copper pieces, turning it so its best side faces you. “Presentation is included in the price.”
- **Compliment his baking.** He adds a crumb to the plate and nods gravely. “A complimentary sample, for a discerning customer.”

### Where they stand

Snikkit knows who is stealing the croissants. He’ll name the thief for one gold piece toward a new oven; stolen pastries are costly, but so is an oven with a door that shuts properly.

### How they seem, and what is underneath

**On the surface:** He treats every exchange like a matter of rigorous professional standards.

**Underneath:** He wants that oven badly enough to charge for what he knows.

### What wins them over

He starts **Hesitant**; a convincing appeal earns a roll, with Advantage for an approach he likes.

- **Pay one gold piece toward the oven.** He names the thief, whom the DM decides. “One gold piece, please. Oven fund.”
- **Offer him a tempting food or drink.** He accepts a taste and listens with unusual warmth, giving Advantage on the appeal. “I shall evaluate your request while I chew.”

### What shuts them down

- **Press him about his crush.** He fiddles with his armor and produces what he considers a seamless lie; further appeals have Disadvantage. “I have never admired anyone. Not even slightly. Next question.”
- **Demand the thief’s name for free.** He folds his arms over the copper scales; further appeals have Disadvantage. “The oven fund does not accept demands as currency.”

### Lines for anywhere

- **An odd question:** “Is this a professional inquiry? I have a different nod for those.”
- **An awkward silence:** “Take your time.” He adjusts the same copper scale three times.
- **Ending the conversation:** “Thank you for your custom. If you haven’t bought anything, there’s still time.”

### Afterwards

**If they didn’t get it:** He keeps the thief’s name to himself and complains about unpaid consultations.

**If they made an enemy:** He refuses to sell them the pastries with the nicest shapes.

### Checks and results

- **Insight:** Mention of the stolen croissants makes him anxious; his fingers catch repeatedly on one copper scale.

## 1, take 1

`[skill] <scratch>\wt\NpcForge.Console\bin\Debug\net10.0\skills\npc-writer\SKILL.md + tones/Comic.md (7814 chars, 8104cb00)`

## Snikkit Vex

### Who they are

- **Comes across as:** trying hard to sound professional
- **Habit:** finds something to fiddle with
- **Weakness:** is easily tempted by food or drink
- **Wrong about:** believes they are an excellent liar

### Read it to the table

> In the tiny bakery, an old male goblin in a one-of-a-kind suit of overlapping metal armour is arranging bread. He straightens a loaf, adjusts it again, then gives the row a solemn nod. “Welcome. The bread has passed inspection.”

### First meeting

- **Browse the bread:** Snikkit names the day’s loaves and fusses with their alignment. “Take your time; they’re arranged in order of professionalism.”
- **Offer him a taste:** He accepts, then tries to resume his work with his mouth full. “A baker must assess the competition. Is there more to assess?”

### Where they stand

Snikkit knows who has been taking the croissants. He’ll name the thief for enough coin to buy the thing he has his eye on; he considers payment before disclosure an essential mark of a reputable bakery.

### How they seem, and what is underneath

**On the surface:** He treats every transaction as a matter of professional principle.

**Underneath:** He wants the thing he has his eye on badly enough to sell what he knows, but is anxious not to seem grasping.

### What wins them over

He starts **Hesitant**; a fitting approach gives the check Advantage.

- **Pay his price:** He names the thief. “Enough for the thing I’ve had my eye on, please. Professional rates.”
- **Offer excellent food or drink:** He samples it with growing enthusiasm and is more willing to bargain. “That is exceptional. May I inspect another?”

### What shuts them down

- **Press him about his crush:** He fiddles with his armour and attempts a grin that convinces nobody. “I have no idea who you mean. That was a very good lie.”
- **Demand the name for nothing:** He puts both hands firmly on the counter. “Information is not a free sample.”

### Lines for anywhere

- **An odd question:** “Is that a business question? I have a voice for those.”
- **An awkward silence:** “You may speak while I adjust this. It’s a professional adjustment.”
- **Ending the conversation:** “Thank you for your custom. Was there a crumb left from that sample?”

### Afterwards

- **They didn’t get it:** Snikkit keeps the thief’s name to himself and rearranges the bread by height.
- **They made an enemy:** He refuses their custom and puts the nicest loaf out of their reach.

### Checks and results

- **Insight:** His eager glances linger on any offered food or drink.

## 1.3, take 1

`[skill] <scratch>\wt\NpcForge.Console\bin\Debug\net10.0\skills\npc-writer\SKILL.md + tones/Comic.md (7814 chars, 8104cb00)`

## Snikkit Vex

### Who they are

- **Comes across as:** trying hard to sound professional
- **Habit:** finds something to fiddle with
- **Weakness:** is easily tempted by food or drink
- **Wrong about:** believes they are an excellent liar

### Read it to the table

> In a tiny bakery, an old male goblin in mismatched armour with a heart-shaped breastplate adjusts a tray of croissants, then adjusts it again. He straightens one pastry with particular care and clasps his hands, though his fingers soon find a buckle to fiddle with. “Good day. Please allow the merchandise to finish being arranged before you admire it.”

### First meeting

- **Browse the counter.** Snikkit offers the pastries for their marked prices, turning each one to present its best side. “That one has a distinguished profile. Would you like a paper bag for it?”
- **Ask for a recommendation.** He picks up a bun, catches its scent, and reluctantly puts it down again. “The bun is excellent. I must ask you to decide quickly.”

### Where they stand

Snikkit knows who is stealing the croissants, but won’t name them for free. He wants to afford something he has his eye on, and considers the information an asset that must not be given away under any circumstances.

### How they seem, and what is underneath

**On the surface:** Every exchange must be conducted with what he calls proper business dignity.  
**Underneath:** He is anxious about the missing croissants—and terribly pleased with his own supposed skill at lying.

### What wins them over

He starts **Hesitant**; a roll can work immediately, with Advantage after either approach below.

- **Offer enough coin to buy what he has his eye on.** He names the croissant thief. “That covers my price. Count it onto the counter, please.”
- **Tempt him with good food or drink.** He samples it and becomes more agreeable, offering a better table and Advantage on the next roll. “Leave the rest here while we negotiate. For professional reasons.”

### What shuts them down

Either approach gives Disadvantage on a subsequent roll.

- **Press him about the person he has a crush on.** He twists his buckle and tries to look indifferent. “I have never been fond of anyone. Not even slightly. Change the subject.”
- **Demand the thief’s name without payment.** He folds his arms over his breastplate. “A professional does not give away valuable information. You may purchase it professionally.”

### Lines for anywhere

- **An odd question:** “Is that a business question? I can put on a more serious expression if you wait.”
- **An awkward silence:** “I am not nervous. I always polish this buckle during negotiations.”
- **Ending the conversation:** “You have been deceived by a master. Now, would you like a bun?”

### Afterwards

If the players don’t get the name, Snikkit resumes arranging the croissants and insists the matter remains confidential, along with his bun recommendation.

If they make an enemy of him, he refuses to serve them and holds a lasting grudge over whichever pastry they looked at longest.

### Checks and results

- **Insight:** Snikkit’s fingers worry at his buckle whenever the missing croissants come up; beneath his professional manner, he is anxious.
