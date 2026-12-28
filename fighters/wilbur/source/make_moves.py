"""Wilbur's move list -> ../fighter.json and ../MOVES.md. Frames are 60 fps and checked against clips.py."""
import json, os
from clips import C
H = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
S = lambda *a: [x + '.wav' for x in a]
# name: (input, title, clip, first active, last active, damage %, angle, base kb, kb growth, sounds, what it does)
M = {
 'jab': ('A','Snout Poke','Jab',5,7,3,60,20,30,S('oink_1','oink_2'),'Quick poke. Starts nothing fancy, just gets people off him.'),
 'ftilt': ('Side + A','Big Head Swing','ForwardTilt',8,11,9,40,35,75,S('whoosh_1'),'Swings his whole head sideways.'),
 'utilt': ('Up + A','Snout Toss','UpTilt',7,12,7,88,40,60,S('oink_3'),'Flicks people straight up. His main combo starter.'),
 'dtilt': ('Down + A','Root Around','DownTilt',6,9,6,75,30,45,S('oink_4'),'Low sweep along the floor that pops them up.'),
 'dash': ('Run + A','Belly Slide','DashAttack',8,20,10,55,50,65,S('squeal_1'),'Slides on his belly. Slow to get up if it misses.'),
 'fsmash': ('Side Smash','Ham Ram','ForwardSmash',18,22,18,38,30,98,S('squeal_2','stomp_1'),'Squashes back, then launches forward like a cannonball. Charge on frame 15.'),
 'usmash': ('Up Smash','Belly Bump','UpSmash',16,21,16,90,32,94,S('oinkoink_1'),'Rears up and bumps with his belly. Charge on frame 13.'),
 'dsmash': ('Down Smash','Belly Flop','DownSmash',14,18,15,30,35,88,S('stomp_1'),'Hits both sides at once. Charge on frame 11.'),
 'nair': ('Air A','Pig Spin','NeutralAir',5,23,8,50,30,60,S('whoosh_2'),'Spins with his legs out. Hits all around him for a long time.'),
 'fair': ('Air Forward','Headbutt','ForwardAir',12,16,12,42,32,85,S('whoosh_1','oink_2'),'Strong forward headbutt.'),
 'bair': ('Air Back','Mule Kick','BackAir',9,13,13,38,34,90,S('whoosh_2'),'Both back hooves. His best air move for a KO.'),
 'uair': ('Air Up','Chomp Up','UpAir',8,11,9,85,30,78,S('chomp_1'),'Bites upward.'),
 'dair': ('Air Down','Butt Drop','DownAir',18,33,13,270,25,80,S('whoosh_1','stomp_1'),'Drops butt first. Frames 18-21 spike straight down.'),
 'neutral_special': ('B','Oink Oink Burp','BurpCloud',18,28,8,45,40,50,S('burp_1','burp_2','gas_1'),'Shockwave burp up close (8%), then a gas cloud floats forward and lingers 2 seconds (1% every 20 frames, no knockback). One cloud at a time.'),
 'side_special': ('Side + B','Slopp Devour','DevourPounce',13,24,9,60,35,55,S('slurp_1','chomp_2','gulp_1'),'Pounces mouth first. On a hit he latches on and bites (DevourBite, 3 bites of 3%), then spits them forward. Gives 1 Feast. Can be blocked.'),
 'up_special': ('Up + B','Gas Rocket','GasRocket',9,30,7,80,45,55,S('gas_1','squeal_1'),'Recovery. Blasts upward on his own gas and can be steered a little. Falls helpless afterwards.'),
 'down_special': ('Down + B','Truffle Burrow','BurrowErupt',4,12,12,85,45,72,S('dig_1','erupt_1'),'Digs in (BurrowIn), moves underground for up to 1.5 seconds while the button is held, then bursts out. Ground only; in the air he just drops. Grabs and hits on the way in still catch him.'),
 'ultimate': ('Ultimate','Super Piggy','SuperStart',32,40,10,50,60,70,S('rainbow_1','oinkoink_2'),'Turns gold and flies for 6 seconds. Attack fires the rainbow beam (SuperBeam, 2% every 6 frames); ends with Ham Slam (HamSlam, active 16-22, 20%, knockback 50 + 95).'),
 'fthrow': ('Throw Forward','Spit Out','ThrowForward',12,12,8,45,55,55,S('puke_1'),'Spits them forward.'),
 'bthrow': ('Throw Back','Over the Shoulder','ThrowBack',14,14,10,135,50,65,S('oinkoink_3'),'Tosses them behind him. Can KO near the edge.'),
 'uthrow': ('Throw Up','Burp Launch','ThrowUp',11,11,7,90,60,50,S('burp_1'),'Burps them into the air.'),
 'dthrow': ('Throw Down','Sit On It','ThrowDown',16,16,6,75,50,35,S('deflate_1'),'Jumps on them. Leads into Snout Toss at low percent.')}
X = dict(
 name='Wilbur', role='Heavy brawler who gets bigger as he eats', engineAgnostic=True, fps=60,
 stats=dict(weight=112, runSpeed=1.55, walkSpeed=.95, airSpeed=1.02, fallSpeed=1.7, fullHop='low', doubleJumps=1, note='100 = average weight; speeds are relative to an average fighter at 1.6 run / 1.0 walk / 1.05 air / 1.6 fall'),
 passives=dict(
  feast=dict(max=5, perStack=dict(scale=.05, damage=.03, weight=3, runSpeed=-.03), gain='1 for each Slopp Devour that lands', loseAll='on KO', note='Scale the root bone and his hit and hurt boxes together. He gets easier to hit as he grows.'),
  piggyBank=dict(on='each KO he scores', roll=[dict(chance=.55, prize='nothing', sound='slot_bad.wav'), dict(chance=.35, prize='heal 10%', sound='slot_good.wav'), dict(chance=.10, prize='heal 25% and full Feast', sound='slot_jackpot.wav')], spinSound='slot_spin.wav')),
 movementClips=dict(idle='Idle', walk='Walk', run='Run', crouch='Crouch', jumpSquat='JumpSquat', jump='Jump', doubleJump='DoubleJump', fall='Fall', land='Land', shield='Shield', roll='Roll', airDodge='AirDodge', hurt='Hurt', tumble='Tumble', grab='Grab', hold='Hold', entrance='Entrance', taunt='Taunt', victory='Victory', lose='Lose'),
 grab=dict(clip='Grab', active=[7, 9], total=C['Grab'][0]), moves={}, clips={k: dict(frames=v[0], loop=bool(v[1])) for k, v in C.items()},
 introLines=['Oink oink. That means move.', 'You smell like lunch.', 'I skipped breakfast. And second breakfast.', 'Is that a truffle, or are you just scared?'])
for k, (i, t, c, a, b, d, an, bk, kg, snd, txt) in M.items():
    n = C[c][0]; assert 0 < a <= b < n, k
    for s in snd: assert os.path.exists(f'{H}/sounds/{s}'), s
    X['moves'][k] = dict(input=i, name=t, clip=c, active=[a, b], total=n, damage=d, angle=an, baseKnockback=bk, knockbackGrowth=kg, sounds=snd, description=txt)
used = {c['clip'] for c in X['moves'].values()} | set(X['movementClips'].values()) | {'DevourBite', 'BurrowIn', 'SuperFly', 'SuperBeam', 'HamSlam'}
assert used == set(C), set(C) ^ used
json.dump(X, open(f'{H}/fighter.json', 'w'), indent=1)
o = ['# Wilbur', '', f"**{X['role']}.** From the Broken Characters Mod for Risk of Rain 2.", '', '> All numbers are a first draft. None of this has been tested in S.M.A.S.H yet.', '',
 '## What makes him different', '', '- **Feast:** every Slopp Devour that lands makes him 5% bigger and hit 3% harder, up to 5 times. He also gets heavier, slower and easier to hit. Resets when he is KO\'d.',
 '- **Piggy Bank:** each KO spins a slot machine: 55% nothing, 35% heal 10%, 10% jackpot (heal 25% and full Feast).', '', '## Moves', '', '| Input | Move | Hits on frames | Total | Damage | What it does |', '|---|---|---|---|---|---|']
o += [f"| {m['input']} | **{m['name']}** | {m['active'][0]}-{m['active'][1]} | {m['total']} | {m['damage']}% | {m['description']} |" for m in X['moves'].values()]
o += ['', '## Adding him to the game', '', '1. Import `model/wilbur.fbx` (or `wilbur.glb`). One mesh, one material, 16 bones, one animation per clip name in `fighter.json`.',
 '2. For skins, swap the material\'s texture for any file in `skins/`. Set the texture to Point filtering with no compression.',
 '3. Copy `fighter.json` values into the game\'s own fighter format. Active frames line up with the poses in the clips.',
 '4. Animations play in place. The game has to move him during the slide, pounce, rocket and burrow.',
 '5. Hitboxes, gas, the rainbow beam and the gold Super Piggy effect still have to be made in the game.', '', 'To rebuild: `pip install bpy numpy pillow`, then `python3 source/build_wilbur_fighter.py` and `python3 source/make_moves.py`.', '']
open(f'{H}/MOVES.md', 'w').write('\n'.join(o)); print(len(M), 'moves ok')
