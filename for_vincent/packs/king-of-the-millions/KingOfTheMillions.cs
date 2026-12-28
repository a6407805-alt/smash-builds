using System.Collections.Generic;

namespace SMASH;

/// KING OF MILLIONS: all numbers and moves. Change damage, speed or range here
public static partial class CtDex
{
	public static Critter KingOfTheMillions() => new Critter
	{
		id = "KingOfTheMillions",
		no = 10,
		nick = "\"Strength in Bunnies\"",
		bio = "One rabbit is a pet. Two rabbits are a plan. Nobody has counted the Millions, because every time somebody tries, there are more of them. They chose a king because he was the one who stood still. He has a crown, a cape and a catapult, and they climb into the catapult themselves. They like it.",
		series = "Critters",
		name = "KING OF MILLIONS",
		role = "SWARM / HEAVYWEIGHT",
		tag = "One king. Several million rabbits. You do the math",
		weight = Weight.Heavy,
		power = 1.35f,
		walk = 0.88f,
		run = 1.7f,
		air = 1.06f,
		jump = 36f,
		girth = 1.106f,
		tall = 1.1f,
		meter = "SWARM",
		meterCol = "F5E6D3",
		color = "F5D9B8",
		swing = "ck_boing1",
		smash = "ck_bump",
		roar = "ck_trumpets",
		storm = true,
		word = "ROYAL CATAPULT!",
		rain = "prop_millions_rabbit",
		hits = new Dictionary<string, (int, int, Hit[])>
		{
			["Jab1"] = (21, 0, new Hit[] { new Hit { f0 = 6, f1 = 10, id = 0, ox = 11f, oy = 9.288f, r = 5.2f, dmg = 2f, ang = 361f, bkb = 24f, kbg = 20f, fx = Fx.Punch } }),
			["Jab2"] = (23, 0, new Hit[] { new Hit { f0 = 6, f1 = 10, id = 0, ox = 11.5f, oy = 12.862f, r = 5.4f, dmg = 3f, ang = 361f, bkb = 24f, kbg = 20f, fx = Fx.Punch } }),
			["Jab3"] = (37, 0, new Hit[] { new Hit { f0 = 12, f1 = 18, id = 0, ox = 13f, oy = 4.8f, r = 6.8f, dmg = 4f, ang = 361f, bkb = 56f, kbg = 76f, fx = Fx.Punch } }),
			["ForwardTilt"] = (33, 0, new Hit[] { new Hit { f0 = 11, f1 = 17, id = 0, ox = 14f, oy = 9.416f, r = 6.8f, dmg = 8f, ang = 361f, bkb = 42f, kbg = 82f, fx = Fx.Kick } }),
			["UpTilt"] = (30, 0, new Hit[] { new Hit { f0 = 8, f1 = 14, id = 0, ox = 5f, oy = 16f, r = 7.6f, dmg = 8f, ang = 88f, bkb = 48f, kbg = 70f, fx = Fx.Punch } }),
			["DownTilt"] = (31, 0, new Hit[] { new Hit { f0 = 10, f1 = 16, id = 0, ox = 12f, oy = 2.1f, r = 6.2f, dmg = 7f, ang = 76f, bkb = 46f, kbg = 44f, fx = Fx.Kick } }),
			["DashAttack"] = (38, 0, new Hit[] { new Hit { f0 = 11, f1 = 24, id = 0, ox = 8f, oy = 6.441f, r = 8.2f, dmg = 10f, ang = 52f, bkb = 64f, kbg = 66f, fx = Fx.Slam } }),
			["ForwardSmash"] = (56, 0, new Hit[] { new Hit { f0 = 22, f1 = 29, id = 0, ox = 15f, oy = 5.4f, r = 9.8f, dmg = 17f, ang = 361f, bkb = 44f, kbg = 92f, fx = Fx.Slam } }),
			["UpSmash"] = (52, 0, new Hit[] { new Hit { f0 = 21, f1 = 28, id = 0, ox = 1f, oy = 19f, r = 9.8f, dmg = 16f, ang = 89f, bkb = 42f, kbg = 91f, fx = Fx.Slam } }),
			["DownSmash"] = (57, 0, new Hit[] { new Hit { f0 = 23, f1 = 30, id = 0, ox = -11f, oy = 4f, r = 8.8f, dmg = 15f, ang = 33f, bkb = 44f, kbg = 86f, fx = Fx.Slam }, new Hit { f0 = 23, f1 = 30, id = 0, ox = 11f, oy = 4f, r = 9.6f, dmg = 15f, ang = 33f, bkb = 44f, kbg = 86f, fx = Fx.Slam } }),
			["NeutralAir"] = (38, 9, new Hit[] { new Hit { f0 = 8, f1 = 15, id = 0, ox = 0f, oy = 9f, r = 11.8f, dmg = 9f, ang = 361f, bkb = 42f, kbg = 76f, fx = Fx.Kick }, new Hit { f0 = 16, f1 = 24, id = 0, ox = 0f, oy = 9f, r = 10.8f, dmg = 5.85f, ang = 361f, bkb = 38f, kbg = 64f, fx = Fx.Kick } }),
			["ForwardAir"] = (40, 13, new Hit[] { new Hit { f0 = 13, f1 = 20, id = 0, ox = 12f, oy = 8.092f, r = 7.6f, dmg = 11f, ang = 361f, bkb = 42f, kbg = 88f, fx = Fx.Punch } }),
			["BackAir"] = (38, 12, new Hit[] { new Hit { f0 = 12, f1 = 19, id = 0, ox = -12f, oy = 5f, r = 7.6f, dmg = 10f, ang = 361f, bkb = 42f, kbg = 92f, fx = Fx.Kick } }),
			["UpAir"] = (38, 11, new Hit[] { new Hit { f0 = 10, f1 = 17, id = 0, ox = 3f, oy = 18f, r = 8.4f, dmg = 9f, ang = 84f, bkb = 44f, kbg = 82f, fx = Fx.Kick } }),
			["DownAir"] = (44, 18, new Hit[] { new Hit { f0 = 16, f1 = 23, id = 0, ox = 0f, oy = 1f, r = 7.8f, dmg = 12f, ang = 270f, bkb = 32f, kbg = 82f, fx = Fx.Kick, meteor = true } })
		},
		moves = new FaunaMove[4]
		{
			new FaunaMove { id = "ct_KingOfTheMillions0", name = "RABBIT SWARM", style = "KING OF MILLIONS", slot = 0, kind = 'Q', end = 54, desc = "Summons a scurrying Millions rabbit forward.", range = 74f, shot = new Shot { f = 23, prop = "prop_millions_rabbit", mode = 'M', n = 1, gap = 6, ox = 13f, oy = 0f, vx = 2f, vy = 0f, grav = 0f, r = 6f, dmg = 7f, ang = 50f, bkb = 38f, kbg = 52f, life = 85, size = 8f, fx = Fx.Fang, max = 3, hop = true } },
			new FaunaMove { id = "ct_KingOfTheMillions1", name = "CATAPULT FLING", style = "KING OF MILLIONS", slot = 1, kind = 'Q', end = 61, desc = "Sets down a Catapult flinging rabbits far.", range = 62f, shot = new Shot { f = 19, prop = "prop_millions_rabbit", mode = 'B', n = 3, gap = 4, ox = 8f, oy = 16f, vx = 1.9f, vy = 2.1f, grav = 0.085f, r = 5f, dmg = 5f, ang = 60f, bkb = 38f, kbg = 46f, life = 100, size = 7f, fx = Fx.Fang, max = 6, spin = 14f, fan = -0.28f } },
			new FaunaMove { id = "ct_KingOfTheMillions2", name = "BURROW TUNNEL", style = "KING OF MILLIONS", slot = 2, kind = 'U', end = 54, desc = "Dives under the stage and erupts upward.", range = 13f, hits = new Hit[] { new Hit { f0 = 11, f1 = 33, id = 0, ox = 5f, oy = 12f, r = 9.2f, dmg = 10f, ang = 76f, bkb = 56f, kbg = 58f, fx = Fx.Slam } }, vel = new float[][] { new float[] { 11f, 30f, 0.6f, 3.5f, 2f } }, up = true, inv0 = 8, inv1 = 18 },
			new FaunaMove { id = "ct_KingOfTheMillions3", name = "PROLIFIC STOMP", style = "KING OF MILLIONS", slot = 3, kind = 'W', end = 62, desc = "Calls reinforcements slamming ground around him.", range = 20f, hits = new Hit[] { new Hit { f0 = 23, f1 = 37, id = 0, ox = 0f, oy = 8f, r = 16f, dmg = 12.6f, ang = 62f, bkb = 54f, kbg = 68f, fx = Fx.Fang } }, slam = 24, shot = new Shot { f = 23, prop = "prop_millions_rabbit", mode = 'M', n = 2, gap = 6, ox = 12f, oy = 0f, vx = 1.7f, vy = 0f, grav = 0f, r = 6f, dmg = 5f, ang = 60f, bkb = 36f, kbg = 40f, life = 40, size = 8f, fx = Fx.Fang, max = 3, hop = true, both = true } }
		}
	};
}
