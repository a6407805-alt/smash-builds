# Iron Fauna

Pick one of ten mechs, then give it four of the 60 moves in the Dojo. The Dojo plays a clip of every move.

**First install [base-fighters](../base-fighters/INSTALL.md)**, once. If it is already in the game, skip it.

The "find" lines come from a rebuilt copy of version 2026.12.27.10, so names of local variables can differ from the real source. Look for the same place, not the same letters.

**His number.** Fighters are numbered by their place in `Defs.All`, from 0. He goes at the end, so his number is how many there are now (26 in version 2026.12.27.10). Use the same number in `Roster`, and keep the same order in every list below.

## 1. Files

Download [iron-fauna.zip](https://raw.githubusercontent.com/a6407805-alt/smash-builds/wilbur-fighter/for_vincent/packs/iron-fauna/iron-fauna.zip). Copy `Audio`, `Clips`, `Figures`, `Lore`, `Portraits` into the folders where the game keeps the same kind of files. Add the lines of `audio_index_lines.txt` to the end of `Audio/index.txt`. `Lore` holds the clips for the lore screen, as .ogv.

## 2. New code files

Add these whole, next to the game's own code: [Fauna.cs](Fauna.cs), [FaunaMenu.cs](FaunaMenu.cs), [FaunaMoves.cs](FaunaMoves.cs).

Add the word `partial` to these classes, if it is not there yet: `App`, `Bank`, `Cpu`, `Defs`, `Fighter`, `GameView`, `Skins`, `Slot`.

## 3. Small changes in the game's own files

### Defs.cs

**`Load()`, the list `All`**

Add to the end of the list `All`, and raise its size by 1:
```csharp
Fauna(0)
```

**`Roster`**

Add to the end of the list `Roster`, and raise its size by 1:
```csharp
<the number of this fighter, see "His number">
```

**First lines of `Call`**

Add as the first lines inside `public static string Call(int d)`:
```csharp
if (d == If)
{
	return "A_ironfauna";
}
```

**First lines of `Mouth`**

Add as the first lines inside `public static string Mouth(int d)`:
```csharp
if (d == If)
{
	return "IF_";
}
```

**`Load()`, the loop that loads the clips**

Change (inside `public static void Load()`):
```csharp
Def[] all = All;
```
to:
```csharp
Def[] all = WithMechs(All);
```

**Inside that loop**

Change:
```csharp
"Fighters/" + def.id
```
to:
```csharp
"Fighters/" + (def.fig ?? def.id)
```

### App.cs

**`Clips`**

Add to the end of the list `Clips`, and raise its size by 1:
```csharp
new Clip[9]
{
	new Clip("PICK YOUR MECH", "Ten bodies with their own weight, speed and power. Choose on the character screen."),
	new Clip("THE DOJO", "Sixty moves in six styles. Give every mech its own four specials."),
	new Clip("THROWS", "Suplex, powerbomb, piledriver: get close and the whole body goes for a ride."),
	new Clip("SUBMISSIONS", "Armbars and leg locks. What you crank stays damaged for a while."),
	new Clip("PINFALL 1-2-3", "Cover somebody who is down. They have to mash to kick out."),
	new Clip("PHILLY SHELL", "Roll with their punch, then pay it back."),
	new Clip("SEISMIC STOMP", "Up, and then all the way down."),
	new Clip("OVERCLOCK", "Damage fills the meter. When it is full, your next special hits 30% harder."),
	new Clip("IRON OVERDRIVE", "He roars, he rushes, and whoever he catches gets the whole dojo at once.")
}
```

**`From`**

Add to the end of the list `From`, and raise its size by 1:
```csharp
"IRONFAUNA, the robot brawler"
```

**`Nick`**

Add to the end of the list `Nick`, and raise its size by 1:
```csharp
"\"Ten Mechs, One Dojo\""
```

**`Bio`**

Add to the end of the list `Bio`, and raise its size by 1:
```csharp
"Deep under the city there is a league where robots settle things with their hands. Ten machines made it to the top of the ladder: Ironclad, Bastion, Overclock, Ripjaw, Afterburn, Voltaic, Salvo, Goliath, Mantis and Aegis. They share one dojo with sixty moves on the wall, from the one-inch palm to the tombstone, and every mech trains the four it likes best. They bow before a fight. They do not always bow after."
```

**`Title()`, the row of faces**

Add to the end of the list `array` (inside `private void Title()`), and raise its size by 1:
```csharp
"IronFauna"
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

**Where the match is made**

Find:
```csharp
fighter.skin = item.skin;
```
Add after it:
```csharp
fighter.kit = (item.cpu ? 0u : ((net == null && item.def == Defs.If) ? FaunaDex.Saved(item.skin) : item.kit));
```

**The costume button of the character screen**

Find:
```csharp
string text = Skins.Name(slot.def, slot.skin);
```
Add after it:
```csharp
if (slot.def == Defs.If)
{
	text += " ▾";
}
```

**What that button does**

Find:
```csharp
if (slots[q].cpu)
{
	slots[q].skin = Skins.Turn(slots[q].def, slots[q].skin, 1);
```
Add before it:
```csharp
if (slots[q].def == Defs.If)
{
	sfx.Play("o_select", 0.5f);
	MechMenu(q);
	return;
}
```

**`Update`: the two new pages use the normal menu controls**

Find:
```csharp
case 17:
```
Add after it:
```csharp
case 31:
case 32:
```

**`StopVideo`**

Change:
```csharp
vid.isPlaying && screen != 7)
```
to:
```csharp
vid.isPlaying && screen != 7 && screen != 32)
```

**The character cards**

Change:
```csharp
new Vector2(num5, num5), Color.white, Hud.Face(def.id)
```
to:
```csharp
new Vector2(num5, num5), Color.white, (def.mech > 0) ? Skins.Face(def.id, 0) : Hud.Face(def.id)
```

### FighterView.cs

**A new field**

Find:
```csharp
private int defi = -1;
```
Add after it:
```csharp
private string fig;
```

**`Load()`**

Find:
```csharp
defi = f.defi;
```
Add after it:
```csharp
fig = f.def.fig;
```

**`Load()`, next line**

Change:
```csharp
"Fighters/" + f.def.id
```
to:
```csharp
"Fighters/" + (f.def.fig ?? f.def.id)
```

**`Tick`**

Change:
```csharp
if (defi != f.defi)
```
to:
```csharp
if (defi != f.defi || fig != f.def.fig)
```

### Shade.cs

**Constructor**

Change:
```csharp
"Fighters/" + v.f.def.id
```
to:
```csharp
"Fighters/" + (v.f.def.fig ?? v.f.def.id)
```

### Fighter.cs

**Delete the field `public int skin;`. `Fauna.cs` has a property with that name, which also switches the mech**


**Where a special is picked by fighter id**

Find:
```csharp
case "FlapJackFiona":
text2 = FionaSpecial(
```
Add before it:
```csharp
case "IronFauna":
	text2 = IronSpecial(flag, flag2, flag3);
	if (text2 == null)
	{
		return;
	}
	break;
```

**The switch that runs Crash Attacks**

Find:
```csharp
case "PorcelainMenace":
CrashFan(num);
```
Add before it:
```csharp
case "IronFauna":
	CrashIron(num);
	return;
```

**Where a Crash Attack starts**

Find:
```csharp
Set(St.Crash, anim);
```
Add before it:
```csharp
if (Iron)
{
	anim = "OverStart";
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
if (me.Iron)
{
	return ExtraIron(T, dx, dy, ax, dir);
}
```

### GameView.cs

**Where Crash Attacks are drawn**

Find:
```csharp
case "PorcelainMenace":
CrashesFan(
```
Add before it:
```csharp
case "IronFauna":
	CrashesIron(star, vector3);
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
case "IronFauna":
	sfx.Say(e.who, "IF_crash1", 12, 1f);
	break;
```

**Where taunts speak**

Find:
```csharp
else if (fighter.defi == 23)
```
Add before it:
```csharp
else if (fighter.Iron)
{
	this.sfx.Say(item.who, "IF_taunt1", 9, 1f);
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
case "IronFauna":
	return Hangar;
```

**`Deal`: two people may pick the same mech**

Find:
```csharp
item.skin = (item.skin % num + num) % num;
```
Add after it:
```csharp
if (item.Iron)
{
	continue;
}
```

**`Face`**

Change:
```csharp
if (k <= 0 || k >= 100
```
to:
```csharp
if ((k <= 0 && id != "IronFauna") || k < 0 || k >= 100
```

**`Shoot`**

Find:
```csharp
}).Add(num, cpu: false, 5, 0, "x");
```
Add after it:
```csharp
fighter.skin = k;
```

**`Shoot`, before the camera is placed (`num2` is the height of the picture)**

Find:
```csharp
bool flag = Prop(id, k) != null;
```
Add after it:
```csharp
if (fighter.Iron)
{
	fighterView.Figure.SetPositionAndRotation(vector, Quaternion.Euler(0f, 148f, 0f));
	vector += new Vector3(-0.03f * num2, 0.265f * num2, 0f);
	num2 *= 0.62f;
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
FaunaSounds();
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
else if (id == "IronFauna")
{
	color = new Color(0.12f, 0.2f, 0.28f);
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
else if (id == "IronFauna")
{
	lines = "IF_win,IF_win2,IF_win3";
}
```

### Net.cs

**`Want`: the four moves travel with the costume**

Find:
```csharp
public byte skin;
```
Add after it:
```csharp
public uint kit;
```

**`Want`, where it is written**

Find:
```csharp
w.Write(skin);
```
Add after it:
```csharp
w.Write((def == Defs.If) ? FaunaDex.Saved(skin) : 0u);
```

**`Want`, where it is read**

Find:
```csharp
byte b3 = r.ReadByte();
```
Add after it:
```csharp
uint num = r.ReadUInt32();
```

**Next lines**

Find:
```csharp
skin = b3,
```
Add after it:
```csharp
kit = num,
```

**Where a guest's `Want` goes into a slot, both times**

Find, every time it appears:
```csharp
slot.skin = item.skin;
```
Add after it:
```csharp
slot.kit = item.kit;
```

**The check for changes**

Change:
```csharp
slot.skin != item.skin ||
```
to:
```csharp
slot.skin != item.skin || slot.kit != item.kit ||
```

**`SendLobby`**

Find:
```csharp
w.Write((byte)slot3.skin);
```
Add after it:
```csharp
if (slot3.owner == 0 && !slot3.cpu)
{
	slot3.kit = ((slot3.def == Defs.If) ? FaunaDex.Saved(slot3.skin) : 0u);
}
w.Write(slot3.cpu ? 0u : slot3.kit);
```

**Where a guest reads the lobby**

Find:
```csharp
byte[] array4 = new byte[12];
```
Add after it:
```csharp
uint[] kits = new uint[12];
```

**Inside that loop**

Find:
```csharp
array4[l] = r.ReadByte();
```
Add after it:
```csharp
kits[l] = r.ReadUInt32();
```

**Further down**

Find:
```csharp
slot.skin = array4[m];
```
Add after it:
```csharp
slot.kit = kits[m];
```

The shared part for fighters goes in as well, but `CritterList.cs` can stay empty.

## Check

Tested by putting only this and the shared part into the clean game, building it and letting the computer play matches: no errors. LAN: everyone needs the same build.
