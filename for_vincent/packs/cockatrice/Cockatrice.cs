using System.Collections.Generic;

namespace SMASH;

/// COCKATRICE: all numbers and moves. Change damage, speed or range here
public static partial class CtDex
{
	public static Critter Cockatrice() => new Critter
	{
		id = "Cockatrice",
		no = 3,
		nick = "\"Ooh, Shiny\"",
		bio = "Nobody knows who made the Cockatrice, and nobody has admitted it. Head of a rooster, tail of a lizard, brain of neither. It saw something shiny once and has been running ever since. The gems go into the gizzard and do things to it. It does not know they are magic. It thinks they are snacks.",
		series = "Critters",
		name = "COCKATRICE",
		role = "RUSHDOWN / STANCE",
		tag = "Half rooster, half lizard, all bad ideas. Will eat your jewelry",
		weight = Weight.Medium,
		power = 1.095f,
		walk = 1.04f,
		run = 2.1f,
		air = 1.26f,
		jump = 36f,
		girth = 1.45f,
		tall = 1.075f,
		meter = "GIZZARD",
		meterCol = "F96981",
		color = "FF7A92",
		swing = "rr_wing",
		smash = "rr_bigpeck",
		roar = "rr_ultra",
		storm = false,
		word = "GIZZARD DETONATION!",
		rain = "",
		hits = new Dictionary<string, (int, int, Hit[])>
		{
			["Jab1"] = (17, 0, new Hit[] { new Hit { f0 = 4, f1 = 8, id = 0, ox = 11f, oy = 11.583f, r = 5.2f, dmg = 2f, ang = 361f, bkb = 24f, kbg = 20f, fx = Fx.Punch } }),
			["Jab2"] = (20, 0, new Hit[] { new Hit { f0 = 5, f1 = 9, id = 0, ox = 11.5f, oy = 9.59f, r = 5.4f, dmg = 3f, ang = 361f, bkb = 24f, kbg = 20f, fx = Fx.Punch } }),
			["Jab3"] = (33, 0, new Hit[] { new Hit { f0 = 11, f1 = 17, id = 0, ox = 13f, oy = 6.091f, r = 6.8f, dmg = 4f, ang = 361f, bkb = 56f, kbg = 76f, fx = Fx.Punch } }),
			["ForwardTilt"] = (29, 0, new Hit[] { new Hit { f0 = 9, f1 = 15, id = 0, ox = 14f, oy = 9.65f, r = 6.8f, dmg = 8f, ang = 361f, bkb = 42f, kbg = 82f, fx = Fx.Kick } }),
			["UpTilt"] = (27, 0, new Hit[] { new Hit { f0 = 7, f1 = 13, id = 0, ox = 5f, oy = 16f, r = 7.6f, dmg = 8f, ang = 88f, bkb = 48f, kbg = 70f, fx = Fx.Punch } }),
			["DownTilt"] = (26, 0, new Hit[] { new Hit { f0 = 8, f1 = 14, id = 0, ox = 12f, oy = 12.552f, r = 6.2f, dmg = 7f, ang = 76f, bkb = 46f, kbg = 44f, fx = Fx.Kick } }),
			["DashAttack"] = (34, 0, new Hit[] { new Hit { f0 = 9, f1 = 22, id = 0, ox = 8f, oy = 6.866f, r = 8.2f, dmg = 10f, ang = 52f, bkb = 64f, kbg = 66f, fx = Fx.Slam } }),
			["ForwardSmash"] = (50, 0, new Hit[] { new Hit { f0 = 19, f1 = 26, id = 0, ox = 15f, oy = 6.848f, r = 9.8f, dmg = 17f, ang = 361f, bkb = 44f, kbg = 92f, fx = Fx.Slam } }),
			["UpSmash"] = (44, 0, new Hit[] { new Hit { f0 = 16, f1 = 23, id = 0, ox = 1f, oy = 19f, r = 9.8f, dmg = 16f, ang = 89f, bkb = 42f, kbg = 91f, fx = Fx.Slam } }),
			["DownSmash"] = (51, 0, new Hit[] { new Hit { f0 = 20, f1 = 27, id = 0, ox = -11f, oy = 4f, r = 8.8f, dmg = 15f, ang = 33f, bkb = 44f, kbg = 86f, fx = Fx.Slam }, new Hit { f0 = 20, f1 = 27, id = 0, ox = 11f, oy = 4f, r = 9.6f, dmg = 15f, ang = 33f, bkb = 44f, kbg = 86f, fx = Fx.Slam } }),
			["NeutralAir"] = (34, 9, new Hit[] { new Hit { f0 = 7, f1 = 14, id = 0, ox = 0f, oy = 9f, r = 11.8f, dmg = 9f, ang = 361f, bkb = 42f, kbg = 76f, fx = Fx.Kick }, new Hit { f0 = 15, f1 = 23, id = 0, ox = 0f, oy = 9f, r = 10.8f, dmg = 5.85f, ang = 361f, bkb = 38f, kbg = 64f, fx = Fx.Kick } }),
			["ForwardAir"] = (36, 13, new Hit[] { new Hit { f0 = 11, f1 = 18, id = 0, ox = 12f, oy = 4.901f, r = 7.6f, dmg = 11f, ang = 361f, bkb = 42f, kbg = 88f, fx = Fx.Punch } }),
			["BackAir"] = (33, 12, new Hit[] { new Hit { f0 = 10, f1 = 17, id = 0, ox = -14.548f, oy = 5f, r = 7.6f, dmg = 10f, ang = 361f, bkb = 42f, kbg = 92f, fx = Fx.Kick } }),
			["UpAir"] = (32, 11, new Hit[] { new Hit { f0 = 9, f1 = 16, id = 0, ox = 3f, oy = 18f, r = 8.4f, dmg = 9f, ang = 84f, bkb = 44f, kbg = 82f, fx = Fx.Kick } }),
			["DownAir"] = (39, 18, new Hit[] { new Hit { f0 = 14, f1 = 21, id = 0, ox = 0f, oy = 1f, r = 7.8f, dmg = 12f, ang = 270f, bkb = 32f, kbg = 82f, fx = Fx.Kick, meteor = true } })
		},
		moves = new FaunaMove[4]
		{
			new FaunaMove { id = "ct_Cockatrice0", name = "CONFOUNDING GLARE", style = "COCKATRICE", slot = 0, kind = 'S', end = 49, desc = "Flashes a bright gem glare pushing everyone back.", range = 24f, hits = new Hit[] { new Hit { f0 = 19, f1 = 33, id = 0, ox = 11f, oy = 10.764f, r = 12f, dmg = 13.44f, ang = 361f, bkb = 46f, kbg = 88f, fx = Fx.Slam } }, ring = 19 },
			new FaunaMove { id = "ct_Cockatrice1", name = "OH SHINY!", style = "COCKATRICE", slot = 1, kind = 'S', end = 52, desc = "Wild frantic rush knocking bystanders aside.", range = 72f, hits = new Hit[] { new Hit { f0 = 14, f1 = 36, id = 0, ox = 11f, oy = 6.603f, r = 9f, dmg = 13f, ang = 45f, bkb = 54f, kbg = 72f, fx = Fx.Slam } }, vel = new float[][] { new float[] { 13f, 36f, 3f, 0f, 0f } } },
			new FaunaMove { id = "ct_Cockatrice2", name = "DRAGON FLAP", style = "COCKATRICE", slot = 2, kind = 'U', end = 47, desc = "Triple wingbeat vaulting high into the sky.", range = 13f, hits = new Hit[] { new Hit { f0 = 10, f1 = 30, id = 0, ox = 5f, oy = 12f, r = 9.2f, dmg = 10f, ang = 76f, bkb = 56f, kbg = 58f, fx = Fx.Slam } }, vel = new float[][] { new float[] { 10f, 30f, 0.8f, 3.7f, 2f } }, up = true },
			new FaunaMove { id = "ct_Cockatrice3", name = "EAT GEM", style = "COCKATRICE", slot = 3, kind = 'E', end = 56, desc = "Gobbles a Shiny Gem into the Gizzard for buffs.", range = 16f, hits = new Hit[] { new Hit { f0 = 21, f1 = 35, id = 0, ox = 0f, oy = 8f, r = 16f, dmg = 9.8f, ang = 62f, bkb = 54f, kbg = 68f, fx = Fx.Slam } }, ring = 21, heal = 5f, fill = 34f }
		}
	};
}
