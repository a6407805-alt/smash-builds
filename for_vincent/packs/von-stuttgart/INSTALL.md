# Von Stuttgart Motors

Midnight luxury: a sliding top step, and valets in a hurry.

**First install [base-maps](../base-maps/INSTALL.md)**, once. If it is already in the game, skip it.

The "find" lines come from a rebuilt copy of version 2026.12.27.10, so names of local variables can differ from the real source. Look for the same place, not the same letters.

## 1. New code files

Add these whole, next to the game's own code: [Stuttgart.cs](Stuttgart.cs).

Add the word `partial` to these classes, if it is not there yet: `Stage`.

## 2. One line

Add to the list in `MapList.cs`:
```csharp
Stage.StuttgartMap(),
```

That is all. The map menu and the random map pick it up by themselves.

## Check

Tested by putting only this and the shared part into the clean game, building it and letting the computer play matches: no errors. LAN: everyone needs the same build.
