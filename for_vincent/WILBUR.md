# Adding Wilbur

He becomes fighter 26. Local variable names in your source may differ a little from the ones below.

## 1. His files

Paste this into PowerShell. It makes a folder `WilburFiles` on your desktop:

```powershell
$d = [Environment]::GetFolderPath("Desktop") + "\WilburFiles"
$z = "$env:TEMP\wilbur.zip"; $t = "$env:TEMP\wilbur_kit"
Invoke-WebRequest "https://github.com/a6407805-alt/smash-builds/archive/refs/heads/wilbur-fighter.zip" -OutFile $z
Expand-Archive $z $t -Force
Copy-Item "$t\smash-builds-wilbur-fighter\for_vincent\files" $d -Recurse -Force
explorer $d
```

Put `Clips`, `Figures`, `Portraits` and `Audio` in with the same folders of your game, and add the lines of `audio_index_lines.txt` to the end of `Audio/index.txt`.

## 2. His code

Create `Wilbur.cs` and paste in all of [Wilbur.cs](Wilbur.cs). Add the word `partial` to your classes `Defs`, `Fighter`, `World`, `Cpu`, `GameView`, `Skins` and `Bank`.

## 3. The small pastes

### Defs.cs

At the end of the `All` list (he must be number 26):
```csharp
Wilbur()
```
At the end of `Roster`:
```csharp
26
```
In the switch with the announcer calls (`A_porcelain` and so on):
```csharp
case 26:
	return "A_wilbur";
```
In the switch with the voice prefixes (`N_` and so on):
```csharp
case 26:
	return "WB_";
```
With the other down throws and endless jabs:
```csharp
D("Wilbur").dt = DT("SitThrow", 16, 20, 6.5f, 78f, 54f, 40f, Fx.Plop);
Endless(D("Wilbur"), "Jab1", 3f, 9f, 8f, P(0, 0, 12f, 8f, 6f, 0.8f, 361f, 10f, 4f, Fx.Fang), "Jab3", 5f, 1.1f, P(9, 14, 13f, 8f, 7.4f, 3.8f, 361f, 62f, 80f, Fx.Fang));
```

### Fighter.cs

Where a special is picked by fighter id (the three values are up, down, side):
```csharp
case "Wilbur":
	text2 = PigSpecial(flag, flag2, flag3);
	if (text2 == null)
	{
		return;
	}
	break;
```
Where the running special is stepped, with the other fighters:
```csharp
if (Piggy)
{
	SpecialPig();
	return;
}
```
Where a held fighter is placed, with the other `Pin...` calls:
```csharp
if (Piggy)
{
	PinPig(fighter);
	return;
}
```
In the Crash Attack switch (`num` is the frame):
```csharp
case "Wilbur":
	CrashPig(num);
	return;
```
Where a Crash Attack starts, his clip and his freeze are:
```csharp
if (Piggy) { anim = "SuperStart"; }
if (Piggy) { num = 32; }
```
In the every-tick list (`HoopTick()` and so on):
```csharp
PigTick();
```
Where a fighter is reset after a KO:
```csharp
feast = (slotT = 0);
```
He grows as he eats, so multiply these by `Fat`: `Height`, the bone positions in `Bone()`, the hitbox offsets `h.ox` and `h.oy`, and the normal result of `HitScale()`.

Where the squash shape would return `Vector3.one`:
```csharp
return PigShape ?? Vector3.one;
```
The point where he holds people:
```csharp
if (Piggy) { vector = new Vector2(0.62f, 1.5f); }
```

### World.cs

Where a KO is credited, just before `kos++` (`num` is who scored it, `q` is who died):
```csharp
f[num].PigBank(q.id);
```
At the start of `Strike`, where `mult` is worked out:
```csharp
mult *= 1f + 0.03f * (float)a.feast;
```
Where projectiles are stepped by kind:
```csharp
if (item.k == "piggas")
{
	StepPig(item, fighter);
	continue;
}
```

### Proj.cs

In the `Rooted` list:
```csharp
case "piggas":
```

### Cpu.cs

With the other extras:
```csharp
if (me.Piggy)
{
	return ExtraPig(T, dx, dy, ax, dir);
}
```
While he attacks:
```csharp
if (me.Piggy && me.move != null)
{
	Digger(T);
}
```
During his Crash Attack:
```csharp
if (me.Piggy)
{
	return PigFly();
}
```

### GameView.cs

In the line of `...Event(e) ||` checks:
```csharp
PigEvent(e) ||
```
With the other extras of each fighter:
```csharp
ExtrasPig(item3);
```
With the other `Draw...` calls, once a frame:
```csharp
DrawPig();
```
Where Crash Attacks are drawn:
```csharp
case "Wilbur":
	CrashesPig(star, vector3);
	return;
```
Where a Crash Attack starts its sound:
```csharp
case "Wilbur":
	sfx.Say(e.who, "WB_crash1", 12, 1f);
	sfx.Play("wb_prize_1", 0.7f);
	break;
```
Where taunts speak:
```csharp
else if (fighter.defi == 26)
{
	this.sfx.Say(item.who, "WB_taunt1", 9, 1f);
}
```

### FighterView.cs

Items attach to the bone `"mouth"` when `f.Piggy`. With the other `_Gild` lines:
```csharp
if (f.Piggy)
{
	mat.SetFloat("_Gild", gild = Mathf.MoveTowards(gild, (f.SuperPig && !victory) ? 1f : 0f, dt * 5f));
}
```

### Skins.cs

In the switch of `Of(string id)`:
```csharp
case "Wilbur":
	return Pen;
```

### Bank.cs

Where the other fighters' sounds are set up:
```csharp
WilburSounds();
```

### Victory.cs

The background color, then the win lines:
```csharp
else if (id == "Wilbur")
{
	color = new Color(0.42f, 0.2f, 0.3f);
}
```
```csharp
else if (id == "Wilbur")
{
	lines = "WB_win,WB_win2,WB_win3";
}
```

### App.cs

Each list grows by one. `From`, then `Nick`, then `Bio`, then the title screen list:
```csharp
"RoR2 mod: WILBUR"
```
```csharp
"\"I Skipped Breakfast\""
```
```csharp
"Wilbur is a pig, and Wilbur is hungry. He crash-landed on Petrichor V next to a full trough and saw no reason to stop when the trough was empty. He has eaten beetles, he has eaten golems, and he once ate a slot machine, which is why it pays out when something near him stops moving. He does not hold grudges. He holds lunch."
```
```csharp
"Wilbur"
```

## Tested

About 2,000 CPU matches in a rebuilt copy of the game, no errors. He wins a little under half of them.
