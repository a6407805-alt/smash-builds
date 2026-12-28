using System;
using System.Collections.Generic;
using UnityEngine;

namespace SMASH;

// WILBUR: a heavy brawler who gets bigger as he eats. Ported from the Broken Characters Mod for Risk of Rain 2.
public static partial class Defs
{
	/// his place in the list of fighters
	public static int WilburNo => Array.FindIndex(All, (Def q) => q.id == "Wilbur");

	public const int Wb = 26;

	private static Def Wilbur()
	{
		Def def = new Def
		{
			id = "Wilbur",
			power = 0.84f,
			name = "WILBUR",
			series = "RoR2 Mods",
			tagline = "Eats you, spits you out, and comes back bigger",
			weight = Weight.Heavy,
			walk = 0.86f,
			run = 1.6f,
			dash = 1.8f,
			air = 1.06f,
			accel = 0.07f,
			grav = 0.095f,
			fall = 1.62f,
			fast = 2.6f,
			jump = 33f,
			hop = 16f,
			djump = 33f,
			girth = 1.42f,
			tall = 0.74f,
			color = C("F58BAB"),
			meter = "FEAST",
			meterCol = C("FF9CBC"),
			taunt = "TauntWiggle",
			throwRel = 12,
			grabRange = 14f
		};
		A(def, "Jab1", Kind.Ground, 0, P(5, 8, 12f, 8f, 5f, 2.6f, 361f, 24f, 20f, Fx.Punch));
		A(def, "Jab2", Kind.Ground, 0, P(5, 8, 12f, 8f, 5f, 2.6f, 361f, 24f, 20f, Fx.Punch));
		A(def, "Jab3", Kind.Ground, 0, P(9, 14, 13f, 8f, 6.8f, 5.4f, 361f, 56f, 76f, Fx.Fang));
		A(def, "ForwardTilt", Kind.Ground, 0, P(8, 13, 13f, 9f, 6.4f, 9.5f, 361f, 42f, 82f, Fx.Slam));
		A(def, "UpTilt", Kind.Ground, 0, P(7, 12, 6f, 17f, 7.6f, 7.5f, 90f, 48f, 66f, Fx.Punch));
		A(def, "DownTilt", Kind.Ground, 0, P(6, 9, 12f, 3f, 5.6f, 6f, 76f, 46f, 44f, Fx.Plop));
		A(def, "DashAttack", Kind.Ground, 0, P(8, 21, 7f, 6f, 8f, 10.5f, 56f, 64f, 64f, Fx.Slam));
		Lunge(def, "DashAttack", 2.1f, 6, 24);
		A(def, "ForwardSmash", Kind.Smash, 0, P(18, 23, 15f, 8f, 9f, 17.5f, 361f, 44f, 92f, Fx.Slam));
		A(def, "UpSmash", Kind.Smash, 0, P(16, 22, 2f, 19f, 10f, 15.5f, 89f, 42f, 91f, Fx.Plop));
		A(def, "DownSmash", Kind.Smash, 0, P(14, 19, 11f, 4f, 9f, 14.5f, 34f, 44f, 86f, Fx.Slam), P(14, 19, -11f, 4f, 9f, 14.5f, 34f, 44f, 86f, Fx.Slam));
		A(def, "NeutralAir", Kind.Air, 9, P(5, 12, 0f, 8f, 12.5f, 8.5f, 361f, 42f, 74f, Fx.Kick), P(13, 23, 0f, 8f, 11.5f, 5.5f, 361f, 38f, 64f, Fx.Kick));
		A(def, "ForwardAir", Kind.Air, 13, P(12, 17, 12f, 6f, 7.4f, 12f, 361f, 42f, 88f, Fx.Slam));
		A(def, "BackAir", Kind.Air, 12, P(9, 14, -13f, 8f, 7.4f, 13f, 361f, 42f, 92f, Fx.Kick));
		A(def, "UpAir", Kind.Air, 11, P(8, 13, 4f, 19f, 7.8f, 9.5f, 86f, 44f, 82f, Fx.Fang));
		A(def, "DownAir", Kind.Air, 18, M(P(18, 22, 0f, 0f, 8f, 13f, 270f, 32f, 82f, Fx.Plop)), P(23, 34, 0f, 0f, 7.4f, 9.5f, 60f, 44f, 70f, Fx.Plop));
		A(def, "Grab", Kind.Grab, 0, P(7, 11, 13f, 8f, 5.8f, 0f, 0f, 0f, 0f, Fx.Grab));
		def.moves["Throw"] = new Move
		{
			name = "Throw",
			clip = "Throw",
			kind = Kind.Throw,
			end = 32
		};
		A(def, "BurpCloud", Kind.Special, 0, P(18, 26, 17f, 9f, 9f, 8f, 45f, 48f, 60f, Fx.Gas));
		def.moves["BurpCloud"].end = 46;
		A(def, "GasRocket", Kind.Special, 0, P(9, 30, 1f, 14f, 8.5f, 7f, 78f, 54f, 56f, Fx.Gas));
		def.moves["GasRocket"].end = 46;
		A(def, "BurrowErupt", Kind.Special, 0, P(3, 11, 0f, 9f, 12.5f, 12f, 82f, 52f, 74f, Fx.Stone));
		def.moves["BurrowErupt"].end = 34;
		A(def, "BurrowDrop", Kind.Special, 0, P(16, 70, 0f, 0f, 7.4f, 9f, 60f, 44f, 66f, Fx.Plop));
		def.moves["BurrowDrop"].clip = "DownAir";
		def.moves["BurrowDrop"].end = 9999;
		(string, int)[] array = new (string, int)[4] { ("DevourPounce", 44), ("DevourBite", 48), ("BurrowIn", 18), ("Burrow", 9999) };
		foreach (var (key, end) in array)
		{
			A(def, key, Kind.Special, 0);
			def.moves[key].end = end;
		}
		return def;
	}
}

public partial class Fighter
{
	public const int FeastMax = 5;

	public int feast;

	public int slotT;

	public int slotR;

	public bool Piggy => def.id == "Wilbur";

	/// how much bigger he has eaten himself
	public float Fat => Piggy ? (1f + 0.06f * feast) : 1f;

	public bool SuperPig
	{
		get
		{
			if (Piggy && st == St.Crash)
			{
				return animName != "SuperStart" || ct >= 28f;
			}
			return false;
		}
	}

	public bool PigBeam => SuperPig && animName == "SuperBeam";

	public Vector2 PigMouth => new Vector2(x + (float)face * 14f * Fat, y + 14f * Fat);

	public float PigReach => Mathf.Min(96f, (float)(beamT % 96 - 30) * 9f);

	public bool Dug => Piggy && st == St.Attack && move != null && move.name == "Burrow";

	/// out of sight while he digs: also keeps him from hanging out under thin platforms
	private Vector3? PigShape
	{
		get
		{
			if (!Piggy)
			{
				return null;
			}
			float num = Fat;
			if (st == St.Attack && move != null)
			{
				if (move.name == "Burrow")
				{
					num = 0.02f;
				}
				else if (move.name == "BurrowIn")
				{
					num *= Mathf.Lerp(1f, 0.02f, Mathf.Clamp01((ct - 11f) / 6f));
				}
				else if (move.name == "BurrowErupt")
				{
					num *= Mathf.Lerp(0.3f, 1f, Mathf.Clamp01(ct / 3f));
				}
			}
			return Vector3.one * num;
		}
	}

	private string PigSpecial(bool up, bool dn, bool side)
	{
		if (up)
		{
			return "GasRocket";
		}
		if (dn)
		{
			return Grounded ? "BurrowIn" : "BurrowDrop";
		}
		if (side)
		{
			if (rideUsed && !Grounded)
			{
				return null;
			}
			return "DevourPounce";
		}
		return "BurpCloud";
	}

	private void SpecialPig()
	{
		Move move = this.move;
		bool grounded = Grounded;
		int num = (int)ct;
		switch (move.name)
		{
		case "BurpCloud":
			Hang(grounded, 0.7f);
			if (num >= 18 && loops == 0)
			{
				loops = 1;
				w.E("wbburp", x + (float)(face * 16) * Fat, y + 9f * Fat, face, 0f, id);
				w.PigGas(this);
			}
			break;
		case "DevourPounce":
			if (t == 1)
			{
				loops = 0;
				if (!grounded)
				{
					rideUsed = true;
				}
			}
			if (ct < 12f)
			{
				Hang(grounded, 0.3f);
			}
			else if (ct <= 25f)
			{
				if (loops == 0)
				{
					loops = 1;
					plat = -1;
					y += 0.3f;
					vy = 0.95f;
					w.E("wbpounce", x, y, 0f, 0f, id);
				}
				vx = (float)face * 2.25f;
				vy = Mathf.Max(vy - 0.09f, -0.9f);
				Gobble();
				if (this.move != move)
				{
					return;
				}
			}
			else if (grounded)
			{
				Fric();
			}
			else
			{
				Drift(0.6f);
			}
			break;
		case "DevourBite":
			if (grounded)
			{
				Fric();
			}
			else
			{
				vx *= 0.9f;
				vy = Mathf.Max(vy - 0.03f, -0.3f);
			}
			if (holding >= 0 && (num == 5 || num == 14 || num == 23) && num != lastF)
			{
				Fighter fighter = w.f[holding];
				float num2 = 3f * def.power * (1f + 0.03f * (float)feast);
				fighter.pct += num2;
				fighter.t = 0;
				OnDealLite(fighter, num2);
				w.E("wbbite", fighter.x, fighter.y + 8f, num, 0f, id, fighter.id);
			}
			if (ct >= 31f && holding >= 0)
			{
				Fighter fighter2 = w.f[holding];
				holding = -1;
				fighter2.holder = -1;
				fighter2.grabImmune = 60;
				fighter2.plat = -1;
				fighter2.x = x + (float)(face * 15) * Fat;
				fighter2.y = Mathf.Max(fighter2.y, y + 3f);
				w.Strike(this, fighter2, new Hit
				{
					dmg = 2f,
					ang = 44f,
					bkb = 62f,
					kbg = 62f,
					fx = Fx.Water,
					id = 85
				}, face, fighter2.x, fighter2.y + 7f, 1f, Kind.Special, proj: false);
				feast = Mathf.Min(FeastMax, feast + 1);
				meter = feast * 20;
				w.E("wbfeast", x, y + 16f * Fat, feast, 0f, id);
			}
			break;
		case "GasRocket":
			if (ct < 9f)
			{
				vx *= 0.8f;
				vy = (grounded ? 0f : Mathf.Max(vy * 0.6f, -0.3f));
				if (t == 1)
				{
					upUsed = true;
				}
				lastF = num;
				return;
			}
			plat = -1;
			if (ct <= 32f)
			{
				float num3 = (ct - 9f) / 23f;
				vy = 3.5f * (1f - num3) + 0.35f;
				vx = Mathf.MoveTowards(vx, pad.x * 0.95f, 0.1f);
				if (num != lastF && num % 2 == 0)
				{
					w.E("wbtoot", x, y, num, 0f, id);
				}
			}
			else
			{
				Drift(0.8f);
			}
			lastF = num;
			if (ct >= (float)move.end)
			{
				End(helpless: true);
			}
			return;
		case "BurrowDrop":
			if (grounded && t > 3)
			{
				vx = (vy = 0f);
				w.E("quakelet", x, y, 0f, 0f, id);
				Attack("BurrowIn");
				return;
			}
			if (ct < 16f)
			{
				vx *= 0.88f;
				vy = ((ct < 10f) ? 0.35f : 0f);
			}
			else
			{
				vy = -3f;
				vx = Mathf.MoveTowards(vx, pad.x * 0.4f, 0.05f);
				if (ct >= 33f)
				{
					ct = 32f;
				}
			}
			if (t >= 80)
			{
				Set(St.Helpless, "Fall", 1f, lp: true);
			}
			return;
		case "BurrowIn":
			vx *= 0.8f;
			if (!grounded)
			{
				End(helpless: false);
				return;
			}
			if (num != lastF && num >= 5 && num % 2 == 0)
			{
				w.E("wbdirt", x + (float)(face * 5), y, 0f, 0f, id);
			}
			if (ct >= 17f)
			{
				Attack("Burrow");
				loop = true;
				lastF = -1;
				return;
			}
			lastF = num;
			return;
		case "Burrow":
		{
			invuln = 3;
			if (Mathf.Abs(pad.x) > 0.4f)
			{
				face = ((pad.x > 0f) ? 1 : (-1));
			}
			float num4 = ((Mathf.Abs(pad.x) > 0.25f) ? (pad.x * 1.75f) : 0f);
			vx = Mathf.MoveTowards(vx, num4, 0.22f);
			if (t % 3 == 0)
			{
				w.E("wbdirt", x, y, 1f, 0f, id);
			}
			if (!grounded || t >= 90 || (t >= 12 && !pad.special))
			{
				invuln = 0;
				vx = 0f;
				w.E("wberupt", x, y, 0f, 0f, id);
				Attack("BurrowErupt");
				if (!grounded)
				{
					vy = 2.2f;
				}
			}
			return;
		}
		case "BurrowErupt":
			Hang(grounded, 0.5f);
			break;
		default:
			Hang(grounded, 0.6f);
			break;
		}
		lastF = num;
		if (this.move == move && ct >= (float)move.end)
		{
			End(helpless: false);
		}
	}

	private void Gobble()
	{
		foreach (Fighter item in w.f)
		{
			if (item == this || Ally(item) || item.dead || item.Untouchable || item.Captive || item.Planted || item.grabImmune > 0 || item.st == St.Ledge || item.st == St.Broken || item.st == St.Respawn || item.st == St.Tango || item.st == St.Finisher || (item.st == St.Hitstun && item.hitlag > 0))
			{
				continue;
			}
			float num = (item.x - x) * (float)face;
			float num2 = item.y - y;
			if (num < -4f || num > 16f * Fat + 3f * item.def.girth || num2 > 15f * Fat || num2 + item.Height < 2f)
			{
				continue;
			}
			if (item.Boss)
			{
				if (done.Add(9000 + item.id))
				{
					w.E("toobig", item.x, item.y + 30f, 0f, 0f, item.id, id);
				}
				continue;
			}
			if (item.Shielding)
			{
				item.ShieldHit(null, new Hit
				{
					dmg = 9f,
					fx = Fx.Fang
				}, face, 9f, proj: false, Kind.Special);
				vx = (float)(-face) * 0.9f;
				ct = 27f;
				return;
			}
			Take(item);
			Attack("DevourBite");
			lastF = -1;
			w.E("gotyou", item.x, item.y + 9f, 0f, 0f, item.id, id);
			return;
		}
	}

	/// whoever he is holding sits in his mouth
	private void PinPig(Fighter v)
	{
		float num = face * 15;
		float num2 = 1.5f;
		if (st == St.Attack && move != null)
		{
			float num3 = Mathf.Clamp01(ct / Mathf.Max(1f, (float)move.land));
			switch (move.name)
			{
			case "ThrowD":
				num = (float)face * Mathf.Lerp(15f, 4f, num3);
				num2 = 0.2f;
				break;
			case "ThrowU":
				num = (float)face * Mathf.Lerp(15f, 9f, num3);
				num2 = 1.5f + 9f * num3;
				break;
			case "ThrowB":
				num2 = 1.5f + 8f * Mathf.Sin(num3 * (float)Math.PI);
				break;
			case "DevourBite":
				num2 = 2.5f + 1.2f * Dm.Sin(ct * 1.4f);
				break;
			}
		}
		v.x = Mathf.Lerp(v.x, x + num * Fat, 0.55f);
		v.y = Mathf.Lerp(v.y, y + num2, 0.55f);
		v.face = -face;
	}

	/// SUPER PIGGY: takeoff blast, five seconds of flying with a rainbow in his mouth, then a Ham Slam
	private void CrashPig(int f)
	{
		if (animName == "SuperStart")
		{
			vx = (vy = 0f);
			if (f >= 32 && lastF < 32)
			{
				w.E("wbsuper", x, y + 9f, 0f, 0f, id);
				PigBlast(25f, 10f, 70f, 52f, 58f);
			}
			if (f >= 34)
			{
				plat = -1;
				vy = 0.32f;
			}
			lastF = f;
			if (ct >= (float)(clip.frames - 1))
			{
				Play("SuperFly", 1f, lp: true);
				beamT = 0;
				lastF = -1;
			}
			return;
		}
		if (animName == "HamSlam")
		{
			if (Grounded)
			{
				vx = (vy = 0f);
				if (lastF < 100)
				{
					lastF = 100;
					ct = 16f;
					w.E("wbslam", x, y, 0f, 0f, id);
					PigBlast(30f, 19f, 42f, 56f, 86f);
				}
			}
			else
			{
				vx = 0f;
				vy = ((ct < 10f) ? 0.9f : (-4.6f));
				if (ct >= 14f)
				{
					ct = 13f;
				}
				if (y < -8f)
				{
					CrashEnd();
					return;
				}
			}
			if (ct >= (float)(clip.frames - 2))
			{
				CrashEnd();
			}
			return;
		}
		beamT++;
		plat = -1;
		dropThru = 3;
		int num = beamT % 96;
		bool flag = num >= 30 && num < 86 && beamT < 288;
		if (flag != (animName == "SuperBeam"))
		{
			Play(flag ? "SuperBeam" : "SuperFly", 1f, lp: true);
			w.E(flag ? "wbbeam" : "wbbeamend", x, y + 10f, 0f, 0f, id);
		}
		if (!flag && Mathf.Abs(pad.x) > 0.4f)
		{
			face = ((pad.x > 0f) ? 1 : (-1));
		}
		vx = Mathf.MoveTowards(vx, pad.x * (flag ? 0.7f : 1.9f), 0.12f);
		vy = Mathf.MoveTowards(vy, pad.y * (flag ? 0.8f : 1.6f), 0.12f);
		float num2 = (w.Walled ? (w.Wall - 12f) : (w.W + ((beamT > 230) ? (-12f) : 24f)));
		if (Mathf.Abs(x) > num2)
		{
			x = Mathf.MoveTowards(x, Mathf.Sign(x) * num2, 2.2f);
			vx = 0f;
		}
		if (y < 2f)
		{
			y = 2f;
			vy = Mathf.Max(vy, 0f);
		}
		if (y > 80f)
		{
			vy = Mathf.Min(vy, 0f);
		}
		if (flag && num % 6 == 0)
		{
			Vector2 pigMouth = PigMouth;
			foreach (Fighter item in w.f)
			{
				if (!Prey(item))
				{
					continue;
				}
				float num3 = (item.x - pigMouth.x) * (float)face;
				if (num3 < -5f || num3 > PigReach + 3f || Mathf.Abs(item.y + item.Height * 0.5f - pigMouth.y) > 6.5f * Fat + item.Height * 0.5f)
				{
					continue;
				}
				if (item.Shielding)
				{
					item.ShieldHit(null, new Hit
					{
						dmg = 3f,
						fx = Fx.Volt
					}, face, 3f, proj: true, Kind.Special);
				}
				else
				{
					w.Strike(this, item, new Hit
					{
						dmg = 1.3f,
						ang = 30f,
						bkb = 22f,
						kbg = 6f,
						fx = Fx.Volt,
						id = 99,
						lag = 0.2f
					}, face, item.x, item.y + 8f, 1f, Kind.Special, proj: true);
				}
			}
		}
		if (beamT >= 300)
		{
			Play("HamSlam");
			lastF = -1;
			dropThru = 0;
			w.E("wbham", x, y + 9f, 0f, 0f, id);
		}
	}

	private void PigBlast(float r, float dmg, float ang, float bkb, float kbg)
	{
		foreach (Fighter item in w.f)
		{
			if (!Prey(item))
			{
				continue;
			}
			float num = item.x - x;
			float num2 = item.y + item.Height * 0.5f - (y + 8f);
			if (num * num + num2 * num2 > (r + 3f * item.def.girth) * (r + 3f * item.def.girth))
			{
				continue;
			}
			Hit hit = new Hit
			{
				dmg = dmg,
				ang = ang,
				bkb = bkb,
				kbg = kbg,
				fx = Fx.Blast,
				id = 99
			};
			float dir = ((num >= 0f) ? 1 : (-1));
			if (item.Shielding)
			{
				item.ShieldHit(null, hit, dir, dmg, proj: true, Kind.Special);
			}
			else
			{
				w.Strike(this, item, hit, dir, item.x, item.y + 8f, 1f, Kind.Special, proj: true);
			}
		}
	}

	/// every KO he scores spins the Piggy Bank
	public void PigBank(int salt)
	{
		if (Piggy && !dead)
		{
			int num = (w.tick * 7919 + id * 131 + salt * 31 + (int)(pct * 10f)) % 100;
			slotR = ((num >= 55) ? ((num < 90) ? 1 : 2) : 0);
			slotT = 78;
			w.E("wbslot", x, y + 20f, 0f, 0f, id);
		}
	}

	private void PigTick()
	{
		if (!Piggy)
		{
			return;
		}
		meter = feast * 20;
		if (slotT > 0 && --slotT == 0 && !dead)
		{
			if (slotR > 0)
			{
				pct = Mathf.Max(0f, pct - (float)((slotR == 2) ? 25 : 10));
			}
			if (slotR == 2)
			{
				feast = FeastMax;
			}
			w.E("wbprize", x, y + 20f, slotR, 0f, id);
		}
	}
}

public partial class World
{
	private static readonly Hit GasHit = new Hit
	{
		dmg = 1.6f,
		ang = 80f,
		bkb = 6f,
		kbg = 0f,
		fx = Fx.Gas,
		lag = 0.2f
	};

	/// one cloud at a time: a new burp clears the old one
	public void PigGas(Fighter o)
	{
		foreach (Proj item in proj)
		{
			if (item.k == "piggas" && item.by == o.id)
			{
				item.dead = true;
			}
		}
		proj.Add(new Proj
		{
			k = "piggas",
			by = o.id,
			x = o.x + (float)(o.face * 18) * o.Fat,
			y = o.y + 9f * o.Fat,
			vx = (float)o.face * 1.05f,
			r = 8f * o.Fat,
			life = 150,
			face = o.face,
			hit = GasHit
		});
	}

	private void StepPig(Proj p, Fighter o)
	{
		p.vx *= ((p.age < 40) ? 0.985f : 0.92f);
		p.x += p.vx;
		p.y += 0.05f * Dm.Sin((float)p.age * 0.08f);
		if (Walled && Mathf.Abs(p.x) > Wall - 4f)
		{
			p.x = Mathf.Sign(p.x) * (Wall - 4f);
		}
		if (p.age > p.life)
		{
			p.dead = true;
			return;
		}
		if (p.age % 18 != 9)
		{
			return;
		}
		foreach (Fighter item in f)
		{
			if (!item.dead && Foes(o, item) && !item.Untouchable && !item.Captive && !item.Shielding && Mathf.Abs(item.x - p.x) < p.r + 2.4f * item.def.girth && Mathf.Abs(item.y + item.Height * 0.5f - p.y) < p.r + item.Height * 0.5f)
			{
				float num = GasHit.dmg * o.def.power;
				item.pct += num;
				item.lastBy = o.id;
				item.lastByTick = tick;
				o.dealt += num;
				E("wbgas", item.x, item.y + 9f, num, 0f, item.id, o.id);
			}
		}
	}
}

public partial class Cpu
{
	private bool ExtraPig(Fighter T, float dx, float dy, float ax, int dir)
	{
		if (me.Grounded && me.CanRide && T.grabImmune == 0 && !T.Boss && ax > 13f && ax < 36f && Mathf.Abs(dy) < 11f && Chance((T.Shielding ? 0.05f : 0.1f) + 0.12f * L))
		{
			pad.special = true;
			pad.x = dir;
			return true;
		}
		if (me.Grounded && ax < 44f && dy > -4f && dy < 18f && Mathf.Abs(me.x) < w.W - 16f && Chance((T.st == St.Attack || T.Shielding) ? 0.09f : 0.025f))
		{
			pad.special = true;
			pad.y = -1f;
			pad.x = 0f;
			return true;
		}
		if (ax > 20f && ax < 70f && Mathf.Abs(dy) < 14f && Chance(0.05f) && !w.proj.Exists((Proj q) => q.k == "piggas" && q.by == me.id && !q.dead))
		{
			pad.special = true;
			pad.x = ((me.face == dir) ? 0f : ((float)dir * 0.3f));
			return true;
		}
		return false;
	}

	private void Digger(Fighter T)
	{
		if (me.move.name == "Burrow" && T != null)
		{
			float num = T.x + T.vx * 6f - me.x;
			bool flag = Mathf.Abs(me.x) > w.W - 8f && me.plat == 0;
			pad.special = me.t < 13 || (Mathf.Abs(num) > 5f && me.t < 80);
			pad.x = ((Mathf.Abs(num) > 3f) ? Mathf.Sign(num) : 0f);
			if (flag && pad.x * me.x > 0f)
			{
				pad.x = 0f;
				pad.special = false;
			}
		}
	}

	private Pad PigFly()
	{
		Fighter fighter = null;
		float num = 1E+09f;
		foreach (Fighter item in w.f)
		{
			if (!item.dead && item.team != me.team && item.st != St.Respawn && Mathf.Abs(item.x - me.x) < num)
			{
				num = Mathf.Abs(item.x - me.x);
				fighter = item;
			}
		}
		if (fighter == null)
		{
			return pad;
		}
		int num2 = ((fighter.x > me.x) ? 1 : (-1));
		float num3 = fighter.y + fighter.Height * 0.5f - 14f - me.y;
		pad.y = Mathf.Clamp(num3 * 0.12f, -1f, 1f);
		if (me.beamT > 262)
		{
			pad.x = Mathf.Clamp((fighter.x - me.x) * 0.12f, -1f, 1f);
			pad.y = 0.6f;
		}
		else
		{
			pad.x = ((num < 22f) ? (0f - 0.3f * (float)num2) : ((num > 46f) ? num2 : (0.42f * (float)num2)));
			if (!me.PigBeam && me.face != num2)
			{
				pad.x = num2;
			}
		}
		return pad;
	}
}

public partial class GameView
{
	private static readonly Color PigP = new Color(1f, 0.55f, 0.7f, 1f);

	private static readonly Color GasA = new Color(0.62f, 0.8f, 0.2f, 1f);

	private static readonly Color GasB = new Color(0.4f, 0.6f, 0.14f, 1f);

	private static readonly Color MudA = new Color(0.36f, 0.2f, 0.11f, 1f);

	private static readonly Color MudB = new Color(0.55f, 0.34f, 0.18f, 1f);

	private static readonly Color PigG = new Color(1f, 0.82f, 0.25f, 1f);

	private bool PigEvent(Ev e)
	{
		if (!e.k.StartsWith("wb"))
		{
			return false;
		}
		Vector2 v = S(e.x, e.y);
		Fighter q = w.f[e.who];
		switch (e.k)
		{
		case "wbburp":
			for (int i = 0; i < 3; i++)
			{
				Add(1, v + new Vector2(e.p * 0.3f * (float)i, 0f), new Vector2(e.p * 5f, 0f), 0.25f + 0.25f * (float)i, 9f, 0.35f, GasA);
			}
			for (int j = 0; j < 12; j++)
			{
				Add(2, v, new Vector2(e.p * R(3f, 15f), R(-4f, 5f)), R(0.35f, 0.7f), 0.8f, R(0.3f, 0.6f), (j % 2 == 0) ? GasA : GasB);
			}
			sfx.Play((w.tick % 2 == 0) ? "wb_burp_1" : "wb_burp_2", 1f, R(0.94f, 1.06f));
			sfx.Play("wb_gas_1", 0.5f);
			shake = Mathf.Max(shake, 0.18f);
			break;
		case "wbgas":
			Add(2, v + new Vector2(R(-0.5f, 0.5f), 0f), new Vector2(0f, 2f), 0.3f, 0.6f, 0.35f, GasA);
			fv[e.who].Flash(GasA, 0.5f);
			break;
		case "wbpounce":
			sfx.Play("wb_slurp_1", 0.9f);
			sfx.Play("wb_oink_3", 0.5f);
			for (int k = 0; k < 6; k++)
			{
				Add(2, v, new Vector2(R(-4f, 4f), R(0.5f, 2.5f)), 0.35f, 0.8f, 0.4f, Smoke);
			}
			break;
		case "wbbite":
			sfx.Play("wb_chomp_" + (1 + (int)e.p % 3), 1f);
			Burst(v, 6, 10f, 0.14f, PigP, 3);
			Add(3, v, default, 0.6f, 5f, 0.14f, Color.white);
			fv[e.by].Flash(Color.white, 0.9f);
			shake = Mathf.Max(shake, 0.12f);
			break;
		case "wbfeast":
			sfx.Play("wb_gulp_1", 1f);
			sfx.Play("wb_puke_2", 0.6f);
			Text((e.p >= 5f) ? "FULL FEAST!" : ("FEAST x" + (int)e.p), v + Vector2.up * 0.5f, 0.85f + 0.06f * e.p, PigP);
			fv[e.who].Flash(PigP, 0.8f);
			break;
		case "wbtoot":
			for (int l = 0; l < 3; l++)
			{
				Add(2, v + new Vector2(R(-0.6f, 0.6f), R(-0.1f, 0.4f)), new Vector2(R(-2f, 2f), R(-7f, -2f)), R(0.4f, 0.75f), 0.9f, R(0.4f, 0.7f), (l % 2 == 0) ? GasA : GasB);
			}
			if ((int)e.p <= 11)
			{
				sfx.Play("wb_gas_1", 1f, 1.1f);
				sfx.Play("wb_squeal_2", 0.6f);
			}
			break;
		case "wbdirt":
			for (int m = 0; m < 3; m++)
			{
				Add(0, v + new Vector2(R(-0.8f, 0.8f), 0.05f), new Vector2(R(-3f, 3f), R(3f, 8f)), R(0.1f, 0.2f), 0f, R(0.25f, 0.45f), (m % 2 == 0) ? MudA : MudB);
			}
			if (w.tick % 24 == 0 || e.p < 0.5f)
			{
				sfx.Play("wb_dig_1", 0.45f, 1.2f);
			}
			break;
		case "wberupt":
			for (int n = 0; n < 26; n++)
			{
				Add(0, v + new Vector2(R(-1.2f, 1.2f), 0.1f), new Vector2(R(-8f, 8f), R(6f, 20f)), R(0.14f, 0.34f), 0f, R(0.4f, 0.8f), (n % 2 == 0) ? MudA : MudB);
			}
			Add(1, v, default, 0.4f, 12f, 0.3f, MudB);
			sfx.Play("wb_erupt_1", 1f);
			sfx.Play("wb_oinkoink_1", 0.7f);
			shake = Mathf.Max(shake, 0.35f);
			break;
		case "wbsuper":
			for (int num = 0; num < 3; num++)
			{
				Add(1, v, default, 0.5f + 0.5f * (float)num, 18f, 0.45f, (num == 1) ? Color.white : PigG);
			}
			Burst(v, 26, 18f, 0.18f, PigG, 3);
			sfx.Play("wb_prize_1", 0.8f);
			sfx.Play("wb_erupt_1", 0.8f);
			shake = 0.5f;
			break;
		case "wbbeam":
			sfx.Play("wb_rainbow_1", 1f);
			sfx.Say(e.who, "WB_atk5", 5, 0.8f);
			break;
		case "wbham":
			sfx.Play("wb_oinkoink_3", 1f);
			Text("HAM SLAM!", v + Vector2.up * 1.8f, 1.1f, PigG);
			break;
		case "wbslam":
			for (int num2 = 0; num2 < 3; num2++)
			{
				Add(1, v + Vector2.up * 0.3f, default, 0.6f + 0.6f * (float)num2, 22f, 0.5f, (num2 == 1) ? Color.white : PigG);
			}
			for (int num3 = 0; num3 < 24; num3++)
			{
				Add(2, v, new Vector2(R(-16f, 16f), R(0.5f, 6f)), R(0.4f, 0.9f), 0.9f, R(0.4f, 0.8f), Smoke);
			}
			sfx.Play("wb_stomp_1", 1f);
			sfx.Play("wb_quake_1", 0.8f);
			shake = 0.8f;
			punch = 1f;
			break;
		case "wbslot":
			sfx.Play("wb_slot_spin", 0.9f);
			break;
		case "wbprize":
		{
			string text = ((e.p < 0.5f) ? "NO PRIZE" : ((e.p < 1.5f) ? "HEAL 10%" : "JACKPOT!!"));
			Text(text, v + Vector2.up * 1.2f, (e.p > 1.5f) ? 1.3f : 0.85f, (e.p < 0.5f) ? Color.white : PigG);
			sfx.Play((e.p < 0.5f) ? "wb_slot_bad" : ((e.p < 1.5f) ? "wb_slot_good" : "wb_slot_jackpot"), 0.9f);
			if (e.p > 0.5f)
			{
				fv[e.who].Flash(PigG, 1f);
				Burst(v, (e.p > 1.5f) ? 30 : 12, 12f, 0.16f, PigG, 3);
			}
			break;
		}
		}
		return true;
	}

	private void ExtrasPig(Fighter q)
	{
		if (!q.Piggy || q.dead)
		{
			return;
		}
		Vector2 vector = S(q.x, q.y);
		if (q.slotT > 0)
		{
			Vector2 vector2 = vector + new Vector2(0f, q.Height / 9f + 1.15f);
			ink.Quad(vector2 + new Vector2(-1.05f, -0.4f), vector2 + new Vector2(-1.05f, 0.4f), vector2 + new Vector2(1.05f, 0.4f), vector2 + new Vector2(1.05f, -0.4f), Ink2D.Dark);
			for (int i = 0; i < 3; i++)
			{
				Vector2 vector3 = vector2 + new Vector2((float)(i - 1) * 0.66f, 0f);
				ink.Quad(vector3 + new Vector2(-0.29f, -0.3f), vector3 + new Vector2(-0.29f, 0.3f), vector3 + new Vector2(0.29f, 0.3f), vector3 + new Vector2(0.29f, -0.3f), new Color(1f, 0.96f, 0.86f, 1f));
				bool flag = q.slotT < 48 - i * 16;
				int num = (flag ? ((q.slotR == 2) ? 0 : ((q.slotR == 1) ? 1 : i)) : ((q.slotT / 3 + i) % 3));
				switch (num)
				{
				case 0:
					ink.Disc(vector3, 0.2f, PigP, 18);
					ink.Disc(vector3 + new Vector2(0f, -0.03f), 0.1f, new Color(0.9f, 0.32f, 0.5f, 1f), 14);
					break;
				case 1:
					ink.Disc(vector3, 0.2f, PigG, 18);
					ink.Disc(vector3, 0.12f, new Color(0.9f, 0.58f, 0.1f, 1f), 14);
					break;
				default:
					ink.Star(vector3, 0.22f, 0.09f, 5, 0f, new Color(0.4f, 0.45f, 0.6f, 1f));
					break;
				}
			}
		}
		if (!q.SuperPig)
		{
			return;
		}
		if (w.tick % 2 == 0)
		{
			Add(0, vector + new Vector2(R(-1.3f, 1.3f), R(0.2f, 1.9f)), new Vector2(0f - q.vx, R(0.5f, 2f)), 0.07f, 0f, 0.5f, PigG);
		}
		if (!q.PigBeam)
		{
			return;
		}
		sfx.Loop("c_beam_loop");
		Vector2 vector4 = S(q.PigMouth);
		float fd = q.face;
		float num2 = Mathf.Max(0.5f, q.PigReach / 9f);
		float num3 = 0.2f * q.Fat;
		for (int j = 0; j < 6; j++)
		{
			Color color = Rainbow((float)j / 6f);
			for (int k = 0; k < 14; k++)
			{
				float num4 = num2 * (float)k / 14f;
				float num5 = num2 * (float)(k + 1) / 14f;
				float num6 = Y(num4, j);
				float num7 = Y(num5, j);
				ink.Quad(vector4 + new Vector2(fd * num4, num6), vector4 + new Vector2(fd * num4, num6 + num3 * W(num4)), vector4 + new Vector2(fd * num5, num7 + num3 * W(num5)), vector4 + new Vector2(fd * num5, num7), color);
			}
		}
		add.Disc(vector4, 0.55f + 0.08f * Mathf.Sin(clock * 34f), new Color(1f, 1f, 0.9f, 0.8f), 24);
		Vector2 vector5 = vector4 + new Vector2(fd * num2, 0f);
		add.Disc(vector5, 0.8f + 0.1f * Mathf.Sin(clock * 41f), new Color(1f, 1f, 1f, 0.55f), 24);
		if (w.tick % 2 == 0)
		{
			Add(3, vector4 + new Vector2(fd * R(0.5f, num2), R(-0.6f, 0.6f)), new Vector2(fd * 8f, 0f), 0.14f, 0f, 0.3f, Color.white);
		}
		shake = Mathf.Max(shake, 0.1f);
		float W(float z)
		{
			return Mathf.Min(1f, 0.35f + z * 0.5f);
		}
		float Y(float z, int j2)
		{
			return ((float)(3 - j2) - 1f) * num3 * W(z) + 0.07f * Mathf.Sin(z * 1.7f - clock * 26f);
		}
	}

	private void DrawPig()
	{
		foreach (Proj item in w.proj)
		{
			if (item.k == "piggas" && !item.dead)
			{
				Vector2 vector = S(item.x, item.y);
				float num = Mathf.Min(1f, (float)item.age / 12f) * Mathf.Min(1f, (float)(item.life - item.age) / 24f);
				for (int i = 0; i < 9; i++)
				{
					float f = (float)i * 2.4f + clock * ((i % 2 == 0) ? 0.7f : (-0.5f));
					Vector2 o = vector + new Vector2(Mathf.Cos(f), 0.8f * Mathf.Sin(f * 1.3f)) * (item.r / 9f) * (0.25f + 0.09f * (float)(i % 5));
					Color k = ((i % 2 == 0) ? GasA : GasB);
					ink.Puff(o, item.r / 9f * (0.36f + 0.05f * (float)(i % 4)), k, 0.5f * num, i * 3);
				}
				if (w.tick % 7 == 0)
				{
					Add(0, vector + new Vector2(R(-0.8f, 0.8f), R(-0.5f, 0.6f)), new Vector2(0f, 1.2f), 0.07f, 0f, 0.5f, GasA);
				}
			}
		}
	}

	private void CrashesPig(Fighter s, Vector2 me)
	{
		if (w.freeze <= 0)
		{
			return;
		}
		float num = Mathf.Clamp01(s.ct / 16f);
		back.Clear();
		back.z = 0f;
		back.Quad(new Vector2(-60f, -40f), new Vector2(-60f, 40f), new Vector2(60f, 40f), new Vector2(60f, -40f), new Color(0.98f, 0.5f, 0.68f, 1f));
		for (int i = 0; i < 24; i++)
		{
			float f = (float)i * (float)Math.PI * 2f / 24f + clock * 0.5f;
			Vector2 vector = new Vector2(Mathf.Cos(f), Mathf.Sin(f));
			Vector2 vector2 = new Vector2(0f - vector.y, vector.x);
			back.Tri(vector * 1.5f, vector * 46f + vector2 * 3f, vector * 46f - vector2 * 3f, (i % 2 == 0) ? new Color(1f, 0.82f, 0.3f, 1f) : new Color(1f, 0.66f, 0.8f, 1f));
		}
		for (int j = 0; j < 6; j++)
		{
			back.Ring(Vector2.zero, (4.6f + (float)j * 0.62f) * num, 0.62f, Rainbow((float)j / 6f), 52);
		}
		back.Disc(Vector2.zero, 4.4f * num, new Color(1f, 0.95f, 0.8f, 1f), 48);
		back.Upload();
		Graphics.DrawMesh(back.mesh, Matrix4x4.Translate(new Vector3(me.x, me.y + 0.8f, 14f)), fx, 0);
	}
}

/// his 8 skins
public static partial class Skins
{
	private static readonly Skin[] Pen = new Skin[8]
	{
		new Skin
		{
			name = "ORIGINAL"
		},
		new Skin
		{
			name = "CHOCOLATE TRUFFLE",
			ramp = 1f,
			keep = 0f,
			dark = C(0.05f, 0.02f, 0.01f),
			mid = C(0.16f, 0.07f, 0.04f),
			lite = C(0.42f, 0.22f, 0.14f)
		},
		new Skin
		{
			name = "PIGGY BANK",
			ramp = 1f,
			keep = 0f,
			dark = C(0.45f, 0.2f, 0.02f),
			mid = C(0.95f, 0.52f, 0.04f),
			lite = C(1f, 0.78f, 0.16f)
		},
		new Skin
		{
			name = "MUDBATH",
			ramp = 1f,
			keep = 0f,
			dark = C(0.1f, 0.05f, 0.025f),
			mid = C(0.3f, 0.15f, 0.08f),
			lite = C(0.78f, 0.42f, 0.4f)
		},
		new Skin
		{
			name = "BLUEBERRY PIE",
			ramp = 1f,
			keep = 0f,
			dark = C(0.03f, 0.03f, 0.2f),
			mid = C(0.1f, 0.13f, 0.55f),
			lite = C(0.32f, 0.4f, 0.95f)
		},
		new Skin
		{
			name = "SOUR GAS",
			ramp = 1f,
			keep = 0f,
			dark = C(0.05f, 0.14f, 0.02f),
			mid = C(0.2f, 0.45f, 0.05f),
			lite = C(0.55f, 0.85f, 0.2f)
		},
		new Skin
		{
			name = "BLACK TIE",
			ramp = 1f,
			keep = 0f,
			dark = C(0.004f, 0.004f, 0.008f),
			mid = C(0.025f, 0.025f, 0.035f),
			lite = C(0.07f, 0.07f, 0.09f)
		},
		new Skin
		{
			name = "GHOST PEPPER",
			ramp = 1f,
			keep = 0f,
			dark = C(0.2f, 0.01f, 0.01f),
			mid = C(0.6f, 0.03f, 0.02f),
			lite = C(1f, 0.16f, 0.06f)
		}
	};
}

/// the sounds of his moves
public static partial class Bank
{
	private static void WilburSounds()
	{
		string voice = "WB_atk1,WB_atk2,WB_atk3,WB_atk4";
		A("Wilbur." + "Jab1", null, "wb_whoosh_1:.4", voice, 0.35f);
		A("Wilbur." + "Jab2", null, "wb_whoosh_1:.4:1.1", voice, 0.35f);
		A("Wilbur." + "Jab3", null, "wb_chomp_1:.7", voice, 0.4f);
		A("Wilbur." + "ForwardTilt", null, "wb_whoosh_1:.6:.9", voice, 0.5f);
		A("Wilbur." + "UpTilt", null, "wb_whoosh_2:.5:1.1", voice, 0.5f);
		A("Wilbur." + "DownTilt", null, "wb_whoosh_1:.5:1.2", voice, 0.4f);
		A("Wilbur." + "DashAttack", null, "wb_whoosh_2:.6:.8", "WB_hurt3", 0.6f);
		A("Wilbur." + "ForwardSmash", null, "wb_whoosh_2:.8:.7", "WB_hurt1", 0.9f);
		A("Wilbur." + "UpSmash", null, "wb_whoosh_2:.7:.8", "WB_atk5", 0.9f);
		A("Wilbur." + "DownSmash", null, "wb_stomp_1:.8", "WB_atk5", 0.7f);
		A("Wilbur." + "NeutralAir", null, "wb_whoosh_2:.5", voice, 0.4f);
		A("Wilbur." + "ForwardAir", null, "wb_whoosh_1:.6:.8", voice, 0.5f);
		A("Wilbur." + "BackAir", null, "wb_whoosh_2:.6:1.1", voice, 0.5f);
		A("Wilbur." + "UpAir", null, "wb_chomp_2:.6", voice, 0.4f);
		A("Wilbur." + "DownAir", null, "wb_whoosh_2:.7:.7", "WB_hurt2", 0.5f);
		A("Wilbur." + "Grab", null, "wb_slurp_2:.7");
		A("Wilbur." + "Throw", null, "wb_puke_1:.6");
	}
}
