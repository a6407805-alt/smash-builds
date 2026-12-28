# Adding the 15 Critters of Calamity leaders, the Surveyor and the Rubber Ducky

> **Update: freeze fixed.** If you already added the critters, paste the [throw fix](#throw-fix-needed) into `Fighter.cs`. Without it a critter that throws somebody stays stuck.

They become fighters 28 to 44 (43 is the Surveyor, 44 the Rubber Ducky), so add [Wilbur](WILBUR.md) (26) and [Iron Fauna](IRONFAUNA.md) (27) first. They run on the special move engine of Iron Fauna.

![The critters](critterfighters/critters.jpg)

## 1. Files

Copy `Clips`, `Figures`, `Portraits`, `Audio` and the new folder `Props` from [critterfighters/files](critterfighters/files) into the same folders of your game. Copy the clips in `lore` into your `lore` folder. Add the lines of [audio_index_lines.txt](critterfighters/audio_index_lines.txt) to the end of `Audio/index.txt`.

## 2. Code to paste in whole

| File | What it is |
|---|---|
| [Critters.cs](critterfighters/Critters.cs) | the engine: specials, thrown things, traps, Crash Attacks, CPU, effects |
| [CritterData.cs](critterfighters/CritterData.cs) | all numbers and moves. Change damage or speed here |
| [CritterLore.cs](critterfighters/CritterLore.cs) | lore screen texts |
| [CritterTests.cs](critterfighters/CritterTests.cs) | optional: automatic tests |

## 3. Small pastes

**Def.cs**: `public int crit;`

**Hit.cs**: `public int poison, limp, weak, leech;` and copy these four in `Hit.Clone` too.

**Proj.cs**: new fields, and in `Rooted`, first line: `if (ct != null) { return ct.mode == 'T' || ct.mode == 'Z' || ct.mode == 'F' || ct.mode == 'V'; }`.
```csharp
public Shot ct;
public float ctMul = 1f;
public float ctFloor;
```

**Fauna.cs**, in `FaunaMove`:
```csharp
public int pull0, pull1, poison, limp;
public float heal, fill, beam;
public bool dig;
public Shot shot;
```
In `FaunaDex.By`, before the last lookup:
```csharp
if (move.StartsWith("mv_ct_"))
{
	return CtDex.By(move.Substring(3));
}
```
Change `Iron` to `Martial` in `Art`, `Overclocked`, `IronDeal` and the `hotMove` line of `IronTick`. At the start of `IronTick`'s hotMove check add `CritTick();`. At the start of `IronEvent` add `if (CritEvent(e)) { return true; }`. In `SpecialIron`, before the `art.jet0` check:
```csharp
if (Crit)
{
	CritStep(art, num);
	if (this.move != move)
	{
		return;
	}
}
```

**Defs.cs**: wrap the roster, `Roster = WithCritters(new int[26] { ... });`. Right before `Twists();`:
```csharp
List<Def> critters = new List<Def>(All);
for (int j = 0; j < CtDex.All.Length; j++)
{
	critters.Add(CritterDef(j));
}
All = critters.ToArray();
```
First lines of `Call`, then of `Mouth`:
```csharp
if (d >= CtFirst) { return "A_ct" + (d - CtFirst); }
```
```csharp
if (d >= CtFirst) { return "CT" + (d - CtFirst) + "_"; }
```

**Fighter.cs**: use `Martial` instead of `Iron` where `PinIron`, `SpecialIron` and `IronLand` are called, in the ledge line and in the Crash Attack freeze (`Martial ? 44`). The Crash Attack clip is `Crit ? "CrashStart" : Iron ? "OverStart"`. Reset `poisonT = 0` next to `limpT`. Then, where specials and Crash Attacks are picked by id:
```csharp
case string _ when Crit:
	text2 = CritSpecial(flag, flag2, flag3);
	if (text2 == null)
	{
		return;
	}
	break;
```
```csharp
case string _ when Crit:
	CrashCrit(num);
	return;
```

### Throw fix (needed)

In `ThrowTick` a throw ended only at `move.end`. The critters' throw clips are shorter than that, so the thrower never came out of it, and a thrower can't be hit either. In `Fighter.cs`, above `ThrowTick`:
```csharp
private bool ClipDone => !loop && clip != null && ct >= (float)clip.frames;
```
In `ThrowTick`, the release and the end:
```csharp
if (holding >= 0 && (ct >= (float)move.land || ClipDone))
```
```csharp
if (ct >= (float)move.end || ClipDone)
```
Make the same `|| ClipDone` change at the two `ct >= (float)move.end` lines in `Fauna.cs`.

**World.cs**: in `StepProj`, before `piggas`:
```csharp
if (item.k == "ct")
{
	StepCt(item, fighter);
	continue;
}
```
After the call `StepProj();` add `CtFlush();`. In `Strike`, right after `v.OnTake(num2);` add `v.CritMark(h, a);`.

**Cpu.cs**: `if (me.Crit) { return ExtraCrit(T, dx, dy, ax, dir); }` before the Iron Fauna line.

**GameView.cs**: `ExtrasCrit(item3);` after `ExtrasIron(item3);`, and where Crash Attacks are drawn and started:
```csharp
case string _ when star.Crit:
	CrashesCrit(star, vector3);
	return;
```
```csharp
case string _ when w.f[e.who].Crit:
	sfx.Say(e.who, "CT" + (w.f[e.who].def.crit - 1) + "_crash", 12, 1f);
	break;
```

**Bank.cs**: `CritterSounds();` after `FaunaSounds();`

**Victory.cs**: next to the Iron Fauna lines, `else if (CtDex.Of(id) != null) { color = Defs.All[Defs.CtFirst + Array.IndexOf(CtDex.All, CtDex.Of(id))].color * 0.4f + new Color(0f, 0f, 0f, 1f); }` and for the lines `"CT" + Array.IndexOf(CtDex.All, CtDex.Of(id)) + "_win"`.

In the loop that draws leftover projectiles (`foreach (Proj item4 in w.proj)`), first line: `if (item4.ct != null) { continue; }`

**App.cs**: wrap the lore lists, `From = CtDex.Join(new string[26] {...}, null)`, `Nick` with `CtDex.Nick`, `Bio` with `CtDex.Bio`, and `Clips = WithCritters(new Clip[26][] {...})`.

## A bug I found in your game

`StepPlug` (Toaster Knight) can crash: `p.done` sometimes holds numbers that are not fighters. First line of its first loop:
```csharp
if (item < 0 || item >= f.Count) { continue; }
```

## Tested, in a rebuilt copy of the game

- Every move of all 17 on a dummy
- 6,000 matches of a player who grabs a lot against the CPU, watching for anybody who gets stuck: none
- More than 10,000 CPU matches against everybody. Each of the 15 critters wins between 40% and 56%
- Not made yet: lore clips for the Surveyor and the Rubber Ducky
- Not tested: a LAN match with critters, a real phone
