using System.Collections.Generic;

namespace SMASH;

/// TROUBLEMAKERS: all numbers and moves. Change damage, speed or range here
public static partial class CtDex
{
	public static Critter BandOfTroublemakers() => new Critter
	{
		id = "BandOfTroublemakers",
		no = 6,
		nick = "\"Who Threw That?\"",
		bio = "Three tanukis, stacked. The one at the bottom carries the drum, the one in the middle plays it, and the one on top picks your pocket. There is a leaf on the floor. It is only a leaf. You can step on it. Really. They have a shrine full of coins and every single one of them used to be yours.",
		series = "Critters",
		name = "TROUBLEMAKERS",
		role = "TRICKSTER / ALL-ROUNDER",
		tag = "Three tanukis, one drum, no adult supervision",
		weight = Weight.Medium,
		power = 1.416f,
		walk = 0.96f,
		run = 1.86f,
		air = 1.2f,
		jump = 36f,
		girth = 1.417f,
		tall = 1.006f,
		meter = "COINS",
		meterCol = "FDE76F",
		color = "F2C94C",
		swing = "ck_whoosh",
		smash = "r_tom",
		roar = "r_titan",
		storm = true,
		word = "GRAND FINALE DRUM!",
		rain = "prop_coin_token",
		hits = new Dictionary<string, (int, int, Hit[])>
		{
			["Jab1"] = (19, 0, new Hit[] { new Hit { f0 = 6, f1 = 10, id = 0, ox = 11f, oy = 13.384f, r = 5.2f, dmg = 2f, ang = 361f, bkb = 24f, kbg = 20f, fx = Fx.Punch } }),
			["Jab2"] = (21, 0, new Hit[] { new Hit { f0 = 7, f1 = 11, id = 0, ox = 11.5f, oy = 12.248f, r = 5.4f, dmg = 3f, ang = 361f, bkb = 24f, kbg = 20f, fx = Fx.Punch } }),
			["Jab3"] = (35, 0, new Hit[] { new Hit { f0 = 12, f1 = 18, id = 0, ox = 13f, oy = 8.055f, r = 6.8f, dmg = 4f, ang = 361f, bkb = 56f, kbg = 76f, fx = Fx.Punch } }),
			["ForwardTilt"] = (30, 0, new Hit[] { new Hit { f0 = 10, f1 = 16, id = 0, ox = 14f, oy = 11.405f, r = 6.8f, dmg = 8f, ang = 361f, bkb = 42f, kbg = 82f, fx = Fx.Kick } }),
			["UpTilt"] = (28, 0, new Hit[] { new Hit { f0 = 8, f1 = 14, id = 0, ox = 5f, oy = 16f, r = 7.6f, dmg = 8f, ang = 88f, bkb = 48f, kbg = 70f, fx = Fx.Punch } }),
			["DownTilt"] = (29, 0, new Hit[] { new Hit { f0 = 10, f1 = 16, id = 0, ox = 12f, oy = 2.1f, r = 6.2f, dmg = 7f, ang = 76f, bkb = 46f, kbg = 44f, fx = Fx.Kick } }),
			["DashAttack"] = (38, 0, new Hit[] { new Hit { f0 = 11, f1 = 24, id = 0, ox = 8f, oy = 8.405f, r = 8.2f, dmg = 10f, ang = 52f, bkb = 64f, kbg = 66f, fx = Fx.Slam } }),
			["ForwardSmash"] = (51, 0, new Hit[] { new Hit { f0 = 21, f1 = 28, id = 0, ox = 15f, oy = 7.692f, r = 9.8f, dmg = 17f, ang = 361f, bkb = 44f, kbg = 92f, fx = Fx.Slam } }),
			["UpSmash"] = (50, 0, new Hit[] { new Hit { f0 = 20, f1 = 27, id = 0, ox = 1f, oy = 19f, r = 9.8f, dmg = 16f, ang = 89f, bkb = 42f, kbg = 91f, fx = Fx.Slam } }),
			["DownSmash"] = (56, 0, new Hit[] { new Hit { f0 = 23, f1 = 30, id = 0, ox = -11f, oy = 4f, r = 8.8f, dmg = 15f, ang = 33f, bkb = 44f, kbg = 86f, fx = Fx.Slam }, new Hit { f0 = 23, f1 = 30, id = 0, ox = 11f, oy = 4f, r = 9.6f, dmg = 15f, ang = 33f, bkb = 44f, kbg = 86f, fx = Fx.Slam } }),
			["NeutralAir"] = (37, 9, new Hit[] { new Hit { f0 = 8, f1 = 15, id = 0, ox = 0f, oy = 9f, r = 11.8f, dmg = 9f, ang = 361f, bkb = 42f, kbg = 76f, fx = Fx.Kick }, new Hit { f0 = 16, f1 = 24, id = 0, ox = 0f, oy = 9f, r = 10.8f, dmg = 5.85f, ang = 361f, bkb = 38f, kbg = 64f, fx = Fx.Kick } }),
			["ForwardAir"] = (41, 13, new Hit[] { new Hit { f0 = 14, f1 = 21, id = 0, ox = 12f, oy = 7.501f, r = 7.6f, dmg = 11f, ang = 361f, bkb = 42f, kbg = 88f, fx = Fx.Punch } }),
			["BackAir"] = (37, 12, new Hit[] { new Hit { f0 = 12, f1 = 19, id = 0, ox = -11f, oy = 5f, r = 7.6f, dmg = 10f, ang = 361f, bkb = 42f, kbg = 92f, fx = Fx.Kick } }),
			["UpAir"] = (35, 11, new Hit[] { new Hit { f0 = 9, f1 = 16, id = 0, ox = 3f, oy = 18f, r = 8.4f, dmg = 9f, ang = 84f, bkb = 44f, kbg = 82f, fx = Fx.Kick } }),
			["DownAir"] = (41, 18, new Hit[] { new Hit { f0 = 15, f1 = 22, id = 0, ox = 0f, oy = 1f, r = 7.8f, dmg = 12f, ang = 270f, bkb = 32f, kbg = 82f, fx = Fx.Kick, meteor = true } })
		},
		moves = new FaunaMove[4]
		{
			new FaunaMove { id = "ct_BandOfTroublemakers0", name = "COIN TOSS", style = "TROUBLEMAKERS", slot = 0, kind = 'Q', end = 52, desc = "Flings gleaming Coin Tokens straight ahead.", range = 62f, shot = new Shot { f = 22, prop = "prop_coin_token", mode = 'P', n = 3, gap = 5, ox = 12f, oy = 11f, vx = 2.7f, vy = 0f, grav = 0f, r = 4f, dmg = 3.6f, ang = 361f, bkb = 30f, kbg = 30f, life = 42, size = 6f, fx = Fx.Cash, max = 6, spin = 20f, fan = 0.35f } },
			new FaunaMove { id = "ct_BandOfTroublemakers1", name = "TAIKO SHOCKWAVE", style = "TROUBLEMAKERS", slot = 1, kind = 'S', end = 56, desc = "Bangs a booming shockwave dashing ahead.", range = 40f, hits = new Hit[] { new Hit { f0 = 16, f1 = 38, id = 0, ox = 11f, oy = 8.058f, r = 9f, dmg = 13f, ang = 45f, bkb = 54f, kbg = 72f, fx = Fx.Drum } }, vel = new float[][] { new float[] { 12f, 24f, 1.2f, 0f, 0f } }, ring = 16, shot = new Shot { f = 16, prop = "", mode = 'V', n = 1, gap = 6, ox = 16f, oy = 9f, vx = 2.3f, vy = 0f, grav = 0f, r = 9f, dmg = 6f, ang = 361f, bkb = 44f, kbg = 60f, life = 24, size = 0f, fx = Fx.Drum, max = 3 } },
			new FaunaMove { id = "ct_BandOfTroublemakers2", name = "SWITCHEROO LEAP", style = "TROUBLEMAKERS", slot = 2, kind = 'U', end = 52, desc = "Swaps top-to-bottom midair vaulting skyward.", range = 13f, hits = new Hit[] { new Hit { f0 = 11, f1 = 34, id = 0, ox = 5f, oy = 12f, r = 9.2f, dmg = 10f, ang = 76f, bkb = 56f, kbg = 58f, fx = Fx.Slam } }, vel = new float[][] { new float[] { 11f, 30f, 0.9f, 3.6f, 2f } }, up = true },
			new FaunaMove { id = "ct_BandOfTroublemakers3", name = "FALLEN LEAF TRAP", style = "TROUBLEMAKERS", slot = 3, kind = 'Q', end = 58, desc = "Slips a hidden Fallen Leaf onto the ground.", range = 24f, shot = new Shot { f = 23, prop = "prop_fallen_leaf", mode = 'T', n = 1, gap = 6, ox = 11f, oy = 1f, vx = 0f, vy = 0f, grav = 0f, r = 8f, dmg = 5f, ang = 85f, bkb = 20f, kbg = 10f, life = 600, size = 8f, fx = Fx.Feather, max = 3, stun = 42 } }
		}
	};
}
