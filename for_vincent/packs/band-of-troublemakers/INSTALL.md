# Troublemakers

Three tanukis, one drum, no adult supervision.

**First install [base-fighters](../base-fighters/INSTALL.md)**, once. If it is already in the game, skip it.

The "find" lines come from a rebuilt copy of version 2026.12.27.10, so names of local variables can differ from the real source. Look for the same place, not the same letters.

## 1. Files

Download [band-of-troublemakers.zip](https://raw.githubusercontent.com/a6407805-alt/smash-builds/wilbur-fighter/for_vincent/packs/band-of-troublemakers/band-of-troublemakers.zip). Copy `Audio`, `Clips`, `Figures`, `Lore`, `Portraits`, `Props` into the folders where the game keeps the same kind of files (`Props` is a new folder, next to `Figures`). Add the lines of `audio_index_lines.txt` to the end of `Audio/index.txt`. `Lore` holds the clips for the lore screen, as .ogv.

## 2. New code files

Add these whole, next to the game's own code: [BandOfTroublemakers.cs](BandOfTroublemakers.cs).

## 3. One line

Add to the list in `CritterList.cs`:
```csharp
BandOfTroublemakers(),
```

That is all. He gets his number, menu card, lore page and sounds from that line.

## Check

Tested by putting only this and the shared part into the clean game, building it and letting the computer play matches: no errors. LAN: everyone needs the same build.
