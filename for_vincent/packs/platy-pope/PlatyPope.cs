using System.Collections.Generic;

namespace SMASH;

/// PLATY-POPE: all numbers and moves. Change damage, speed or range here
public static partial class CtDex
{
	public static Critter PlatyPope() => new Critter
	{
		id = "PlatyPope",
		no = 7,
		nick = "\"Tithe or Else\"",
		bio = "The Platy-Pope speaks softly, and the crusaders do not. His pilgrims walked across the whole forest to hear him, and he thanked them and passed around a plate. Faith can move mountains, he says, and a big enough beam of light can move everything else. Donations are voluntary. Nobody has tested that.",
		series = "Critters",
		name = "PLATY-POPE",
		role = "DEFENSIVE / ZONER",
		tag = "Holy, humble and extremely armed. Bring a donation",
		weight = Weight.Medium,
		power = 1.249f,
		walk = 0.84f,
		run = 1.58f,
		air = 1.06f,
		jump = 34f,
		girth = 1f,
		tall = 1.017f,
		meter = "FAITH",
		meterCol = "FFF3A0",
		color = "FFE27A",
		swing = "ck_whoosh",
		smash = "k_flash",
		roar = "ck_dong",
		storm = true,
		word = "DIVINE JUDGMENT!",
		rain = "prop_holy_relic",
		hits = new Dictionary<string, (int, int, Hit[])>
		{
			["Jab1"] = (20, 0, new Hit[] { new Hit { f0 = 5, f1 = 9, id = 0, ox = 11f, oy = 11.063f, r = 5.2f, dmg = 2f, ang = 361f, bkb = 24f, kbg = 20f, fx = Fx.Punch } }),
			["Jab2"] = (22, 0, new Hit[] { new Hit { f0 = 6, f1 = 10, id = 0, ox = 11.5f, oy = 12.788f, r = 5.4f, dmg = 3f, ang = 361f, bkb = 24f, kbg = 20f, fx = Fx.Punch } }),
			["Jab3"] = (37, 0, new Hit[] { new Hit { f0 = 12, f1 = 18, id = 0, ox = 13f, oy = 7.773f, r = 6.8f, dmg = 4f, ang = 361f, bkb = 56f, kbg = 76f, fx = Fx.Punch } }),
			["ForwardTilt"] = (31, 0, new Hit[] { new Hit { f0 = 10, f1 = 16, id = 0, ox = 14f, oy = 10.776f, r = 6.8f, dmg = 8f, ang = 361f, bkb = 42f, kbg = 82f, fx = Fx.Kick } }),
			["UpTilt"] = (31, 0, new Hit[] { new Hit { f0 = 9, f1 = 15, id = 0, ox = 5f, oy = 16f, r = 7.6f, dmg = 8f, ang = 88f, bkb = 48f, kbg = 70f, fx = Fx.Punch } }),
			["DownTilt"] = (30, 0, new Hit[] { new Hit { f0 = 10, f1 = 16, id = 0, ox = 12f, oy = 8.872f, r = 6.2f, dmg = 7f, ang = 76f, bkb = 46f, kbg = 44f, fx = Fx.Kick } }),
			["DashAttack"] = (37, 0, new Hit[] { new Hit { f0 = 10, f1 = 23, id = 0, ox = 8f, oy = 7.309f, r = 8.2f, dmg = 10f, ang = 52f, bkb = 64f, kbg = 66f, fx = Fx.Slam } }),
			["ForwardSmash"] = (54, 0, new Hit[] { new Hit { f0 = 20, f1 = 27, id = 0, ox = 15f, oy = 8.031f, r = 9.8f, dmg = 17f, ang = 361f, bkb = 44f, kbg = 92f, fx = Fx.Slam } }),
			["UpSmash"] = (53, 0, new Hit[] { new Hit { f0 = 19, f1 = 26, id = 0, ox = 1f, oy = 19f, r = 9.8f, dmg = 16f, ang = 89f, bkb = 42f, kbg = 91f, fx = Fx.Slam } }),
			["DownSmash"] = (58, 0, new Hit[] { new Hit { f0 = 24, f1 = 31, id = 0, ox = -11f, oy = 4f, r = 8.8f, dmg = 15f, ang = 33f, bkb = 44f, kbg = 86f, fx = Fx.Slam }, new Hit { f0 = 24, f1 = 31, id = 0, ox = 11f, oy = 4f, r = 9.6f, dmg = 15f, ang = 33f, bkb = 44f, kbg = 86f, fx = Fx.Slam } }),
			["NeutralAir"] = (37, 9, new Hit[] { new Hit { f0 = 9, f1 = 16, id = 0, ox = 0f, oy = 9f, r = 11.8f, dmg = 9f, ang = 361f, bkb = 42f, kbg = 76f, fx = Fx.Kick }, new Hit { f0 = 17, f1 = 25, id = 0, ox = 0f, oy = 9f, r = 10.8f, dmg = 5.85f, ang = 361f, bkb = 38f, kbg = 64f, fx = Fx.Kick } }),
			["ForwardAir"] = (41, 13, new Hit[] { new Hit { f0 = 13, f1 = 20, id = 0, ox = 12f, oy = 5.128f, r = 7.6f, dmg = 11f, ang = 361f, bkb = 42f, kbg = 88f, fx = Fx.Punch } }),
			["BackAir"] = (39, 12, new Hit[] { new Hit { f0 = 12, f1 = 19, id = 0, ox = -11f, oy = 5f, r = 7.6f, dmg = 10f, ang = 361f, bkb = 42f, kbg = 92f, fx = Fx.Kick } }),
			["UpAir"] = (38, 11, new Hit[] { new Hit { f0 = 10, f1 = 17, id = 0, ox = 3f, oy = 18f, r = 8.4f, dmg = 9f, ang = 84f, bkb = 44f, kbg = 82f, fx = Fx.Kick } }),
			["DownAir"] = (42, 18, new Hit[] { new Hit { f0 = 15, f1 = 22, id = 0, ox = 0f, oy = 1f, r = 7.8f, dmg = 12f, ang = 270f, bkb = 32f, kbg = 82f, fx = Fx.Kick, meteor = true } })
		},
		moves = new FaunaMove[4]
		{
			new FaunaMove { id = "ct_PlatyPope0", name = "HOLY BEAM", style = "PLATY-POPE", slot = 0, kind = 'S', end = 53, desc = "Fires a long piercing beam of golden light.", range = 66f, hits = new Hit[] { new Hit { f0 = 21, f1 = 35, id = 0, ox = 10f, oy = 11f, r = 6f, dmg = 9f, ang = 361f, bkb = 40f, kbg = 60f, fx = Fx.Volt }, new Hit { f0 = 21, f1 = 35, id = 0, ox = 23f, oy = 11f, r = 6f, dmg = 9f, ang = 361f, bkb = 40f, kbg = 60f, fx = Fx.Volt }, new Hit { f0 = 21, f1 = 35, id = 0, ox = 36f, oy = 11f, r = 6f, dmg = 9f, ang = 361f, bkb = 40f, kbg = 60f, fx = Fx.Volt }, new Hit { f0 = 21, f1 = 35, id = 0, ox = 49f, oy = 11f, r = 6f, dmg = 9f, ang = 361f, bkb = 40f, kbg = 60f, fx = Fx.Volt }, new Hit { f0 = 21, f1 = 35, id = 0, ox = 62f, oy = 11f, r = 6f, dmg = 9f, ang = 361f, bkb = 40f, kbg = 60f, fx = Fx.Volt }, new Hit { f0 = 21, f1 = 35, id = 0, ox = 75f, oy = 11f, r = 6f, dmg = 9f, ang = 361f, bkb = 40f, kbg = 60f, fx = Fx.Volt } }, beam = 74f },
			new FaunaMove { id = "ct_PlatyPope1", name = "SUMMON CRUSADER", style = "PLATY-POPE", slot = 1, kind = 'Q', end = 59, desc = "Calls forth a platypus Crusader charging ahead.", range = 70f, shot = new Shot { f = 16, prop = "prop_crusader", mode = 'M', n = 1, gap = 6, ox = 14f, oy = 0f, vx = 1.7f, vy = 0f, grav = 0f, r = 7f, dmg = 10f, ang = 45f, bkb = 50f, kbg = 64f, life = 95, size = 15f, fx = Fx.Slash, max = 1 } },
			new FaunaMove { id = "ct_PlatyPope2", name = "LEVITATION", style = "PLATY-POPE", slot = 2, kind = 'U', end = 53, desc = "Floats gently skyward on golden wings of light.", range = 13f, hits = new Hit[] { new Hit { f0 = 10, f1 = 42, id = 0, ox = 5f, oy = 12f, r = 9.2f, dmg = 10f, ang = 76f, bkb = 56f, kbg = 58f, fx = Fx.Volt } }, vel = new float[][] { new float[] { 10f, 42f, 0.9f, 2.9f, 2f } }, up = true },
			new FaunaMove { id = "ct_PlatyPope3", name = "INDULGENCE GUARD", style = "PLATY-POPE", slot = 3, kind = 'E', end = 62, desc = "Places a Holy Relic dome pulsing Faith.", range = 16f, hits = new Hit[] { new Hit { f0 = 25, f1 = 39, id = 0, ox = 0f, oy = 8f, r = 16f, dmg = 9.8f, ang = 62f, bkb = 54f, kbg = 68f, fx = Fx.Volt } }, inv0 = 12, inv1 = 30, ring = 25, heal = 4f }
		}
	};
}
