# Adding Iron Fauna

![Mech screen and Dojo](ironfauna_menus.jpg)

One fighter with 10 mechs to pick from and a Dojo menu with 60 special moves. He becomes fighter 27, so add [Wilbur](WILBUR.md) (26) first. Without Wilbur, change `If = 27` in `Fauna.cs` and every `27` below to your next free number.

Local variable names in your source may differ a little from the ones below.

## 1. His files

Paste this into PowerShell. It makes a folder `IronFaunaFiles` on your desktop:

```powershell
$d = [Environment]::GetFolderPath("Desktop") + "\IronFaunaFiles"
$z = "$env:TEMP\fauna.zip"; $t = "$env:TEMP\fauna_kit"
Invoke-WebRequest "https://github.com/a6407805-alt/smash-builds/archive/refs/heads/wilbur-fighter.zip" -OutFile $z
Expand-Archive $z $t -Force
Copy-Item "$t\smash-builds-wilbur-fighter\for_vincent\ironfauna\files" $d -Recurse -Force
explorer $d
```

Put `Clips`, `Figures`, `Portraits` and `Audio` in with the same folders of your game, and add the lines of `audio_index_lines.txt` to the end of `Audio/index.txt`.

## 2. His code

Create these three files and paste them in whole:

| File | What it is |
|---|---|
| [Fauna.cs](ironfauna/Fauna.cs) | the fighter: 10 sets of stats, how the moves work, CPU, effects, sounds |
| [FaunaMoves.cs](ironfauna/FaunaMoves.cs) | the 60 moves as data. Change damage or knockback here |
| [FaunaMenu.cs](ironfauna/FaunaMenu.cs) | the mech screen and the Dojo |

`App`, `Defs`, `Fighter`, `World`, `Cpu`, `GameView`, `Skins` and `Bank` need the word `partial`.

## 3. The small pastes

### Def.cs and Slot.cs

New fields in `Def`:
```csharp
public string fig;
public int mech;
```
New field in `Slot`:
```csharp
public uint kit;
```

### Defs.cs

At the end of the `All` list (number 27):
```csharp
Fauna(0)
```
At the end of `Roster`: `27`

Announcer call, then voice prefix:
```csharp
case 27:
	return "A_ironfauna";
```
```csharp
case 27:
	return "IF_";
```
In `Load()`, the loop that loads the clips must also run over the other nine mechs. Before the loop:
```csharp
Mechs = new Def[10];
Mechs[0] = All[If];
for (int k = 1; k < 10; k++)
{
	Mechs[k] = Fauna(k);
}
List<Def> all = new List<Def>(All);
all.AddRange(Mechs[1..]);
```
Loop over `all`, and load the figure with:
```csharp
"Fighters/" + (def.fig ?? def.id)
```

### FighterView.cs, Shade.cs, BirdActor.cs

Same change where they load `"Fighters/" + ...def.id`: use `(def.fig ?? def.id)`.

In `FighterView`, add a field `private string fig;`, set `fig = f.def.fig;` in `Load()` next to `defi = f.defi;`, and reload when it changes:
```csharp
if (defi != f.defi || fig != f.def.fig)
```
After the figure is placed for the frame (so thrown fighters tip over):
```csharp
if (f.tilt != 0f)
{
	go.transform.RotateAround(vector + Vector3.up * (f.Height / 18f), Vector3.forward, (float)f.face * f.tilt);
}
```

### Fighter.cs

Delete the field `public int skin;`. `Fauna.cs` replaces it with a property that also switches the mech.

Where a special is picked by fighter id:
```csharp
case "IronFauna":
	text2 = IronSpecial(flag, flag2, flag3);
	if (text2 == null)
	{
		return;
	}
	break;
```
Where the running special is stepped:
```csharp
if (Iron)
{
	SpecialIron();
	return;
}
```
Where a held fighter is placed:
```csharp
if (Iron)
{
	PinIron(fighter);
	return;
}
```
When a special lands (`SpecialLand`), before the others:
```csharp
if (Iron)
{
	IronLand();
	return;
}
```
Crash Attack switch, then its clip and freeze:
```csharp
case "IronFauna":
	CrashIron(num);
	return;
```
```csharp
if (Iron) { anim = "OverStart"; }
if (Iron) { num = 44; }
```
In the every-tick list:
```csharp
IronTick();
```
After a KO, where a fighter is reset:
```csharp
limpT = (weakT = 0);
hotMove = false;
```
First line of `CounterHit`:
```csharp
if (Shelled(a, proj))
{
	return true;
}
```
First line of `OnDeal`:
```csharp
IronDeal(d);
```
`Brisk` (the speed factor) is multiplied by `Limp`. `Height` uses the crouch factor also when:
```csharp
(Art != null && Art.low)
```

### World.cs

At the start of `Strike`, where `mult` is worked out and `a` is not null:
```csharp
mult *= a.Hot;
```

### Cpu.cs

```csharp
if (me.Iron)
{
	return ExtraIron(T, dx, dy, ax, dir);
}
```

### GameView.cs

In the line of `...Event(e) ||` checks: `IronEvent(e) ||`

With the other extras of each fighter:
```csharp
ExtrasIron(item3);
```
Where Crash Attacks are drawn, then where they start their sound, then taunts:
```csharp
case "IronFauna":
	CrashesIron(star, vector3);
	return;
```
```csharp
case "IronFauna":
	sfx.Say(e.who, "IF_crash1", 12, 1f);
	break;
```
```csharp
else if (fighter.defi == 27)
{
	this.sfx.Say(item.who, "IF_taunt1", 9, 1f);
}
```

### Skins.cs

In `Of(string id)`:
```csharp
case "IronFauna":
	return Hangar;
```
In `Deal`, right after `item.skin` is brought into range (two people may pick the same mech):
```csharp
if (item.Iron)
{
	continue;
}
```
In `Shoot`, after the fighter is made:
```csharp
fighter.skin = k;
```
and before the camera is placed:
```csharp
if (fighter.Iron)
{
	fighterView.Figure.SetPositionAndRotation(vector, Quaternion.Euler(0f, 148f, 0f));
	vector += new Vector3(-0.03f * num2, 0.265f * num2, 0f);
	num2 *= 0.62f;
}
```
In `Face`, the check for the first costume must let him through:
```csharp
(k <= 0 && id != "IronFauna")
```

### Bank.cs and Victory.cs

With the other sound lists:
```csharp
FaunaSounds();
```
Win screen color and lines:
```csharp
else if (id == "IronFauna")
{
	color = new Color(0.12f, 0.2f, 0.28f);
}
```
```csharp
else if (id == "IronFauna")
{
	lines = "IF_win,IF_win2,IF_win3";
}
```

### App.cs

When the match is made, next to `fighter.skin = item.skin;`:
```csharp
fighter.kit = (item.cpu ? 0u : ((net == null && item.def == Defs.If) ? FaunaDex.Saved(item.skin) : item.kit));
```
In the costume button of the character screen, first thing when it is pressed:
```csharp
if (slots[q].def == Defs.If)
{
	sfx.Play("o_select", 0.5f);
	MechMenu(q);
	return;
}
```
In `Update`, the two new pages use the normal menu controls:
```csharp
case 31:
case 32:
	Nav();
	break;
```
![Dojo page with clips](ironfauna/dojo_page.jpg)

The Dojo plays a clip of the move you point at. Copy the 60 files from `ironfauna/files/lore` into your `lore` folder, next to the `.ogv` clips of the fighters. In `StopVideo`, keep clips running on the Dojo page:
```csharp
if ((bool)vid && vid.isPlaying && screen != 7 && screen != 32)
```
Without the clips the page still works, the picture just stays empty.

On the character cards, use `(def.mech > 0) ? Skins.Face(def.id, 0) : Hud.Face(def.id)`.

Each lore list grows by one: `From`, `Nick`, `Bio`, `Clips` and the title screen list (`"IronFauna"`).

### Net.cs (LAN)

The four moves travel with the costume, as one extra `uint` each time.

- `Want`: a field `public uint kit;`. Write it after `skin`, read it back in the same place:
```csharp
w.Write((def == Defs.If) ? FaunaDex.Saved(skin) : 0u);
```
- Where a guest's `Want` goes into a slot: `slot.kit = item.kit;`, and compare it with the skin when you check for changes.
- `SendLobby`, after each slot's skin:
```csharp
if (slot3.owner == 0 && !slot3.cpu)
{
	slot3.kit = ((slot3.def == Defs.If) ? FaunaDex.Saved(slot3.skin) : 0u);
}
w.Write(slot3.cpu ? 0u : slot3.kit);
```
- Where a guest reads the lobby: read the `uint` after each skin byte and put it in `slot.kit`.

## Tested, in a rebuilt copy of the game

- All 60 moves with all 10 mechs on a dummy: every one starts, hits and ends
- More than 4,000 CPU matches with random moves against everybody: no errors. He wins about 45%
- A LAN match with a custom move set stayed in sync
- The Dojo page with a real mouse pointer: the clip, text and damage change with the move
- Not tested: a real phone, a real Windows PC

`ironfauna/source/` holds the scripts that made the models and animations.
