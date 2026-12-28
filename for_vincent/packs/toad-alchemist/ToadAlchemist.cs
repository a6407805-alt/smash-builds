using System.Collections.Generic;

namespace SMASH;

/// TOAD ALCHEMIST: all numbers and moves. Change damage, speed or range here
public static partial class CtDex
{
	public static Critter ToadAlchemist() => new Critter
	{
		id = "ToadAlchemist",
		no = 4,
		nick = "\"Trust Me, I Am a Toad\"",
		bio = "The Toad Herbalist has a cure for everything, and most of it is worse than what you had. He grows his own mushrooms in his own hat. The bag has a green bottle, a greener bottle, and one he will not talk about. If your skin tingles, that means it is working. He is not saying what is working.",
		series = "Critters",
		name = "TOAD ALCHEMIST",
		role = "TRAPPER / DEBUFF",
		tag = "Poison, mushrooms, a very big hat. Do not drink anything he gives you",
		weight = Weight.Medium,
		power = 1.202f,
		walk = 0.88f,
		run = 1.66f,
		air = 1.18f,
		jump = 37f,
		girth = 1.118f,
		tall = 0.903f,
		meter = "BREW",
		meterCol = "7BFF6A",
		color = "A0F999",
		swing = "s_flop",
		smash = "ck_tinkle",
		roar = "n_splash",
		storm = true,
		word = "CAULDRON OVERFLOW!",
		rain = "prop_potion_flask",
		hits = new Dictionary<string, (int, int, Hit[])>
		{
			["Jab1"] = (20, 0, new Hit[] { new Hit { f0 = 5, f1 = 9, id = 0, ox = 11f, oy = 5.272f, r = 5.2f, dmg = 2f, ang = 361f, bkb = 24f, kbg = 20f, fx = Fx.Punch } }),
			["Jab2"] = (23, 0, new Hit[] { new Hit { f0 = 7, f1 = 11, id = 0, ox = 11.5f, oy = 6.564f, r = 5.4f, dmg = 3f, ang = 361f, bkb = 24f, kbg = 20f, fx = Fx.Punch } }),
			["Jab3"] = (36, 0, new Hit[] { new Hit { f0 = 12, f1 = 18, id = 0, ox = 13f, oy = 9.584f, r = 6.8f, dmg = 4f, ang = 361f, bkb = 56f, kbg = 76f, fx = Fx.Punch } }),
			["ForwardTilt"] = (32, 0, new Hit[] { new Hit { f0 = 11, f1 = 17, id = 0, ox = 14f, oy = 10.747f, r = 6.8f, dmg = 8f, ang = 361f, bkb = 42f, kbg = 82f, fx = Fx.Kick } }),
			["UpTilt"] = (31, 0, new Hit[] { new Hit { f0 = 9, f1 = 15, id = 0, ox = 5f, oy = 16f, r = 7.6f, dmg = 8f, ang = 88f, bkb = 48f, kbg = 70f, fx = Fx.Punch } }),
			["DownTilt"] = (30, 0, new Hit[] { new Hit { f0 = 9, f1 = 15, id = 0, ox = 12f, oy = 2.645f, r = 6.2f, dmg = 7f, ang = 76f, bkb = 46f, kbg = 44f, fx = Fx.Kick } }),
			["DashAttack"] = (38, 0, new Hit[] { new Hit { f0 = 11, f1 = 24, id = 0, ox = 8f, oy = 7.645f, r = 8.2f, dmg = 10f, ang = 52f, bkb = 64f, kbg = 66f, fx = Fx.Slam } }),
			["ForwardSmash"] = (53, 0, new Hit[] { new Hit { f0 = 21, f1 = 28, id = 0, ox = 15f, oy = 6.471f, r = 9.8f, dmg = 17f, ang = 361f, bkb = 44f, kbg = 92f, fx = Fx.Slam } }),
			["UpSmash"] = (52, 0, new Hit[] { new Hit { f0 = 20, f1 = 27, id = 0, ox = 1f, oy = 19f, r = 9.8f, dmg = 16f, ang = 89f, bkb = 42f, kbg = 91f, fx = Fx.Slam } }),
			["DownSmash"] = (58, 0, new Hit[] { new Hit { f0 = 25, f1 = 32, id = 0, ox = -11f, oy = 4f, r = 8.8f, dmg = 15f, ang = 33f, bkb = 44f, kbg = 86f, fx = Fx.Slam }, new Hit { f0 = 25, f1 = 32, id = 0, ox = 11f, oy = 4f, r = 9.6f, dmg = 15f, ang = 33f, bkb = 44f, kbg = 86f, fx = Fx.Slam } }),
			["NeutralAir"] = (38, 9, new Hit[] { new Hit { f0 = 9, f1 = 16, id = 0, ox = 0f, oy = 9f, r = 11.8f, dmg = 9f, ang = 361f, bkb = 42f, kbg = 76f, fx = Fx.Kick }, new Hit { f0 = 17, f1 = 25, id = 0, ox = 0f, oy = 9f, r = 10.8f, dmg = 5.85f, ang = 361f, bkb = 38f, kbg = 64f, fx = Fx.Kick } }),
			["ForwardAir"] = (40, 13, new Hit[] { new Hit { f0 = 12, f1 = 19, id = 0, ox = 12f, oy = 4.955f, r = 7.6f, dmg = 11f, ang = 361f, bkb = 42f, kbg = 88f, fx = Fx.Punch } }),
			["BackAir"] = (39, 12, new Hit[] { new Hit { f0 = 12, f1 = 19, id = 0, ox = -11f, oy = 5f, r = 7.6f, dmg = 10f, ang = 361f, bkb = 42f, kbg = 92f, fx = Fx.Kick } }),
			["UpAir"] = (35, 11, new Hit[] { new Hit { f0 = 10, f1 = 17, id = 0, ox = 3f, oy = 18f, r = 8.4f, dmg = 9f, ang = 84f, bkb = 44f, kbg = 82f, fx = Fx.Kick } }),
			["DownAir"] = (45, 18, new Hit[] { new Hit { f0 = 17, f1 = 24, id = 0, ox = 0f, oy = 1f, r = 7.8f, dmg = 12f, ang = 270f, bkb = 32f, kbg = 82f, fx = Fx.Kick, meteor = true } })
		},
		moves = new FaunaMove[4]
		{
			new FaunaMove { id = "ct_ToadAlchemist0", name = "TOXIC OOZE", style = "TOAD ALCHEMIST", slot = 0, kind = 'Q', end = 52, desc = "Lobs a bubbling green poison flask forward.", range = 50f, shot = new Shot { f = 21, prop = "prop_potion_flask", mode = 'B', n = 1, gap = 6, ox = 11f, oy = 14f, vx = 1.75f, vy = 1.5f, grav = 0.085f, r = 5f, dmg = 7f, ang = 55f, bkb = 40f, kbg = 50f, life = 90, size = 7f, fx = Fx.Gas, max = 3, spin = 9f, poison = 150, pool = true } },
			new FaunaMove { id = "ct_ToadAlchemist1", name = "CROAK HOP", style = "TOAD ALCHEMIST", slot = 1, kind = 'S', end = 59, desc = "Bounds forward leaving bursting poison spores.", range = 58f, hits = new Hit[] { new Hit { f0 = 18, f1 = 40, id = 0, ox = 11f, oy = 7.218f, r = 9f, dmg = 13f, ang = 45f, bkb = 54f, kbg = 72f, fx = Fx.Gas, poison = 120 } }, vel = new float[][] { new float[] { 10f, 16f, 2.3f, 1.9f, 1f }, new float[] { 17f, 32f, 2f, -0.9f, 1f } }, poison = 120 },
			new FaunaMove { id = "ct_ToadAlchemist2", name = "SPORE BOUNCE", style = "TOAD ALCHEMIST", slot = 2, kind = 'U', end = 52, desc = "Plants a springy Mushroom and rockets upward.", range = 13f, hits = new Hit[] { new Hit { f0 = 10, f1 = 33, id = 0, ox = 5f, oy = 12f, r = 9.2f, dmg = 10f, ang = 76f, bkb = 56f, kbg = 58f, fx = Fx.Gas } }, vel = new float[][] { new float[] { 10f, 28f, 0.6f, 3.8f, 2f } }, up = true },
			new FaunaMove { id = "ct_ToadAlchemist3", name = "PLANT MUSHROOM", style = "TOAD ALCHEMIST", slot = 3, kind = 'Q', end = 61, desc = "Plants a Mushroom trap that sprays poison.", range = 24f, shot = new Shot { f = 23, prop = "prop_mushroom", mode = 'T', n = 1, gap = 6, ox = 10f, oy = 2f, vx = 0f, vy = 0f, grav = 0f, r = 8f, dmg = 10f, ang = 80f, bkb = 48f, kbg = 52f, life = 540, size = 10f, fx = Fx.Gas, max = 2, poison = 180 } }
		}
	};
}
