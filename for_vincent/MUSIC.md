# Adding the music

19 original songs: 13 from Iron Fauna and 6 from Faction Command. Every match picks a new song, mixed with the game's own. The name shows at the top left, and **M** skips to the next one.

## 1. The songs

Put the 19 `.ogg` files from [music](music) into `Audio`, and add the lines of [audio_index_lines.txt](music/audio_index_lines.txt) to the end of `Audio/index.txt`.

This PowerShell line downloads them to a folder `SmashMusic` on your desktop:

```powershell
$d = [Environment]::GetFolderPath("Desktop") + "\SmashMusic"
$z = "$env:TEMP\music.zip"; $t = "$env:TEMP\music_kit"
Invoke-WebRequest "https://github.com/a6407805-alt/smash-builds/archive/refs/heads/wilbur-fighter.zip" -OutFile $z
Expand-Archive $z $t -Force
Copy-Item "$t\smash-builds-wilbur-fighter\for_vincent\music" $d -Recurse -Force
explorer $d
```

## 2. The code

Create [Jukebox.cs](music/Jukebox.cs) and paste it in whole. `App` needs the word `partial`.

## 3. The pastes, all in App.cs

Where a match starts, replace `sfx.Music((demo != null) ? "m_battle" : Stage.Tunes[num]);` with:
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
Replace every `sfx.Music("m_menu");` with:
```csharp
sfx.Music(Jukebox.Menu());
```
In `Update`, after `WindowKey();`:
```csharp
SongTick();
```
A missing song is skipped, so you can leave some out. The song never touches the match itself, so LAN stays in sync.
