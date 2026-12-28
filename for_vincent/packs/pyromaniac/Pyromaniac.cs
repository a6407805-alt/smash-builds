using System.Collections.Generic;

namespace SMASH;

/// PYROMANIAC: all numbers and moves. Change damage, speed or range here
public static partial class CtDex
{
	public static Critter Pyromaniac() => new Critter
	{
		id = "Pyromaniac",
		no = 5,
		nick = "\"It Was Cold\"",
		bio = "Every squirrel hides acorns for the winter. This one worked out that a burning acorn keeps you warm right now. The forest had some opinions about that, and then there was less forest. He is quick, he is thin, and he smells like a campfire. Please do not stand on anything that looks wet.",
		series = "Critters",
		name = "PYROMANIAC",
		role = "GLASS CANNON / RUSHDOWN",
		tag = "A squirrel with matches. The forest was here a minute ago",
		weight = Weight.Superlight,
		power = 0.883f,
		walk = 1.12f,
		run = 2.28f,
		air = 1.36f,
		jump = 37f,
		girth = 1f,
		tall = 0.88f,
		meter = "CHARCOAL",
		meterCol = "FF8A2A",
		color = "FF9A3C",
		swing = "o_flame",
		smash = "n_backdraft",
		roar = "o_erupt",
		storm = false,
		word = "FOREST INFERNO!",
		rain = "",
		hits = new Dictionary<string, (int, int, Hit[])>
		{
			["Jab1"] = (17, 0, new Hit[] { new Hit { f0 = 4, f1 = 8, id = 0, ox = 11f, oy = 8.749f, r = 5.2f, dmg = 2f, ang = 361f, bkb = 24f, kbg = 20f, fx = Fx.Punch } }),
			["Jab2"] = (19, 0, new Hit[] { new Hit { f0 = 5, f1 = 9, id = 0, ox = 11.5f, oy = 9.765f, r = 5.4f, dmg = 3f, ang = 361f, bkb = 24f, kbg = 20f, fx = Fx.Punch } }),
			["Jab3"] = (30, 0, new Hit[] { new Hit { f0 = 9, f1 = 15, id = 0, ox = 13f, oy = 9.001f, r = 6.8f, dmg = 4f, ang = 361f, bkb = 56f, kbg = 76f, fx = Fx.Punch } }),
			["ForwardTilt"] = (26, 0, new Hit[] { new Hit { f0 = 8, f1 = 14, id = 0, ox = 14f, oy = 9.322f, r = 6.8f, dmg = 8f, ang = 361f, bkb = 42f, kbg = 82f, fx = Fx.Kick } }),
			["UpTilt"] = (25, 0, new Hit[] { new Hit { f0 = 6, f1 = 12, id = 0, ox = 5f, oy = 16f, r = 7.6f, dmg = 8f, ang = 88f, bkb = 48f, kbg = 70f, fx = Fx.Punch } }),
			["DownTilt"] = (25, 0, new Hit[] { new Hit { f0 = 7, f1 = 13, id = 0, ox = 12f, oy = 2.1f, r = 6.2f, dmg = 7f, ang = 76f, bkb = 46f, kbg = 44f, fx = Fx.Kick } }),
			["DashAttack"] = (33, 0, new Hit[] { new Hit { f0 = 8, f1 = 21, id = 0, ox = 8f, oy = 7.895f, r = 8.2f, dmg = 10f, ang = 52f, bkb = 64f, kbg = 66f, fx = Fx.Slam } }),
			["ForwardSmash"] = (44, 0, new Hit[] { new Hit { f0 = 16, f1 = 23, id = 0, ox = 15f, oy = 7.384f, r = 9.8f, dmg = 17f, ang = 361f, bkb = 44f, kbg = 92f, fx = Fx.Slam } }),
			["UpSmash"] = (42, 0, new Hit[] { new Hit { f0 = 16, f1 = 23, id = 0, ox = 1f, oy = 19f, r = 9.8f, dmg = 16f, ang = 89f, bkb = 42f, kbg = 91f, fx = Fx.Slam } }),
			["DownSmash"] = (47, 0, new Hit[] { new Hit { f0 = 18, f1 = 25, id = 0, ox = -11f, oy = 4f, r = 8.8f, dmg = 15f, ang = 33f, bkb = 44f, kbg = 86f, fx = Fx.Slam }, new Hit { f0 = 18, f1 = 25, id = 0, ox = 11f, oy = 4f, r = 9.6f, dmg = 15f, ang = 33f, bkb = 44f, kbg = 86f, fx = Fx.Slam } }),
			["NeutralAir"] = (33, 9, new Hit[] { new Hit { f0 = 6, f1 = 13, id = 0, ox = 0f, oy = 9f, r = 11.8f, dmg = 9f, ang = 361f, bkb = 42f, kbg = 76f, fx = Fx.Kick }, new Hit { f0 = 14, f1 = 22, id = 0, ox = 0f, oy = 9f, r = 10.8f, dmg = 5.85f, ang = 361f, bkb = 38f, kbg = 64f, fx = Fx.Kick } }),
			["ForwardAir"] = (33, 13, new Hit[] { new Hit { f0 = 10, f1 = 17, id = 0, ox = 12f, oy = 6.427f, r = 7.6f, dmg = 11f, ang = 361f, bkb = 42f, kbg = 88f, fx = Fx.Punch } }),
			["BackAir"] = (31, 12, new Hit[] { new Hit { f0 = 9, f1 = 16, id = 0, ox = -11f, oy = 7.532f, r = 7.6f, dmg = 10f, ang = 361f, bkb = 42f, kbg = 92f, fx = Fx.Kick } }),
			["UpAir"] = (31, 11, new Hit[] { new Hit { f0 = 7, f1 = 14, id = 0, ox = 3f, oy = 18f, r = 8.4f, dmg = 9f, ang = 84f, bkb = 44f, kbg = 82f, fx = Fx.Kick } }),
			["DownAir"] = (35, 18, new Hit[] { new Hit { f0 = 12, f1 = 19, id = 0, ox = 0f, oy = 1f, r = 7.8f, dmg = 12f, ang = 270f, bkb = 32f, kbg = 82f, fx = Fx.Kick, meteor = true } })
		},
		moves = new FaunaMove[4]
		{
			new FaunaMove { id = "ct_Pyromaniac0", name = "ACORN FIRESTARTER", style = "PYROMANIAC", slot = 0, kind = 'Q', end = 44, desc = "Tosses a volatile glowing Acorn Bomb.", range = 54f, shot = new Shot { f = 16, prop = "prop_acorn_bomb", mode = 'B', n = 1, gap = 6, ox = 11f, oy = 12f, vx = 2.1f, vy = 1.2f, grav = 0.085f, r = 5f, dmg = 8f, ang = 55f, bkb = 46f, kbg = 60f, life = 90, size = 6f, fx = Fx.Fire, max = 3, spin = 12f, burn = 70, boom = 11f } },
			new FaunaMove { id = "ct_Pyromaniac1", name = "FLAME DASH", style = "PYROMANIAC", slot = 1, kind = 'S', end = 51, desc = "Rockets ahead engulfed in blazing fire.", range = 74f, hits = new Hit[] { new Hit { f0 = 13, f1 = 35, id = 0, ox = 11f, oy = 7.576f, r = 9f, dmg = 13f, ang = 45f, bkb = 54f, kbg = 72f, fx = Fx.Fire, burn = 80 } }, vel = new float[][] { new float[] { 11f, 30f, 3.4f, 0f, 0f } }, jet0 = 11, jet1 = 30 },
			new FaunaMove { id = "ct_Pyromaniac2", name = "THERMAL UPDRAFT", style = "PYROMANIAC", slot = 2, kind = 'U', end = 45, desc = "Blasts upward on a scorching jet of flame.", range = 13f, hits = new Hit[] { new Hit { f0 = 9, f1 = 29, id = 0, ox = 5f, oy = 12f, r = 9.2f, dmg = 10f, ang = 76f, bkb = 56f, kbg = 58f, fx = Fx.Fire, burn = 60 } }, vel = new float[][] { new float[] { 9f, 28f, 0.9f, 3.9f, 2f } }, up = true, jet0 = 9, jet1 = 28 },
			new FaunaMove { id = "ct_Pyromaniac3", name = "OIL SPILL", style = "PYROMANIAC", slot = 3, kind = 'Q', end = 51, desc = "Splashes flammable Oil beneath foes.", range = 26f, shot = new Shot { f = 19, prop = "prop_oil_flask", mode = 'T', n = 1, gap = 6, ox = 14f, oy = 2f, vx = 0f, vy = 0f, grav = 0f, r = 9f, dmg = 11f, ang = 75f, bkb = 52f, kbg = 62f, life = 480, size = 7f, fx = Fx.Fire, max = 2, burn = 100 } }
		}
	};
}
