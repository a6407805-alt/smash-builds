# Wilbur

A hungry pig. Every meal makes him bigger, and every KO spins his slot machine.

The "find" lines come from a rebuilt copy of version 2026.12.27.10, so names of local variables can differ from the real source. Look for the same place, not the same letters.

**His number.** Fighters are numbered by their place in `Defs.All`, from 0. He goes at the end, so his number is how many there are now (26 in version 2026.12.27.10). Use the same number in `Roster`, and keep the same order in every list below.

## 1. Files

Download [wilbur.zip](https://raw.githubusercontent.com/a6407805-alt/smash-builds/wilbur-fighter/for_vincent/packs/wilbur/wilbur.zip). Copy `Audio`, `Clips`, `Figures`, `Portraits` into the folders where the game keeps the same kind of files. Add the lines of `audio_index_lines.txt` to the end of `Audio/index.txt`.

## 2. New code files

Add these whole, next to the game's own code: [Wilbur.cs](Wilbur.cs).

Add the word `partial` to these classes, if it is not there yet: `Bank`, `Cpu`, `Defs`, `Fighter`, `GameView`, `Skins`, `World`.

## 3. Small changes in the game's own files

### Defs.cs

**`Load()`, the list `All`**

Add to the end of the list `All`, and raise its size by 1:
```csharp
Wilbur()
```

**`Roster`**

Add to the end of the list `Roster`, and raise its size by 1:
```csharp
<the number of this fighter, see "His number">
```

**First lines of `Call`**

Add as the first lines inside `public static string Call(int d)`:
```csharp
if (d == WilburNo)
{
	return "A_wilbur";
}
```

**First lines of `Mouth`**

Add as the first lines inside `public static string Mouth(int d)`:
```csharp
if (d == WilburNo)
{
	return "WB_";
}
```

**`Twists()`, with the other down throws**

Find:
```csharp
D("Pinklette").dt =
```
Add before it:
```csharp
D("Wilbur").dt = DT("SitThrow", 16, 20, 6.5f, 78f, 54f, 40f, Fx.Plop);
Endless(D("Wilbur"), "Jab1", 3f, 9f, 8f, P(0, 0, 12f, 8f, 6f, 0.8f, 361f, 10f, 4f, Fx.Fang), "Jab3", 5f, 1.1f, P(9, 14, 13f, 8f, 7.4f, 3.8f, 361f, 62f, 80f, Fx.Fang));
```

### App.cs

**`Clips`**

Add to the end of the list `Clips`, and raise its size by 1:
```csharp
new Clip[9]
{
	new Clip("SLOPP DEVOUR", "Side special. He pounces, chews three times and spits you out. Every meal makes him bigger."),
	new Clip("OINK OINK BURP", "Special. A shockwave up close, then a cloud that hangs around."),
	new Clip("GAS ROCKET", "Up special. His way back to the stage. It does not smell good."),
	new Clip("TRUFFLE BURROW", "Down special. Hold it to dig, let go to burst out."),
	new Clip("HAM RAM", "Forward smash. All of him, at once."),
	new Clip("BELLY FLOP", "Down smash. Both sides."),
	new Clip("BUTT DROP", "Down air. The start of it is a meteor."),
	new Clip("PIGGY BANK", "Every KO spins the slot machine. Three pigs is the jackpot."),
	new Clip("SUPER PIGGY", "Gold, flying, and there is a rainbow coming out of his mouth. Then the Ham Slam.")
}
```

**`From`**

Add to the end of the list `From`, and raise its size by 1:
```csharp
"RoR2 mod: WILBUR"
```

**`Nick`**

Add to the end of the list `Nick`, and raise its size by 1:
```csharp
"\"I Skipped Breakfast\""
```

**`Bio`**

Add to the end of the list `Bio`, and raise its size by 1:
```csharp
"Wilbur is a pig, and Wilbur is hungry. He crash-landed on Petrichor V next to a full trough and saw no reason to stop when the trough was empty. He has eaten beetles, he has eaten golems, and he once ate a slot machine, which is why it pays out when something near him stops moving. He does not hold grudges. He holds lunch."
```

**`Title()`, the row of faces**

Add to the end of the list `array` (inside `private void Title()`), and raise its size by 1:
```csharp
"Wilbur"
```

**`Title()`, so that the row still fits. Skip it if it is already there**

Change:
```csharp
74.5f * (float)num++
```
to:
```csharp
1788f / (float)array.Length * (float)num++
```

### Fighter.cs

**Where a special is picked by fighter id**

Find:
```csharp
case "FlapJackFiona":
text2 = FionaSpecial(
```
Add before it:
```csharp
case "Wilbur":
	text2 = PigSpecial(flag, flag2, flag3);
	if (text2 == null)
	{
		return;
	}
	break;
```

**Where the running special is stepped**

Find:
```csharp
if (Loo)
{
	SpecialLoo();
```
Add before it:
```csharp
if (Piggy)
{
	SpecialPig();
	return;
}
```

**Where a held fighter is placed**

Find:
```csharp
if (Loo)
{
	PinLoo(fighter);
```
Add before it:
```csharp
if (Piggy)
{
	PinPig(fighter);
	return;
}
```

**The switch that runs Crash Attacks**

Find:
```csharp
case "PorcelainMenace":
CrashFan(num);
```
Add before it:
```csharp
case "Wilbur":
	CrashPig(num);
	return;
```

**Where a Crash Attack starts**

Find:
```csharp
Set(St.Crash, anim);
```
Add before it:
```csharp
if (Piggy)
{
	anim = "SuperStart";
}
```

**A few lines further down**

Find:
```csharp
freeze = num;
w.E("crash"
```
Add before it:
```csharp
if (Piggy)
{
	num = 32;
}
```

**The every-tick list**

Find:
```csharp
HoopTick();
```
Add after it:
```csharp
PigTick();
```

**Where a fighter is reset after a KO**

Find:
```csharp
Unhinged();
CallOver();
```
Add before it:
```csharp
feast = (slotT = 0);
```

**`Height`: he grows when he eats**

Change:
```csharp
float Height => 16f * def.tall
```
to:
```csharp
float Height => 16f * Fat * def.tall
```

**`Bone()`**

Change:
```csharp
clipData.pts[num * 9 + b] * (9f * def.scale);
```
to:
```csharp
clipData.pts[num * 9 + b] * (9f * def.scale * Fat);
```

**Where a hitbox is placed**

Change:
```csharp
new Vector2(x + (float)face * h.ox, y + h.oy)
```
to:
```csharp
new Vector2(x + (float)face * h.ox * Fat, y + h.oy * Fat)
```

**`HitScale()`**

Change:
```csharp
if (!(move.name == "Eruption"))
{
	return 1f;
```
to:
```csharp
if (!(move.name == "Eruption"))
{
	return Fat;
```

**`Squash`**

Change:
```csharp
if (holder < 0 || st != St.Held)
{
	return Vector3.one;
```
to:
```csharp
if (holder < 0 || st != St.Held)
{
	return PigShape ?? Vector3.one;
```

**Where he hangs on a ledge**

Find:
```csharp
Vector2 vector2 = vector * (9f * def.scale);
```
Add before it:
```csharp
if (Piggy)
{
	vector = new Vector2(0.62f, 1.5f);
}
```

**`ThrowTick`: a throw must also end when its animation ends, or the thrower stays stuck for good. Skip it if it is already there**

Change (inside `private void ThrowTick()`):
```csharp
if (holding >= 0 && ct >= (float)move.land)
```
to:
```csharp
if (holding >= 0 && (ct >= (float)move.land || (!loop && clip != null && ct >= (float)clip.frames)))
```

**Further down in `ThrowTick`, same thing**

Change (inside `private void ThrowTick()`):
```csharp
if (ct >= (float)move.end)
```
to:
```csharp
if (ct >= (float)move.end || (!loop && clip != null && ct >= (float)clip.frames))
```

### World.cs

**`Strike`**

Find:
```csharp
mult *= a.def.power * a.might
```
Add before it:
```csharp
mult *= 1f + 0.03f * (float)a.feast;
```

**Where a KO is credited**

Find:
```csharp
{q.pct:0}%");
if (num >= 0)
{
```
Add after it:
```csharp
	f[num].PigBank(q.id);
```

**`StepProj`**

Find:
```csharp
if (item.Loud)
{
	StepLoud(
```
Add before it:
```csharp
if (item.k == "piggas")
{
	StepPig(item, fighter);
	continue;
}
```

### Proj.cs

**`Rooted`**

Find:
```csharp
case "crown":
case "steam":
case "shell":
```
Add before it:
```csharp
case "piggas":
```

### Cpu.cs

**With the other extras**

Find:
```csharp
if (me.Loo)
{
	return ExtraLoo(
```
Add before it:
```csharp
if (me.Piggy)
{
	return ExtraPig(T, dx, dy, ax, dir);
}
```

**While he attacks**

Find:
```csharp
if (me.Loo && me.move != null)
{
	Plumber(T);
```
Add before it:
```csharp
if (me.Piggy && me.move != null)
{
	Digger(T);
}
```

**During a Crash Attack**

Find:
```csharp
if (me.Stinky)
{
	return Balloon();
```
Add before it:
```csharp
if (me.Piggy)
{
	return PigFly();
}
```

### GameView.cs

**The long line of events**

Change:
```csharp
HeadEvent(e) || 
```
to:
```csharp
HeadEvent(e) || PigEvent(e) || 
```

**With the other extras**

Find:
```csharp
ExtrasLoo(item3);
```
Add after it:
```csharp
ExtrasPig(item3);
```

**With the other `Draw` calls**

Find:
```csharp
DrawLoo(dt);
```
Add after it:
```csharp
DrawPig();
```

**Where Crash Attacks are drawn**

Find:
```csharp
case "PorcelainMenace":
CrashesFan(
```
Add before it:
```csharp
case "Wilbur":
	CrashesPig(star, vector3);
	return;
```

**Where a Crash Attack starts its sound**

Find:
```csharp
case "Chunk":
sfx.Play("ck_royal", 0.9f);
```
Add before it:
```csharp
case "Wilbur":
	sfx.Say(e.who, "WB_crash1", 12, 1f);
	sfx.Play("wb_prize_1", 0.7f);
	break;
```

**Where taunts speak**

Find:
```csharp
else if (fighter.defi == 23)
```
Add before it:
```csharp
else if (fighter.Piggy)
{
	this.sfx.Say(item.who, "WB_taunt1", 9, 1f);
}
```

### FighterView.cs

**Where items are held**

Change:
```csharp
f.Drake ? "mouth"
```
to:
```csharp
(f.Drake || f.Piggy) ? "mouth"
```

**`Tick`**

Find:
```csharp
mat.SetColor("_Flash", v);
```
Add before it:
```csharp
if (f.Piggy)
{
	mat.SetFloat("_Gild", gild = Mathf.MoveTowards(gild, (f.SuperPig && !victory) ? 1f : 0f, dt * 5f));
}
```

### Skins.cs

**`Of(string id)`**

Find:
```csharp
case "PorcelainMenace":
return Throne;
```
Add before it:
```csharp
case "Wilbur":
	return Pen;
```

### Bank.cs

**Start of `static Bank()`**

Find:
```csharp
d = new Dictionary<string, M>();
```
Add after it:
```csharp
WilburSounds();
```

### Victory.cs

**The background color**

Find:
```csharp
else if (id == "MidnightLibrary")
{
	color = 
```
Add before it:
```csharp
else if (id == "Wilbur")
{
	color = new Color(0.42f, 0.2f, 0.3f);
}
```

**The win lines**

Find:
```csharp
else if (id == "MidnightLibrary")
{
	lines = 
```
Add before it:
```csharp
else if (id == "Wilbur")
{
	lines = "WB_win,WB_win2,WB_win3";
}
```


## Check

Tested by putting only this into the clean game, building it and letting the computer play matches: no errors. LAN: everyone needs the same build.
