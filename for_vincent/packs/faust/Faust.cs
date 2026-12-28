using System.Collections.Generic;

namespace SMASH;

/// FAUST: all numbers and moves. Change damage, speed or range here
public static partial class CtDex
{
	public static Critter Faust() => new Critter
	{
		id = "Faust",
		no = 13,
		nick = "\"Read Page Six\"",
		bio = "Faust joined the cult for the robes. He stayed for the library. There is one book in it that opens by itself, and he reads aloud from it, and things come out of the floor to listen. He has made some deals. He is behind on some payments. The thing with the horns says he has until the end of the match.",
		series = "Critters",
		name = "FAUST",
		role = "MAGE / SUMMONER",
		tag = "A goat with a book. The book is looking back at you",
		weight = Weight.Light,
		power = 1.181f,
		walk = 0.9f,
		run = 1.72f,
		air = 1.14f,
		jump = 35f,
		girth = 1f,
		tall = 0.994f,
		meter = "PURGATORY",
		meterCol = "FF5A4A",
		color = "F66F81",
		swing = "ck_whirl",
		smash = "n_backdraft",
		roar = "aw_bigroar",
		storm = true,
		word = "THE HORNED BEAST!",
		rain = "prop_summon_circle",
		hits = new Dictionary<string, (int, int, Hit[])>
		{
			["Jab1"] = (19, 0, new Hit[] { new Hit { f0 = 5, f1 = 9, id = 0, ox = 11f, oy = 12.423f, r = 5.2f, dmg = 2f, ang = 361f, bkb = 24f, kbg = 20f, fx = Fx.Punch } }),
			["Jab2"] = (21, 0, new Hit[] { new Hit { f0 = 6, f1 = 10, id = 0, ox = 11.5f, oy = 14f, r = 5.4f, dmg = 3f, ang = 361f, bkb = 24f, kbg = 20f, fx = Fx.Punch } }),
			["Jab3"] = (36, 0, new Hit[] { new Hit { f0 = 12, f1 = 18, id = 0, ox = 13f, oy = 6.894f, r = 6.8f, dmg = 4f, ang = 361f, bkb = 56f, kbg = 76f, fx = Fx.Punch } }),
			["ForwardTilt"] = (33, 0, new Hit[] { new Hit { f0 = 11, f1 = 17, id = 0, ox = 14f, oy = 5.708f, r = 6.8f, dmg = 8f, ang = 361f, bkb = 42f, kbg = 82f, fx = Fx.Kick } }),
			["UpTilt"] = (30, 0, new Hit[] { new Hit { f0 = 8, f1 = 14, id = 0, ox = 5f, oy = 16f, r = 7.6f, dmg = 8f, ang = 88f, bkb = 48f, kbg = 70f, fx = Fx.Punch } }),
			["DownTilt"] = (29, 0, new Hit[] { new Hit { f0 = 9, f1 = 15, id = 0, ox = 12f, oy = 2.1f, r = 6.2f, dmg = 7f, ang = 76f, bkb = 46f, kbg = 44f, fx = Fx.Kick } }),
			["DashAttack"] = (38, 0, new Hit[] { new Hit { f0 = 11, f1 = 24, id = 0, ox = 8f, oy = 6.751f, r = 8.2f, dmg = 10f, ang = 52f, bkb = 64f, kbg = 66f, fx = Fx.Slam } }),
			["ForwardSmash"] = (56, 0, new Hit[] { new Hit { f0 = 22, f1 = 29, id = 0, ox = 15f, oy = 6.982f, r = 9.8f, dmg = 17f, ang = 361f, bkb = 44f, kbg = 92f, fx = Fx.Slam } }),
			["UpSmash"] = (48, 0, new Hit[] { new Hit { f0 = 18, f1 = 25, id = 0, ox = 1f, oy = 19f, r = 9.8f, dmg = 16f, ang = 89f, bkb = 42f, kbg = 91f, fx = Fx.Slam } }),
			["DownSmash"] = (57, 0, new Hit[] { new Hit { f0 = 23, f1 = 30, id = 0, ox = -11f, oy = 4f, r = 8.8f, dmg = 15f, ang = 33f, bkb = 44f, kbg = 86f, fx = Fx.Slam }, new Hit { f0 = 23, f1 = 30, id = 0, ox = 11f, oy = 4f, r = 9.6f, dmg = 15f, ang = 33f, bkb = 44f, kbg = 86f, fx = Fx.Slam } }),
			["NeutralAir"] = (37, 9, new Hit[] { new Hit { f0 = 8, f1 = 15, id = 0, ox = 0f, oy = 9f, r = 11.8f, dmg = 9f, ang = 361f, bkb = 42f, kbg = 76f, fx = Fx.Kick }, new Hit { f0 = 16, f1 = 24, id = 0, ox = 0f, oy = 9f, r = 10.8f, dmg = 5.85f, ang = 361f, bkb = 38f, kbg = 64f, fx = Fx.Kick } }),
			["ForwardAir"] = (40, 13, new Hit[] { new Hit { f0 = 11, f1 = 18, id = 0, ox = 12f, oy = 5.013f, r = 7.6f, dmg = 11f, ang = 361f, bkb = 42f, kbg = 88f, fx = Fx.Punch } }),
			["BackAir"] = (37, 12, new Hit[] { new Hit { f0 = 12, f1 = 19, id = 0, ox = -12f, oy = 5f, r = 7.6f, dmg = 10f, ang = 361f, bkb = 42f, kbg = 92f, fx = Fx.Kick } }),
			["UpAir"] = (35, 11, new Hit[] { new Hit { f0 = 9, f1 = 16, id = 0, ox = 3f, oy = 18f, r = 8.4f, dmg = 9f, ang = 84f, bkb = 44f, kbg = 82f, fx = Fx.Kick } }),
			["DownAir"] = (42, 18, new Hit[] { new Hit { f0 = 16, f1 = 23, id = 0, ox = 0f, oy = 1f, r = 7.8f, dmg = 12f, ang = 270f, bkb = 32f, kbg = 82f, fx = Fx.Kick, meteor = true } })
		},
		moves = new FaunaMove[4]
		{
			new FaunaMove { id = "ct_Faust0", name = "GRIMOIRE SPELL", style = "FAUST", slot = 0, kind = 'Q', end = 50, desc = "Reads a cursed page firing a red hex bolt.", range = 70f, shot = new Shot { f = 19, prop = "hex", mode = 'H', n = 1, gap = 6, ox = 12f, oy = 13f, vx = 1.7f, vy = 0f, grav = 0f, r = 5f, dmg = 9f, ang = 361f, bkb = 40f, kbg = 60f, life = 80, size = 6f, fx = Fx.Fire, max = 2 } },
			new FaunaMove { id = "ct_Faust1", name = "DEMON CALL", style = "FAUST", slot = 1, kind = 'S', end = 59, desc = "Unleashes a roaring demonic surge ahead.", range = 32f, hits = new Hit[] { new Hit { f0 = 17, f1 = 39, id = 0, ox = 22f, oy = 6f, r = 13f, dmg = 14.56f, ang = 361f, bkb = 46f, kbg = 88f, fx = Fx.Fire } }, ring = 17 },
			new FaunaMove { id = "ct_Faust2", name = "VOID PORTAL", style = "FAUST", slot = 2, kind = 'U', end = 51, desc = "Opens a red rift warping high upward.", range = 13f, hits = new Hit[] { new Hit { f0 = 12, f1 = 31, id = 0, ox = 5f, oy = 12f, r = 9.2f, dmg = 10f, ang = 76f, bkb = 56f, kbg = 58f, fx = Fx.Fire } }, vel = new float[][] { new float[] { 12f, 30f, 0.9f, 3.6f, 2f } }, up = true, inv0 = 10, inv1 = 24 },
			new FaunaMove { id = "ct_Faust3", name = "SUMMONING CIRCLE", style = "FAUST", slot = 3, kind = 'Q', end = 60, desc = "Etches a glowing crimson circle on the floor.", range = 30f, shot = new Shot { f = 21, prop = "prop_summon_circle", mode = 'F', n = 1, gap = 6, ox = 18f, oy = 0f, vx = 0f, vy = 0f, grav = 0f, r = 15f, dmg = 14f, ang = 86f, bkb = 56f, kbg = 72f, life = 52, size = 20f, fx = Fx.Fire, max = 1, flat = true } }
		}
	};
}
