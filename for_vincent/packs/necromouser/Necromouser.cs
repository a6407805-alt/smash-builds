using System.Collections.Generic;

namespace SMASH;

/// NECROMOUSER: all numbers and moves. Change damage, speed or range here
public static partial class CtDex
{
	public static Critter Necromouser() => new Critter
	{
		id = "Necromouser",
		no = 1,
		nick = "\"It Was Like That When I Found It\"",
		bio = "Everybody fights in the forest, and nobody thinks about who cleans up afterwards. The Necromouser does. He waits until it is quiet, pushes his cauldron out, and goes home with company. He will tell you he is not brave, and he is right. That is what the skeletons are for.",
		series = "Critters",
		name = "NECROMOUSER",
		role = "ZONER / SUMMONER",
		tag = "A mouse with a skull on a stick. The dead do his chores",
		weight = Weight.Light,
		power = 1.306f,
		walk = 0.92f,
		run = 1.78f,
		air = 1.14f,
		jump = 35f,
		girth = 1f,
		tall = 0.96f,
		meter = "DEAD",
		meterCol = "C881F1",
		color = "B072FF",
		swing = "aw_whip",
		smash = "n_backdraft",
		roar = "ck_whirl",
		storm = true,
		word = "MASS NECROSIS!",
		rain = "prop_bloat",
		hits = new Dictionary<string, (int, int, Hit[])>
		{
			["Jab1"] = (19, 0, new Hit[] { new Hit { f0 = 5, f1 = 9, id = 0, ox = 11f, oy = 7.234f, r = 5.2f, dmg = 2f, ang = 361f, bkb = 24f, kbg = 20f, fx = Fx.Punch } }),
			["Jab2"] = (21, 0, new Hit[] { new Hit { f0 = 6, f1 = 10, id = 0, ox = 11.5f, oy = 14f, r = 5.4f, dmg = 3f, ang = 361f, bkb = 24f, kbg = 20f, fx = Fx.Punch } }),
			["Jab3"] = (35, 0, new Hit[] { new Hit { f0 = 11, f1 = 17, id = 0, ox = 13f, oy = 5.964f, r = 6.8f, dmg = 4f, ang = 361f, bkb = 56f, kbg = 76f, fx = Fx.Punch } }),
			["ForwardTilt"] = (31, 0, new Hit[] { new Hit { f0 = 10, f1 = 16, id = 0, ox = 14f, oy = 14f, r = 6.8f, dmg = 8f, ang = 361f, bkb = 42f, kbg = 82f, fx = Fx.Kick } }),
			["UpTilt"] = (29, 0, new Hit[] { new Hit { f0 = 8, f1 = 14, id = 0, ox = 5f, oy = 16f, r = 7.6f, dmg = 7f, ang = 88f, bkb = 48f, kbg = 70f, fx = Fx.Punch } }),
			["DownTilt"] = (29, 0, new Hit[] { new Hit { f0 = 9, f1 = 15, id = 0, ox = 12f, oy = 12.074f, r = 6.2f, dmg = 7f, ang = 76f, bkb = 46f, kbg = 44f, fx = Fx.Kick } }),
			["DashAttack"] = (37, 0, new Hit[] { new Hit { f0 = 10, f1 = 23, id = 0, ox = 8f, oy = 5.92f, r = 8.2f, dmg = 9f, ang = 52f, bkb = 64f, kbg = 66f, fx = Fx.Slam } }),
			["ForwardSmash"] = (53, 0, new Hit[] { new Hit { f0 = 20, f1 = 27, id = 0, ox = 15f, oy = 6.189f, r = 9.8f, dmg = 16f, ang = 361f, bkb = 44f, kbg = 92f, fx = Fx.Slam } }),
			["UpSmash"] = (49, 0, new Hit[] { new Hit { f0 = 18, f1 = 25, id = 0, ox = 1f, oy = 19f, r = 10.6f, dmg = 15f, ang = 89f, bkb = 42f, kbg = 91f, fx = Fx.Slam } }),
			["DownSmash"] = (55, 0, new Hit[] { new Hit { f0 = 22, f1 = 29, id = 0, ox = -11f, oy = 4f, r = 8.8f, dmg = 15f, ang = 33f, bkb = 44f, kbg = 86f, fx = Fx.Slam }, new Hit { f0 = 22, f1 = 29, id = 0, ox = 11f, oy = 4f, r = 9.6f, dmg = 15f, ang = 33f, bkb = 44f, kbg = 86f, fx = Fx.Slam } }),
			["NeutralAir"] = (37, 9, new Hit[] { new Hit { f0 = 8, f1 = 15, id = 0, ox = 0f, oy = 9f, r = 11.8f, dmg = 8f, ang = 361f, bkb = 42f, kbg = 76f, fx = Fx.Kick }, new Hit { f0 = 16, f1 = 24, id = 0, ox = 0f, oy = 9f, r = 10.8f, dmg = 5.2f, ang = 361f, bkb = 38f, kbg = 64f, fx = Fx.Kick } }),
			["ForwardAir"] = (39, 13, new Hit[] { new Hit { f0 = 12, f1 = 19, id = 0, ox = 12f, oy = 11.407f, r = 7.6f, dmg = 10f, ang = 361f, bkb = 42f, kbg = 88f, fx = Fx.Punch } }),
			["BackAir"] = (37, 12, new Hit[] { new Hit { f0 = 11, f1 = 18, id = 0, ox = -12f, oy = 10.909f, r = 7.6f, dmg = 10f, ang = 361f, bkb = 42f, kbg = 92f, fx = Fx.Kick } }),
			["UpAir"] = (35, 11, new Hit[] { new Hit { f0 = 9, f1 = 16, id = 0, ox = 3f, oy = 18f, r = 8.4f, dmg = 9f, ang = 84f, bkb = 44f, kbg = 82f, fx = Fx.Kick } }),
			["DownAir"] = (41, 18, new Hit[] { new Hit { f0 = 15, f1 = 22, id = 0, ox = 0f, oy = 1f, r = 7.8f, dmg = 11f, ang = 270f, bkb = 32f, kbg = 82f, fx = Fx.Kick, meteor = true } })
		},
		moves = new FaunaMove[4]
		{
			new FaunaMove { id = "ct_Necromouser0", name = "MIASMA CLOUD", style = "NECROMOUSER", slot = 0, kind = 'Q', end = 51, desc = "Conjures a lingering toxic cloud in front of him.", range = 50f, shot = new Shot { f = 22, prop = "prop_miasma", mode = 'Z', n = 1, gap = 6, ox = 12f, oy = 9f, vx = 0.9f, vy = 0f, grav = 0f, r = 9f, dmg = 1.7f, ang = 361f, bkb = 40f, kbg = 60f, life = 170, size = 17f, fx = Fx.Gas, max = 1, limp = 1 } },
			new FaunaMove { id = "ct_Necromouser1", name = "ARISE SKELETON", style = "NECROMOUSER", slot = 1, kind = 'Q', end = 57, desc = "Summons a Skeleton minion that marches forward.", range = 60f, shot = new Shot { f = 20, prop = "prop_skeleton", mode = 'M', n = 1, gap = 6, ox = 14f, oy = 0f, vx = 1.25f, vy = 0f, grav = 0f, r = 7f, dmg = 9f, ang = 50f, bkb = 44f, kbg = 60f, life = 170, size = 15f, fx = Fx.Slash, max = 2 } },
			new FaunaMove { id = "ct_Necromouser2", name = "COWARDICE FLEE", style = "NECROMOUSER", slot = 2, kind = 'U', end = 51, desc = "Dissolves into purple smoke and floats back toward stage.", range = 13f, hits = new Hit[] { new Hit { f0 = 14, f1 = 32, id = 0, ox = 5f, oy = 12f, r = 9.2f, dmg = 8f, ang = 76f, bkb = 56f, kbg = 58f, fx = Fx.Slam } }, vel = new float[][] { new float[] { 14f, 32f, 1f, 3.3f, 2f } }, up = true, inv0 = 12, inv1 = 26 },
			new FaunaMove { id = "ct_Necromouser3", name = "NECROSIS BLOAT", style = "NECROMOUSER", slot = 3, kind = 'Q', end = 61, desc = "Raises a swollen Bloat minion that detonates in fog.", range = 26f, shot = new Shot { f = 24, prop = "prop_bloat", mode = 'F', n = 1, gap = 6, ox = 15f, oy = 0f, vx = 0f, vy = 0f, grav = 0f, r = 17f, dmg = 15f, ang = 60f, bkb = 52f, kbg = 80f, life = 46, size = 15f, fx = Fx.Gas, max = 1 } }
		}
	};
}
