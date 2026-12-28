using System.Collections.Generic;

namespace SMASH;

/// CAPYBARA TRADER: all numbers and moves. Change damage, speed or range here
public static partial class CtDex
{
	public static Critter CapybaraTrader() => new Critter
	{
		id = "CapybaraTrader",
		no = 11,
		nick = "\"No Worries\"",
		bio = "He has walked every river in the forest with a shop on his back, and he has never once been in a hurry. Tea, crates, gold, whatever you need. People have attacked him. He sat down. It went badly for them, and he was very nice about it afterwards. They are all guests now. They buy things.",
		series = "Critters",
		name = "CAPYBARA TRADER",
		role = "COUNTER / TANK",
		tag = "He is fine. Everything is fine. Would you like to buy something?",
		weight = Weight.Ultraheavy,
		power = 1.394f,
		walk = 0.76f,
		run = 1.46f,
		air = 0.96f,
		jump = 31f,
		girth = 1.45f,
		tall = 0.937f,
		meter = "CALM",
		meterCol = "81DDF6",
		color = "81DDF6",
		swing = "s_whif",
		smash = "s_bigstep",
		roar = "n_waves_loop",
		storm = false,
		word = "DELUGE OF TRANQUILITY!",
		rain = "",
		hits = new Dictionary<string, (int, int, Hit[])>
		{
			["Jab1"] = (22, 0, new Hit[] { new Hit { f0 = 6, f1 = 10, id = 0, ox = 11f, oy = 10.812f, r = 5.2f, dmg = 2f, ang = 361f, bkb = 24f, kbg = 20f, fx = Fx.Punch } }),
			["Jab2"] = (23, 0, new Hit[] { new Hit { f0 = 7, f1 = 11, id = 0, ox = 11.5f, oy = 4.8f, r = 5.4f, dmg = 3f, ang = 361f, bkb = 24f, kbg = 20f, fx = Fx.Punch } }),
			["Jab3"] = (40, 0, new Hit[] { new Hit { f0 = 12, f1 = 18, id = 0, ox = 13f, oy = 7.953f, r = 6.8f, dmg = 4f, ang = 361f, bkb = 56f, kbg = 76f, fx = Fx.Punch } }),
			["ForwardTilt"] = (35, 0, new Hit[] { new Hit { f0 = 11, f1 = 17, id = 0, ox = 14f, oy = 8.254f, r = 6.8f, dmg = 8f, ang = 361f, bkb = 42f, kbg = 82f, fx = Fx.Kick } }),
			["UpTilt"] = (32, 0, new Hit[] { new Hit { f0 = 10, f1 = 16, id = 0, ox = 5f, oy = 16f, r = 7.6f, dmg = 8f, ang = 88f, bkb = 48f, kbg = 70f, fx = Fx.Punch } }),
			["DownTilt"] = (33, 0, new Hit[] { new Hit { f0 = 11, f1 = 17, id = 0, ox = 12f, oy = 11.391f, r = 6.2f, dmg = 7f, ang = 76f, bkb = 46f, kbg = 44f, fx = Fx.Kick } }),
			["DashAttack"] = (41, 0, new Hit[] { new Hit { f0 = 12, f1 = 25, id = 0, ox = 8f, oy = 9.4f, r = 8.2f, dmg = 10f, ang = 52f, bkb = 64f, kbg = 66f, fx = Fx.Slam } }),
			["ForwardSmash"] = (62, 0, new Hit[] { new Hit { f0 = 24, f1 = 31, id = 0, ox = 15f, oy = 6.103f, r = 9.8f, dmg = 17f, ang = 361f, bkb = 44f, kbg = 92f, fx = Fx.Slam } }),
			["UpSmash"] = (55, 0, new Hit[] { new Hit { f0 = 22, f1 = 29, id = 0, ox = 1f, oy = 19f, r = 9.8f, dmg = 16f, ang = 89f, bkb = 42f, kbg = 91f, fx = Fx.Slam } }),
			["DownSmash"] = (64, 0, new Hit[] { new Hit { f0 = 27, f1 = 34, id = 0, ox = -11f, oy = 4f, r = 8.8f, dmg = 15f, ang = 33f, bkb = 44f, kbg = 86f, fx = Fx.Slam }, new Hit { f0 = 27, f1 = 34, id = 0, ox = 11f, oy = 4f, r = 9.6f, dmg = 15f, ang = 33f, bkb = 44f, kbg = 86f, fx = Fx.Slam } }),
			["NeutralAir"] = (40, 9, new Hit[] { new Hit { f0 = 10, f1 = 17, id = 0, ox = 0f, oy = 9f, r = 11.8f, dmg = 9f, ang = 361f, bkb = 42f, kbg = 76f, fx = Fx.Kick }, new Hit { f0 = 18, f1 = 26, id = 0, ox = 0f, oy = 9f, r = 10.8f, dmg = 5.85f, ang = 361f, bkb = 38f, kbg = 64f, fx = Fx.Kick } }),
			["ForwardAir"] = (44, 13, new Hit[] { new Hit { f0 = 14, f1 = 21, id = 0, ox = 12f, oy = 8.076f, r = 7.6f, dmg = 11f, ang = 361f, bkb = 42f, kbg = 88f, fx = Fx.Punch } }),
			["BackAir"] = (43, 12, new Hit[] { new Hit { f0 = 14, f1 = 21, id = 0, ox = -11f, oy = 5f, r = 7.6f, dmg = 10f, ang = 361f, bkb = 42f, kbg = 92f, fx = Fx.Kick } }),
			["UpAir"] = (41, 11, new Hit[] { new Hit { f0 = 11, f1 = 18, id = 0, ox = 3f, oy = 18f, r = 8.4f, dmg = 9f, ang = 84f, bkb = 44f, kbg = 82f, fx = Fx.Kick } }),
			["DownAir"] = (47, 18, new Hit[] { new Hit { f0 = 18, f1 = 25, id = 0, ox = 0f, oy = 1f, r = 7.8f, dmg = 12f, ang = 270f, bkb = 32f, kbg = 82f, fx = Fx.Kick, meteor = true } })
		},
		moves = new FaunaMove[4]
		{
			new FaunaMove { id = "ct_CapybaraTrader0", name = "TRADED GOODS", style = "CAPYBARA TRADER", slot = 0, kind = 'Q', end = 56, desc = "Tosses a random good (Tea heal / Crate / Gold).", range = 48f, shot = new Shot { f = 23, prop = "prop_trade_goods", mode = 'G', n = 1, gap = 6, ox = 13f, oy = 13f, vx = 1.7f, vy = 1.6f, grav = 0.085f, r = 5.5f, dmg = 10f, ang = 50f, bkb = 46f, kbg = 58f, life = 90, size = 8f, fx = Fx.Tin, max = 3, spin = 9f } },
			new FaunaMove { id = "ct_CapybaraTrader1", name = "RIVER WAVE", style = "CAPYBARA TRADER", slot = 1, kind = 'S', end = 64, desc = "Rides a smooth rolling stream wave forward.", range = 54f, hits = new Hit[] { new Hit { f0 = 20, f1 = 42, id = 0, ox = 11f, oy = 8f, r = 9.5f, dmg = 9.1f, ang = 28f, bkb = 72f, kbg = 44f, fx = Fx.Water } }, vel = new float[][] { new float[] { 13f, 34f, 2.1f, 0f, 0f } }, shot = new Shot { f = 20, prop = "prop_water_wave", mode = 'V', n = 1, gap = 6, ox = 16f, oy = 6f, vx = 2.5f, vy = 0f, grav = 0f, r = 9f, dmg = 5f, ang = 30f, bkb = 66f, kbg = 40f, life = 30, size = 16f, fx = Fx.Water, max = 3 } },
			new FaunaMove { id = "ct_CapybaraTrader2", name = "STREAM GEYSER", style = "CAPYBARA TRADER", slot = 2, kind = 'U', end = 56, desc = "Rides a gentle warm spout straight upward.", range = 13f, hits = new Hit[] { new Hit { f0 = 11, f1 = 33, id = 0, ox = 5f, oy = 12f, r = 9.2f, dmg = 10f, ang = 76f, bkb = 56f, kbg = 58f, fx = Fx.Slam } }, vel = new float[][] { new float[] { 11f, 32f, 0.6f, 3.3f, 2f } }, up = true },
			new FaunaMove { id = "ct_CapybaraTrader3", name = "MELLOW COUNTER", style = "CAPYBARA TRADER", slot = 3, kind = 'C', end = 66, desc = "Sits completely relaxed—counters any strike!", range = 22f, win0 = 4, win1 = 24, strike = 26, hits = new Hit[] { new Hit { f0 = 27, f1 = 40, id = 0, ox = 13f, oy = 9f, r = 11f, dmg = 17.5f, ang = 40f, bkb = 56f, kbg = 86f, fx = Fx.Slam } } }
		}
	};
}
