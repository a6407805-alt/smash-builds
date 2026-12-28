# Shared part for new maps

Needed once for any of the maps.

The "find" lines come from a rebuilt copy of version 2026.12.27.10, so names of local variables can differ from the real source. Look for the same place, not the same letters.

## 1. New code files

Add these whole, next to the game's own code: [ExtraMaps.cs](ExtraMaps.cs).

Add the word `partial` to these classes, if it is not there yet: `Stage`, `World`.

Also create `MapList.cs`, with one line for each map you install:
```csharp
namespace SMASH;

public static partial class ExtraMaps
{
	public static readonly ExtraMap[] All = new ExtraMap[]
	{
		// Stage.MaxLotMap(),
	};
}
```

## 2. Small changes in the game's own files

### Stage.cs

**`Names`**

Put this around the list, and leave what is in it alone:
```csharp
string[] Names = ExtraMaps.Add( ...the list you have... , (ExtraMap q) => q.name);
```

**`Notes`**

Put this around the list, and leave what is in it alone:
```csharp
string[] Notes = ExtraMaps.Add( ...the list you have... , (ExtraMap q) => q.note);
```

**`Tunes`**

Put this around the list, and leave what is in it alone:
```csharp
string[] Tunes = ExtraMaps.Add( ...the list you have... , (ExtraMap q) => q.tune);
```

**`Build(int map)`, in the switch**

Find:
```csharp
default:
stage.Lab();
```
Add before it:
```csharp
case int _ when ExtraMaps.Of(map) != null:
	ExtraMaps.Of(map).build(stage);
	break;
```

**Where the stage moves every frame**

Find:
```csharp
BeachTick();
```
Add after it:
```csharp
DealerTick();
```

### World.cs

**Constructor `World(Rules r)`**

Find:
```csharp
if (r.map == 1)
{
	W = 92f;
```
Add before it:
```csharp
ExtraSize(r.map);
```

**Same constructor, after the floor is added**

Find:
```csharp
if (r.map == 0)
{
	plats.Add(
```
Add before it:
```csharp
ExtraPlats(r.map);
```

**Where `Cars()` is called**

Change:
```csharp
rules.hazards && rules.map == 0
```
to:
```csharp
rules.hazards && (rules.map == 0 || ExtraCars)
```

### App.cs

**The map pictures**

Change:
```csharp
shots = new Texture[5]
```
to:
```csharp
shots = new Texture[Stage.Names.Length]
```

**The random map**

Change:
```csharp
seed / 7 % 5
```
to:
```csharp
seed / 7 % Stage.Names.Length
```

**`Maps()`, the loop that takes the pictures**

Change:
```csharp
for (int i = 0; i < 5; i++)
{
	Shot(i);
```
to:
```csharp
for (int i = 0; i < Stage.Names.Length; i++)
{
	Shot(i);
```

**`Maps()`: replace everything from `Vector2 sz = ...` to `reference = num;` (it places the six cards) with a 3 by 3 grid**

New code:
```csharp
Vector2 sz = new Vector2(500f, 288f);
List<int> order = new List<int> { 0, 1, 3, 4, 2 };
for (int o = 5; o < Stage.Names.Length; o++)
{
	order.Add(o);
}
order.Add(-1);
for (int o = 0; o < order.Count; o++)
{
	Card(order[o], new Vector2((float)(o % 3 - 1) * 520f, 280f - (float)(o / 3) * 300f), sz);
}
sel = Mathf.Max(0, order.IndexOf(map));
```

**The small text on a map card**

Change:
```csharp
Stage.Notes[m], 20,
```
to:
```csharp
Stage.Notes[m], 15,
```


## Check

Tested by putting only this into the clean game, building it and letting the computer play matches: no errors. LAN: everyone needs the same build.
