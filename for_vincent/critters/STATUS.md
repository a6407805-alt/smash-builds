# Critters of Calamity — S.M.A.S.H. Art & Move Design Status

Branch: `critters-art` (branched from `wilbur-fighter`).
Scope: `for_vincent/critters/` only. No game code modified; `critters-of-calamity` repo untouched.

## Roster Progress (1 / 15)

| # | Fighter | Status | Tris | Bones | Actions | Sounds | Portrait | Preview | Notes |
|---|---|---|---|---|---|---|---|---|---|
| 1 | **CurlyTail** | **Done & Verified (awaiting approval)** | 16,611 | 19 | 44 / 44 | 15 WAV | 512×512 RGBA | 2138×2042 | Stopping here for user review before Necromouser |
| 2 | Necromouser | Pending | — | — | — | — | — | — | — |
| 3 | EmperorPenguin | Pending | — | — | — | — | — | — | — |
| 4 | Cockatrice | Pending | — | — | — | — | — | — | — |
| 5 | ToadAlchemist | Pending | — | — | — | — | — | — | — |
| 6 | Pyromaniac | Pending | — | — | — | — | — | — | — |
| 7 | BandOfTroublemakers | Pending | — | — | — | — | — | — | — |
| 8 | PlatyPope | Pending | — | — | — | — | — | — | — |
| 9 | CarnivorousQueen | Pending | — | — | — | — | — | — | — |
| 10 | Consul | Pending | — | — | — | — | — | — | — |
| 11 | KingOfTheMillions | Pending | — | — | — | — | — | — | — |
| 12 | CapybaraTrader | Pending | — | — | — | — | — | — | — |
| 13 | BloomingBriar | Pending | — | — | — | — | — | — | — |
| 14 | Faust | Pending | — | — | — | — | — | — | — |
| 15 | MoleAndShrew | Pending | — | — | — | — | — | — | — |

---

## Fighter 1: `CurlyTail` — Verified Details

Files in `for_vincent/critters/CurlyTail/`:
- `CurlyTail.glb` (2,622,964 bytes, glTF 2.0 binary)
- `moves.json` (27 attack/special/crash entries, Momentum 0–4 mechanic from the rulebook)
- `portrait.png` (512×512 RGBA transparent background, head and chest, rendered from re-imported GLB)
- `preview.png` (2138×2042 contact sheet showing the peak pose of all 27 moves, rendered from re-imported GLB)
- `sounds/` (15 original synthesized mono 44100 Hz 16-bit PCM WAV files):
  - Attacks: `atk1.wav`, `atk2.wav`, `atk3.wav`, `atk4.wav`
  - Hurts: `hurt1.wav`, `hurt2.wav`, `hurt3.wav`
  - KO / Taunt / Win: `ko.wav`, `taunt.wav`, `win.wav`
  - Specials: `special_neutral.wav`, `special_side.wav`, `special_up.wav`, `special_down.wav`
  - Extra Crash sound: `crash.wav`

### Clean Re-import Checks (`Blender 5.3.0 --factory-startup`, 60 FPS)
- **Single armature / skin:** 1 (`Rig`)
- **Bones (19):** `Root`, `Hips`, `Chest`, `Axe`, `Head`, `UpperArmL`, `ForearmL`, `HandL`, `UpperArmR`, `ForearmR`, `HandR`, `Sword`, `Tail`, `ThighL`, `ShinL`, `FootL`, `ThighR`, `ShinR`, `FootR`
- **Meshes (6):** `CurlyTail`, `prop_golden_axe`, `prop_golden_chestplate`, `prop_golden_gauntlet`, `prop_golden_sword`, `prop_tyrants_crown`
- **Triangle count:** `16,611` (< 20,000 limit)
- **Skinning:** max `2` bone influences per vertex (<= 4), `0` unweighted vertices
- **Rest pose:** feet at `Z = +0.0005`, crown height `1.804` units (`body_top = 1.724`, `axe_top = 1.950`), facing `-Y` in Blender (`+Z` in glTF)
- **Actions:** `44 / 44` exact names verified verbatim in raw GLB JSON and re-imported Blender scene
- **Loop closure (10 loops):** worst start-to-end difference `0.0022 rad` / `0.0000 pos` (`Shield`)
- **Root motion:** `0.00000` horizontal XY drift across all 44 actions
- **Floor check (grounded actions):** lowest evaluated body vertex `Z = -0.0000` (`SpecialNeutral` f21)
- **Deformation check:** no NaN/Inf, max evaluated body extent `2.09` (`Jab3` f15)
- **`moves.json` check:** all `anim` names exist in GLB, all `bone` names exist in GLB armature, all frame counts and hit windows match GLB, damage ranges within guidelines
- **Sounds check:** all 15 WAVs verified mono, 44100 Hz, 16-bit PCM, non-silent, no clipping (peak 0.88)
- **Portrait & preview check:** `portrait.png` verified 512×512 RGBA with all four corners alpha `0.0`; `preview.png` visually inspected

### What Changed from Source `CurlyTail.fbx` / Issues Encountered
1. Source FBX totaled `51,878` triangles (mostly high-poly rivets, pauldrons, and gauntlet rings). Decimated cleanly per mesh preserving material/UV seams down to `16,611` triangles.
2. Source FBX rig only had `7` bones (`Root`, `Hips`, `Chest`, `Head`, `Tail`, `FootL`, `FootR` — no arm, elbow, hand, knee, or weapon bones). Rebuilt a `19`-bone rig with component-based weights and zero bleed.
3. Source `Gear_golden_war_axe` shared a mesh with its front chest harness strap/buckle and slightly clipped the brown back shell. Separated the harness onto `prop_golden_chestplate` and shifted `prop_golden_axe` outward on its own `Axe` bone so it clears the shell cleanly at rest and animates into his right hand for `ForwardSmash`, `SpecialNeutral`, `CrashFinish`, and `Victory`.
4. All 5 golden gear items from the FBX were kept and renamed `prop_*` so game code can toggle or gild them if desired.
5. Note on **audio & engine testing:** WAV files were procedurally synthesized and numerically verified (headers, peak, RMS), not auditioned by ear. GLB/animations were verified in Blender 5.3 re-import only — not yet imported into S.M.A.S.H. (game integration is Claude's step).
6. During `render_art.py`, Blender's empty factory scene defaulted to 24 FPS which compressed imported 60 FPS glTF keyframe ranges by 0.4×; setting `scene.render.fps = 60` before importing the GLB fixed it cleanly.
7. Visual inspection of `preview.png` prompted toning back excessive backward lean on `UpTilt`, `UpSmash`, `UpAir`, and `CrashStart`, reducing excessive back-turning twist on `Jab2`, `Roundhouse`, and `SpecialDown`, shifting `SpecialUp`'s preview frame to `f12`, and renaming mesh datablocks to match `prop_*` node names.
