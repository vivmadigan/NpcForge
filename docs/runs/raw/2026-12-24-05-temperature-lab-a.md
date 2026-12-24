# Temperature lab A: the goblin baker on Terra

The console trace, then the lab's whole sheet. Lab B is `2026-12-24-05-temperature-lab-b.md`: nine
characters needed two runs, because the lab's estimate for nine is over its session cap.

- **Model:** `gpt-6.1-terra`
- **Commit:** `3864915`, plus the uncommitted edit to `NpcForge.Console/Lab.cs` below
- **`default`** sends what a normal run sends: no temperature and no reasoning setting. **`1`** and **`1.3`**
  send that temperature with reasoning set to `None`. The namer runs once, on the default settings.
- `<scratch>` stands for the run's temporary folder. The answer `yes` was piped in.

```text
echo yes | NPCFORGE_CHARACTERS=<scratch file> dotnet run --no-build --project NpcForge.Console -- --lab temperature=default,1,1.3 --repeat 2 --seed 7 --provider openai --model gpt-6.1-terra --setting "a tiny bakery" --want "to find out who is stealing the croissants" --occupation baker --difficulty SomeWork --tone Comic --out <scratch>/lab-a 2>&1 | tee <scratch>/lab-a.txt
```

## Tokens

Added up from the trace, which lists the characters in the sheet's order.

| Character | Calls | In | Out |
| --- | --- | --- | --- |
| the name (shared) | 2 | 894 | 39 |
| default, take 1 | 1 | 2145 | 1340 |
| default, take 2 | 2 | 4359 | 1106 |
| 1, take 1 | 2 | 4338 | 670 |
| 1, take 2 | 2 | 4338 | 626 |
| 1.3, take 1 | 2 | 4338 | 692 |
| 1.3, take 2 | 2 | 4338 | 680 |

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
[lab] 6 characters (3 variants x 2 takes), written by gpt-6.1-terra.
[lab] About 174,230 tokens, against the session cap of 200,000. The cap stops the lab if it runs over.
Run this lab? Type yes to run it. Anything else stops before any model call.
[skill] <scratch>\wt\NpcForge.Console\bin\Debug\net10.0\skills\namer\SKILL.md (1182 chars, 777095a4)
[loop] turn 1: 1 tool call(s), history 3, 422 in / 30 out
[tool] give_name {"syllables":["Snik","it"],"family":"Vex"}
[tool]   Accepted: Snikit Vex.
[loop] turn 2: 0 tool call(s), history 5, 472 in / 9 out
[app] name Snikit Vex (S, 2, V)
[skill] <scratch>\wt\NpcForge.Console\bin\Debug\net10.0\skills\npc-writer\SKILL.md + tones/Comic.md (7814 chars, 8104cb00)
[loop] turn 1: 0 tool call(s), history 3, 2145 in / 1340 out
[skill] <scratch>\wt\NpcForge.Console\bin\Debug\net10.0\skills\npc-writer\SKILL.md + tones/Comic.md (7814 chars, 8104cb00)
[loop] turn 1: 1 tool call(s), history 3, 2145 in / 42 out
[tool] lookup_archetype {"occupation":"baker"}
[tool]   A typical baker is busy, watchful, and knows everyone's business.
[loop] turn 2: 0 tool call(s), history 5, 2214 in / 1064 out
[skill] <scratch>\wt\NpcForge.Console\bin\Debug\net10.0\skills\npc-writer\SKILL.md + tones/Comic.md (7814 chars, 8104cb00)
[loop] turn 1: 1 tool call(s), history 3, 2145 in / 21 out
[tool] lookup_archetype {"occupation":"baker"}
[tool]   A typical baker is busy, watchful, and knows everyone's business.
[loop] turn 2: 0 tool call(s), history 5, 2193 in / 649 out
[skill] <scratch>\wt\NpcForge.Console\bin\Debug\net10.0\skills\npc-writer\SKILL.md + tones/Comic.md (7814 chars, 8104cb00)
[loop] turn 1: 1 tool call(s), history 3, 2145 in / 21 out
[tool] lookup_archetype {"occupation":"baker"}
[tool]   A typical baker is busy, watchful, and knows everyone's business.
[loop] turn 2: 0 tool call(s), history 5, 2193 in / 605 out
[skill] <scratch>\wt\NpcForge.Console\bin\Debug\net10.0\skills\npc-writer\SKILL.md + tones/Comic.md (7814 chars, 8104cb00)
[loop] turn 1: 1 tool call(s), history 3, 2145 in / 21 out
[tool] lookup_archetype {"occupation":"baker"}
[tool]   A typical baker is busy, watchful, and knows everyone's business.
[loop] turn 2: 0 tool call(s), history 5, 2193 in / 671 out
[skill] <scratch>\wt\NpcForge.Console\bin\Debug\net10.0\skills\npc-writer\SKILL.md + tones/Comic.md (7814 chars, 8104cb00)
[loop] turn 1: 1 tool call(s), history 3, 2145 in / 21 out
[tool] lookup_archetype {"occupation":"baker"}
[tool]   A typical baker is busy, watchful, and knows everyone's business.
[loop] turn 2: 0 tool call(s), history 5, 2193 in / 659 out
[lab] written to <scratch>/lab-a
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

## Snikit Vex

### Who they are

- **Comes across as:** trying hard to sound professional
- **Habit:** finds something to fiddle with
- **Weakness:** is easily tempted by food or drink
- **Wrong about:** believes they are an excellent liar

### Read it to the table

> In the tiny bakery, an old male goblin straightens his apron over armor made from overlapping metal baking tins. He turns a pastry tong in his hands, sets it down, then picks it up again. “Welcome to the bakery. Please allow me a moment to arrange my professional expression.”

### First meeting

- **Ask to buy a croissant.** He serves one for 2 copper pieces, aligning it precisely on the counter. “There. Please approach the pastry from whichever end suits you.”
- **Offer him a taste of food or drink.** He accepts immediately, then tries to make it look like an inspection. “A professional must know what the competition is up to. May I inspect another bite?”

### Where they stand

Snikit knows who is stealing the croissants. He’ll name the thief for 2 gold pieces, enough to buy the brass pastry cutter he’s been eyeing; he considers the cutter essential to the future of baking.

### How they seem, and what is underneath

**On the surface:** He treats every exchange like a test of his professionalism, down to the angle of his tongs.

**Underneath:** He’s anxious about affording the cutter and determined to make this information pay for it.

### What wins them over

He starts **Hesitant**.

- **Pay 2 gold pieces for the information.** He reveals the thief’s identity; the DM decides who it is. “Two gold, please. The cutter has a very fine edge.”
- **Praise his professional manner.** He straightens up and offers a small extra treat with a purchase. “You noticed. Have the larger one; it’s the more professional size.”

### What shuts them down

- **Press him about his crush.** He fiddles furiously with the tongs and changes the subject. “The croissants are the matter under discussion. Aren’t they?”
- **Demand the thief’s name for free.** He folds his arms and refuses. “Then I suppose the cutter will have to remain blunt and imaginary.”

### Lines for anywhere

- **An odd question:** “Would you like to hear one of my lies? No, wait—you’d never spot it.”
- **An awkward silence:** “I’m going to adjust these tongs until one of us feels professional again.”
- **Ending the conversation:** “If you come across anything delicious, bring it here. For inspection.”

### Afterwards

If the players don’t get the name, Snikit keeps saving for the cutter and resents every blunt edge in the bakery.

If they make an enemy of him, he refuses to serve them the larger croissants.

### Checks and results

- **Insight:** He’s anxious about money; his gaze keeps drifting to a sketch of a pastry cutter beside the till.

## default, take 2

`[skill] <scratch>\wt\NpcForge.Console\bin\Debug\net10.0\skills\npc-writer\SKILL.md + tones/Comic.md (7814 chars, 8104cb00)`

## Snikit Vex

### Who they are

- **Comes across as:** trying hard to sound professional
- **Habit:** finds something to fiddle with
- **Weakness:** is easily tempted by food or drink
- **Wrong about:** believes they are an excellent liar

### Read it to the table

> In the tiny bakery, an old male goblin in armor made from overlapping copper plates straightens a row of croissants. He adjusts one, adjusts it back, then fusses with a strap on his armor. “Welcome to the bakery,” he says. “Please allow the croissants a moment to compose themselves.”

### First meeting

- **Buy a pastry.** Snikit wraps it with elaborate care and charges one silver piece. “I must ask you not to unwrap it until the transaction is complete.”
- **Offer him a taste of food or drink.** He accepts at once, then attempts to resume his professional manner. “Thank you. That was an official tasting.”

### Where they stand

Snikit saw who took the croissants. He’ll name the thief for two gold pieces, which he intends to put toward something he has his eye on; he considers the information a premium bakery product.

### How they seem, and what is underneath

**On the surface:** He treats every small exchange as a matter of professional procedure.

**Underneath:** He wants the money badly enough to charge for what he knows, and is rather proud of having thought of it.

### What wins them over

Snikit starts **Hesitant**; the players can roll, with Advantage after an approach that wins him over.

- **Ask for the information as a formal transaction.** He straightens his armor and names his price; paying it gets them the identity of the croissant thief. “Two gold pieces, payable before disclosure.”
- **Compliment his professional standards.** He glows and offers a little help with their purchase, such as the best pastry on the tray. “Finally, a customer who recognizes a regulated establishment.”

### What shuts them down

- **Press him about the person he has a crush on.** He fiddles furiously with a strap and tries to change the subject. “Would you like to discuss literally any bread?”
- **Demand the thief’s name for free.** He folds his arms over the till. “That would be an unauthorized discount, and I’m afraid I must report it to myself.”

### Lines for anywhere

- **An odd question:** “I’m an excellent liar. No, really—I never lie, but I’m certain I’d be excellent.”
- **An awkward silence:** “Do carry on. This strap and I have business.”
- **Ending the conversation:** “Thank you for visiting. If you have any spare cake, the tasting department is still open.”

### Afterwards

If the players don’t get the name, Snikit watches them leave and counts how much of his price he might have offered as a discount.

If they make an enemy of him, he remembers the insult and refuses to give them the neatly wrapped pastries.

### Checks and results

- **Insight:** He is anxious when the theft comes up, and keeps glancing toward the till.

## 1, take 1

`[skill] <scratch>\wt\NpcForge.Console\bin\Debug\net10.0\skills\npc-writer\SKILL.md + tones/Comic.md (7814 chars, 8104cb00)`

## Snikit Vex

### Who they are

- **Comes across as:** trying hard to sound professional
- **Habit:** finds something to fiddle with
- **Weakness:** is easily tempted by food or drink
- **Wrong about:** believes they are an excellent liar

### Read it to the table

> In a tiny bakery, an old male goblin in a set of uniquely shaped metal armour arranges croissants. He turns each one a fraction, fiddles with the edge of a tray, then turns them all back again. “Welcome,” he says. “Please allow the display to finish settling before you make your selection.”

### First meeting

- **Browse the counter:** Snikit presents the croissants with an exacting sweep of his hand. “Take your time. The display has been briefed.”
- **Ask for a recommendation:** He nudges one croissant forward, then adjusts it until it faces you. “This one has shown excellent potential.”

### Where they stand

Snikit knows who is stealing the croissants. He’ll name the thief for enough coin to buy what he has his eye on; he considers this a proper fee for a specialized service, not a substitute for selling the missing pastries.

### How they seem, and what is underneath

**On the surface:** He treats every exchange as a matter of rigorous bakery protocol.

**Underneath:** He wants that purchase badly and is worried the thefts will put it out of reach.

### What wins them over

Snikit starts **Hesitant**; play along with his terms for Advantage.

- **Pay his price:** He reveals who is stealing the croissants. “Enough for my purchase, please. Professional discretion is a premium service.”
- **Offer tempting food or drink:** He accepts a taste and makes the counter more comfortable for negotiations, but still expects his fee. “An excellent sample. I shall assess the remainder thoroughly.”

### What shuts them down

- **Press him about his crush:** He tugs at his armour and tries to dodge the subject. “I have no preference for any customer whatsoever. Particularly not that one.”
- **Demand the name for free:** He draws the tray firmly back. “The croissants were taken without payment. I cannot endorse a second such transaction.”

### Lines for anywhere

- **An odd question:** “Is this an official inquiry, or shall I use my informal croissant voice?”
- **An awkward silence:** He fiddles with the tray. “I am giving you professional time to admire the arrangement.”
- **Ending the conversation:** “I must attend to the stock. Some of it is developing an attitude.”

### Afterwards

**If they didn’t get it:** Snikit resumes arranging the croissants and mutters that inquiries ought to pay for themselves.

**If they made an enemy:** He remembers their faces and makes a point of offering them the least attractive croissants.

### Checks and results

- **Insight:** Snikit is anxious; his composure slips when he looks at the depleted croissant display.
- **Perception:** The croissant display has conspicuous empty spaces.

## 1, take 2

`[skill] <scratch>\wt\NpcForge.Console\bin\Debug\net10.0\skills\npc-writer\SKILL.md + tones/Comic.md (7814 chars, 8104cb00)`

## Snikit Vex

### Who they are

- **Comes across as:** trying hard to sound professional
- **Habit:** finds something to fiddle with
- **Weakness:** is easily tempted by food or drink
- **Wrong about:** believes he is an excellent liar

### Read it to the table

> In a tiny bakery, an old male goblin wears armour made from fitted baking tins. He straightens a row of croissants, then fiddles with one until it faces precisely the same way as the others. “Good day. Please allow the pastries a moment to settle.”

### First meeting

- **Ask to buy something.** Snikit serves them, turning each pastry once with the tongs before passing it over. “That one is ready for the public.”
- **Offer him food or drink.** He reaches for it, then remembers to use the tongs. “A professional sample is always welcome.”

### Where they stand

Snikit knows who has been stealing the croissants. He’ll name the thief for enough coin to afford the thing he has his eye on; he has calculated the price carefully and resents being expected to round it down.

### How they seem, and what is underneath

**On the surface:** Every movement is part of a bakery procedure he has just invented.

**Underneath:** He wants the money badly enough to sell what he knows, but insists the transaction is a professional consultation.

### What wins them over

He starts **Hesitant**.

- **Pay his price.** He names the thief. “The full amount, please. I have something in mind, and it is not on sale.”
- **Treat the consultation with ceremony.** He straightens his tongs and considers an offer seriously. “You may state your terms once I have finished preparing the counter.”

### What shuts them down

- **Press him about his crush.** He fiddles furiously with his tongs and changes the subject. “I have never heard of them. Was that convincing?”
- **Call his price unprofessional.** He plants the tongs on the counter and refuses to bargain further. “It is precisely professional. I counted twice.”

### Lines for anywhere

- **An odd question:** “Is that edible? I ask purely as a baker.”
- **An awkward silence:** “I am not nervous.” He adjusts the same tong for the fourth time. “Excellent lie, that.”
- **Ending the conversation:** “Our business is concluded. Please leave the croissants facing forward.”

### Afterwards

**If the players don’t get it:** Snikit returns to work, grumbling that consultations ought to be paid in advance.

**If they make an enemy:** He remembers them as the customers who upset his croissant arrangement.

### Checks and results

- **Insight:** He is eager but guarded; his eyes linger on offered coin before he carefully looks away.

## 1.3, take 1

`[skill] <scratch>\wt\NpcForge.Console\bin\Debug\net10.0\skills\npc-writer\SKILL.md + tones/Comic.md (7814 chars, 8104cb00)`

## Snikit Vex

### Who they are

- **Comes across as:** trying hard to sound professional
- **Habit:** finds something to fiddle with
- **Weakness:** is easily tempted by food or drink
- **Wrong about:** believes he is an excellent liar

### Read it to the table

> In a tiny bakery, an old goblin stands behind the counter in armor made from overlapping metal baking tins. He straightens a paper bag, folds it shut, opens it again, and gives you a grave nod. “Welcome. Please allow me a moment to present the bag.”

### First meeting

- **Ask for a croissant.** He bags one with the solemnity of a royal presentation. “One copper, please. The bag is included; it is not a separate course.”
- **Offer him a taste of something.** He accepts a small bite and finds a neater bag for their purchase. “For quality control. Yours is very good.”

### Where they stand

Snikit knows who has been stealing the croissants. Once asked, he’ll name the thief for enough coin to buy the thing he has his eye on; he has already worked out the amount and refuses to call it a fund.

### How they seem, and what is underneath

**On the surface:** He treats every exchange as an occasion for flawless professional conduct.

**Underneath:** He is anxious to afford his purchase and convinced no one can tell when he’s lying.

### What wins them over

He starts **Hesitant**; a roll can win his cooperation, with Advantage after an approach that wins him over.

- **Pay the full amount he needs.** He names the croissant thief. “That covers it. I shall count the coins only once in front of you.”
- **Help him calculate what he still needs.** He brings out his savings and, if the party makes up the shortfall, names the thief. “A proper accountant would not have included the button.”

### What shuts them down

- **Press him about his crush.** He twists a bag until it tears, then denies having one with conspicuous care. “No such person exists. I have lied about this excellently.”
- **Demand the thief’s name without paying.** He plants both hands on the counter. “This is a bakery, not a complimentary naming service.”

Further checks to persuade him are at Disadvantage after either approach.

### Lines for anywhere

- **An odd question:** He adjusts a loose tin on his armor. “Would a professional say that out loud? I ask for procedural reasons.”
- **An awkward silence:** He reaches for an offered snack. “I can inspect this while we’re quiet.”
- **Ending the conversation:** He folds a bag into a narrow strip. “Thank you for attending my bakery. Your departure is being handled.”

### Afterwards

**The players didn’t get it:** Snikit keeps saving and charges them for bags next time.

**They made an enemy:** He holds a grudge and gives them the bag with the least impressive fold.

### Checks and results

- **Insight:** His composure slips into anxiety when he counts his coins, though he tries to make the counting look routine.

## 1.3, take 2

`[skill] <scratch>\wt\NpcForge.Console\bin\Debug\net10.0\skills\npc-writer\SKILL.md + tones/Comic.md (7814 chars, 8104cb00)`

## Snikit Vex

### Who they are

- **Comes across as:** trying hard to sound professional
- **Habit:** finds something to fiddle with
- **Weakness:** is easily tempted by food or drink
- **Wrong about:** believes they are an excellent liar

### Read it to the table

> In a tiny bakery, an old male goblin in armour made from fitted baking tins turns a pastry with tongs. He adjusts the tongs, adjusts them again, and gives you a solemn nod. “Welcome. All pastries are handled with professional-grade hesitation.”

### First meeting

- **Ask to buy something.** Snikit straightens the pastries with his tongs and offers the tray, naming the ordinary price. “Please indicate your selection; pointing is sufficiently binding.”
- **Offer him a taste of food or drink.** He reaches for it, then hastily places his hands behind his back. “For quality-control purposes, what exactly is it?”

### Where they stand

Snikit knows who has been stealing the croissants. He wants to buy something he has his eye on, and he’ll name it and its price if asked; identifying the thief is worth that much to him.

### How they seem, and what is underneath

**On the surface:** He conducts every exchange as if the bakery has a board of directors.

**Underneath:** He’s tempted by the prospect of getting what he wants, though he’s convinced his perfectly professional expression conceals it.

### What wins them over

He starts **Hesitant**; meeting his price earns Advantage on the check.

- **Pay the price of the thing he wants.** Snikit reveals who has been taking the croissants. “That will cover it. Professional discretion has overheads.”
- **Praise his professional standards.** He proudly lets them inspect the pastry tray, though this alone won’t buy the thief’s name. “At last, a client who appreciates the tongs.”

### What shuts them down

- **Press him about someone he has a crush on.** He denies any interest, smiling so broadly that the denial convinces nobody. “I have never thought about that person, especially not today.”
- **Insist he should name the thief for nothing.** He grips the tongs shut and gives them a stern professional look. “And shall I charge the flour for its services?”

### Lines for anywhere

- **An odd question:** “Would you call this a professional grip, or is my little finger too ambitious?”
- **An awkward silence:** “I’m not thinking about that drink. My eyes simply happen to be on it.”
- **Ending the conversation:** “I have told several excellent lies today. You may rest assured none was to you.”

### Afterwards

If the players leave without the name, Snikit continues saving for his purchase and grudgingly counts the missing croissants.

If they make an enemy of him, he refuses to serve them and keeps a tong-polished space where their pastries would have been.

### Checks and results

- **Insight:** His attention lingers on offered food and drink; he looks plainly tempted, even while refusing a taste.
