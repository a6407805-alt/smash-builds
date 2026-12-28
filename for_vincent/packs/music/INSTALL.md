# 19 songs

13 songs from Iron Fauna and 6 from Faction Command, mixed in with the game's own. The name shows at the start of a match, and M skips to the next song.

The "find" lines come from a rebuilt copy of version 2026.12.27.10, so names of local variables can differ from the real source. Look for the same place, not the same letters.

## 1. Files

Download [music.zip](https://raw.githubusercontent.com/a6407805-alt/smash-builds/wilbur-fighter/for_vincent/packs/music/music.zip). Copy `Audio` into the folders where the game keeps the same kind of files. Add the lines of `audio_index_lines.txt` to the end of `Audio/index.txt`.

## 2. New code files

Add these whole, next to the game's own code: [Jukebox.cs](Jukebox.cs).

Add the word `partial` to these classes, if it is not there yet: `App`.

## 3. Small changes in the game's own files

### App.cs

**Where a match starts**

Change:
```csharp
sfx.Music((demo != null) ? "m_battle" : Stage.Tunes[num]);
```
to:
```csharp
ownTune = Stage.Tunes[num];
if (demo != null)
{
	sfx.Music("m_battle");
}
else
{
	Song(Jukebox.Fight(ownTune), show: true);
}
```

**Every place that plays the menu song**

Change, every time it appears:
```csharp
sfx.Music("m_menu");
```
to:
```csharp
sfx.Music(Jukebox.Menu());
```

**`Update`**

Find:
```csharp
WindowKey();
```
Add after it:
```csharp
SongTick();
```

The song never touches the match itself, so LAN stays in sync. A missing song is skipped, so some can be left out.

## Check

Tested by putting only this into the clean game, building it and letting the computer play matches: no errors. LAN: everyone needs the same build.
