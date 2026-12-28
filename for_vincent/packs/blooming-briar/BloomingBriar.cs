using System.Collections.Generic;

namespace SMASH;

/// BLOOMING BRIAR: all numbers and moves. Change damage, speed or range here
public static partial class CtDex
{
	public static Critter BloomingBriar() => new Critter
	{
		id = "BloomingBriar",
		no = 12,
		nick = "\"Do Not Smell Me\"",
		bio = "It was the prettiest flower in the garden, so somebody leaned in to smell it. There is no garden now. The Briar does not move much, because it does not have to. The thorns do the walking. If a seed lands near your foot, do not look at it to see what grows. Go.",
		series = "Critters",
		name = "BLOOMING BRIAR",
		role = "HEAVY ZONER / TURRET",
		tag = "Pretty flower. Terrible neighbor",
		weight = Weight.Heavy,
		power = 1.196f,
		walk = 0.72f,
		run = 1.38f,
		air = 1f,
		jump = 33f,
		girth = 1f,
		tall = 1.051f,
		meter = "THORNS",
		meterCol = "FF5A9A",
		color = "FF6FA5",
		swing = "s_whip",
		smash = "aw_nip",
		roar = "aw_bite",
		storm = true,
		word = "LAST GASP!",
		rain = "prop_thorn_spike",
		hits = new Dictionary<string, (int, int, Hit[])>
		{
			["Jab1"] = (20, 0, new Hit[] { new Hit { f0 = 6, f1 = 10, id = 0, ox = 11f, oy = 8.066f, r = 5.2f, dmg = 2f, ang = 361f, bkb = 24f, kbg = 20f, fx = Fx.Punch } }),
			["Jab2"] = (22, 0, new Hit[] { new Hit { f0 = 7, f1 = 11, id = 0, ox = 11.5f, oy = 8.022f, r = 5.4f, dmg = 3f, ang = 361f, bkb = 24f, kbg = 20f, fx = Fx.Punch } }),
			["Jab3"] = (41, 0, new Hit[] { new Hit { f0 = 14, f1 = 20, id = 0, ox = 13f, oy = 8.837f, r = 6.8f, dmg = 4f, ang = 361f, bkb = 56f, kbg = 76f, fx = Fx.Punch } }),
			["ForwardTilt"] = (34, 0, new Hit[] { new Hit { f0 = 12, f1 = 18, id = 0, ox = 14f, oy = 7.675f, r = 6.8f, dmg = 8f, ang = 361f, bkb = 42f, kbg = 82f, fx = Fx.Kick } }),
			["UpTilt"] = (31, 0, new Hit[] { new Hit { f0 = 9, f1 = 15, id = 0, ox = 5f, oy = 16f, r = 7.6f, dmg = 8f, ang = 88f, bkb = 48f, kbg = 70f, fx = Fx.Punch } }),
			["DownTilt"] = (31, 0, new Hit[] { new Hit { f0 = 10, f1 = 16, id = 0, ox = 12f, oy = 4.505f, r = 6.2f, dmg = 7f, ang = 76f, bkb = 46f, kbg = 44f, fx = Fx.Kick } }),
			["DashAttack"] = (39, 0, new Hit[] { new Hit { f0 = 11, f1 = 24, id = 0, ox = 8f, oy = 6.992f, r = 8.2f, dmg = 10f, ang = 52f, bkb = 64f, kbg = 66f, fx = Fx.Slam } }),
			["ForwardSmash"] = (58, 0, new Hit[] { new Hit { f0 = 23, f1 = 30, id = 0, ox = 15f, oy = 7.549f, r = 9.8f, dmg = 17f, ang = 361f, bkb = 44f, kbg = 92f, fx = Fx.Slam } }),
			["UpSmash"] = (54, 0, new Hit[] { new Hit { f0 = 20, f1 = 27, id = 0, ox = 1f, oy = 19f, r = 9.8f, dmg = 16f, ang = 89f, bkb = 42f, kbg = 91f, fx = Fx.Slam } }),
			["DownSmash"] = (58, 0, new Hit[] { new Hit { f0 = 24, f1 = 31, id = 0, ox = -11f, oy = 4f, r = 8.8f, dmg = 15f, ang = 33f, bkb = 44f, kbg = 86f, fx = Fx.Slam }, new Hit { f0 = 24, f1 = 31, id = 0, ox = 11f, oy = 4f, r = 9.6f, dmg = 15f, ang = 33f, bkb = 44f, kbg = 86f, fx = Fx.Slam } }),
			["NeutralAir"] = (40, 9, new Hit[] { new Hit { f0 = 9, f1 = 16, id = 0, ox = 0f, oy = 9f, r = 11.8f, dmg = 9f, ang = 361f, bkb = 42f, kbg = 76f, fx = Fx.Kick }, new Hit { f0 = 17, f1 = 25, id = 0, ox = 0f, oy = 9f, r = 10.8f, dmg = 5.85f, ang = 361f, bkb = 38f, kbg = 64f, fx = Fx.Kick } }),
			["ForwardAir"] = (44, 13, new Hit[] { new Hit { f0 = 14, f1 = 21, id = 0, ox = 12f, oy = 6.988f, r = 7.6f, dmg = 11f, ang = 361f, bkb = 42f, kbg = 88f, fx = Fx.Punch } }),
			["BackAir"] = (40, 12, new Hit[] { new Hit { f0 = 12, f1 = 19, id = 0, ox = -11f, oy = 7.912f, r = 7.6f, dmg = 10f, ang = 361f, bkb = 42f, kbg = 92f, fx = Fx.Kick } }),
			["UpAir"] = (40, 11, new Hit[] { new Hit { f0 = 11, f1 = 18, id = 0, ox = 3f, oy = 18f, r = 8.4f, dmg = 9f, ang = 84f, bkb = 44f, kbg = 82f, fx = Fx.Kick } }),
			["DownAir"] = (46, 18, new Hit[] { new Hit { f0 = 17, f1 = 24, id = 0, ox = 0f, oy = 1f, r = 7.8f, dmg = 12f, ang = 270f, bkb = 32f, kbg = 82f, fx = Fx.Kick, meteor = true } })
		},
		moves = new FaunaMove[4]
		{
			new FaunaMove { id = "ct_BloomingBriar0", name = "THISTLE BARRAGE", style = "BLOOMING BRIAR", slot = 0, kind = 'Q', end = 58, desc = "Hurls a sharp piercing Thorn Spike forward.", range = 90f, shot = new Shot { f = 25, prop = "prop_thorn_spike", mode = 'P', n = 1, gap = 6, ox = 12f, oy = 13f, vx = 3.6f, vy = 0f, grav = 0f, r = 4.5f, dmg = 9f, ang = 361f, bkb = 36f, kbg = 56f, life = 42, size = 9f, fx = Fx.Fang, max = 3, point = true } },
			new FaunaMove { id = "ct_BloomingBriar1", name = "VINE LASH", style = "BLOOMING BRIAR", slot = 1, kind = 'S', end = 62, desc = "Extends a heavy sweeping whip vine ahead.", range = 38f, hits = new Hit[] { new Hit { f0 = 19, f1 = 41, id = 0, ox = 12f, oy = 9f, r = 6.4f, dmg = 10.4f, ang = 361f, bkb = 44f, kbg = 76f, fx = Fx.Slash }, new Hit { f0 = 19, f1 = 41, id = 0, ox = 21f, oy = 9f, r = 6.4f, dmg = 10.4f, ang = 361f, bkb = 44f, kbg = 76f, fx = Fx.Slash }, new Hit { f0 = 19, f1 = 41, id = 0, ox = 30f, oy = 9f, r = 6.4f, dmg = 13f, ang = 361f, bkb = 44f, kbg = 76f, fx = Fx.Slash }, new Hit { f0 = 19, f1 = 41, id = 0, ox = 37f, oy = 9f, r = 6.4f, dmg = 13f, ang = 361f, bkb = 44f, kbg = 76f, fx = Fx.Slash } } },
			new FaunaMove { id = "ct_BloomingBriar2", name = "WITHER & SPROUT", style = "BLOOMING BRIAR", slot = 2, kind = 'U', end = 54, desc = "Sheds petals and sprouts upward at a new spot.", range = 13f, hits = new Hit[] { new Hit { f0 = 11, f1 = 34, id = 0, ox = 5f, oy = 12f, r = 9.2f, dmg = 10f, ang = 76f, bkb = 56f, kbg = 58f, fx = Fx.Slam } }, vel = new float[][] { new float[] { 11f, 30f, 0.9f, 3.5f, 2f } }, up = true, inv0 = 9, inv1 = 16 },
			new FaunaMove { id = "ct_BloomingBriar3", name = "SEED TRAP", style = "BLOOMING BRIAR", slot = 3, kind = 'Q', end = 66, desc = "Plants a dormant Thorned Seed on the ground.", range = 26f, shot = new Shot { f = 26, prop = "prop_thorn_seed", mode = 'T', n = 1, gap = 6, ox = 12f, oy = 2f, vx = 0f, vy = 0f, grav = 0f, r = 9f, dmg = 12f, ang = 82f, bkb = 54f, kbg = 56f, life = 600, size = 7f, fx = Fx.Fang, max = 2 } }
		}
	};
}
