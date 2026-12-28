# Critters of Calamity — S.M.A.S.H. Art & Move Design Status

Branch: `critters-art` (branched from `wilbur-fighter`).
Scope: `for_vincent/critters/` only. No game code modified; `critters-of-calamity` repo untouched.

## Roster Progress (3 / 15)

| # | Fighter | Status | Tris | Bones | Actions | Sounds | Portrait | Preview | Notes |
|---|---|---|---|---|---|---|---|---|---|
| 1 | **CurlyTail** | **Done & Verified** | 16,611 | 19 | 44 / 44 | 15 WAV | 512×512 RGBA | 2138×2042 | Also passed local S.M.A.S.H. mod load check (Godot 4.8) |
| 2 | **Necromouser** | **Done & Verified** | 14,376 | 21 | 44 / 44 | 15 WAV | 512×512 RGBA | 2138×2042 | Includes `prop_skull_staff`, `prop_skeleton`, `prop_bloat`, `prop_miasma`; 0 verify failures |
| 3 | **EmperorPenguin** | **Done & Verified** | 15,244 | 13 | 44 / 44 | 15 WAV | 512×512 RGBA | 2138×2042 | Includes `prop_iceberg`, `prop_snowball`; belly-slide & avalanche; 0 verify failures |
| 4 | Cockatrice | In progress | — | — | — | — | — | — | — |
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

### Deep Stress-Test Results (4-Part Suite)
1. **glTF 2.0 binary & buffer integrity (`test_glb_binary.py`):** **0 failures**
   - Single skin (`19` joints), all `inverseBindMatrices` finite and invertible (`|det| = 1.0000`).
   - `16,611` tris / `11,568` verts across 6 meshes; all normals unit-length & finite; all `JOINTS_0` in `[0, 18]`; all `WEIGHTS_0` sum to `1.0` (`<= 2` non-zero weights/vert).
   - glTF coordinates verified: feet at `Y = +0.0005`, crown height `1.804`, facing `+Z` (`snout max_z = +0.776` vs back `min_z = -0.624`).
   - All `44` animation samplers start at `t = 0`, strictly increase at `60 FPS`, use unit quaternions, and have positive finite scales.
2. **Every-frame re-import test (`test_all_frames.py` — 1,776 frames across all 44 actions):**
   - Root horizontal XY drift: **`0.000000`** across every frame.
   - Grounded floor check (`31` grounded actions): worst `min_z = -0.00000` (`Roll f22`).
   - Loop closure (`10` loops): `dpos = 0.00000`, `drot <= 0.125°` (`Shield`).
   - Hitbox bone world positions verified across all 27 moves (forward strikes reach `-0.72` to `-1.05` forward; up moves reach `+1.55` to `+1.70` high; `DownAir` reaches `+0.17` to `+0.22` low; `BackAir` reaches `+0.55` behind).
   - Note: `24` intentional fast-strike frames (e.g., 3-frame arm swing on `Jab1`, `Jab2`, `UpTilt`, `UpAir`) exceed `45°/frame` (max `98.96°` on `UpAir f10 UpperArmL`), and `prop_golden_axe` moves smoothly up to `0.194` units/frame during `ForwardSmash`/`Victory` draw-out. No unintended gimbal flips or pops observed in motion strips.
3. **Audio quality & boundary-click test (`test_audio.py`):** **0 warnings/failures (15 / 15 PASS)** after fix
   - Initial test caught non-zero starting samples (`0.216–0.635`) on `hurt1`, `hurt2`, `hurt3`, `special_neutral`, and `taunt`. Added a `4 ms` fade-in and `10 ms` fade-out envelope in `make_sounds.py`, regenerated all 15 WAVs, and re-tested: all 15 pass mono `44100 Hz` 16-bit PCM, `peak = 0.88`, `rms = 0.146–0.314`, `|dc| <= 0.0017`, `end_edge <= 0.001`, `start_edge <= 0.077`.
4. **Multi-frame motion strip inspection (`motion_test.png`):** Rendered 6 frames each across `Walk`, `Run`, `Roll`, `ForwardSmash`, `SpecialNeutral`, `SpecialSide`, `SpecialUp`, and `CrashFinish` from the re-imported GLB and visually inspected — smooth loops, grounded feet, clean 360° roll, clean axe draw/cleave/sheath, and clean soaring recovery spiral.

### What Changed from Source `CurlyTail.fbx` / Issues Encountered
1. Source FBX totaled `51,878` triangles (mostly high-poly rivets, pauldrons, and gauntlet rings). Decimated cleanly per mesh preserving material/UV seams down to `16,611` triangles.
2. Source FBX rig only had `7` bones (`Root`, `Hips`, `Chest`, `Head`, `Tail`, `FootL`, `FootR` — no arm, elbow, hand, knee, or weapon bones). Rebuilt a `19`-bone rig with component-based weights and zero bleed.
3. Source `Gear_golden_war_axe` shared a mesh with its front chest harness strap/buckle and slightly clipped the brown back shell. Separated the harness onto `prop_golden_chestplate` and shifted `prop_golden_axe` outward on its own `Axe` bone so it clears the shell cleanly at rest and animates into his right hand for `ForwardSmash`, `SpecialNeutral`, `CrashFinish`, and `Victory`.
4. All 5 golden gear items from the FBX were kept and renamed `prop_*` so game code can toggle or gild them if desired.
5. Note on **audio & engine testing:** WAV files were procedurally synthesized and numerically verified (headers, peak, RMS), not auditioned by ear. GLB/animations were verified in Blender 5.3 re-import only — not yet imported into S.M.A.S.H. (game integration is Claude's step).
6. During `render_art.py`, Blender's empty factory scene defaulted to 24 FPS which compressed imported 60 FPS glTF keyframe ranges by 0.4×; setting `scene.render.fps = 60` before importing the GLB fixed it cleanly.
7. Visual inspection of `preview.png` prompted toning back excessive backward lean on `UpTilt`, `UpSmash`, `UpAir`, and `CrashStart`, reducing excessive back-turning twist on `Jab2`, `Roundhouse`, and `SpecialDown`, shifting `SpecialUp`'s preview frame to `f12`, and renaming mesh datablocks to match `prop_*` node names.
