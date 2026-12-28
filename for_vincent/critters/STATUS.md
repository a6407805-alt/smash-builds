# Critters of Calamity — S.M.A.S.H. Art & Move Design Status

Branch: `critters-art` (branched from `wilbur-fighter`).
Scope: `for_vincent/critters/` only. No game code committed; `critters-of-calamity` repo untouched; no game binaries/builds uploaded to GitHub.

## Roster Progress (17 / 17 Complete & Verified — 15 Critters + 2 Guest Fighters)

| # | Fighter | Status | Tris | Bones | Actions | Sounds | Portrait | Preview | Props (`prop_*`) & Notes |
|---|---|---|---|---|---|---|---|---|---|
| 1 | **CurlyTail** | **Done & Verified** | 16,611 | 19 | 44 / 44 | 15 WAV | 512×512 RGBA | 2138×2042 | `prop_golden_axe`, `prop_golden_chestplate`, `prop_golden_gauntlet`, `prop_golden_sword`, `prop_tyrants_crown` (decimated from 51.9k, 7→19 bone rebuild; 1,776-frame & audio-fade stress tests passed) |
| 2 | **Necromouser** | **Done & Verified** | 14,376 | 21 | 44 / 44 | 15 WAV | 512×512 RGBA | 2138×2042 | `prop_skull_staff`, `prop_skeleton` (from `Skeleton.fbx`), `prop_bloat` (from `TheBloat.fbx`), `prop_miasma`; 0 verify failures |
| 3 | **EmperorPenguin** | **Done & Verified** | 15,244 | 13 | 44 / 44 | 15 WAV | 512×512 RGBA | 2138×2042 | `prop_iceberg`, `prop_snowball`; belly-slide & avalanche; keeps original FBX colors (warm brown/gold vs runtime faction tint) |
| 4 | **Cockatrice** | **Done & Verified** | 12,598 | 13 | 44 / 44 | 15 WAV | 512×512 RGBA | 2138×2042 | `prop_shiny_gem`, `prop_egg`; fixed forward neck/head weighting & `prop_egg` floor seat after preview inspection |
| 5 | **ToadAlchemist** | **Done & Verified** | 12,740 | 13 | 44 / 44 | 15 WAV | 512×512 RGBA | 2138×2042 | `prop_potion_flask`, `prop_mushroom`; bouncy frog moves & poison counters |
| 6 | **Pyromaniac** | **Done & Verified** | 12,731 | 13 | 44 / 44 | 15 WAV | 512×512 RGBA | 2138×2042 | `prop_acorn_bomb`, `prop_oil_flask`; hyper squirrel flame dashes & oil/charcoal |
| 7 | **BandOfTroublemakers** | **Done & Verified** | 12,619 | 13 | 44 / 44 | 15 WAV | 512×512 RGBA | 2138×2042 | `prop_coin_token`, `prop_fallen_leaf`; decimated from 45.7k; 3-tanuki stack sway & taiko shockwave |
| 8 | **PlatyPope** | **Done & Verified** | 13,460 | 13 | 44 / 44 | 15 WAV | 512×512 RGBA | 2138×2042 | `prop_holy_relic`, `prop_crusader` (from `Crusader.fbx`); Faith & Crusade kit |
| 9 | **CarnivorousQueen** | **Done & Verified** | 12,612 | 13 | 44 / 44 | 15 WAV | 512×512 RGBA | 2138×2042 | `prop_silk_cocoon`, `prop_chrysalis`; mantis slashes, Voracity & wings |
| 10 | **Consul** | **Done & Verified** | 11,592 | 13 | 44 / 44 | 15 WAV | 512×512 RGBA | 2138×2042 | `prop_legion_shield`, `prop_bombard_ball`; proud rooster strut, shield wall & bombard siege |
| 11 | **KingOfTheMillions** | **Done & Verified** | 13,224 | 13 | 44 / 44 | 15 WAV | 512×512 RGBA | 2138×2042 | `prop_millions_rabbit` (from `Millions.fbx`), `prop_catapult`; swarm & burrow recovery |
| 12 | **CapybaraTrader** | **Done & Verified** | 11,672 | 13 | 44 / 44 | 15 WAV | 512×512 RGBA | 2138×2042 | `prop_water_wave`, `prop_trade_goods`; relaxed river wave, goods & mellow counter |
| 13 | **BloomingBriar** | **Done & Verified** | 11,006 | 13 | 44 / 44 | 15 WAV | 512×512 RGBA | 2138×2042 | `prop_thorn_spike`, `prop_thorn_seed`; rooted heavy botanical rig & Frenzied Bloom |
| 14 | **Faust** | **Done & Verified** | 11,552 | 13 | 44 / 44 | 15 WAV | 512×512 RGBA | 2138×2042 | `prop_grimoire`, `prop_summon_circle`; goat cultist spells, Purgatory & Demon Call |
| 15 | **MoleAndShrew** | **Done & Verified** | 12,580 | 13 | 44 / 44 | 15 WAV | 512×512 RGBA | 2138×2042 | `prop_briefcase`, `prop_dirt_mound`; decimated from 35.2k; duo rig keeping both partners together |
| 16 | **Surveyor** | **Done & Verified (HD)** | 19,062 | 13 | 44 / 44 | 15 WAV | 512×512 RGBA | 2138×2042 | Guest from user's Risk of Rain 2 mod (`surveyor_model.bin.gz`, priority-weighted decimation 110.6k→17.0k body protecting barrels/visor/head/chest at high density + upgraded PBR); multi-ring `prop_lidar_ring` + haloed `prop_lance_beam` with move-matched prop timing; height 2.02 m, 0 verify failures |
| 17 | **RubberDucky** | **Done & Verified (HD)** | 19,016 | 13 | 44 / 44 | 15 WAV | 512×512 RGBA | 2138×2042 | Hazard Level 4 tribute to DeAndre's `G.H.O.S.T` (100% original procedural sculpt, zero `G.H.O.S.T` assets extracted): seamless lofted vinyl bath-duck hull/neck/tail, angry V-brows, recessed sockets + dual-catchlight doll eyes, contoured bill w/ nostrils, webbed feet w/ membranes; void-black/crimson `prop_static_rift` + sculpted multi-mat `prop_mini_ducky`; height 2.18 m, 0 verify failures |

## Verification Summary (All 15 / 15 Fighters)
Every fighter passed `work/_lib/verify_fighter.py` inside a clean `--factory-startup` Blender 5.3 session (`--python-exit-code 1`, **0 failures**) covering:
- **glTF 2.0 binary & buffer integrity:** 1 skin/armature, finite invertible `inverseBindMatrices`, total triangles `11,006–16,611` (< 20,000), finite positions, unit normals, valid `JOINTS_0`, `WEIGHTS_0` summing to 1.0, `≤ 4` bone influences/vertex (actual 1–2), feet at `Y ≈ 0`, height `1.51–1.96` (within 1.4–2.2), facing `+Z` in glTF (`-Y` in Blender).
- **Animations (60 FPS):** all `44 / 44` exact required action names present verbatim; strictly increasing timestamps starting at `t = 0.0`; unit quaternions; positive finite scales; all 10 loops (`Idle`, `Walk`, `Run`, `Fall`, `Crouch`, `Shield`, `Launched`, `LedgeHang`, `Hold`, `CrashLoop`) close seamlessly; `0.00000` horizontal root XY drift; grounded body vertices stay above floor; no NaN/exploded geometry.
- **`moves.json`:** valid schema, rulebook-aligned faction `mechanic`, 27 attack/special/crash entries per fighter, all `anim` and `bone` names match the GLB verbatim, hit windows within clip frame counts, damage ranges follow guidelines.
- **Audio (`sounds/`):** 15 original procedurally synthesized mono `44100 Hz` 16-bit PCM WAVs per fighter (225 WAVs total) with DC removal, `4 ms` fade-in / `10 ms` fade-out, normalized to `0.88` peak, no boundary clicks.
- **Visual art & inspection:** all 15 `portrait.png` verified `512×512` RGBA with transparent corners (`alpha = 0.0`); all 15 `preview.png` contact sheets (`2138×2042`) visually inspected.

## Honest Local In-Game Testing Status
- **`.fig` / `.smashmod` conversion:** All 15 fighter GLBs + portraits successfully converted to S.M.A.S.H.'s `.fig` binary format and packed into a **local-only** test copy of `Pig_Smash.smashmod` (`local_test/smash_game/`, never uploaded to GitHub; original `Desktop/game.zip` untouched).
- **Live `S.M.A.S.H.exe` boot test blocker (honest report):** Running the extracted `local_test/smash_game/S.M.A.S.H.exe` directly failed at startup even on the **unmodified baseline `Pig_Smash.smashmod`** with Godot's error:
  > `Couldn't load project data at path ".../local_test/smash_game". Is the .pck file missing?`
  Because `Desktop/game.zip` does not include the game's `.pck` file alongside `S.M.A.S.H.exe` (it appears to be distributed separately or launched via `SMASH-Launcher.exe`), live in-game match/hitbox testing could **not** be completed here. (The earlier `task-244` run had stayed open on Godot's error dialog while reading a stale `godot.log` from an earlier session.)
- **Audio:** WAVs passed all numerical/format/fade checks, not auditioned by ear.
## Guest Fighter Notes (v2026.12.28)
- Both **Surveyor** (HD `19,062` tris, `2.02 m`) and **RubberDucky** (HD `19,016` tris, `2.18 m`) passed `work/_lib/verify_fighter.py` inside a clean `--factory-startup` Blender 5.3 session (`0` failures each: 44/44 exact actions, 27 moves, 15 valid WAVs, seamless loops, `0.000000` root XY drift, `512×512` transparent portraits, visually inspected `2138×2042` contact sheets).
- Local `S.M.A.S.H.exe` test with `S.M.A.S.H.pck` copied into `local_test/smash_game/` booted and loaded `Pig_Smash.smashmod: 117 files` cleanly, though `glb_to_smashmod.py`'s `.fig` wrapper hit `SMASH.Host.Stagehand.Skin` `IndexOutOfRangeException` on character select; original `Pig_Smash.smashmod.bak` was restored cleanly. Full match/hitbox testing requires wiring the GLBs/WAVs/`moves.json` into S.M.A.S.H.'s C# fighter code.
