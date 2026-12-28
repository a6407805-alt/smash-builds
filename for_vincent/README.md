# Wilbur for S.M.A.S.H

Wilbur as a working fighter, made against version 2026.12.27.10. `Wilbur_in_SMASH.mp4` shows him in the game.

- `Wilbur.cs`: his whole fighter (stats, moves, specials, Crash Attack, CPU brain, effects)
- `files/`: his figure, clips, portrait and sounds in the game's own formats, to go into `game.pak`

## Adding him

1. Pack everything in `files/Clips`, `Figures`, `Portraits` and `Audio` into `game.pak`, and add `files/audio_index_lines.txt` to the end of `Audio/index.txt`.
2. Add `Wilbur.cs` to the project and make `Defs`, `Fighter`, `World`, `Cpu` and `GameView` partial.
3. Hook him in:

| Where | What to add |
|---|---|
| `Defs` | `Wilbur()` as entry 26 of `All`, 26 in `Roster`, `WB_` in `Mouth`, `A_wilbur` as his announcer call, a down throw using the clip `SitThrow` (release 16), and an endless jab from `Jab1` into `Jab3` |
| `Fighter`, specials | `PigSpecial(up, down, side)` picks the move, `SpecialPig()` runs it when `Piggy` |
| `Fighter`, Crash Attack | start with the clip `SuperStart` and a freeze of 32, then `CrashPig(frame)` each tick |
| `Fighter`, holding | `PinPig(victim)` places whoever he holds |
| `Fighter`, size | multiply bones, hitbox offsets, hitbox radius and `Height` by `Fat`; `Squash` returns `PigShape` when it is not null |
| `Fighter`, tick and death | call `PigTick()` every tick; set `feast` and `slotT` to 0 when he dies |
| `World` | step projectiles of kind `piggas` with `StepPig`, and count that kind as rooted; on a KO call `PigBank(victim id)` on the one who scored it; damage dealt goes up 3% per `feast` |
| `Cpu` | `ExtraPig` with the other extras, `Digger(target)` while attacking, `PigFly()` during his Crash Attack |
| `GameView` | `PigEvent` with the other events, `ExtrasPig` per fighter, `DrawPig` once a frame, `CrashesPig` for his Crash Attack |
| `FighterView` | items attach to the bone `mouth`; `_Gild` is 1 while `SuperPig` |
| Lists | title screen, lore (`From`, `Nick`, `Bio`, `Clips`), skins, victory color and `WB_win` lines |

He won about half of 800 test matches against the other CPUs.
LAN: everyone needs a build that has him.
