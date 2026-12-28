using System;
using System.Collections.Generic;
using UnityEngine;

namespace SMASH;

// IRON FAUNA: ten mechs in one slot. The costume picks the mech, the Dojo picks its four specials out of sixty.
public class FaunaMove
{
	public string id, name, style, desc;

	public int slot, end, rel, armor0 = -1, armor1 = -1, inv0 = -1, inv1 = -1, jet0 = -1, jet1 = -1, win0, win1, strike, ring, slam, rope, lame, weak;

	/// S strike, U rising strike, G grab, D dive, C counter, N pinfall
	public char kind;

	public bool up, leap, back, drive, low, quick;

	public float run, range;

	public Hit[] hits = Array.Empty<Hit>();

	public Hit last;

	public float[] orbit, dive, blast;

	public float[][] vel = Array.Empty<float[]>(), path, ticks = Array.Empty<float[]>();
}

public static partial class FaunaDex
{
	public static readonly string[] Slots = new string[4] { "SPECIAL", "SIDE", "UP", "DOWN" };

	public static readonly string[] Mechs = new string[10] { "IRONCLAD", "BASTION", "OVERCLOCK", "RIPJAW", "AFTERBURN", "VOLTAIC", "SALVO", "GOLIATH", "MANTIS", "AEGIS" };

	public static readonly string[] Roles = new string[10]
	{
		"ALL-ROUNDER", "SUPER-HEAVY TANK", "SPEED BOXER", "JIU-JITSU GRAPPLER", "FASTEST FEET", "CLINCH FIGHTER", "POWER PUNCHER", "HEAVY TITAN", "KICKBOXER", "COUNTER FIGHTER"
	};

	private static readonly string[][] Start = new string[10][]
	{
		new string[4] { "double_jab_cross", "spear", "dragon_upper", "philly_counter" },
		new string[4] { "meteor_lariat", "rope_rebound", "gazelle_punch", "backbreaker" },
		new string[4] { "dempsey_roll", "superman_elbow", "corkscrew_upper", "philly_counter" },
		new string[4] { "spinning_backfist", "flying_armbar", "flying_scissor", "kimura_lock" },
		new string[4] { "side_kick", "rocket_dropkick", "tornado_540", "drunken_sweep" },
		new string[4] { "clinch_knees", "german_suplex", "hurricanrana", "rear_naked" },
		new string[4] { "piston_haymaker", "powerbomb", "bolo_uppercut", "elbow_drop" },
		new string[4] { "chokeslam", "giant_swing", "bolo_uppercut", "seismic_stomp" },
		new string[4] { "question_kick", "flying_side", "flying_knee", "axe_kick" },
		new string[4] { "one_inch_palm", "seoi_nage", "meia_lua", "osoto_gari" }
	};

	private static List<FaunaMove>[] of;

	private static Dictionary<string, FaunaMove> by;

	private static void Sort()
	{
		if (by == null)
		{
			of = new List<FaunaMove>[4];
			for (int i = 0; i < 4; i++)
			{
				of[i] = new List<FaunaMove>();
			}
			Dictionary<string, FaunaMove> dictionary = new Dictionary<string, FaunaMove>();
			foreach (FaunaMove item in All)
			{
				of[item.slot].Add(item);
				dictionary[item.id] = item;
			}
			by = dictionary;
		}
	}

	/// the moves that fit into a slot
	public static List<FaunaMove> Of(int slot)
	{
		Sort();
		return of[slot];
	}

	/// "mv_spear" or "mv_chokeslam!" -> the move
	public static FaunaMove By(string move)
	{
		Sort();
		if (move == null || !move.StartsWith("mv_"))
		{
			return null;
		}
		by.TryGetValue(move.EndsWith("!") ? move.Substring(3, move.Length - 4) : move.Substring(3), out var value);
		return value;
	}

	/// a kit is four bytes, one per slot: 0 = the mech's own move, n = the nth move of the slot
	public static FaunaMove Pick(int mech, uint kit, int slot)
	{
		Sort();
		int num = (int)((kit >> (slot * 8)) & 0xFF);
		if (num > 0 && num <= of[slot].Count)
		{
			return of[slot][num - 1];
		}
		return by[Start[mech % 10][slot]];
	}

	public static uint With(uint kit, int slot, FaunaMove m)
	{
		uint num = (uint)(Of(slot).IndexOf(m) + 1);
		return (kit & ~(0xFFu << (slot * 8))) | (num << (slot * 8));
	}

	public static uint Saved(int mech)
	{
		uint.TryParse(PlayerPrefs.GetString("fauna" + mech % 10, "0"), out var result);
		return result;
	}

	public static void Save(int mech, uint kit)
	{
		PlayerPrefs.SetString("fauna" + mech % 10, kit.ToString());
		PlayerPrefs.Save();
	}
}

public static partial class Defs
{
	public const int If = 27;

	/// one Def for each of the ten mechs; All[If] is the first
	public static Def[] Mechs;

	private static Def Fauna(int k)
	{
		//                       weight             power  walk   run    dash   air    jump  tempo  girth  tall   grav    color
		(Weight w, float p, float wk, float rn, float ds, float ar, float j, float t, float g, float h, float gr, string c)[] array = new (Weight, float, float, float, float, float, float, float, float, float, float, string)[10]
		{
			(Weight.Medium, 1.13f, 0.95f, 1.86f, 2.05f, 1.16f, 34f, 1.00f, 1.10f, 1.10f, 0.094f, "C8282E"),
			(Weight.Ultraheavy, 1.20f, 0.76f, 1.48f, 1.72f, 0.98f, 31f, 0.90f, 1.24f, 1.16f, 0.102f, "2F6FC8"),
			(Weight.Light, 1.12f, 1.08f, 2.10f, 2.25f, 1.24f, 34f, 1.13f, 1.04f, 1.08f, 0.092f, "F2C200"),
			(Weight.Medium, 1.04f, 1.04f, 2.02f, 2.20f, 1.22f, 35f, 1.05f, 1.06f, 1.08f, 0.094f, "4A5260"),
			(Weight.Superlight, 1.10f, 1.14f, 2.30f, 2.45f, 1.36f, 37f, 1.12f, 1.00f, 1.05f, 0.092f, "5E7A3E"),
			(Weight.Medium, 1.12f, 0.95f, 1.84f, 2.05f, 1.14f, 34f, 1.00f, 1.10f, 1.10f, 0.094f, "F5C02E"),
			(Weight.Heavy, 1.22f, 0.86f, 1.66f, 1.86f, 1.06f, 32f, 0.93f, 1.18f, 1.14f, 0.098f, "39C542"),
			(Weight.Ultraheavy, 1.36f, 0.72f, 1.42f, 1.64f, 0.94f, 30f, 0.86f, 1.30f, 1.22f, 0.104f, "DDE3E8"),
			(Weight.Light, 1.21f, 1.10f, 2.20f, 2.35f, 1.30f, 37f, 1.09f, 1.00f, 1.05f, 0.092f, "C9A15B"),
			(Weight.Heavy, 1.24f, 0.84f, 1.62f, 1.84f, 1.04f, 32f, 0.96f, 1.14f, 1.12f, 0.098f, "A638FF")
		};
		var q = array[k];
		Def def = new Def
		{
			id = "IronFauna",
			fig = "IronFauna" + (k + 1),
			mech = k + 1,
			power = q.p,
			tempo = q.t,
			name = ((k == 0) ? "IRON FAUNA" : FaunaDex.Mechs[k]),
			series = "IronFauna",
			tagline = "Ten mechs, sixty martial arts moves. Build your own fighter",
			weight = q.w,
			walk = q.wk,
			run = q.rn,
			dash = q.ds,
			air = q.ar,
			accel = 0.075f,
			grav = q.gr,
			fall = 1.62f,
			fast = 2.6f,
			jump = q.j,
			hop = 17f,
			djump = q.j - 1f,
			girth = q.g,
			tall = q.h,
			color = C(q.c),
			meter = "OVERCLOCK",
			meterCol = C("3FEAFF"),
			taunt = "TauntBow",
			throwRel = 14,
			grabRange = 13f
		};
		bool light = q.w <= Weight.Light;
		bool heavy = q.w >= Weight.Heavy;
		A(def, "Jab1", Kind.Ground, 0, H(4, 7, 3, 3, 5f, 2.6f, 361f, 24f, 20f, Fx.Punch));
		A(def, "Jab2", Kind.Ground, 0, H(5, 8, 4, 4, 5f, 2.8f, 361f, 24f, 20f, Fx.Punch));
		A(def, "Jab3", Kind.Ground, 0, H(9, 14, 3, 3, 6.8f, 5.6f, 361f, 56f, 76f, Fx.Punch));
		A(def, "ForwardTilt", Kind.Ground, 0, H(9, 14, 6, 6, 6.6f, 9.5f, 361f, 42f, 82f, Fx.Kick));
		if (light)
		{
			def.moves["ForwardTilt"].clip = "Roundhouse";
		}
		A(def, "UpTilt", Kind.Ground, 0, H(9, 17, 4, 4, 7.4f, 8f, 88f, 48f, 70f, Fx.Punch));
		A(def, "DownTilt", Kind.Ground, 0, H(7, 11, 6, 6, 6f, 6.5f, 76f, 46f, 44f, Fx.Kick));
		A(def, "DashAttack", Kind.Ground, 0, P(7, 20, 7f, 9f, 8f, 10.5f, 52f, 64f, 66f, Fx.Slam));
		Lunge(def, "DashAttack", 2.1f, 5, 24);
		A(def, "ForwardSmash", Kind.Smash, 0, H(18, 23, 4, 4, 8.8f, 17.5f, 361f, 44f, 92f, Fx.Slam));
		A(def, "UpSmash", Kind.Smash, 0, P(15, 21, 1f, 20f, 9.6f, 15.5f, 89f, 42f, 91f, Fx.Slam));
		A(def, "DownSmash", Kind.Smash, 0, H(15, 20, 6, 6, 8f, 14.5f, 32f, 44f, 86f, Fx.Kick), P(21, 27, -9f, 3f, 8f, 13f, 32f, 44f, 84f, Fx.Kick));
		A(def, "NeutralAir", Kind.Air, 9, P(5, 12, 0f, 10f, 11.5f, 8.5f, 361f, 42f, 76f, Fx.Kick), P(13, 23, 0f, 10f, 10.5f, 5.5f, 361f, 38f, 64f, Fx.Kick));
		A(def, "ForwardAir", Kind.Air, 13, H(12, 17, 4, 4, 7.4f, 12f, 361f, 42f, 88f, Fx.Punch));
		A(def, "BackAir", Kind.Air, 12, H(8, 14, 6, 6, 7.4f, 12.5f, 361f, 42f, 92f, Fx.Kick));
		A(def, "UpAir", Kind.Air, 11, P(7, 14, 3f, 18f, 8.4f, 9.5f, 84f, 44f, 82f, Fx.Kick));
		A(def, "DownAir", Kind.Air, 18, M(P(15, 20, 0f, 1f, 7.6f, 12.5f, 270f, 32f, 82f, Fx.Kick)), P(21, 32, 0f, 1f, 7f, 9f, 60f, 44f, 70f, Fx.Kick));
		A(def, "Grab", Kind.Grab, 0, P(7, 11, 11f, 11f, 6f, 0f, 0f, 0f, 0f, Fx.Grab));
		def.moves["Throw"] = new Move
		{
			name = "Throw",
			clip = "Throw",
			kind = Kind.Throw,
			end = 36
		};
		foreach (FaunaMove item in FaunaDex.All)
		{
			string text = "mv_" + item.id;
			bool flag = item.kind == 'G';
			Hit[] hits = Array.ConvertAll(item.hits, (Hit z) =>
			{
				Hit hit = z.Clone();
				hit.meteor = z.meteor;
				return hit;
			});
			A(def, text, Kind.Special, 0, hits);
			Move move = def.moves[text];
			move.clip = (flag ? (item.leap ? "ReachAir" : "Reach") : text);
			move.end = (flag ? (item.leap ? 42 : 36) : item.end);
			move.armor0 = item.armor0;
			move.armor1 = item.armor1;
			move.rate = (light ? 1.08f : (heavy ? 0.95f : 1f)) * (item.quick ? 1.3f : 1f);
			if (flag)
			{
				A(def, text + "!", Kind.Special, 0);
				def.moves[text + "!"].clip = text;
				def.moves[text + "!"].end = item.end;
				def.moves[text + "!"].rate = 1.08f;
			}
		}
		def.dt = DT("mv_ddt", 24, 24, 7f, 80f, 54f, 48f);
		Endless(def, "mv_wing_chun_chain", 5f, 15f, 10f, P(0, 0, 12f, 14f, 6f, 0.8f, 361f, 10f, 4f, Fx.Punch), "Jab3", 5f, 1.1f, H(9, 14, 3, 3, 7.4f, 3.8f, 361f, 62f, 80f, Fx.Punch));
		return def;
	}
}

public partial class Fighter
{
	/// which mech: also hands over its stats and its body
	public int skin
	{
		get
		{
			return skinNo;
		}
		set
		{
			skinNo = value;
			if (def != null && def.mech > 0)
			{
				Def def2 = Defs.Mechs[(value % 10 + 10) % 10];
				if (def2 != def)
				{
					def = def2;
					Play(animName ?? "Idle", rate, loop, ct);
				}
			}
		}
	}

	private int skinNo;

	/// the four specials from the Dojo
	public uint kit;

	/// how far he is tipped over while somebody throws him, in degrees
	public float tilt;

	public int limpT;

	public int weakT;

	private bool hotMove;

	private int count;

	private int pushes;

	private float rideX;

	public bool Iron => def.mech > 0;

	public FaunaMove Art => (Iron && st == St.Attack && move != null) ? FaunaDex.By(move.name) : null;

	public float Limp => ((limpT > 0) ? 0.68f : 1f);

	public bool Overclocked => Iron && (hotMove || meter >= 100f);

	private string IronSpecial(bool up, bool dn, bool side)
	{
		FaunaMove faunaMove = FaunaDex.Pick(def.mech - 1, kit, up ? 2 : (dn ? 3 : (side ? 1 : 0)));
		if (!Grounded && !up && faunaMove.kind != 'D' && (side || faunaMove.kind == 'G' || faunaMove.kind == 'N'))
		{
			if (rideUsed)
			{
				return null;
			}
			rideUsed = true;
		}
		if (up)
		{
			upUsed = true;
		}
		hotMove = meter >= 100f;
		if (hotMove)
		{
			meter = 0f;
			w.E("ifhot", x, y + 10f, 0f, 0f, id);
		}
		return "mv_" + faunaMove.id;
	}

	private void SpecialIron()
	{
		FaunaMove art = Art;
		Move move = this.move;
		bool grounded = Grounded;
		int num = (int)ct;
		if (art == null)
		{
			End(helpless: false);
			return;
		}
		if (t == 1)
		{
			loops = 0;
			lastF = -1;
			count = 0;
		}
		if (num >= art.inv0 && num <= art.inv1 && art.inv0 >= 0)
		{
			invuln = Math.Max(invuln, 2);
		}
		if (Passed(art.ring, num))
		{
			w.E("ifring", x + (float)(face * 14), y + 13f, 0f, 0f, id);
		}
		if (Passed(art.rope, num))
		{
			w.E("ifrope", x - (float)(face * 8), y + 13f, 0f, 0f, id);
		}
		if (art.jet0 >= 0 && num >= art.jet0 && num <= art.jet1 && t % 2 == 0)
		{
			w.E("ifjet", x, y + 6f, vx, vy, id);
		}
		if (move.name.EndsWith("!"))
		{
			IronHold(art, num);
			return;
		}
		switch (art.kind)
		{
		case 'G':
			IronReach(art, num, grounded);
			break;
		case 'D':
			IronDive(art, num, grounded);
			break;
		case 'N':
			IronPin(art, num, grounded);
			break;
		default:
			if (Passed(art.slam, num))
			{
				w.E("ifslam", x + (float)(face * 9), y, 0.5f, 0f, id);
			}
			if (art.kind == 'C' && !countered && num > art.win1 + 1)
			{
				Set(St.Land, "Land", 1f);
				stun = 16;
				if (!grounded)
				{
					End(helpless: false);
				}
				return;
			}
			Move(art, num, grounded);
			break;
		}
		if (this.move != move)
		{
			return;
		}
		lastF = num;
		if (ct >= (float)move.end)
		{
			End(art.up);
		}
	}

	private bool Passed(int f, int num)
	{
		return f > 0 && num >= f && lastF < f;
	}

	/// the steps of a strike: each entry of vel is from, to, speed, height and how the height works
	private void Move(FaunaMove art, int num, bool grounded)
	{
		float[] array = null;
		foreach (float[] item in art.vel)
		{
			if ((float)num >= item[0] && (float)num <= item[1])
			{
				array = item;
			}
		}
		if (array == null)
		{
			if (art.up && num < 14 && !grounded)
			{
				vx *= 0.85f;
				vy = Mathf.Max(vy * 0.6f, -0.3f);
			}
			else
			{
				Hang(grounded, art.up ? 0.8f : 0.55f);
			}
			return;
		}
		float num2 = def.run / 1.86f;
		num2 = Mathf.Lerp(1f, num2, 0.6f);
		float num3 = (float)face * array[2] * num2;
		if (art.drive)
		{
			num3 = pad.x * array[2] * num2;
		}
		else if (array[4] == 2f)
		{
			num3 += pad.x * 0.45f;
		}
		vx = Mathf.MoveTowards(vx, num3, 0.8f);
		if (array[4] == 2f)
		{
			plat = -1;
			float num4 = Mathf.Clamp01((ct - array[0]) / (array[1] - array[0] + 1f));
			vy = array[3] * (1f - num4) + 0.3f;
		}
		else if (array[4] == 1f)
		{
			if (grounded && lastF < (int)array[0])
			{
				plat = -1;
				y += 0.3f;
			}
			vy = array[3];
		}
		else if (!grounded)
		{
			vy = Mathf.Max(vy - 0.08f, -0.9f);
		}
	}

	private void IronReach(FaunaMove art, int num, bool grounded)
	{
		int num2 = (art.leap ? 10 : 7);
		int num3 = (art.leap ? 24 : 14);
		if (art.leap)
		{
			if (num >= 6 && num <= 24)
			{
				plat = -1;
				vy = 2.3f * (1f - (float)(num - 6) / 18f) + 0.25f;
				vx = Mathf.MoveTowards(vx, (float)face * 1.5f + pad.x * 0.4f, 0.4f);
			}
			else
			{
				Hang(grounded, 0.8f);
			}
		}
		else if (num >= 4 && num <= 13)
		{
			vx = Mathf.MoveTowards(vx, (float)face * ((art.run > 0f) ? art.run : 1.35f), 0.5f);
			if (!grounded)
			{
				vy = Mathf.Max(vy - 0.05f, -0.5f);
			}
		}
		else
		{
			Hang(grounded, 0.6f);
		}
		if (num >= num2 && num <= num3)
		{
			Fighter fighter = IronCatch(15f, down: false);
			if (fighter != null)
			{
				Take(fighter);
				Attack("mv_" + art.id + "!");
				lastF = -1;
				vx = 0f;
				w.E("ifgrab", fighter.x, fighter.y + 9f, 0f, 0f, fighter.id, id, art.id);
			}
		}
	}

	private Fighter IronCatch(float reach, bool down)
	{
		Fighter result = null;
		float num = 1E+09f;
		foreach (Fighter item in w.f)
		{
			if (item == this || Ally(item) || item.dead || item.Untouchable || item.Captive || item.Planted || item.st == St.Ledge || item.st == St.Broken || item.st == St.Respawn || item.st == St.Tango || item.st == St.Finisher || (item.st == St.Hitstun && item.hitlag > 0))
			{
				continue;
			}
			if (item.grabImmune > 0 && !(down && item.st == St.Down))
			{
				continue;
			}
			float num2 = (item.x - x) * (float)face;
			float num3 = item.y - y;
			if (num2 < -5f || num2 > reach + 3f * item.def.girth || num3 > 17f || num3 + item.Height < 1f)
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
			if (num2 < num)
			{
				num = num2;
				result = item;
			}
		}
		return result;
	}

	public float Hot => (hotMove ? 1.3f : 1f) * ((weakT > 0) ? 0.75f : 1f);

	/// the throw itself: the caught fighter rides along the path of the move
	private void IronHold(FaunaMove art, int num)
	{
		invuln = Math.Max(invuln, 2);
		vx *= 0.8f;
		if (!Grounded)
		{
			vy = Mathf.Max(vy - 0.05f, -0.8f);
		}
		if (holding >= 0)
		{
			Fighter fighter = w.f[holding];
			fighter.t = 0;
			foreach (float[] item in art.ticks)
			{
				if (Passed((int)item[0], num))
				{
					float num2 = item[1] * def.power * Hot;
					fighter.pct += num2;
					OnDealLite(fighter, num2);
					meter = Mathf.Min(100f, meter + num2);
					w.E("ifcrank", fighter.x, fighter.y + 9f, num2, 0f, fighter.id, id);
				}
			}
			if (Passed(art.slam, num))
			{
				w.E("ifslam", fighter.x, fighter.y, 1f, 0f, id);
			}
			if (num >= art.rel)
			{
				holding = -1;
				fighter.holder = -1;
				fighter.grabImmune = 60;
				fighter.plat = -1;
				fighter.tilt = 0f;
				fighter.zoff = 0f;
				fighter.y = Mathf.Max(fighter.y, y + 1.5f);
				if (art.lame > 0 && fighter.limpT < 60)
				{
					fighter.limpT = 150 + 90 * art.lame;
					w.E("iflimp", fighter.x, fighter.y + 14f, 0f, 0f, fighter.id, id);
				}
				if (art.weak > 0 && fighter.weakT < 60)
				{
					fighter.weakT = 300;
					w.E("ifweak", fighter.x, fighter.y + 17f, 0f, 0f, fighter.id, id);
				}
				w.Strike(this, fighter, art.last, art.back ? (-face) : face, fighter.x, fighter.y + 7f, 1f, Kind.Special, proj: false);
			}
		}
		else if (num < art.rel)
		{
			End(helpless: false);
			return;
		}
		lastF = num;
		if (ct >= (float)move.end)
		{
			End(helpless: false);
		}
	}

	/// where the caught fighter is on the path right now
	private void PinIron(Fighter v)
	{
		FaunaMove art = Art;
		float num = 11f;
		float num2 = 0f;
		float num3 = 0f;
		float zoff = 0f;
		if (art != null && art.path != null)
		{
			float[][] path = art.path;
			int i;
			for (i = 0; i < path.Length - 1 && ct >= path[i + 1][0]; i++)
			{
			}
			float[] array = path[i];
			float[] array2 = path[Math.Min(i + 1, path.Length - 1)];
			float num4 = ((array2[0] > array[0]) ? Mathf.Clamp01((ct - array[0]) / (array2[0] - array[0])) : 1f);
			num4 = num4 * num4 * (3f - 2f * num4);
			num = Mathf.Lerp(array[1], array2[1], num4);
			num2 = Mathf.Lerp(array[2], array2[2], num4);
			num3 = Mathf.Lerp(array[3], array2[3], num4);
			if (art.orbit != null && ct >= art.orbit[0] && ct <= art.orbit[1])
			{
				float num5 = (ct - art.orbit[0]) / (art.orbit[1] - art.orbit[0]) * (float)Math.PI * 8f;
				num = art.orbit[2] * Dm.Cos(num5);
				zoff = -1.6f * Dm.Sin(num5);
				num3 = 90f * ((Dm.Cos(num5) >= 0f) ? 1f : (-1f));
			}
		}
		else if (art != null && art.kind == 'N')
		{
			num = 11f;
			num2 = -6.5f;
			num3 = 90f;
		}
		else if (st == St.Attack && move != null)
		{
			float num6 = Mathf.Clamp01(ct / Mathf.Max(1f, (float)move.land));
			switch (move.name)
			{
			case "ThrowD":
				num = Mathf.Lerp(11f, 5f, num6);
				num2 = 3f * Mathf.Sin(num6 * (float)Math.PI);
				num3 = -150f * num6;
				break;
			case "ThrowU":
				num = Mathf.Lerp(11f, 5f, num6);
				num2 = 12f * num6 * num6;
				break;
			case "ThrowB":
				num2 = 6f * Mathf.Sin(num6 * (float)Math.PI);
				break;
			}
		}
		float num7 = def.tall / 1.1f;
		float num8 = ((art != null) ? 0.85f : 0.55f);
		v.x = Mathf.Lerp(v.x, x + (float)face * num * num7, num8);
		v.y = Mathf.Lerp(v.y, y + num2 * num7, num8);
		v.face = -face;
		v.tilt = num3;
		v.zoff = zoff;
	}

	private void IronDive(FaunaMove art, int num, bool grounded)
	{
		float[] dive = art.dive;
		if (loops < 2 && (float)num >= dive[0] + 5f && grounded)
		{
			loops = 2;
			ct = dive[2];
			vx = (vy = 0f);
			w.E("ifslam", x, y, art.blast[0] / 15f, 0f, id);
			IronBlast(art.blast[0], art.blast[1] * (connected ? 0.4f : 1f), art.blast[2], art.blast[3], art.blast[4]);
			return;
		}
		if (loops >= 2)
		{
			vx = (vy = 0f);
			return;
		}
		if ((float)num < dive[0])
		{
			vx *= 0.8f;
			if (!grounded)
			{
				vy = 0.1f;
			}
			return;
		}
		if (loops == 0)
		{
			loops = 1;
			plat = -1;
			y += 0.3f;
			vy = (grounded ? dive[3] : (dive[3] * 0.62f));
			vx = (float)face * dive[4];
			w.E("ifhop", x, y, 0f, 0f, id);
		}
		if ((float)num < dive[1])
		{
			vy = Mathf.Max(vy - 0.135f, -1.2f);
			vx = Mathf.MoveTowards(vx, (float)face * dive[4] + pad.x * 0.6f, 0.06f);
			return;
		}
		ct = dive[1];
		vy = dive[5];
		if (t > 130)
		{
			Set(St.Helpless, "Fall", 1f, lp: true);
		}
	}

	private void IronBlast(float r, float dmg, float ang, float bkb, float kbg)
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
	/// cover them, and count
	private void IronPin(FaunaMove art, int num, bool grounded)
	{
		if (holding < 0)
		{
			if (count > 0)
			{
				Hang(grounded, 0.5f);
				return;
			}
			Move(art, num, grounded);
			if (num < 7 || num > 20 || !grounded)
			{
				return;
			}
			Fighter fighter = IronCatch(14f, down: true);
			if (fighter == null || !fighter.Grounded)
			{
				return;
			}
			Take(fighter);
			fighter.plat = plat;
			ct = 21f;
			count = 1;
			pushes = 0;
			vx = 0f;
			w.E("ifslam", fighter.x, fighter.y, 0.5f, 0f, id);
			return;
		}
		Fighter fighter2 = w.f[holding];
		vx = 0f;
		invuln = Math.Max(invuln, 2);
		fighter2.t = 0;
		ct = 30f;
		count++;
		if ((fighter2.pad.attack && !fighter2.prev.attack) || (fighter2.pad.special && !fighter2.prev.special) || (fighter2.pad.jump && !fighter2.prev.jump) || (fighter2.pad.shield && !fighter2.prev.shield) || fighter2.newFlick)
		{
			pushes++;
		}
		if (count % 26 == 0)
		{
			fighter2.pct += 1.5f * def.power;
			OnDealLite(fighter2, 1.5f * def.power);
			w.E("ifcount", fighter2.x, fighter2.y + 16f, count / 26, 0f, fighter2.id, id);
		}
		if (pushes > 4 + (int)(fighter2.pct / 14f))
		{
			holding = -1;
			fighter2.holder = -1;
			fighter2.grabImmune = 90;
			fighter2.Set(St.Clank, "Hurt");
			fighter2.stun = 14;
			fighter2.vx = (float)face * 1.3f;
			Set(St.Clank, "Hurt");
			stun = 34;
			vx = (float)(-face) * 1.2f;
			w.E("ifkickout", fighter2.x, fighter2.y + 16f, 0f, 0f, fighter2.id, id);
			return;
		}
		if (count >= 82)
		{
			holding = -1;
			fighter2.holder = -1;
			fighter2.grabImmune = 90;
			fighter2.plat = -1;
			fighter2.y += 1.5f;
			ct = 45f;
			w.Strike(this, fighter2, new Hit
			{
				dmg = 11f,
				ang = 62f,
				bkb = 62f,
				kbg = 96f,
				fx = Fx.Slam,
				id = 85
			}, face, fighter2.x, fighter2.y + 7f, 1f, Kind.Special, proj: false);
		}
	}

	/// the Philly Shell: true when he rolled with it
	private bool Shelled(Fighter a, bool proj)
	{
		FaunaMove art = Art;
		if (art == null || art.kind != 'C' || countered || ct < (float)art.win0 || ct > (float)art.win1)
		{
			return false;
		}
		countered = true;
		ct = art.strike;
		invuln = 18;
		hitlag = 8;
		if (a != null && a != this)
		{
			face = ((a.x > x) ? 1 : (-1));
			if (!proj)
			{
				a.hitlag = 24;
			}
		}
		meter = Mathf.Min(100f, meter + 25f);
		w.E("counter", x, y + 10f, 0f, 0f, id);
		return true;
	}

	private void IronLand()
	{
		FaunaMove art = Art;
		if (art == null)
		{
			return;
		}
		if (art.up && !move.name.EndsWith("!") && ct >= 24f)
		{
			Set(St.Land, "Land");
			stun = 16;
		}
	}

	/// for every fighter: the limp and the weak arm of a submission wear off
	private void IronTick()
	{
		if (limpT > 0)
		{
			limpT--;
		}
		if (weakT > 0)
		{
			weakT--;
		}
		if (st != St.Held && st != St.Caught)
		{
			tilt = 0f;
		}
		if (Iron && hotMove && st != St.Attack && st != St.Crash)
		{
			hotMove = false;
		}
	}

	private void IronDeal(float d)
	{
		if (Iron && !hotMove && st != St.Crash)
		{
			meter = Mathf.Min(100f, meter + d * 0.95f);
		}
	}

	/// IRON OVERDRIVE: a roar, a rush, whoever gets caught takes the whole dojo
	private void CrashIron(int f)
	{
		if (animName == "OverStart")
		{
			vx = (vy = 0f);
			if (f >= 26 && lastF < 26)
			{
				w.E("ifroar", x, y + 12f, 0f, 0f, id);
			}
			lastF = f;
			if (ct >= (float)(clip.frames - 1))
			{
				Play("OverRush", 1f, lp: true);
				beamT = 0;
				count = 0;
				lastF = -1;
			}
			return;
		}
		if (animName == "OverFinish")
		{
			vx = 0f;
			vy = ((f < 18) ? 0f : ((f < 40) ? 0.9f : (-1.8f)));
			if (Grounded && f >= 40)
			{
				vy = 0f;
			}
			else if (f >= 18)
			{
				plat = -1;
			}
			if (f >= 18 && lastF < 18)
			{
				w.E("iffinish", x + (float)(face * 9), y + 12f, 0f, 0f, id);
				List<int> list = new List<int>(caught);
				caught.Clear();
				foreach (int item in list)
				{
					Fighter fighter = w.f[item];
					if (fighter.st == St.Caught)
					{
						fighter.Set(St.Air, "Fall", 1f, lp: true);
						fighter.tilt = 0f;
						w.Strike(this, fighter, new Hit
						{
							dmg = 17f,
							ang = 68f,
							bkb = 62f,
							kbg = 82f,
							fx = Fx.Blast,
							id = 99
						}, face, fighter.x, fighter.y + 8f, 1f, Kind.Special, proj: true);
					}
				}
			}
			lastF = f;
			if (ct >= (float)(clip.frames - 2) || y < -30f)
			{
				CrashEnd();
			}
			return;
		}
		beamT++;
		plat = -1;
		dropThru = 3;
		if (caught.Count == 0)
		{
			Fighter fighter2 = null;
			float num = 1E+09f;
			foreach (Fighter item2 in w.f)
			{
				if (Prey(item2) && !item2.Untouchable)
				{
					float num2 = Mathf.Abs(item2.x - x) + Mathf.Abs(item2.y - y) * 0.7f;
					if (num2 < num)
					{
						num = num2;
						fighter2 = item2;
					}
				}
			}
			if (beamT > 74 || fighter2 == null)
			{
				CrashEnd();
				return;
			}
			if (beamT < 8 || beamT % 24 == 0)
			{
				face = ((fighter2.x > x) ? 1 : (-1));
			}
			vx = Mathf.MoveTowards(vx, (float)face * 4.3f, 0.6f);
			vy = Mathf.Clamp((fighter2.y - y) * 0.14f, -2.6f, 2.6f);
			float num3 = (w.Walled ? (w.Wall - 10f) : (w.W + 34f));
			if (Mathf.Abs(x) > num3)
			{
				x = Mathf.Sign(x) * num3;
				vx = 0f;
				face = -(int)Mathf.Sign(x);
			}
			if (beamT % 2 == 0)
			{
				w.E("ifjet", x, y + 8f, vx, vy, id);
			}
			foreach (Fighter item3 in w.f)
			{
				if (Prey(item3) && Mathf.Abs(item3.x - x) < 12f && Mathf.Abs(item3.y - y) < 15f)
				{
					Catch(item3, "Hurt", 0.6f);
				}
			}
			if (caught.Count > 0)
			{
				count = 0;
				lastF = -1;
				rideX = Mathf.Clamp(x, 0f - w.W + 22f, w.W - 22f);
			}
			return;
		}
		count++;
		vx = 0f;
		x = Mathf.MoveTowards(x, rideX, 1.6f);
		vy = ((y < 0f) ? 1.4f : 0f);
		foreach (int item4 in caught)
		{
			Fighter fighter3 = w.f[item4];
			if (fighter3.st == St.Caught)
			{
				fighter3.x = Mathf.Lerp(fighter3.x, x + (float)(face * 13), 0.4f);
				fighter3.y = Mathf.Lerp(fighter3.y, y, 0.4f);
				fighter3.face = -face;
				if (count % 7 == 0)
				{
					Hurt(fighter3, 2f * def.power);
				}
			}
		}
		if (count % 7 == 0)
		{
			w.E("ifpow", x + (float)(face * 12), y + 8f + (float)(count * 5 % 9), count / 7, 0f, id);
		}
		string text = (new string[6] { "mv_wing_chun_chain", "OverKick", "Jab3", "UpTilt", "mv_teep_launcher", "Roundhouse" })[Math.Min(5, count / 16)];
		if (animName != text)
		{
			Play(text, 1.35f, lp: true, (text == "mv_teep_launcher") ? 6f : 3f);
		}
		if (count >= 96)
		{
			Play("OverFinish", 1.15f);
			lastF = -1;
		}
	}
}

public partial class Cpu
{
	private bool ExtraIron(Fighter T, float dx, float dy, float ax, int dir)
	{
		int mech = me.def.mech - 1;
		for (int i = 0; i < 4; i++)
		{
			int num = ((i == 0) ? 3 : ((i == 1) ? 1 : ((i == 2) ? 0 : 2)));
			FaunaMove faunaMove = FaunaDex.Pick(mech, me.kit, num);
			bool flag = false;
			float num2 = 0.05f + 0.07f * L;
			switch (faunaMove.kind)
			{
			case 'C':
				flag = T.st == St.Attack && ax < 22f && Mathf.Abs(dy) < 14f;
				num2 *= 1.6f;
				break;
			case 'N':
				flag = me.Grounded && T.Grounded && ax < 24f && (T.st == St.Down || (T.pct > 80f && T.st == St.Land));
				num2 *= 4f;
				break;
			case 'G':
				flag = ax < 15f + 2f * T.def.girth && dy > -5f && dy < (faunaMove.leap ? 22f : 11f) && T.grabImmune == 0 && !T.Boss;
				num2 *= (T.Shielding ? 2f : 1f);
				break;
			case 'D':
				flag = Mathf.Abs(ax - faunaMove.range + 6f) < 15f && Mathf.Abs(dy) < 14f && Mathf.Abs(T.x) < w.W - 8f && me.Grounded;
				num2 *= 0.6f;
				break;
			case 'U':
				flag = ax < 14f && dy > -2f && dy < 24f && me.Grounded;
				num2 *= ((dy > 8f) ? 1.3f : 0.35f);
				break;
			default:
				flag = ax < faunaMove.range + 5f && ax > faunaMove.range * 0.25f && Mathf.Abs(dy) < 11f && me.Grounded && Mathf.Abs(me.x + (float)dir * faunaMove.range) < w.W + 14f;
				break;
			}
			if (num == 1 && !me.Grounded)
			{
				flag = false;
			}
			if (flag && Chance(num2))
			{
				pad.special = true;
				pad.x = ((num == 1) ? dir : ((num == 0 && me.face != dir) ? ((float)dir * 0.36f) : 0f));
				pad.y = ((num == 2) ? 1f : ((num == 3) ? (-1f) : 0f));
				if (num != 0 || me.face == dir)
				{
					return true;
				}
				pad.special = false;
				pad.x = dir;
				return true;
			}
		}
		return false;
	}
}

public partial class GameView
{
	private static readonly Color IfC = new Color(0.25f, 0.92f, 1f, 1f);

	private static readonly Color IfO = new Color(1f, 0.55f, 0.14f, 1f);

	private static readonly Color IfY = new Color(1f, 0.82f, 0.2f, 1f);

	private static readonly Color IfG = new Color(0.45f, 0.49f, 0.55f, 1f);

	private bool IronEvent(Ev e)
	{
		if (!e.k.StartsWith("if"))
		{
			return false;
		}
		Vector2 v = S(e.x, e.y);
		switch (e.k)
		{
		case "ifhot":
			Add(1, v, default, 0.4f, 14f, 0.35f, IfC);
			Burst(v, 12, 12f, 0.12f, IfC, 3);
			fv[e.who].Flash(IfC, 1f);
			sfx.Play("jx_zap", 0.7f);
			sfx.Play("jx_on", 0.5f);
			break;
		case "ifring":
			for (int i = 0; i < 3; i++)
			{
				Add(1, v, default, 0.3f + 0.4f * (float)i, 20f, 0.32f, (i == 1) ? Color.white : IfC);
			}
			shake = Mathf.Max(shake, 0.3f);
			sfx.Play("jx_boom", 0.5f, 1.3f);
			sfx.Play("s_whifbig", 0.8f);
			break;
		case "ifrope":
			for (int j = -1; j <= 1; j++)
			{
				Add(3, v + new Vector2(0f, (float)j * 0.4f), new Vector2(0f, (float)j * 2f), 0.4f, 5f, 0.3f, IfY);
			}
			sfx.Play("ck_twang", 0.9f);
			break;
		case "ifjet":
			for (int k = 0; k < 2; k++)
			{
				Add(2, v + new Vector2(R(-0.3f, 0.3f), R(-0.3f, 0.3f)), new Vector2((0f - e.p) * R(1f, 3f), (0f - e.ang) * R(1f, 3f)), R(0.25f, 0.45f), 0.5f, R(0.2f, 0.35f), (k == 0) ? IfO : IfY);
			}
			if (w.tick % 8 == 0)
			{
				sfx.Play("jx_vent", 0.35f, 1.2f);
			}
			break;
		case "ifhop":
			Dust(v, 8);
			sfx.Play("jx_piston", 0.8f);
			break;
		case "ifslam":
			for (int l = 0; l < 2; l++)
			{
				Add(1, v + Vector2.up * 0.2f, default, 0.4f + 0.5f * (float)l, 12f + 10f * e.p, 0.36f, (l == 0) ? Color.white : IfO);
			}
			for (int m = 0; m < 14; m++)
			{
				Add((m % 2 == 0) ? 2 : 0, v, new Vector2(R(-11f, 11f) * (0.6f + e.p), R(1f, 8f)), (m % 2 == 0) ? 0.5f : 0.12f, (m % 2 == 0) ? 0.8f : 0f, R(0.3f, 0.6f), (m % 2 == 0) ? Smoke : IfG);
			}
			shake = Mathf.Max(shake, 0.25f + 0.25f * e.p);
			sfx.Play("jx_press", 1f, R(0.92f, 1.05f));
			sfx.Play("o_quake", 0.35f + 0.3f * e.p);
			break;
		case "ifgrab":
			sfx.Play("jx_clamp", 1f);
			sfx.Play("s_grabhit", 0.7f);
			if (FaunaDex.By("mv_" + e.s) is FaunaMove caught)
			{
				Text(caught.name + "!", v + Vector2.up * 1.6f, 0.7f, IfY);
			}
			break;
		case "ifcrank":
			sfx.Play("jx_servo", 0.8f, R(0.85f, 1.1f));
			sfx.Play("jx_hit" + (int)(e.p * 7f) % 3, 0.6f);
			Burst(v, 7, 9f, 0.1f, IfY, 3);
			fv[e.who].Flash(Color.white, 0.8f);
			shake = Mathf.Max(shake, 0.12f);
			break;
		case "iflimp":
			Text("LEG DAMAGED", v, 0.7f, IfO);
			sfx.Play("jx_sizzle", 0.6f);
			break;
		case "ifweak":
			Text("ARM DAMAGED", v, 0.7f, IfO);
			sfx.Play("jx_sizzle", 0.6f);
			break;
		case "ifcount":
			Text(((int)e.p).ToString() + ((e.p >= 3f) ? "!!!" : ""), v + Vector2.up * 0.6f, 1f + 0.35f * e.p, (e.p >= 3f) ? IfO : Color.white);
			sfx.Play("s_slamcard", 0.9f);
			shake = Mathf.Max(shake, 0.1f * e.p);
			break;
		case "ifkickout":
			Text("KICK OUT!", v + Vector2.up * 0.6f, 1.1f, IfC);
			sfx.Play("o_cheer", 0.6f);
			break;
		case "ifroar":
			for (int n = 0; n < 4; n++)
			{
				Add(1, v, default, 0.4f + 0.5f * (float)n, 24f, 0.5f, (n % 2 == 0) ? IfC : Color.white);
			}
			sfx.Play("jx_flush", 0.9f);
			sfx.Play("jx_warn", 0.6f);
			shake = 0.6f;
			break;
		case "ifpow":
			sfx.Play("jx_hit" + (int)e.p % 3, 1f, R(0.95f, 1.1f));
			sfx.Play("s_punchbig", 0.7f);
			Add(3, v, default, 0.7f, 6f, 0.14f, Color.white);
			Burst(v, 8, 13f, 0.13f, ((int)e.p % 2 == 0) ? IfC : IfY, 3);
			shake = Mathf.Max(shake, 0.22f);
			break;
		case "iffinish":
			for (int num = 0; num < 4; num++)
			{
				Add(1, v, default, 0.5f + 0.6f * (float)num, 26f, 0.5f, (num % 2 == 0) ? Color.white : IfO);
			}
			Burst(v, 34, 20f, 0.2f, IfY, 3);
			Text("K.O. PROTOCOL!", v + Vector2.up * 2f, 1.3f, IfC);
			sfx.Play("jx_boom", 1f);
			sfx.Play("eruption", 0.6f);
			shake = 0.9f;
			punch = 1f;
			break;
		}
		return true;
	}

	private void ExtrasIron(Fighter q)
	{
		if (q.dead)
		{
			return;
		}
		if ((q.limpT > 0 || q.weakT > 0) && w.tick % 9 == 0)
		{
			Vector2 vector = S(q.x, q.y + ((q.limpT > 0) ? 4f : 11f));
			Add(3, vector + new Vector2(R(-0.4f, 0.4f), R(-0.3f, 0.3f)), new Vector2(R(-2f, 2f), R(1f, 4f)), 0.09f, 0f, 0.3f, IfY);
		}
		if (!q.Iron)
		{
			return;
		}
		if (q.Overclocked && w.tick % 5 == 0)
		{
			Add(3, S(q.x, q.y) + new Vector2(R(-0.8f, 0.8f), R(0.2f, 1.9f)), new Vector2(0f, R(1f, 3f)), 0.08f, 0f, 0.35f, IfC);
		}
	}

	private void CrashesIron(Fighter s, Vector2 me)
	{
		if (w.freeze <= 0)
		{
			return;
		}
		float num = Mathf.Clamp01(s.ct / 14f);
		back.Clear();
		back.z = 0f;
		back.Quad(new Vector2(-60f, -40f), new Vector2(-60f, 40f), new Vector2(60f, 40f), new Vector2(60f, -40f), new Color(0.07f, 0.08f, 0.11f, 1f));
		Color color = s.def.color;
		for (int i = -9; i <= 9; i++)
		{
			float num2 = (float)i * 3.4f + Mathf.Repeat(clock * 9f, 3.4f);
			back.Quad(new Vector2(num2 - 6f, -20f), new Vector2(num2 + 6f, 20f), new Vector2(num2 + 7.4f, 20f), new Vector2(num2 - 4.6f, -20f), (i % 2 == 0) ? (color * 0.55f + new Color(0f, 0f, 0f, 1f)) : new Color(0.16f, 0.18f, 0.23f, 1f));
		}
		for (int j = 0; j < 12; j++)
		{
			float f = (float)j * (float)Math.PI / 6f + clock * 0.9f;
			Vector2 vector = new Vector2(Mathf.Cos(f), Mathf.Sin(f));
			Vector2 vector2 = new Vector2(0f - vector.y, vector.x);
			back.Quad(vector * 4.2f * num - vector2 * 0.7f, vector * 5.9f * num - vector2 * 0.5f, vector * 5.9f * num + vector2 * 0.5f, vector * 4.2f * num + vector2 * 0.7f, IfG);
		}
		back.Disc(Vector2.zero, 4.7f * num, IfG, 48);
		back.Disc(Vector2.zero, 3.9f * num, color, 48);
		back.Disc(Vector2.zero, 3.3f * num, new Color(0.12f, 0.14f, 0.18f, 1f), 48);
		back.Ring(Vector2.zero, 2.6f * num, 0.18f, IfC, 48);
		back.Upload();
		Graphics.DrawMesh(back.mesh, Matrix4x4.Translate(new Vector3(me.x, me.y + 1.2f, 14f)), fx, 0);
	}
}

public static partial class Skins
{
	private static readonly Skin[] Hangar = Array.ConvertAll(FaunaDex.Mechs, (string q) => new Skin { name = q });
}

public static partial class Bank
{
	private static void FaunaSounds()
	{
		string voice = "IF_atk1,IF_atk2,IF_atk3,IF_atk4,IF_atk5";
		foreach (string item in new string[9] { "Jab1", "Jab2", "Jab3", "UpTilt", "ForwardAir", "UpAir", "DownTilt", "ForwardTilt", "NeutralAir" })
		{
			A("IronFauna." + item, "jx_servo:.25:1.3", "s_whif:.5", voice, 0.25f);
		}
		foreach (string item2 in new string[3] { "BackAir", "DownAir", "DashAttack" })
		{
			A("IronFauna." + item2, "jx_servo:.35", "s_whifbig:.5", voice, 0.4f);
		}
		A("IronFauna." + "ForwardSmash", "jx_piston:.6", "s_whifbig:.8", "IF_smash1", 0.9f);
		A("IronFauna." + "UpSmash", "jx_piston:.6:1.2", "s_whifbig:.7:1.1", "IF_smash2", 0.9f);
		A("IronFauna." + "DownSmash", "jx_piston:.6:.9", "s_whifbig:.7:.9", "IF_smash3", 0.9f);
		A("IronFauna." + "Grab", null, "jx_servo:.5:1.2");
		A("IronFauna." + "Throw", null, "s_whifbig:.6");
		foreach (FaunaMove faunaMove in FaunaDex.All)
		{
			bool flag = faunaMove.kind == 'G';
			A("IronFauna.mv_" + faunaMove.id, flag ? "jx_servo:.5" : "jx_servo:.35:1.15", flag ? null : "s_whifbig:.6", voice, flag ? 0.4f : 0.7f);
			if (flag)
			{
				A("IronFauna.mv_" + faunaMove.id + "!", "jx_piston:.5", null, "IF_smash1,IF_smash2,IF_smash3", 0.7f);
			}
		}
	}
}
