# Shared part for new fighters

The special move engine. Needed once for Iron Fauna, the Critters, the Surveyor or the Rubber Ducky.

The "find" lines come from a rebuilt copy of version 2026.12.27.10, so names of local variables can differ from the real source. Look for the same place, not the same letters.

## 1. New code files

Add these whole, next to the game's own code: [Critters.cs](Critters.cs), [SpecialEngine.cs](SpecialEngine.cs).

Add the word `partial` to these classes, if it is not there yet: `App`, `Bank`, `Cpu`, `Def`, `Defs`, `Fighter`, `GameView`, `Hit`, `Proj`, `World`.

Also create `CritterList.cs`. Each fighter with his own pack gets one line in it. Without any, leave the list empty:
```csharp
namespace SMASH;

public static partial class CtDex
{
	public static readonly Critter[] All = new Critter[]
	{
		// CurlyTail(),
	};
}
```

## 2. Small changes in the game's own files

### Defs.cs

**`Roster`**

Put this around the list, and leave what is in it alone:
```csharp
int[] Roster = WithCritters( ...the list you have... );
```

**Where a `Hit` is copied field by field**

Find:
```csharp
r = h.r,
```
Add after it:
```csharp
poison = h.poison,
limp = h.limp,
weak = h.weak,
leech = h.leech,
```

**First lines of `Call`**

Add as the first lines inside `public static string Call(int d)`:
```csharp
if (d >= CtFirst && CtDex.All.Length > 0)
{
	return "A_ct" + CtDex.All[d - CtFirst].no;
}
```

**First lines of `Mouth`**

Add as the first lines inside `public static string Mouth(int d)`:
```csharp
if (d >= CtFirst && CtDex.All.Length > 0)
{
	return "CT" + CtDex.All[d - CtFirst].no + "_";
}
```

**`Load()`**

Find:
```csharp
Twists();
All[Gorilla]
```
Add before it:
```csharp
AddCritters();
```

### Fighter.cs

**`Height`**

Change:
```csharp
(st == St.Crouch) ? 0.7f
```
to:
```csharp
(st == St.Crouch || Low) ? 0.7f
```

**`Brisk`**

Change:
```csharp
float Brisk => Airs
```
to:
```csharp
float Brisk => Limp * Airs
```

**Where a Crash Attack starts**

Find:
```csharp
Set(St.Crash, anim);
```
Add before it:
```csharp
if (Crit)
{
	anim = "CrashStart";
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
if (Martial)
{
	num = 44;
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
case string _ when Crit:
	CrashCrit(num);
	return;
```

**The every-tick list**

Find:
```csharp
HoopTick();
```
Add after it:
```csharp
IronTick();
```

**Where a fighter is reset after a KO**

Find:
```csharp
Unhinged();
CallOver();
```
Add before it:
```csharp
limpT = (weakT = (poisonT = 0));
hotMove = false;
```

**First lines of `CounterHit`**

Add as the first lines inside `public bool CounterHit(Fighter a, float d, bool proj)`:
```csharp
if (Shelled(a, proj))
{
	return true;
}
```

**First line of `OnDeal`**

Add as the first lines inside `public void OnDeal(Fighter v, Hit h, float d, Kind k)`:
```csharp
IronDeal(d);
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

**Where a held fighter is placed**

Find:
```csharp
if (Loo)
{
	PinLoo(fighter);
```
Add before it:
```csharp
if (Martial)
{
	PinIron(fighter);
	return;
}
```

**Where a special is picked by fighter id**

Find:
```csharp
case "FlapJackFiona":
text2 = FionaSpecial(
```
Add before it:
```csharp
case string _ when Crit:
	text2 = CritSpecial(flag, flag2, flag3);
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
if (Martial)
{
	SpecialIron();
	return;
}
```

**When a special lands**

Find:
```csharp
if (Pinky)
{
	PinkLand();
```
Add before it:
```csharp
if (Martial)
{
	IronLand();
}
else
```

### World.cs

**`Strike`**

Find:
```csharp
mult *= a.def.power * a.might
```
Add before it:
```csharp
mult *= a.Hot;
```

**`Strike`, further down**

Find:
```csharp
v.OnTake(num2);
```
Add after it:
```csharp
v.CritMark(h, a);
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
if (item.k == "ct")
{
	StepCt(item, fighter);
	continue;
}
```

**Where `StepProj()` is called**

Find:
```csharp
StepProj();
```
Add after it:
```csharp
CtFlush();
```

### Proj.cs

**First lines of `Rooted`**

Find (inside `public bool Rooted`):
```csharp
bool flag;
switch (k)
```
Add before it:
```csharp
if (ct != null)
{
	return CtStays;
}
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
if (me.Crit)
{
	return ExtraCrit(T, dx, dy, ax, dir);
}
```

### GameView.cs

**Where a Crash Attack starts its sound**

Find:
```csharp
case "Chunk":
sfx.Play("ck_royal", 0.9f);
```
Add before it:
```csharp
case string _ when w.f[e.who].Crit:
	sfx.Say(e.who, "CT" + w.f[e.who].Ct.no + "_crash", 12, 1f);
	break;
```

**Where Crash Attacks are drawn**

Find:
```csharp
case "PorcelainMenace":
CrashesFan(
```
Add before it:
```csharp
case string _ when star.Crit:
	CrashesCrit(star, vector3);
	return;
```

**The long line of events**

Change:
```csharp
MechEvent(e) || 
```
to:
```csharp
MechEvent(e) || IronEvent(e) || 
```

**With the other extras**

Find:
```csharp
ExtrasLoo(item3);
```
Add after it:
```csharp
ExtrasIron(item3);
ExtrasCrit(item3);
```

**The loop that draws leftover projectiles**

Change:
```csharp
if (!item4.Homes && 
```
to:
```csharp
if (item4.ct == null && !item4.Homes && 
```

### FighterView.cs

**`Tick`, after the figure is placed (so that thrown fighters tip over)**

Find:
```csharp
if (f.Flying7)
```
Add before it:
```csharp
if (f.tilt != 0f)
{
	go.transform.RotateAround(vector + Vector3.up * (f.Height / 18f), Vector3.forward, (float)f.face * f.tilt);
}
```

### Bank.cs

**Start of `static Bank()`**

Find:
```csharp
d = new Dictionary<string, M>();
```
Add after it:
```csharp
CritterSounds();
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
else if (CtDex.Of(id) != null)
{
	color = CtDex.Backdrop(id);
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
else if (CtDex.Of(id) != null)
{
	lines = "CT" + CtDex.Of(id).no + "_win";
}
```

### App.cs

**`Clips`**

Put this around the list, and leave what is in it alone:
```csharp
Clip[][] Clips = WithCritters( ...the list you have... );
```

**`From`**

Put this around the list, and leave what is in it alone:
```csharp
string[] From = WithCritters( ...the list you have... , (Critter q) => q.from);
```

**`Nick`**

Put this around the list, and leave what is in it alone:
```csharp
string[] Nick = WithCritters( ...the list you have... , (Critter q) => q.nick);
```

**`Bio`**

Put this around the list, and leave what is in it alone:
```csharp
string[] Bio = WithCritters( ...the list you have... , (Critter q) => q.bio);
```

**First lines of `ClipFile`**

Add as the first lines inside `public static string ClipFile(int k, int c)`:
```csharp
if (CtClip(k, c) is string own)
{
	return own;
}
```


## Check

Tested by putting only this into the clean game, building it and letting the computer play matches: no errors. LAN: everyone needs the same build.
