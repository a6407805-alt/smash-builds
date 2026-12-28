using System.Collections.Generic;

namespace SMASH;

/// THE SURVEYOR: all numbers and moves. Change damage, speed or range here
public static partial class CtDex
{
	public static Critter Surveyor() => new Critter
	{
		id = "Surveyor",
		no = 15,
		from = "RoR2 mod: THE SURVEYOR",
		nick = "\"Do Not Turn On the Light\"",
		bio = "He was sent to map a place nobody had mapped, and then the lights went out. He cannot see. The scanner sees for him, one dot at a time, and lately the dots have been in the shape of somebody standing behind him. The suit is heavy, the gun has six barrels, and he keeps both hands on it. Please do not ask him what is in the room.",
		series = "RoR2 Mods",
		name = "THE SURVEYOR",
		role = "HEAVY ZONER / GUNNER",
		tag = "Blind. Armored. Something follows",
		weight = Weight.Heavy,
		power = 1.377f,
		walk = 0.84f,
		run = 1.62f,
		air = 1.02f,
		jump = 33f,
		girth = 1.174f,
		tall = 1.074f,
		meter = "SPOOL",
		meterCol = "7FE9FF",
		color = "7FE9FF",
		swing = "s_whif",
		smash = "n_spkboom",
		roar = "k_charge",
		storm = true,
		word = "LIDAR OVERDRIVE!",
		rain = "prop_lance_beam",
		hits = new Dictionary<string, (int, int, Hit[])>
		{
			["Jab1"] = (20, 0, new Hit[] { new Hit { f0 = 6, f1 = 10, id = 0, ox = 11f, oy = 14f, r = 5.2f, dmg = 2f, ang = 361f, bkb = 24f, kbg = 20f, fx = Fx.Punch } }),
			["Jab2"] = (21, 0, new Hit[] { new Hit { f0 = 6, f1 = 10, id = 0, ox = 11.5f, oy = 8.276f, r = 5.4f, dmg = 3f, ang = 361f, bkb = 24f, kbg = 20f, fx = Fx.Punch } }),
			["Jab3"] = (36, 0, new Hit[] { new Hit { f0 = 11, f1 = 17, id = 0, ox = 13f, oy = 13.101f, r = 6.8f, dmg = 4f, ang = 361f, bkb = 56f, kbg = 76f, fx = Fx.Punch } }),
			["ForwardTilt"] = (32, 0, new Hit[] { new Hit { f0 = 11, f1 = 17, id = 0, ox = 14f, oy = 12.595f, r = 6.8f, dmg = 8f, ang = 361f, bkb = 42f, kbg = 82f, fx = Fx.Kick } }),
			["UpTilt"] = (29, 0, new Hit[] { new Hit { f0 = 8, f1 = 14, id = 0, ox = 5f, oy = 16f, r = 7.6f, dmg = 8f, ang = 88f, bkb = 48f, kbg = 70f, fx = Fx.Punch } }),
			["DownTilt"] = (30, 0, new Hit[] { new Hit { f0 = 10, f1 = 16, id = 0, ox = 12f, oy = 3.487f, r = 6.2f, dmg = 7f, ang = 76f, bkb = 46f, kbg = 44f, fx = Fx.Kick } }),
			["DashAttack"] = (39, 0, new Hit[] { new Hit { f0 = 11, f1 = 24, id = 0, ox = 8f, oy = 10.583f, r = 8.2f, dmg = 10f, ang = 52f, bkb = 64f, kbg = 66f, fx = Fx.Slam } }),
			["ForwardSmash"] = (53, 0, new Hit[] { new Hit { f0 = 21, f1 = 28, id = 0, ox = 15f, oy = 6.11f, r = 9.8f, dmg = 17f, ang = 361f, bkb = 44f, kbg = 92f, fx = Fx.Slam } }),
			["UpSmash"] = (51, 0, new Hit[] { new Hit { f0 = 19, f1 = 26, id = 0, ox = 1f, oy = 19f, r = 9.8f, dmg = 16f, ang = 89f, bkb = 42f, kbg = 91f, fx = Fx.Slam } }),
			["DownSmash"] = (59, 0, new Hit[] { new Hit { f0 = 24, f1 = 31, id = 0, ox = -11f, oy = 4f, r = 8.8f, dmg = 15f, ang = 33f, bkb = 44f, kbg = 86f, fx = Fx.Slam }, new Hit { f0 = 24, f1 = 31, id = 0, ox = 11f, oy = 4f, r = 9.6f, dmg = 15f, ang = 33f, bkb = 44f, kbg = 86f, fx = Fx.Slam } }),
			["NeutralAir"] = (38, 9, new Hit[] { new Hit { f0 = 9, f1 = 16, id = 0, ox = 0f, oy = 9f, r = 11.8f, dmg = 9f, ang = 361f, bkb = 42f, kbg = 76f, fx = Fx.Kick }, new Hit { f0 = 17, f1 = 25, id = 0, ox = 0f, oy = 9f, r = 10.8f, dmg = 5.85f, ang = 361f, bkb = 38f, kbg = 64f, fx = Fx.Kick } }),
			["ForwardAir"] = (40, 13, new Hit[] { new Hit { f0 = 13, f1 = 20, id = 0, ox = 12f, oy = 13.784f, r = 7.6f, dmg = 11f, ang = 361f, bkb = 42f, kbg = 88f, fx = Fx.Punch } }),
			["BackAir"] = (38, 12, new Hit[] { new Hit { f0 = 12, f1 = 19, id = 0, ox = -11f, oy = 11.236f, r = 7.6f, dmg = 10f, ang = 361f, bkb = 42f, kbg = 92f, fx = Fx.Kick } }),
			["UpAir"] = (37, 11, new Hit[] { new Hit { f0 = 10, f1 = 17, id = 0, ox = 3f, oy = 18f, r = 8.4f, dmg = 9f, ang = 84f, bkb = 44f, kbg = 82f, fx = Fx.Kick } }),
			["DownAir"] = (44, 18, new Hit[] { new Hit { f0 = 16, f1 = 23, id = 0, ox = 0f, oy = 1f, r = 7.8f, dmg = 12f, ang = 270f, bkb = 32f, kbg = 82f, fx = Fx.Kick, meteor = true } })
		},
		moves = new FaunaMove[4]
		{
			new FaunaMove { id = "ct_Surveyor0", name = "ROTARY SURVEY GUN", style = "THE SURVEYOR", slot = 0, kind = 'Q', end = 53, desc = "Spools up the six barrels for rapid pushing rounds.", range = 96f, shot = new Shot { f = 21, prop = "tracer", mode = 'P', n = 8, gap = 3, ox = 15f, oy = 11f, vx = 4.4f, vy = 0f, grav = 0f, r = 3.6f, dmg = 1.7f, ang = 361f, bkb = 20f, kbg = 14f, life = 26, size = 5f, fx = Fx.Lead, max = 12, point = true } },
			new FaunaMove { id = "ct_Surveyor1", name = "SURVEYOR LANCE", style = "THE SURVEYOR", slot = 1, kind = 'S', end = 58, desc = "Charges and fires a piercing beam of light.", range = 100f, hits = new Hit[] { new Hit { f0 = 17, f1 = 39, id = 0, ox = 10f, oy = 11f, r = 6f, dmg = 9.75f, ang = 361f, bkb = 40f, kbg = 60f, fx = Fx.Volt }, new Hit { f0 = 17, f1 = 39, id = 0, ox = 23f, oy = 11f, r = 6f, dmg = 9.75f, ang = 361f, bkb = 40f, kbg = 60f, fx = Fx.Volt }, new Hit { f0 = 17, f1 = 39, id = 0, ox = 36f, oy = 11f, r = 6f, dmg = 9.75f, ang = 361f, bkb = 40f, kbg = 60f, fx = Fx.Volt }, new Hit { f0 = 17, f1 = 39, id = 0, ox = 49f, oy = 11f, r = 6f, dmg = 9.75f, ang = 361f, bkb = 40f, kbg = 60f, fx = Fx.Volt }, new Hit { f0 = 17, f1 = 39, id = 0, ox = 62f, oy = 11f, r = 6f, dmg = 9.75f, ang = 361f, bkb = 40f, kbg = 60f, fx = Fx.Volt }, new Hit { f0 = 17, f1 = 39, id = 0, ox = 75f, oy = 11f, r = 6f, dmg = 9.75f, ang = 361f, bkb = 40f, kbg = 60f, fx = Fx.Volt }, new Hit { f0 = 17, f1 = 39, id = 0, ox = 88f, oy = 11f, r = 6f, dmg = 9.75f, ang = 361f, bkb = 40f, kbg = 60f, fx = Fx.Volt }, new Hit { f0 = 17, f1 = 39, id = 0, ox = 101f, oy = 11f, r = 6f, dmg = 9.75f, ang = 361f, bkb = 40f, kbg = 60f, fx = Fx.Volt } }, beam = 106f },
			new FaunaMove { id = "ct_Surveyor2", name = "THRUSTER BOOST", style = "THE SURVEYOR", slot = 2, kind = 'U', end = 51, desc = "Fires backpack EVA jets climbing skyward.", range = 13f, hits = new Hit[] { new Hit { f0 = 10, f1 = 32, id = 0, ox = 5f, oy = 12f, r = 9.2f, dmg = 10f, ang = 76f, bkb = 56f, kbg = 58f, fx = Fx.Slam } }, vel = new float[][] { new float[] { 10f, 32f, 0.7f, 3.3f, 2f } }, up = true, jet0 = 10, jet1 = 32 },
			new FaunaMove { id = "ct_Surveyor3", name = "ACOUSTIC SHOCKWAVE", style = "THE SURVEYOR", slot = 3, kind = 'W', end = 59, desc = "360-degree sonar blast painting every foe in sight.", range = 20f, hits = new Hit[] { new Hit { f0 = 22, f1 = 36, id = 0, ox = 0f, oy = 8f, r = 16f, dmg = 12.6f, ang = 62f, bkb = 54f, kbg = 68f, fx = Fx.Slam } }, ring = 22, limp = 1 }
		}
	};
}
