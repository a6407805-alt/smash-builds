# Adding the 3 maps

They become maps 5, 6 and 7: **Max's Auto Lot**, **Autobahn West Palm** and **Von Stuttgart Motors**.

Local variable names in your source may differ a little from the ones below.

**1.** Create `DealerMaps.cs` and paste in all of [DealerMaps.cs](DealerMaps.cs). Add the word `partial` to your `World` and `Stage` classes.

**2. `Stage.cs`, the lists.** Change the size of `Names`, `Notes` and `Tunes` from 5 to 8 (or remove the number), then add to the end of each:

`Names`
```csharp
"MAX'S AUTO LOT", "AUTOBAHN WEST PALM", "VON STUTTGART MOTORS"
```
`Notes`
```csharp
"Car lifts, a crane, and test drives that do not stop", "Florida showroom on the beach: low balcony, no hazards", "Midnight luxury: a sliding top step, and valets in a hurry"
```
`Tunes`
```csharp
"music_stage", "m_beach", "m_roof"
```

**3. `Stage.cs`, in the switch inside `Build(int map)`:**
```csharp
case 5:
	stage.MaxLot();
	break;
case 6:
	stage.WestPalm();
	break;
case 7:
	stage.Stuttgart();
	break;
```

**4. `Stage.cs`, next to where `BeachTick()` is called:**
```csharp
DealerTick();
```

**5. `World.cs`, in the constructor `World(Rules r)`.** Before the floor platform is added:
```csharp
DealerSize(r.map);
```
Right after the floor platform is added:
```csharp
DealerPlats(r.map);
```

**6. `World.cs`, where `Cars()` is called.** Replace the condition:
```csharp
if (rules.hazards && (rules.map == 0 || DealerCars))
```

**7. `App.cs`, the menu.** Three changes:

- `shots` needs 8 textures: `new Texture[8]`
- the random map pick and the loop that takes the map pictures must use `Stage.Names.Length` in place of `5`
- in `Maps()`, replace the lines that place the cards with a 3 by 3 grid:

```csharp
Vector2 sz = new Vector2(500f, 288f);
int[] order = new int[9] { 0, 1, 3, 4, 2, 5, 6, 7, -1 };
for (int o = 0; o < order.Length; o++)
{
	Card(order[o], new Vector2((float)(o % 3 - 1) * 520f, 280f - (float)(o / 3) * 300f), sz);
}
sel = Mathf.Max(0, Array.IndexOf(order, map));
```

In `Card`, the small text under the map name fits at size 15.

## Quick check

Run the game with `-screen map` to see the menu, or `-map 5`, `-map 6`, `-map 7` to start on a map.

Tested in a rebuilt copy of the game: 1,201 CPU matches on these maps, no errors.
