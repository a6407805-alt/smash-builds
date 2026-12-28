using System.Collections.Generic;

namespace SMASH;

/// EMPEROR PENGUIN: all numbers and moves. Change damage, speed or range here
public static partial class CtDex
{
	public static Critter EmperorPenguin() => new Critter
	{
		id = "EmperorPenguin",
		no = 2,
		nick = "\"Chill\"",
		bio = "The Glacier Kingdom started as one cold rock and one penguin who said it was his. The rock is bigger now. He walks slowly, he speaks slowly, and then he lies down on his belly and nobody can catch him. He does not hold a grudge. He holds a grudge very well, in fact, but he keeps it on ice.",
		series = "Critters",
		name = "EMPEROR PENGUIN",
		role = "HEAVY BRAWLER / STAGE CONTROL",
		tag = "King of the ice. Slides on his belly and makes it look noble",
		weight = Weight.Heavy,
		power = 1.184f,
		walk = 0.84f,
		run = 1.62f,
		air = 1f,
		jump = 31f,
		girth = 1.181f,
		tall = 0.983f,
		meter = "COLD SHOULDER",
		meterCol = "8FE3FF",
		color = "BFE3F2",
		swing = "aw_glide",
		smash = "aw_shatter",
		roar = "aw_freeze",
		storm = true,
		word = "GLACIER AVALANCHE!",
		rain = "prop_iceberg",
		hits = new Dictionary<string, (int, int, Hit[])>
		{
			["Jab1"] = (21, 0, new Hit[] { new Hit { f0 = 6, f1 = 10, id = 0, ox = 11f, oy = 11.48f, r = 5.2f, dmg = 3f, ang = 361f, bkb = 24f, kbg = 20f, fx = Fx.Punch } }),
			["Jab2"] = (23, 0, new Hit[] { new Hit { f0 = 7, f1 = 11, id = 0, ox = 11.5f, oy = 10.022f, r = 5.4f, dmg = 3f, ang = 361f, bkb = 24f, kbg = 20f, fx = Fx.Punch } }),
			["Jab3"] = (37, 0, new Hit[] { new Hit { f0 = 13, f1 = 19, id = 0, ox = 13f, oy = 9.687f, r = 6.8f, dmg = 4f, ang = 361f, bkb = 56f, kbg = 76f, fx = Fx.Punch } }),
			["ForwardTilt"] = (34, 0, new Hit[] { new Hit { f0 = 12, f1 = 18, id = 0, ox = 14f, oy = 7.89f, r = 6.8f, dmg = 8f, ang = 361f, bkb = 42f, kbg = 82f, fx = Fx.Kick } }),
			["UpTilt"] = (32, 0, new Hit[] { new Hit { f0 = 9, f1 = 15, id = 0, ox = 5f, oy = 16f, r = 7.6f, dmg = 8f, ang = 88f, bkb = 48f, kbg = 70f, fx = Fx.Punch } }),
			["DownTilt"] = (30, 0, new Hit[] { new Hit { f0 = 10, f1 = 16, id = 0, ox = 12f, oy = 4.158f, r = 6.2f, dmg = 7f, ang = 76f, bkb = 46f, kbg = 44f, fx = Fx.Kick } }),
			["DashAttack"] = (39, 0, new Hit[] { new Hit { f0 = 11, f1 = 25, id = 0, ox = 8f, oy = 4.8f, r = 8.2f, dmg = 10f, ang = 52f, bkb = 64f, kbg = 66f, fx = Fx.Slam } }),
			["ForwardSmash"] = (59, 0, new Hit[] { new Hit { f0 = 24, f1 = 31, id = 0, ox = 15f, oy = 5.607f, r = 9.8f, dmg = 18f, ang = 361f, bkb = 44f, kbg = 92f, fx = Fx.Slam } }),
			["UpSmash"] = (53, 0, new Hit[] { new Hit { f0 = 20, f1 = 27, id = 0, ox = 1f, oy = 19f, r = 9.8f, dmg = 16f, ang = 89f, bkb = 42f, kbg = 91f, fx = Fx.Slam } }),
			["DownSmash"] = (58, 0, new Hit[] { new Hit { f0 = 23, f1 = 30, id = 0, ox = -11f, oy = 4f, r = 8.8f, dmg = 16f, ang = 33f, bkb = 44f, kbg = 86f, fx = Fx.Slam }, new Hit { f0 = 23, f1 = 30, id = 0, ox = 11f, oy = 4f, r = 9.6f, dmg = 16f, ang = 33f, bkb = 44f, kbg = 86f, fx = Fx.Slam } }),
			["NeutralAir"] = (39, 9, new Hit[] { new Hit { f0 = 9, f1 = 16, id = 0, ox = 0f, oy = 9f, r = 11.8f, dmg = 9f, ang = 361f, bkb = 42f, kbg = 76f, fx = Fx.Kick }, new Hit { f0 = 17, f1 = 25, id = 0, ox = 0f, oy = 9f, r = 10.8f, dmg = 5.85f, ang = 361f, bkb = 38f, kbg = 64f, fx = Fx.Kick } }),
			["ForwardAir"] = (42, 13, new Hit[] { new Hit { f0 = 13, f1 = 20, id = 0, ox = 12f, oy = 6.382f, r = 7.6f, dmg = 11f, ang = 361f, bkb = 42f, kbg = 88f, fx = Fx.Punch } }),
			["BackAir"] = (40, 12, new Hit[] { new Hit { f0 = 12, f1 = 19, id = 0, ox = -11f, oy = 5f, r = 7.6f, dmg = 10f, ang = 361f, bkb = 42f, kbg = 92f, fx = Fx.Kick } }),
			["UpAir"] = (36, 11, new Hit[] { new Hit { f0 = 9, f1 = 16, id = 0, ox = 3f, oy = 18f, r = 8.4f, dmg = 9f, ang = 84f, bkb = 44f, kbg = 82f, fx = Fx.Kick } }),
			["DownAir"] = (45, 18, new Hit[] { new Hit { f0 = 18, f1 = 25, id = 0, ox = 0f, oy = 1f, r = 7.8f, dmg = 13f, ang = 270f, bkb = 32f, kbg = 82f, fx = Fx.Kick, meteor = true } })
		},
		moves = new FaunaMove[4]
		{
			new FaunaMove { id = "ct_EmperorPenguin0", name = "SNOWBALL ROLL", style = "EMPEROR PENGUIN", slot = 0, kind = 'Q', end = 53, desc = "Hurls a growing Snowball forward down the lane.", range = 70f, shot = new Shot { f = 22, prop = "prop_snowball", mode = 'R', n = 1, gap = 6, ox = 14f, oy = 5f, vx = 1.7f, vy = 0f, grav = 0.12f, r = 5f, dmg = 9f, ang = 40f, bkb = 50f, kbg = 62f, life = 95, size = 10f, fx = Fx.Ice, max = 1, grow = 0.075f, limp = 1 } },
			new FaunaMove { id = "ct_EmperorPenguin1", name = "SLIP & SLIDE", style = "EMPEROR PENGUIN", slot = 1, kind = 'S', end = 60, desc = "Zooms flat on his belly across a sheet of ice.", range = 70f, hits = new Hit[] { new Hit { f0 = 15, f1 = 41, id = 0, ox = 11f, oy = 6f, r = 9f, dmg = 12f, ang = 45f, bkb = 54f, kbg = 72f, fx = Fx.Ice } }, vel = new float[][] { new float[] { 12f, 38f, 2.8f, 0f, 0f } }, low = true },
			new FaunaMove { id = "ct_EmperorPenguin2", name = "ICEBERG LAUNCH", style = "EMPEROR PENGUIN", slot = 2, kind = 'U', end = 55, desc = "Raises an Iceberg pillar beneath him to vault skyward.", range = 13f, hits = new Hit[] { new Hit { f0 = 9, f1 = 29, id = 0, ox = 5f, oy = 12f, r = 9.2f, dmg = 9f, ang = 76f, bkb = 56f, kbg = 58f, fx = Fx.Ice } }, vel = new float[][] { new float[] { 9f, 28f, 0.6f, 3.5f, 2f } }, up = true },
			new FaunaMove { id = "ct_EmperorPenguin3", name = "AVALANCHE", style = "EMPEROR PENGUIN", slot = 3, kind = 'W', end = 63, desc = "Summons a rolling Snowfall Avalanche pushing everyone away.", range = 20f, hits = new Hit[] { new Hit { f0 = 26, f1 = 42, id = 0, ox = 0f, oy = 8f, r = 16f, dmg = 12.6f, ang = 62f, bkb = 54f, kbg = 68f, fx = Fx.Ice } }, ring = 26, limp = 1, shot = new Shot { f = 26, prop = "prop_iceberg", mode = 'V', n = 2, gap = 6, ox = 16f, oy = 6f, vx = 1.1f, vy = 0f, grav = 0f, r = 7f, dmg = 5f, ang = 60f, bkb = 50f, kbg = 40f, life = 22, size = 13f, fx = Fx.Ice, max = 3, both = true } }
		}
	};
}
