using System.Collections.Generic;

namespace SMASH;

/// CONSUL: all numbers and moves. Change damage, speed or range here
public static partial class CtDex
{
	public static Critter Consul() => new Critter
	{
		id = "Consul",
		no = 9,
		nick = "\"Hail Me\"",
		bio = "The Republic fell a long time ago, and nobody told the Consul. He found some old walls, called them a fortress, and shouted until a legion turned up. Now he has archers, a shield wall and a cannon he is not supposed to fire indoors. He greets every sunrise in person. It is louder than you think.",
		series = "Critters",
		name = "CONSUL",
		role = "TACTICIAN / ALL-ROUNDER",
		tag = "A rooster of the Republic. He brought a legion, a shield and a cannon",
		weight = Weight.Medium,
		power = 1.158f,
		walk = 0.94f,
		run = 1.8f,
		air = 1.14f,
		jump = 35f,
		girth = 1.23f,
		tall = 0.926f,
		meter = "VETERANS",
		meterCol = "E2B44C",
		color = "E2B44C",
		swing = "s_sword1",
		smash = "k_clang",
		roar = "n_horn",
		storm = true,
		word = "IMPERIAL BOMBARDMENT!",
		rain = "prop_bombard_ball",
		hits = new Dictionary<string, (int, int, Hit[])>
		{
			["Jab1"] = (19, 0, new Hit[] { new Hit { f0 = 5, f1 = 9, id = 0, ox = 11f, oy = 9.484f, r = 5.2f, dmg = 2f, ang = 361f, bkb = 24f, kbg = 20f, fx = Fx.Punch } }),
			["Jab2"] = (20, 0, new Hit[] { new Hit { f0 = 6, f1 = 10, id = 0, ox = 11.5f, oy = 5.125f, r = 5.4f, dmg = 3f, ang = 361f, bkb = 24f, kbg = 20f, fx = Fx.Punch } }),
			["Jab3"] = (34, 0, new Hit[] { new Hit { f0 = 11, f1 = 17, id = 0, ox = 13f, oy = 5.343f, r = 6.8f, dmg = 4f, ang = 361f, bkb = 56f, kbg = 76f, fx = Fx.Punch } }),
			["ForwardTilt"] = (30, 0, new Hit[] { new Hit { f0 = 9, f1 = 15, id = 0, ox = 14f, oy = 7.957f, r = 6.8f, dmg = 8f, ang = 361f, bkb = 42f, kbg = 82f, fx = Fx.Kick } }),
			["UpTilt"] = (28, 0, new Hit[] { new Hit { f0 = 8, f1 = 14, id = 0, ox = 5f, oy = 16f, r = 7.6f, dmg = 8f, ang = 88f, bkb = 48f, kbg = 70f, fx = Fx.Punch } }),
			["DownTilt"] = (29, 0, new Hit[] { new Hit { f0 = 9, f1 = 15, id = 0, ox = 12f, oy = 2.1f, r = 6.2f, dmg = 7f, ang = 76f, bkb = 46f, kbg = 44f, fx = Fx.Kick } }),
			["DashAttack"] = (37, 0, new Hit[] { new Hit { f0 = 10, f1 = 23, id = 0, ox = 8f, oy = 5.337f, r = 8.2f, dmg = 10f, ang = 52f, bkb = 64f, kbg = 66f, fx = Fx.Slam } }),
			["ForwardSmash"] = (52, 0, new Hit[] { new Hit { f0 = 20, f1 = 27, id = 0, ox = 15f, oy = 5.4f, r = 9.8f, dmg = 17f, ang = 361f, bkb = 44f, kbg = 92f, fx = Fx.Slam } }),
			["UpSmash"] = (48, 0, new Hit[] { new Hit { f0 = 17, f1 = 24, id = 0, ox = 1f, oy = 19f, r = 9.8f, dmg = 16f, ang = 89f, bkb = 42f, kbg = 91f, fx = Fx.Slam } }),
			["DownSmash"] = (52, 0, new Hit[] { new Hit { f0 = 22, f1 = 29, id = 0, ox = -11f, oy = 4f, r = 8.8f, dmg = 15f, ang = 33f, bkb = 44f, kbg = 86f, fx = Fx.Slam }, new Hit { f0 = 22, f1 = 29, id = 0, ox = 11f, oy = 4f, r = 9.6f, dmg = 15f, ang = 33f, bkb = 44f, kbg = 86f, fx = Fx.Slam } }),
			["NeutralAir"] = (36, 9, new Hit[] { new Hit { f0 = 8, f1 = 15, id = 0, ox = 0f, oy = 9f, r = 11.8f, dmg = 9f, ang = 361f, bkb = 42f, kbg = 76f, fx = Fx.Kick }, new Hit { f0 = 16, f1 = 24, id = 0, ox = 0f, oy = 9f, r = 10.8f, dmg = 5.85f, ang = 361f, bkb = 38f, kbg = 64f, fx = Fx.Kick } }),
			["ForwardAir"] = (37, 13, new Hit[] { new Hit { f0 = 12, f1 = 19, id = 0, ox = 12f, oy = 7.864f, r = 7.6f, dmg = 11f, ang = 361f, bkb = 42f, kbg = 88f, fx = Fx.Punch } }),
			["BackAir"] = (36, 12, new Hit[] { new Hit { f0 = 11, f1 = 18, id = 0, ox = -11f, oy = 8.987f, r = 7.6f, dmg = 10f, ang = 361f, bkb = 42f, kbg = 92f, fx = Fx.Kick } }),
			["UpAir"] = (34, 11, new Hit[] { new Hit { f0 = 8, f1 = 15, id = 0, ox = 3f, oy = 18f, r = 8.4f, dmg = 9f, ang = 84f, bkb = 44f, kbg = 82f, fx = Fx.Kick } }),
			["DownAir"] = (39, 18, new Hit[] { new Hit { f0 = 14, f1 = 21, id = 0, ox = 0f, oy = 1f, r = 7.8f, dmg = 12f, ang = 270f, bkb = 32f, kbg = 82f, fx = Fx.Kick, meteor = true } })
		},
		moves = new FaunaMove[4]
		{
			new FaunaMove { id = "ct_Consul0", name = "ARCHER VOLLEY", style = "CONSUL", slot = 0, kind = 'Q', end = 49, desc = "Orders a crisp arrow volley flying ahead.", range = 80f, shot = new Shot { f = 19, prop = "arrow", mode = 'P', n = 3, gap = 4, ox = 12f, oy = 12f, vx = 3.5f, vy = 0.25f, grav = 0.022f, r = 4f, dmg = 3.8f, ang = 361f, bkb = 28f, kbg = 34f, life = 46, size = 9f, fx = Fx.Slash, max = 6, fan = 0.3f } },
			new FaunaMove { id = "ct_Consul1", name = "BOMBARD SIEGE", style = "CONSUL", slot = 1, kind = 'Q', end = 54, desc = "Fires a heavy iron cannonball blast.", range = 60f, shot = new Shot { f = 14, prop = "prop_bombard_ball", mode = 'B', n = 1, gap = 6, ox = 14f, oy = 12f, vx = 1.9f, vy = 1.9f, grav = 0.09f, r = 6f, dmg = 14f, ang = 50f, bkb = 54f, kbg = 78f, life = 100, size = 8f, fx = Fx.Blast, max = 1, spin = 8f, boom = 13f } },
			new FaunaMove { id = "ct_Consul2", name = "EAGLE SOAR", style = "CONSUL", slot = 2, kind = 'U', end = 49, desc = "Flaps cape and wings vaulting upward.", range = 13f, hits = new Hit[] { new Hit { f0 = 10, f1 = 31, id = 0, ox = 5f, oy = 12f, r = 9.2f, dmg = 10f, ang = 76f, bkb = 56f, kbg = 58f, fx = Fx.Slam } }, vel = new float[][] { new float[] { 10f, 30f, 0.8f, 3.6f, 2f } }, up = true },
			new FaunaMove { id = "ct_Consul3", name = "SHIELD WALL", style = "CONSUL", slot = 3, kind = 'C', end = 56, desc = "Locks behind an unyielding Roman Scutum.", range = 22f, win0 = 4, win1 = 24, strike = 26, hits = new Hit[] { new Hit { f0 = 27, f1 = 34, id = 0, ox = 13f, oy = 9f, r = 11f, dmg = 17.5f, ang = 40f, bkb = 56f, kbg = 86f, fx = Fx.Slam } } }
		}
	};
}
