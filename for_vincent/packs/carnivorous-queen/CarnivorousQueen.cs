using System.Collections.Generic;

namespace SMASH;

/// CARNIVOROUS QUEEN: all numbers and moves. Change damage, speed or range here
public static partial class CtDex
{
	public static Critter CarnivorousQueen() => new Critter
	{
		id = "CarnivorousQueen",
		no = 8,
		nick = "\"You Look Delicious\"",
		bio = "She started as an egg nobody noticed. Then something small went missing, and then something bigger. Every meal teaches her a new trick: wings, claws, a silk that does not let go. She is very polite about it. She waits until you have finished your sentence before she wraps you.",
		series = "Critters",
		name = "CARNIVOROUS QUEEN",
		role = "ASSASSIN / COMBO",
		tag = "She wraps you, she eats you, she grows. In that order",
		weight = Weight.Light,
		power = 1.012f,
		walk = 1.08f,
		run = 2.16f,
		air = 1.32f,
		jump = 37f,
		girth = 1.188f,
		tall = 1.1f,
		meter = "VORACITY",
		meterCol = "9BE36A",
		color = "B3EAA0",
		swing = "s_slash1",
		smash = "s_slash2",
		roar = "aw_chomp",
		storm = false,
		word = "EVOLUTION!",
		rain = "",
		hits = new Dictionary<string, (int, int, Hit[])>
		{
			["Jab1"] = (17, 0, new Hit[] { new Hit { f0 = 4, f1 = 8, id = 0, ox = 11f, oy = 14f, r = 5.2f, dmg = 2f, ang = 361f, bkb = 24f, kbg = 20f, fx = Fx.Punch } }),
			["Jab2"] = (18, 0, new Hit[] { new Hit { f0 = 5, f1 = 9, id = 0, ox = 11.5f, oy = 14f, r = 5.4f, dmg = 3f, ang = 361f, bkb = 24f, kbg = 20f, fx = Fx.Punch } }),
			["Jab3"] = (31, 0, new Hit[] { new Hit { f0 = 9, f1 = 15, id = 0, ox = 13f, oy = 8.379f, r = 6.8f, dmg = 4f, ang = 361f, bkb = 56f, kbg = 76f, fx = Fx.Punch } }),
			["ForwardTilt"] = (27, 0, new Hit[] { new Hit { f0 = 8, f1 = 14, id = 0, ox = 14f, oy = 10.152f, r = 6.8f, dmg = 8f, ang = 361f, bkb = 42f, kbg = 82f, fx = Fx.Kick } }),
			["UpTilt"] = (25, 0, new Hit[] { new Hit { f0 = 7, f1 = 13, id = 0, ox = 5f, oy = 16f, r = 7.6f, dmg = 8f, ang = 88f, bkb = 48f, kbg = 70f, fx = Fx.Punch } }),
			["DownTilt"] = (25, 0, new Hit[] { new Hit { f0 = 7, f1 = 13, id = 0, ox = 12f, oy = 11.319f, r = 6.2f, dmg = 7f, ang = 76f, bkb = 46f, kbg = 44f, fx = Fx.Kick } }),
			["DashAttack"] = (33, 0, new Hit[] { new Hit { f0 = 8, f1 = 21, id = 0, ox = 8f, oy = 7.418f, r = 8.2f, dmg = 10f, ang = 52f, bkb = 64f, kbg = 66f, fx = Fx.Slam } }),
			["ForwardSmash"] = (46, 0, new Hit[] { new Hit { f0 = 17, f1 = 24, id = 0, ox = 15f, oy = 9.697f, r = 9.8f, dmg = 17f, ang = 361f, bkb = 44f, kbg = 92f, fx = Fx.Slam } }),
			["UpSmash"] = (42, 0, new Hit[] { new Hit { f0 = 15, f1 = 22, id = 0, ox = 1f, oy = 19f, r = 9.8f, dmg = 16f, ang = 89f, bkb = 42f, kbg = 91f, fx = Fx.Slam } }),
			["DownSmash"] = (49, 0, new Hit[] { new Hit { f0 = 18, f1 = 25, id = 0, ox = -11f, oy = 4f, r = 8.8f, dmg = 15f, ang = 33f, bkb = 44f, kbg = 86f, fx = Fx.Slam }, new Hit { f0 = 18, f1 = 25, id = 0, ox = 11f, oy = 4f, r = 9.6f, dmg = 15f, ang = 33f, bkb = 44f, kbg = 86f, fx = Fx.Slam } }),
			["NeutralAir"] = (34, 9, new Hit[] { new Hit { f0 = 7, f1 = 14, id = 0, ox = 0f, oy = 9f, r = 11.8f, dmg = 9f, ang = 361f, bkb = 42f, kbg = 76f, fx = Fx.Kick }, new Hit { f0 = 15, f1 = 23, id = 0, ox = 0f, oy = 9f, r = 10.8f, dmg = 5.85f, ang = 361f, bkb = 38f, kbg = 64f, fx = Fx.Kick } }),
			["ForwardAir"] = (33, 13, new Hit[] { new Hit { f0 = 10, f1 = 17, id = 0, ox = 12f, oy = 10.24f, r = 7.6f, dmg = 11f, ang = 361f, bkb = 42f, kbg = 88f, fx = Fx.Punch } }),
			["BackAir"] = (33, 12, new Hit[] { new Hit { f0 = 9, f1 = 16, id = 0, ox = -11f, oy = 5f, r = 7.6f, dmg = 10f, ang = 361f, bkb = 42f, kbg = 92f, fx = Fx.Kick } }),
			["UpAir"] = (31, 11, new Hit[] { new Hit { f0 = 7, f1 = 14, id = 0, ox = 3f, oy = 18f, r = 8.4f, dmg = 9f, ang = 84f, bkb = 44f, kbg = 82f, fx = Fx.Kick } }),
			["DownAir"] = (37, 18, new Hit[] { new Hit { f0 = 13, f1 = 20, id = 0, ox = 0f, oy = 1f, r = 7.8f, dmg = 12f, ang = 270f, bkb = 32f, kbg = 82f, fx = Fx.Kick, meteor = true } })
		},
		moves = new FaunaMove[4]
		{
			new FaunaMove { id = "ct_CarnivorousQueen0", name = "SILK ENSNARE", style = "CARNIVOROUS QUEEN", slot = 0, kind = 'Q', end = 44, desc = "Fires a sticky Silk Cocoon wrapping enemies.", range = 60f, shot = new Shot { f = 16, prop = "prop_silk_cocoon", mode = 'P', n = 1, gap = 6, ox = 12f, oy = 11f, vx = 2.3f, vy = 0f, grav = 0f, r = 5f, dmg = 6f, ang = 361f, bkb = 16f, kbg = 8f, life = 40, size = 7f, fx = Fx.Feather, max = 1, spin = 10f, stun = 34 } },
			new FaunaMove { id = "ct_CarnivorousQueen1", name = "STALKER POUNCE", style = "CARNIVOROUS QUEEN", slot = 1, kind = 'S', end = 52, desc = "Crouches then lunges ferociously forward.", range = 66f, hits = new Hit[] { new Hit { f0 = 13, f1 = 35, id = 0, ox = 11f, oy = 6.741f, r = 9f, dmg = 13f, ang = 45f, bkb = 54f, kbg = 72f, fx = Fx.Slash } }, vel = new float[][] { new float[] { 9f, 15f, 3f, 1.2f, 1f }, new float[] { 16f, 30f, 2.8f, -0.5f, 1f } } },
			new FaunaMove { id = "ct_CarnivorousQueen2", name = "MEMBRANOUS WINGS", style = "CARNIVOROUS QUEEN", slot = 2, kind = 'U', end = 47, desc = "Unfurls wings fluttering high into the sky.", range = 13f, hits = new Hit[] { new Hit { f0 = 9, f1 = 30, id = 0, ox = 5f, oy = 12f, r = 9.2f, dmg = 10f, ang = 76f, bkb = 56f, kbg = 58f, fx = Fx.Slash } }, vel = new float[][] { new float[] { 9f, 30f, 0.8f, 4.1f, 2f } }, up = true },
			new FaunaMove { id = "ct_CarnivorousQueen3", name = "CHRYSALIS FEAST", style = "CARNIVOROUS QUEEN", slot = 3, kind = 'Q', end = 52, desc = "Plants a Chrysalis pulsing healing & Voracity.", range = 24f, shot = new Shot { f = 18, prop = "prop_chrysalis", mode = 'T', n = 1, gap = 6, ox = 10f, oy = 3f, vx = 0f, vy = 0f, grav = 0f, r = 8f, dmg = 9f, ang = 80f, bkb = 46f, kbg = 56f, life = 540, size = 11f, fx = Fx.Fang, max = 1, leech = 6 } }
		}
	};
}
