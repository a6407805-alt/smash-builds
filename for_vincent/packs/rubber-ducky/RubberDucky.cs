using System.Collections.Generic;

namespace SMASH;

/// THE RUBBER DUCKY: all numbers and moves. Change damage, speed or range here
public static partial class CtDex
{
	public static Critter RubberDucky() => new Critter
	{
		id = "RubberDucky",
		no = 16,
		from = "G.H.O.S.T: HAZARD LEVEL 4",
		nick = "\"Quack\"",
		bio = "You had one when you were small. It sat on the edge of the bath and it looked at you. It is bigger now. It never walks while you are watching, and every time you blink it is a little closer. It is not angry. It just wants to know why you stopped playing. If you hear a quack behind you, it is already too late to be brave.",
		series = "G.H.O.S.T",
		name = "THE RUBBER DUCKY",
		role = "SUPER-HEAVY HORROR / STALKER",
		tag = "It was in the hallway. It is behind you now. Quack",
		weight = Weight.Ultraheavy,
		power = 1.429f,
		walk = 0.74f,
		run = 1.44f,
		air = 1f,
		jump = 32f,
		girth = 1.45f,
		tall = 1.1f,
		meter = "STATIC",
		meterCol = "FF6FA5",
		color = "FFD83A",
		swing = "s_whip",
		smash = "ck_boom0",
		roar = "aw_bigroar",
		storm = true,
		word = "HAZARD LEVEL 4!",
		rain = "prop_mini_ducky",
		hits = new Dictionary<string, (int, int, Hit[])>
		{
			["Jab1"] = (21, 0, new Hit[] { new Hit { f0 = 5, f1 = 9, id = 0, ox = 11f, oy = 13.159f, r = 5.2f, dmg = 2f, ang = 361f, bkb = 24f, kbg = 20f, fx = Fx.Punch } }),
			["Jab2"] = (24, 0, new Hit[] { new Hit { f0 = 7, f1 = 11, id = 0, ox = 11.5f, oy = 7.306f, r = 5.4f, dmg = 3f, ang = 361f, bkb = 24f, kbg = 20f, fx = Fx.Punch } }),
			["Jab3"] = (39, 0, new Hit[] { new Hit { f0 = 13, f1 = 19, id = 0, ox = 13f, oy = 5.901f, r = 6.8f, dmg = 4f, ang = 361f, bkb = 56f, kbg = 76f, fx = Fx.Punch } }),
			["ForwardTilt"] = (36, 0, new Hit[] { new Hit { f0 = 12, f1 = 18, id = 0, ox = 14f, oy = 9.37f, r = 6.8f, dmg = 8f, ang = 361f, bkb = 42f, kbg = 82f, fx = Fx.Kick } }),
			["UpTilt"] = (31, 0, new Hit[] { new Hit { f0 = 9, f1 = 15, id = 0, ox = 5f, oy = 16f, r = 7.6f, dmg = 8f, ang = 88f, bkb = 48f, kbg = 70f, fx = Fx.Punch } }),
			["DownTilt"] = (31, 0, new Hit[] { new Hit { f0 = 10, f1 = 16, id = 0, ox = 12f, oy = 2.1f, r = 6.2f, dmg = 7f, ang = 76f, bkb = 46f, kbg = 44f, fx = Fx.Kick } }),
			["DashAttack"] = (41, 0, new Hit[] { new Hit { f0 = 12, f1 = 25, id = 0, ox = 8f, oy = 6.338f, r = 8.2f, dmg = 10f, ang = 52f, bkb = 64f, kbg = 66f, fx = Fx.Slam } }),
			["ForwardSmash"] = (62, 0, new Hit[] { new Hit { f0 = 24, f1 = 31, id = 0, ox = 15f, oy = 5.4f, r = 9.8f, dmg = 17f, ang = 361f, bkb = 44f, kbg = 92f, fx = Fx.Slam } }),
			["UpSmash"] = (54, 0, new Hit[] { new Hit { f0 = 20, f1 = 27, id = 0, ox = 1f, oy = 19f, r = 9.8f, dmg = 16f, ang = 89f, bkb = 42f, kbg = 91f, fx = Fx.Slam } }),
			["DownSmash"] = (62, 0, new Hit[] { new Hit { f0 = 25, f1 = 32, id = 0, ox = -11f, oy = 4f, r = 8.8f, dmg = 15f, ang = 33f, bkb = 44f, kbg = 86f, fx = Fx.Slam }, new Hit { f0 = 25, f1 = 32, id = 0, ox = 11f, oy = 4f, r = 9.6f, dmg = 15f, ang = 33f, bkb = 44f, kbg = 86f, fx = Fx.Slam } }),
			["NeutralAir"] = (39, 9, new Hit[] { new Hit { f0 = 9, f1 = 16, id = 0, ox = 0f, oy = 9f, r = 11.8f, dmg = 9f, ang = 361f, bkb = 42f, kbg = 76f, fx = Fx.Kick }, new Hit { f0 = 17, f1 = 25, id = 0, ox = 0f, oy = 9f, r = 10.8f, dmg = 5.85f, ang = 361f, bkb = 38f, kbg = 64f, fx = Fx.Kick } }),
			["ForwardAir"] = (42, 13, new Hit[] { new Hit { f0 = 13, f1 = 20, id = 0, ox = 12f, oy = 5.247f, r = 7.6f, dmg = 11f, ang = 361f, bkb = 42f, kbg = 88f, fx = Fx.Punch } }),
			["BackAir"] = (42, 12, new Hit[] { new Hit { f0 = 14, f1 = 21, id = 0, ox = -11f, oy = 6.732f, r = 7.6f, dmg = 10f, ang = 361f, bkb = 42f, kbg = 92f, fx = Fx.Kick } }),
			["UpAir"] = (37, 11, new Hit[] { new Hit { f0 = 10, f1 = 17, id = 0, ox = 3f, oy = 18f, r = 8.4f, dmg = 9f, ang = 84f, bkb = 44f, kbg = 82f, fx = Fx.Kick } }),
			["DownAir"] = (46, 18, new Hit[] { new Hit { f0 = 18, f1 = 25, id = 0, ox = 0f, oy = 1f, r = 7.8f, dmg = 12f, ang = 270f, bkb = 32f, kbg = 82f, fx = Fx.Kick, meteor = true } })
		},
		moves = new FaunaMove[4]
		{
			new FaunaMove { id = "ct_RubberDucky0", name = "ECHOING QUACK", style = "THE RUBBER DUCKY", slot = 0, kind = 'Q', end = 56, desc = "Deafening echoing quack rippling with Nightmare Static.", range = 60f, shot = new Shot { f = 23, prop = "prop_static_rift", mode = 'V', n = 1, gap = 6, ox = 13f, oy = 10f, vx = 2f, vy = 0f, grav = 0f, r = 10f, dmg = 11f, ang = 361f, bkb = 44f, kbg = 66f, life = 30, size = 14f, fx = Fx.Volt, max = 3, spin = 14f, weak = 200 } },
			new FaunaMove { id = "ct_RubberDucky1", name = "BLINK AMBUSH", style = "THE RUBBER DUCKY", slot = 1, kind = 'S', end = 62, desc = "Teleports behind the nearest foe to strike unseen.", range = 58f, hits = new Hit[] { new Hit { f0 = 20, f1 = 42, id = 0, ox = 11f, oy = 6.069f, r = 9f, dmg = 13f, ang = 45f, bkb = 54f, kbg = 72f, fx = Fx.Slam } }, vel = new float[][] { new float[] { 13f, 19f, 7f, 0f, 0f }, new float[] { 20f, 30f, 1.2f, 0f, 0f } }, inv0 = 10, inv1 = 21 },
			new FaunaMove { id = "ct_RubberDucky2", name = "HAUNTED PLUNGE", style = "THE RUBBER DUCKY", slot = 2, kind = 'U', end = 55, desc = "Leaps skyward crashing down through reality.", range = 13f, hits = new Hit[] { new Hit { f0 = 10, f1 = 34, id = 0, ox = 5f, oy = 12f, r = 9.2f, dmg = 10f, ang = 76f, bkb = 56f, kbg = 58f, fx = Fx.Slam } }, vel = new float[][] { new float[] { 10f, 30f, 0.6f, 3.4f, 2f } }, up = true },
			new FaunaMove { id = "ct_RubberDucky3", name = "NIGHTMARE STATIC", style = "THE RUBBER DUCKY", slot = 3, kind = 'W', end = 65, desc = "Emits an oppressive crimson static field freezing nearby foes.", range = 20f, hits = new Hit[] { new Hit { f0 = 26, f1 = 40, id = 0, ox = 0f, oy = 8f, r = 16f, dmg = 12.6f, ang = 62f, bkb = 54f, kbg = 68f, fx = Fx.Volt } }, ring = 26, limp = 1, shot = new Shot { f = 26, prop = "prop_mini_ducky", mode = 'T', n = 1, gap = 6, ox = -10f, oy = 2f, vx = 0f, vy = 0f, grav = 0f, r = 8f, dmg = 8f, ang = 80f, bkb = 46f, kbg = 50f, life = 480, size = 7f, fx = Fx.Volt, max = 1 } }
		}
	};
}
