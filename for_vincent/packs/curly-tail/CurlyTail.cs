using System.Collections.Generic;

namespace SMASH;

/// CURLY TAIL: all numbers and moves. Change damage, speed or range here
public static partial class CtDex
{
	public static Critter CurlyTail() => new Critter
	{
		id = "CurlyTail",
		no = 0,
		nick = "\"Never Lost a Snack\"",
		bio = "Curly Tail leads the biggest warband in the forest, and he feeds it by winning. The golden sword, the axe, the gauntlet, the crown: every piece came from a fight somebody else started and he finished. He gets hungry fast. When he is hungry he charges, and when he is full he charges a bit slower.",
		series = "Critters",
		name = "CURLY TAIL",
		role = "HEAVY BRUISER",
		tag = "A boar in golden armor. He charges, he gores, he never apologizes",
		weight = Weight.Heavy,
		power = 1.101f,
		walk = 0.86f,
		run = 1.68f,
		air = 1.04f,
		jump = 32f,
		girth = 1.389f,
		tall = 1.1f,
		meter = "MOMENTUM",
		meterCol = "F5C445",
		color = "F2B83B",
		swing = "n_axe",
		smash = "n_axehit",
		roar = "aw_bigroar",
		storm = false,
		word = "TYRANT'S EXECUTION!",
		rain = "",
		hits = new Dictionary<string, (int, int, Hit[])>
		{
			["Jab1"] = (19, 0, new Hit[] { new Hit { f0 = 5, f1 = 9, id = 0, ox = 12.511f, oy = 14f, r = 5.2f, dmg = 2f, ang = 361f, bkb = 24f, kbg = 20f, fx = Fx.Punch } }),
			["Jab2"] = (21, 0, new Hit[] { new Hit { f0 = 6, f1 = 10, id = 0, ox = 11.5f, oy = 11.786f, r = 5.4f, dmg = 3f, ang = 361f, bkb = 24f, kbg = 20f, fx = Fx.Punch } }),
			["Jab3"] = (35, 0, new Hit[] { new Hit { f0 = 11, f1 = 17, id = 0, ox = 13f, oy = 7.553f, r = 6.8f, dmg = 4f, ang = 361f, bkb = 56f, kbg = 76f, fx = Fx.Punch } }),
			["ForwardTilt"] = (31, 0, new Hit[] { new Hit { f0 = 10, f1 = 16, id = 0, ox = 14f, oy = 14f, r = 6.8f, dmg = 9f, ang = 361f, bkb = 42f, kbg = 82f, fx = Fx.Kick } }),
			["UpTilt"] = (29, 0, new Hit[] { new Hit { f0 = 8, f1 = 14, id = 0, ox = 5f, oy = 16f, r = 7.6f, dmg = 8f, ang = 88f, bkb = 48f, kbg = 70f, fx = Fx.Punch } }),
			["DownTilt"] = (29, 0, new Hit[] { new Hit { f0 = 9, f1 = 15, id = 0, ox = 12.342f, oy = 8.872f, r = 6.2f, dmg = 7f, ang = 76f, bkb = 46f, kbg = 44f, fx = Fx.Kick } }),
			["DashAttack"] = (37, 0, new Hit[] { new Hit { f0 = 10, f1 = 23, id = 0, ox = 8f, oy = 6.891f, r = 8.2f, dmg = 10f, ang = 52f, bkb = 64f, kbg = 66f, fx = Fx.Slam } }),
			["ForwardSmash"] = (53, 0, new Hit[] { new Hit { f0 = 20, f1 = 27, id = 0, ox = 15f, oy = 7.577f, r = 9.8f, dmg = 19f, ang = 361f, bkb = 44f, kbg = 92f, fx = Fx.Slam } }),
			["UpSmash"] = (49, 0, new Hit[] { new Hit { f0 = 18, f1 = 25, id = 0, ox = 1f, oy = 19f, r = 9.8f, dmg = 16f, ang = 89f, bkb = 42f, kbg = 91f, fx = Fx.Slam } }),
			["DownSmash"] = (55, 0, new Hit[] { new Hit { f0 = 22, f1 = 29, id = 0, ox = 11f, oy = 4f, r = 8.8f, dmg = 15f, ang = 33f, bkb = 44f, kbg = 86f, fx = Fx.Slam }, new Hit { f0 = 22, f1 = 29, id = 0, ox = -11f, oy = 4f, r = 8.8f, dmg = 15f, ang = 33f, bkb = 44f, kbg = 86f, fx = Fx.Slam } }),
			["NeutralAir"] = (37, 9, new Hit[] { new Hit { f0 = 8, f1 = 15, id = 0, ox = 0f, oy = 9f, r = 11.8f, dmg = 9f, ang = 361f, bkb = 42f, kbg = 76f, fx = Fx.Kick }, new Hit { f0 = 16, f1 = 24, id = 0, ox = 0f, oy = 9f, r = 10.8f, dmg = 5.85f, ang = 361f, bkb = 38f, kbg = 64f, fx = Fx.Kick } }),
			["ForwardAir"] = (39, 13, new Hit[] { new Hit { f0 = 12, f1 = 19, id = 0, ox = 14.174f, oy = 9.596f, r = 7.6f, dmg = 12f, ang = 361f, bkb = 42f, kbg = 88f, fx = Fx.Punch } }),
			["BackAir"] = (37, 12, new Hit[] { new Hit { f0 = 11, f1 = 18, id = 0, ox = -11f, oy = 5f, r = 7.6f, dmg = 11f, ang = 361f, bkb = 42f, kbg = 92f, fx = Fx.Kick } }),
			["UpAir"] = (35, 11, new Hit[] { new Hit { f0 = 9, f1 = 16, id = 0, ox = 3f, oy = 18f, r = 8.4f, dmg = 9f, ang = 84f, bkb = 44f, kbg = 82f, fx = Fx.Kick } }),
			["DownAir"] = (41, 18, new Hit[] { new Hit { f0 = 15, f1 = 22, id = 0, ox = 0f, oy = 1f, r = 7.8f, dmg = 13f, ang = 270f, bkb = 32f, kbg = 82f, fx = Fx.Kick, meteor = true } })
		},
		moves = new FaunaMove[4]
		{
			new FaunaMove { id = "ct_CurlyTail0", name = "FORGE CLEAVE", style = "CURLY TAIL", slot = 0, kind = 'S', end = 55, desc = "Hoists the Golden War Axe and crushes downward with forged armor.", range = 20f, hits = new Hit[] { new Hit { f0 = 22, f1 = 30, id = 0, ox = 11f, oy = 6f, r = 9f, dmg = 17.92f, ang = 361f, bkb = 46f, kbg = 88f, fx = Fx.Slam, shield = 14f } }, armor0 = 8, armor1 = 29, slam = 23 },
			new FaunaMove { id = "ct_CurlyTail1", name = "WAR CHARGE", style = "CURLY TAIL", slot = 1, kind = 'S', end = 59, desc = "Paws the ground and blasts forward in a relentless boar charge.", range = 66f, hits = new Hit[] { new Hit { f0 = 16, f1 = 38, id = 0, ox = 11f, oy = 6f, r = 9f, dmg = 13f, ang = 45f, bkb = 54f, kbg = 72f, fx = Fx.Slam } }, vel = new float[][] { new float[] { 15f, 36f, 2.9f, 0f, 0f } }, armor0 = 12, armor1 = 34 },
			new FaunaMove { id = "ct_CurlyTail2", name = "GLORY UPPERCUT", style = "CURLY TAIL", slot = 2, kind = 'U', end = 55, desc = "Soaring spiral tusk-and-gauntlet uppercut that recovers back to stage.", range = 13f, hits = new Hit[] { new Hit { f0 = 10, f1 = 30, id = 0, ox = 5f, oy = 12f, r = 9.2f, dmg = 11f, ang = 76f, bkb = 56f, kbg = 58f, fx = Fx.Slam } }, vel = new float[][] { new float[] { 10f, 30f, 0.7f, 3.4f, 2f } }, up = true },
			new FaunaMove { id = "ct_CurlyTail3", name = "TAUNT & PILLAGE", style = "CURLY TAIL", slot = 3, kind = 'W', end = 63, desc = "Roars to pull nearby foes closer, braces armor, and counters hard.", range = 22f, hits = new Hit[] { new Hit { f0 = 28, f1 = 37, id = 0, ox = 0f, oy = 8f, r = 17f, dmg = 12.6f, ang = 62f, bkb = 54f, kbg = 68f, fx = Fx.Slam } }, armor0 = 20, armor1 = 36, slam = 29, pull0 = 8, pull1 = 22 }
		}
	};
}
