using System.Collections.Generic;

namespace SMASH;

/// MOLE & SHREW: all numbers and moves. Change damage, speed or range here
public static partial class CtDex
{
	public static Critter MoleAndShrew() => new Critter
	{
		id = "MoleAndShrew",
		no = 14,
		nick = "\"Sign Here\"",
		bio = "Mole does the digging and Shrew does the talking. Between them they own a tunnel under everything you have. They are not criminals. They have paperwork. Somewhere on page nine you agreed to this, and there is your paw print. The briefcase is heavy for a reason, and it comes back to them every time.",
		series = "Critters",
		name = "MOLE & SHREW",
		role = "DUO / TRICKSTER",
		tag = "Two business partners. You have already signed",
		weight = Weight.Medium,
		power = 1.068f,
		walk = 1f,
		run = 1.92f,
		air = 1.2f,
		jump = 35f,
		girth = 1.359f,
		tall = 0.926f,
		meter = "BOUNTY",
		meterCol = "D9B26A",
		color = "D9B26A",
		swing = "s_whif",
		smash = "ck_smash",
		roar = "ck_steal",
		storm = false,
		word = "HOSTILE BUYOUT!",
		rain = "",
		hits = new Dictionary<string, (int, int, Hit[])>
		{
			["Jab1"] = (18, 0, new Hit[] { new Hit { f0 = 5, f1 = 9, id = 0, ox = 11f, oy = 7.517f, r = 5.2f, dmg = 2f, ang = 361f, bkb = 24f, kbg = 20f, fx = Fx.Punch } }),
			["Jab2"] = (20, 0, new Hit[] { new Hit { f0 = 5, f1 = 9, id = 0, ox = 11.5f, oy = 8.393f, r = 5.4f, dmg = 3f, ang = 361f, bkb = 24f, kbg = 20f, fx = Fx.Punch } }),
			["Jab3"] = (32, 0, new Hit[] { new Hit { f0 = 11, f1 = 17, id = 0, ox = 13f, oy = 4.8f, r = 6.8f, dmg = 4f, ang = 361f, bkb = 56f, kbg = 76f, fx = Fx.Punch } }),
			["ForwardTilt"] = (28, 0, new Hit[] { new Hit { f0 = 9, f1 = 15, id = 0, ox = 14f, oy = 11.153f, r = 6.8f, dmg = 8f, ang = 361f, bkb = 42f, kbg = 82f, fx = Fx.Kick } }),
			["UpTilt"] = (27, 0, new Hit[] { new Hit { f0 = 7, f1 = 13, id = 0, ox = 5f, oy = 16f, r = 7.6f, dmg = 8f, ang = 88f, bkb = 48f, kbg = 70f, fx = Fx.Punch } }),
			["DownTilt"] = (28, 0, new Hit[] { new Hit { f0 = 9, f1 = 15, id = 0, ox = 12f, oy = 2.1f, r = 6.2f, dmg = 7f, ang = 76f, bkb = 46f, kbg = 44f, fx = Fx.Kick } }),
			["DashAttack"] = (35, 0, new Hit[] { new Hit { f0 = 9, f1 = 22, id = 0, ox = 8f, oy = 4.8f, r = 8.2f, dmg = 10f, ang = 52f, bkb = 64f, kbg = 66f, fx = Fx.Slam } }),
			["ForwardSmash"] = (49, 0, new Hit[] { new Hit { f0 = 18, f1 = 25, id = 0, ox = 15f, oy = 7.011f, r = 9.8f, dmg = 17f, ang = 361f, bkb = 44f, kbg = 92f, fx = Fx.Slam } }),
			["UpSmash"] = (45, 0, new Hit[] { new Hit { f0 = 17, f1 = 24, id = 0, ox = 1f, oy = 19f, r = 9.8f, dmg = 16f, ang = 89f, bkb = 42f, kbg = 91f, fx = Fx.Slam } }),
			["DownSmash"] = (53, 0, new Hit[] { new Hit { f0 = 21, f1 = 28, id = 0, ox = -11f, oy = 4f, r = 8.8f, dmg = 15f, ang = 33f, bkb = 44f, kbg = 86f, fx = Fx.Slam }, new Hit { f0 = 21, f1 = 28, id = 0, ox = 11f, oy = 4f, r = 9.6f, dmg = 15f, ang = 33f, bkb = 44f, kbg = 86f, fx = Fx.Slam } }),
			["NeutralAir"] = (35, 9, new Hit[] { new Hit { f0 = 8, f1 = 15, id = 0, ox = 0f, oy = 9f, r = 11.8f, dmg = 9f, ang = 361f, bkb = 42f, kbg = 76f, fx = Fx.Kick }, new Hit { f0 = 16, f1 = 24, id = 0, ox = 0f, oy = 9f, r = 10.8f, dmg = 5.85f, ang = 361f, bkb = 38f, kbg = 64f, fx = Fx.Kick } }),
			["ForwardAir"] = (36, 13, new Hit[] { new Hit { f0 = 12, f1 = 19, id = 0, ox = 12f, oy = 4.8f, r = 7.6f, dmg = 11f, ang = 361f, bkb = 42f, kbg = 88f, fx = Fx.Punch } }),
			["BackAir"] = (34, 12, new Hit[] { new Hit { f0 = 10, f1 = 17, id = 0, ox = -11f, oy = 5f, r = 7.6f, dmg = 10f, ang = 361f, bkb = 42f, kbg = 92f, fx = Fx.Kick } }),
			["UpAir"] = (32, 11, new Hit[] { new Hit { f0 = 8, f1 = 15, id = 0, ox = 3f, oy = 18f, r = 8.4f, dmg = 9f, ang = 84f, bkb = 44f, kbg = 82f, fx = Fx.Kick } }),
			["DownAir"] = (37, 18, new Hit[] { new Hit { f0 = 13, f1 = 20, id = 0, ox = 0f, oy = 1f, r = 7.8f, dmg = 12f, ang = 270f, bkb = 32f, kbg = 82f, fx = Fx.Kick, meteor = true } })
		},
		moves = new FaunaMove[4]
		{
			new FaunaMove { id = "ct_MoleAndShrew0", name = "CONTRACT FLING", style = "MOLE & SHREW", slot = 0, kind = 'Q', end = 48, desc = "Tosses a binding Bounty contract straight ahead.", range = 66f, shot = new Shot { f = 19, prop = "prop_briefcase", mode = 'P', n = 1, gap = 6, ox = 12f, oy = 11f, vx = 2.5f, vy = 0f, grav = 0f, r = 5f, dmg = 8f, ang = 361f, bkb = 36f, kbg = 52f, life = 46, size = 8f, fx = Fx.Cash, max = 3, spin = 11f, weak = 240 } },
			new FaunaMove { id = "ct_MoleAndShrew1", name = "TUNNEL AMBUSH", style = "MOLE & SHREW", slot = 1, kind = 'S', end = 55, desc = "Dives under dirt mound bursting forward.", range = 66f, hits = new Hit[] { new Hit { f0 = 16, f1 = 38, id = 0, ox = 11f, oy = 6f, r = 9f, dmg = 13f, ang = 45f, bkb = 54f, kbg = 72f, fx = Fx.Slam } }, vel = new float[][] { new float[] { 8f, 30f, 2.7f, 0f, 0f } }, inv0 = 9, inv1 = 26, dig = true },
			new FaunaMove { id = "ct_MoleAndShrew2", name = "TUNNEL ESCAPE", style = "MOLE & SHREW", slot = 2, kind = 'U', end = 48, desc = "Digs fast and erupts high back onto stage.", range = 13f, hits = new Hit[] { new Hit { f0 = 12, f1 = 30, id = 0, ox = 5f, oy = 12f, r = 9.2f, dmg = 10f, ang = 76f, bkb = 56f, kbg = 58f, fx = Fx.Slam } }, vel = new float[][] { new float[] { 12f, 30f, 0.7f, 3.7f, 2f } }, up = true, inv0 = 6, inv1 = 16, dig = true },
			new FaunaMove { id = "ct_MoleAndShrew3", name = "BLACK MARKET", style = "MOLE & SHREW", slot = 3, kind = 'Q', end = 54, desc = "Drops a dirt mound trap springing Mercenaries.", range = 26f, shot = new Shot { f = 19, prop = "prop_dirt_mound", mode = 'T', n = 1, gap = 6, ox = 13f, oy = 1f, vx = 0f, vy = 0f, grav = 0f, r = 9f, dmg = 11f, ang = 84f, bkb = 56f, kbg = 54f, life = 540, size = 12f, fx = Fx.Stone, max = 2 } }
		}
	};
}
