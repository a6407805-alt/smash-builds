# Wilbur

**Heavy brawler who gets bigger as he eats.** From the Broken Characters Mod for Risk of Rain 2.

> All numbers are a first draft. None of this has been tested in S.M.A.S.H yet.

## What makes him different

- **Feast:** every Slopp Devour that lands makes him 5% bigger and hit 3% harder, up to 5 times. He also gets heavier, slower and easier to hit. Resets when he is KO'd.
- **Piggy Bank:** each KO spins a slot machine: 55% nothing, 35% heal 10%, 10% jackpot (heal 25% and full Feast).

## Moves

| Input | Move | Hits on frames | Total | Damage | What it does |
|---|---|---|---|---|---|
| A | **Snout Poke** | 5-7 | 20 | 3% | Quick poke. Starts nothing fancy, just gets people off him. |
| Side + A | **Big Head Swing** | 8-11 | 30 | 9% | Swings his whole head sideways. |
| Up + A | **Snout Toss** | 7-12 | 28 | 7% | Flicks people straight up. His main combo starter. |
| Down + A | **Root Around** | 6-9 | 22 | 6% | Low sweep along the floor that pops them up. |
| Run + A | **Belly Slide** | 8-20 | 38 | 10% | Slides on his belly. Slow to get up if it misses. |
| Side Smash | **Ham Ram** | 18-22 | 54 | 18% | Squashes back, then launches forward like a cannonball. Charge on frame 15. |
| Up Smash | **Belly Bump** | 16-21 | 50 | 16% | Rears up and bumps with his belly. Charge on frame 13. |
| Down Smash | **Belly Flop** | 14-18 | 48 | 15% | Hits both sides at once. Charge on frame 11. |
| Air A | **Pig Spin** | 5-23 | 38 | 8% | Spins with his legs out. Hits all around him for a long time. |
| Air Forward | **Headbutt** | 12-16 | 36 | 12% | Strong forward headbutt. |
| Air Back | **Mule Kick** | 9-13 | 34 | 13% | Both back hooves. His best air move for a KO. |
| Air Up | **Chomp Up** | 8-11 | 32 | 9% | Bites upward. |
| Air Down | **Butt Drop** | 18-33 | 48 | 13% | Drops butt first. Frames 18-21 spike straight down. |
| B | **Oink Oink Burp** | 18-28 | 46 | 8% | Shockwave burp up close (8%), then a gas cloud floats forward and lingers 2 seconds (1% every 20 frames, no knockback). One cloud at a time. |
| Side + B | **Slopp Devour** | 13-24 | 44 | 9% | Pounces mouth first. On a hit he latches on and bites (DevourBite, 3 bites of 3%), then spits them forward. Gives 1 Feast. Can be blocked. |
| Up + B | **Gas Rocket** | 9-30 | 46 | 7% | Recovery. Blasts upward on his own gas and can be steered a little. Falls helpless afterwards. |
| Down + B | **Truffle Burrow** | 4-12 | 34 | 12% | Digs in (BurrowIn), moves underground for up to 1.5 seconds while the button is held, then bursts out. Ground only; in the air he just drops. Grabs and hits on the way in still catch him. |
| Ultimate | **Super Piggy** | 32-40 | 60 | 10% | Turns gold and flies for 6 seconds. Attack fires the rainbow beam (SuperBeam, 2% every 6 frames); ends with Ham Slam (HamSlam, active 16-22, 20%, knockback 50 + 95). |
| Throw Forward | **Spit Out** | 12-12 | 32 | 8% | Spits them forward. |
| Throw Back | **Over the Shoulder** | 14-14 | 36 | 10% | Tosses them behind him. Can KO near the edge. |
| Throw Up | **Burp Launch** | 11-11 | 32 | 7% | Burps them into the air. |
| Throw Down | **Sit On It** | 16-16 | 44 | 6% | Jumps on them. Leads into Snout Toss at low percent. |

## Adding him to the game

1. Import `model/wilbur.fbx` (or `wilbur.glb`). One mesh, one material, 16 bones, one animation per clip name in `fighter.json`.
2. For skins, swap the material's texture for any file in `skins/`. Set the texture to Point filtering with no compression.
3. Copy `fighter.json` values into the game's own fighter format. Active frames line up with the poses in the clips.
4. Animations play in place. The game has to move him during the slide, pounce, rocket and burrow.
5. Hitboxes, gas, the rainbow beam and the gold Super Piggy effect still have to be made in the game.

To rebuild: `pip install bpy numpy pillow`, then `python3 source/build_wilbur_fighter.py` and `python3 source/make_moves.py`.
