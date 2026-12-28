using System;
using System.Collections.Generic;
using UnityEngine;

namespace SMASH;

// THE SPECIAL MOVE ENGINE: strikes with steps, grabs that carry you along, counters, dives. Iron Fauna and the critters run on it
public class FaunaMove
{
	public string id, name, style, desc;

	public int slot, end, rel, armor0 = -1, armor1 = -1, inv0 = -1, inv1 = -1, jet0 = -1, jet1 = -1, win0, win1, strike, ring, slam, rope, lame, weak, pull0, pull1, poison, limp;

	public float heal, fill, beam;

	public bool dig;

	public Shot shot;

	/// S strike, U rising strike, G grab, D dive, C counter, N pinfall
	public char kind;

	public bool up, leap, back, drive, low, quick;

	public float run, range;

	public Hit[] hits = Array.Empty<Hit>();

	public Hit last;

	public float[] orbit, dive, blast;

	public float[][] vel = Array.Empty<float[]>(), path, ticks = Array.Empty<float[]>();
}

/// finds a special by the name of its move: "mv_ct_CurlyTail0", or the moves of the Iron Fauna dojo
public static partial class FaunaDex
{
	static partial void Dojo(string move, ref FaunaMove found);

	public static FaunaMove By(string move)
	{
		if (move == null || !move.StartsWith("mv_"))
		{
			return null;
		}
		if (move.StartsWith("mv_ct_"))
		{
			return CtDex.By(move.Substring(3));
		}
		FaunaMove found = null;
		Dojo(move, ref found);
		return found;
	}
}

/// new fields in classes you already have (they only need the word "partial")
public partial class Def
{
	/// name of the figure and its clips, when it is not the id
	public string fig;

	/// Iron Fauna: which of the ten mechs, from 1
	public int mech;

	/// a fighter with its own file (CritterList.cs): which one in the list, from 1
	public int crit;
}

public partial class Hit
{
	public int poison, limp, weak, leech;
}

public partial class Proj
{
	public Shot ct;

	public float ctMul = 1f;

	public float ctFloor;

	public bool CtStays => ct.mode == 'T' || ct.mode == 'Z' || ct.mode == 'F' || ct.mode == 'V';
}

public partial class Fighter
{
	/// how far he is tipped over while somebody throws him, in degrees
	public float tilt;

	public int limpT;

	public int weakT;

	private bool hotMove;

	private int count;

	private int pushes;

	private float rideX;

	public bool Iron => def.mech > 0;

	public FaunaMove Art => (Martial && st == St.Attack && move != null) ? FaunaDex.By(move.name) : null;

	private bool Low => Art != null && Art.low;

	/// the animation has played out: a move must never wait for a frame that does not exist
	private bool ClipDone => !loop && clip != null && ct >= (float)clip.frames;

	public float Limp => ((limpT > 0) ? 0.68f : 1f);

	public bool Overclocked => Martial && (hotMove || meter >= 100f);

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
		if (Crit)
		{
			CritStep(art, num);
			if (this.move != move)
			{
				return;
			}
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
		if (ct >= (float)move.end || ClipDone)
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
		if (ct >= (float)move.end || ClipDone)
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
		CritTick();
		if (Martial && hotMove && st != St.Attack && st != St.Crash)
		{
			hotMove = false;
		}
	}

	private void IronDeal(float d)
	{
		if (Martial && !hotMove && st != St.Crash)
		{
			meter = Mathf.Min(100f, meter + d * 0.95f);
		}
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
		if (CritEvent(e))
		{
			return true;
		}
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

}
