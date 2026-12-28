using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace SMASH;

// FIGHTERS FROM ONE FILE: throwing, traps, Crash Attacks, computer player, effects and sounds. Who is in is up to CritterList.cs
public class Critter
{
	public string id, name, series, role, tag, meter, meterCol, color, swing, smash, roar, word, rain;

	public Weight weight;

	public float power, walk, run, air, jump, girth, tall;

	/// the Crash Attack: a storm from above, or a rush
	public bool storm;

	public Dictionary<string, (int end, int land, Hit[] hits)> hits;

	public FaunaMove[] moves;

	/// number in the names of the sound files: CT3_atk1
	public int no;

	/// lore screen
	public string from = "BOARD GAME: CRITTERS OF CALAMITY", nick, bio;
}

/// something a critter throws, rolls, plants or sends out
public class Shot
{
	public string prop;

	/// P straight, B lobbed, R rolls and grows, M walks, T trap, Z cloud, F fuse, V wave, H seeks, G random goods
	public char mode;

	public int f, n = 1, gap = 6, life = 60, max = 3, stun, burn, limp, weak, poison, leech;

	public float ox, oy, vx, vy, grav, r = 5f, dmg, ang = 361f, bkb, kbg, size, spin, grow, fan, boom;

	public bool both, pool, hop, flat, point;

	public Fx fx;
}

public static partial class CtDex
{
	private static Dictionary<string, FaunaMove> by;

	public static FaunaMove By(string id)
	{
		if (by == null)
		{
			Dictionary<string, FaunaMove> dictionary = new Dictionary<string, FaunaMove>();
			foreach (Critter critter in All)
			{
				foreach (FaunaMove move in critter.moves)
				{
					dictionary[move.id] = move;
				}
			}
			by = dictionary;
		}
		by.TryGetValue(id, out var value);
		return value;
	}

	/// win screen
	public static Color Backdrop(string id)
	{
		return Defs.All[Defs.CtFirst + Array.IndexOf(All, Of(id))].color * 0.4f + new Color(0f, 0f, 0f, 1f);
	}

	public static Critter Of(string id)
	{
		foreach (Critter critter in All)
		{
			if (critter.id == id)
			{
				return critter;
			}
		}
		return null;
	}
}

public static partial class Defs
{
	/// the number of the first fighter from CritterList.cs: right after the last one in the roster
	public static int CtFirst;

	public static int[] WithCritters(int[] a)
	{
		List<int> list = new List<int>(a);
		CtFirst = Math.Max(26, list.Max() + 1);
		for (int i = 0; i < CtDex.All.Length; i++)
		{
			list.Add(CtFirst + i);
		}
		return list.ToArray();
	}

	/// in Load, right after the game's own list is made
	private static void AddCritters()
	{
		if (CtDex.All.Length > 0 && All.Length != CtFirst)
		{
			throw new Exception("Defs.All has " + All.Length + " fighters, but the highest number in Roster is " + (CtFirst - 1));
		}
		All = All.Concat(Enumerable.Range(0, CtDex.All.Length).Select(CritterDef)).ToArray();
	}

	private static Def CritterDef(int k)
	{
		Critter q = CtDex.All[k];
		Def def = new Def
		{
			id = q.id,
			crit = k + 1,
			name = q.name,
			series = q.series,
			tagline = q.tag,
			power = q.power,
			weight = q.weight,
			walk = q.walk,
			run = q.run,
			dash = q.run + 0.2f,
			air = q.air,
			accel = 0.075f,
			grav = 0.094f,
			fall = 1.62f,
			fast = 2.6f,
			jump = q.jump,
			hop = 17f,
			djump = q.jump - 1f,
			girth = q.girth,
			tall = q.tall,
			color = C(q.color),
			meter = q.meter,
			meterCol = C(q.meterCol),
			taunt = "TauntBow",
			throwRel = 14,
			grabRange = 13f
		};
		foreach (KeyValuePair<string, (int end, int land, Hit[] hits)> hit in q.hits)
		{
			Kind kind = (hit.Key.EndsWith("Smash") ? Kind.Smash : (hit.Key.EndsWith("Air") ? Kind.Air : Kind.Ground));
			A(def, hit.Key, kind, hit.Value.land, hit.Value.hits);
		}
		Lunge(def, "DashAttack", 2.1f, 5, 24);
		A(def, "Grab", Kind.Grab, 0, P(7, 12, 11f, 9f, 6f, 0f, 0f, 0f, 0f, Fx.Grab));
		def.moves["Throw"] = new Move
		{
			name = "Throw",
			clip = "Throw",
			kind = Kind.Throw,
			end = 34
		};
		string[] array = new string[4] { "SpecialNeutral", "SpecialSide", "SpecialUp", "SpecialDown" };
		for (int i = 0; i < 4; i++)
		{
			FaunaMove faunaMove = q.moves[i];
			A(def, "mv_" + faunaMove.id, Kind.Special, 0, faunaMove.hits);
			Move move = def.moves["mv_" + faunaMove.id];
			move.clip = array[i];
			move.end = faunaMove.end;
			move.armor0 = faunaMove.armor0;
			move.armor1 = faunaMove.armor1;
		}
		def.dt = DT("DownSmash", 24, 20, 7f, 80f, 54f, 48f);
		return def;
	}
}

public partial class Fighter
{
	public int poisonT;

	public int poisonBy = -1;

	public bool Crit => def.crit > 0;

	public Critter Ct => CtDex.All[def.crit - 1];

	/// runs on the engine of the mechs
	public bool Martial => def.mech > 0 || def.crit > 0;

	private string CritSpecial(bool up, bool dn, bool side)
	{
		int num = (up ? 2 : (dn ? 3 : (side ? 1 : 0)));
		FaunaMove faunaMove = Ct.moves[num];
		if (!Grounded && side && faunaMove.vel.Length != 0)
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

	/// what the critters add to a special: pulling, healing, throwing things
	private void CritStep(FaunaMove art, int num)
	{
		int num2 = ((art.shot != null) ? art.shot.f : ((art.hits.Length != 0) ? art.hits[0].f0 : 10));
		if (art.pull1 > 0 && num >= art.pull0 && num <= art.pull1)
		{
			if (Passed(art.pull0, num))
			{
				w.E("ifroar", x, y + 12f, 0f, 0f, id);
			}
			foreach (Fighter item in w.f)
			{
				float num3 = item.x - x;
				if (Prey(item) && !item.Boss && Mathf.Abs(num3) < 52f && Mathf.Abs(num3) > 9f && Mathf.Abs(item.y - y) < 24f)
				{
					item.x -= Mathf.Sign(num3) * 0.95f;
				}
			}
		}
		if (Passed(num2, num))
		{
			if (art.heal > 0f)
			{
				float num4 = Mathf.Min(pct, art.heal * (hotMove ? 2f : 1f));
				pct -= num4;
				w.E("ctheal", x, y + 14f, num4, 0f, id);
			}
			if (art.fill > 0f && !hotMove)
			{
				meter = Mathf.Min(100f, meter + art.fill);
			}
		}
		if (art.dig && num >= 6 && num % 3 == 0 && num != lastF && num < art.end - 14)
		{
			w.E("ctdirt", x, y, 0f, 0f, id);
		}
		Shot shot = art.shot;
		if (shot == null)
		{
			return;
		}
		for (int i = 0; i < shot.n; i++)
		{
			if (Passed(shot.f + (shot.both ? 0 : (i * shot.gap)), num))
			{
				w.CtThrow(this, shot, i);
			}
		}
	}

	private void CritTick()
	{
		if (poisonT > 0)
		{
			poisonT--;
			if (dead || st == St.Respawn)
			{
				poisonT = 0;
			}
			else if (poisonT % 30 == 15 && !Untouchable)
			{
				pct += 1.1f;
				if (poisonBy >= 0 && poisonBy < w.f.Count)
				{
					w.f[poisonBy].dealt += 1.1f;
				}
				w.E("ctpoison", x, y + 12f, 0f, 0f, id);
			}
		}
	}

	public void CritMark(Hit h, Fighter a)
	{
		if (h.poison > 0)
		{
			poisonT = Math.Max(poisonT, h.poison);
			poisonBy = a?.id ?? (-1);
		}
		if (h.limp > 0 && limpT < 60)
		{
			limpT = 130;
			w.E("ctslow", x, y + 14f, 0f, 0f, id);
		}
		if (h.weak > 0 && weakT < 60)
		{
			weakT = h.weak;
			w.E("ctweak", x, y + 14f, 0f, 0f, id);
		}
		if (h.leech > 0 && a != null)
		{
			a.pct = Mathf.Max(0f, a.pct - (float)h.leech);
			w.E("ctheal", a.x, a.y + 14f, h.leech, 0f, a.id);
		}
	}

	/// the Crash Attack of a critter: a roar, then a stampede or a storm, then the big one
	private void CrashCrit(int f)
	{
		Critter ct = Ct;
		if (animName == "CrashStart")
		{
			vx = (vy = 0f);
			if (f >= 22 && lastF < 22)
			{
				w.E("ifroar", x, y + 12f, 0f, 0f, id);
			}
			lastF = f;
			if (this.ct >= (float)(clip.frames - 1))
			{
				Play("CrashLoop", 1f, lp: true);
				beamT = 0;
				count = 0;
				lastF = -1;
				rideX = x;
			}
			return;
		}
		if (animName == "CrashFinish")
		{
			int num = clip.frames * 2 / 5;
			vx = 0f;
			vy = ((!Grounded && f >= num) ? (-2.6f) : 0f);
			if (f >= num && lastF < num)
			{
				w.E("ctfinish", x + (float)(face * 9), y + 10f, 0f, 0f, id);
				List<int> list = new List<int>(caught);
				caught.Clear();
				foreach (int item in list)
				{
					Fighter fighter = w.f[item];
					if (fighter.st == St.Caught)
					{
						fighter.Set(St.Air, "Fall", 1f, lp: true);
						fighter.tilt = 0f;
						w.Strike(this, fighter, new Hit { dmg = 17f, ang = 66f, bkb = 62f, kbg = 82f, fx = Fx.Blast, id = 99 }, face, fighter.x, fighter.y + 8f, 1f, Kind.Special, proj: true);
					}
				}
				IronBlast(ct.storm ? 34f : 24f, ct.storm ? 15f : 12f, 66f, 58f, 78f);
			}
			lastF = f;
			if (this.ct >= (float)(clip.frames - 2) || y < -30f)
			{
				CrashEnd();
			}
			return;
		}
		beamT++;
		plat = -1;
		dropThru = 3;
		if (ct.storm)
		{
			CritStorm(ct);
			return;
		}
		if (caught.Count == 0)
		{
			Fighter fighter2 = CritNearest();
			if (beamT > 78 || fighter2 == null)
			{
				Play("CrashFinish");
				lastF = -1;
				return;
			}
			if (beamT < 8 || beamT % 24 == 0)
			{
				face = ((fighter2.x > x) ? 1 : (-1));
			}
			vx = Mathf.MoveTowards(vx, (float)face * 4.3f, 0.6f);
			vy = Mathf.Clamp((fighter2.y - y) * 0.14f, -2.6f, 2.6f);
			float num2 = (w.Walled ? (w.Wall - 10f) : (w.W + 34f));
			if (Mathf.Abs(x) > num2)
			{
				x = Mathf.Sign(x) * num2;
				vx = 0f;
				face = -(int)Mathf.Sign(x);
			}
			if (beamT % 2 == 0)
			{
				w.E("ifjet", x, y + 7f, vx, vy, id);
			}
			foreach (Fighter item2 in w.f)
			{
				if (Prey(item2) && Mathf.Abs(item2.x - x) < 13f && Mathf.Abs(item2.y - y) < 15f)
				{
					Catch(item2, "Hurt", 0.6f);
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
		foreach (int item3 in caught)
		{
			Fighter fighter3 = w.f[item3];
			if (fighter3.st == St.Caught)
			{
				fighter3.x = Mathf.Lerp(fighter3.x, x + (float)(face * 14), 0.4f);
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
		string text = (new string[6] { "Jab3", "ForwardTilt", "UpTilt", "SpecialNeutral", "Roundhouse", "ForwardSmash" })[Math.Min(5, count / 16)];
		if (animName != text)
		{
			Play(text, 1.7f, lp: true, 3f);
		}
		if (count >= 96)
		{
			Play("CrashFinish");
			lastF = -1;
		}
	}

	private Fighter CritNearest()
	{
		Fighter result = null;
		float num = 1E+09f;
		foreach (Fighter item in w.f)
		{
			if (Prey(item) && !item.Untouchable)
			{
				float num2 = Mathf.Abs(item.x - x) + Mathf.Abs(item.y - y) * 0.7f;
				if (num2 < num)
				{
					num = num2;
					result = item;
				}
			}
		}
		return result;
	}

	private void CritStorm(Critter ct)
	{
		Fighter fighter = CritNearest();
		if (fighter != null && beamT % 30 == 1)
		{
			face = ((fighter.x > x) ? 1 : (-1));
		}
		vx = Mathf.MoveTowards(vx, pad.x * 1.2f, 0.12f);
		if (Mathf.Abs(x + vx) > w.W - 8f)
		{
			vx = 0f;
			x = Mathf.MoveTowards(x, Mathf.Sign(x) * (w.W - 8f), 1.8f);
		}
		vy = Mathf.Clamp((15f + 2f * Dm.Sin((float)beamT * 0.1f) - y) * 0.09f, -2f, 2f);
		if (beamT % 8 == 4 && beamT < 150)
		{
			int num = beamT / 8;
			float num2 = ((num % 3 != 2 && fighter != null) ? (fighter.x + fighter.vx * 16f + (float)((num * 37 + w.tick * 7) % 21 - 10)) : ((float)((num * 53 + w.tick * 13 + id * 31) % 200 - 100) / 100f * (w.W - 6f)));
			w.CtRain(this, num2);
		}
		if (beamT >= 178)
		{
			Play("CrashFinish");
			lastF = -1;
		}
	}
}

public partial class World
{
	private Hit CtHit(Shot s, float mul)
	{
		return new Hit
		{
			dmg = s.dmg * mul,
			ang = s.ang,
			bkb = s.bkb,
			kbg = s.kbg,
			fx = s.fx,
			id = 99,
			stun = s.stun,
			burn = s.burn,
			limp = s.limp,
			weak = s.weak,
			poison = s.poison,
			leech = s.leech,
			lag = 0.6f
		};
	}

	public void CtThrow(Fighter o, Shot s, int i)
	{
		int num = 0;
		Proj proj = null;
		foreach (Proj item in this.proj)
		{
			if (item.ct == s && item.by == o.id && !item.dead)
			{
				num++;
				proj = proj ?? item;
			}
		}
		if (num >= s.max * (s.both ? 2 : 1) && proj != null)
		{
			proj.dead = true;
			E("ctpoof", proj.x, proj.y, 0f, 0f, o.id);
		}
		int num2 = ((s.both && i == 1) ? (-o.face) : o.face);
		float num3 = (o.Hot > 1f) ? 1.3f : 1f;
		float num4 = ((s.fan != 0f) ? (s.fan * ((float)i - (float)(s.n - 1) / 2f)) : 0f);
		int num5 = ((s.mode == 'G') ? ((tick * 7 + o.id * 5 + (int)o.pct) % 3) : 0);
		if (s.mode == 'G' && num5 == 2)
		{
			o.pct = Mathf.Max(0f, o.pct - 6f);
			E("ctheal", o.x, o.y + 14f, 6f, 0f, o.id);
		}
		this.proj.Add(new Proj
		{
			k = "ct",
			ct = s,
			by = o.id,
			x = o.x + (float)num2 * s.ox,
			y = o.y + s.oy,
			vx = (float)num2 * (s.vx + ((s.mode == 'B') ? (0f - num4) : 0f)) + ((s.mode == 'B') ? (o.vx * 0.25f) : 0f),
			vy = s.vy + num4,
			r = s.r * ((num3 > 1f) ? 1.15f : 1f),
			life = s.life,
			face = num2,
			back = false,
			on = num5,
			ctMul = num3 * o.def.power,
			ctFloor = ((o.Grounded && o.y > 1f) ? o.y : 0f),
			hit = CtHit(s, 1f)
		});
		E("ctshot", o.x + (float)num2 * s.ox, o.y + s.oy, (int)s.mode, 0f, o.id);
	}

	private static readonly Dictionary<string, Shot> rains = new Dictionary<string, Shot>();

	public void CtRain(Fighter o, float x)
	{
		string rain = o.Ct.rain;
		if (!rains.TryGetValue(rain, out var value))
		{
			Shot shot = null;
			foreach (FaunaMove move in o.Ct.moves)
			{
				if (move.shot != null && shot == null)
				{
					shot = move.shot;
				}
			}
			value = (rains[rain] = new Shot
			{
				prop = rain,
				mode = 'B',
				grav = 0.06f,
				r = 7f,
				dmg = 4.6f,
				ang = 78f,
				bkb = 40f,
				kbg = 26f,
				size = ((rain == "prop_iceberg") ? 13f : ((rain == "prop_bloat") ? 13f : ((rain == "prop_summon_circle") ? 15f : 10f))),
				spin = 6f,
				boom = 11f,
				max = 40,
				life = 160,
				fx = shot?.fx ?? Fx.Volt
			});
		}
		proj.Add(new Proj
		{
			k = "ct",
			ct = value,
			by = o.id,
			x = x,
			y = 92f,
			vy = -2.2f,
			r = value.r,
			life = value.life,
			face = o.face,
			ctMul = o.def.power,
			hit = CtHit(value, 1f)
		});
	}

	private void CtBoom(Proj p, Fighter o, float r, float mul)
	{
		p.dead = true;
		E("ctboom", p.x, p.y, r, 0f, o.id, -1, null, p.ct.fx);
		foreach (Fighter item in f)
		{
			if (!Touchable(p, o, item))
			{
				continue;
			}
			float num = item.x - p.x;
			float num2 = item.y + item.Height * 0.5f - p.y;
			if (num * num + num2 * num2 < (r + 3f * item.def.girth) * (r + 3f * item.def.girth))
			{
				CtHurt(p, o, item, (num >= 0f) ? 1 : (-1), mul);
			}
		}
	}

	private void CtHurt(Proj p, Fighter o, Fighter v, float dir, float mul)
	{
		Hit hit = p.hit;
		if (mul != 1f)
		{
			hit = CtHit(p.ct, mul);
		}
		if (p.ct.mode == 'G')
		{
			hit = CtHit(p.ct, (p.on == 1) ? 1.5f : ((p.on == 2) ? 0.5f : 0.9f));
			if (p.on == 0)
			{
				hit.stun = 26;
				hit.kbg = 20f;
			}
		}
		if (v.Shielding)
		{
			v.ShieldHit(null, hit, dir, hit.dmg, proj: true, Kind.Special);
		}
		else
		{
			Strike(o, v, hit, dir, v.x, v.y + 8f, p.ctMul / Mathf.Max(0.1f, o.def.power), Kind.Special, proj: true);
		}
	}

	private void StepCt(Proj p, Fighter o)
	{
		Shot ct = p.ct;
		bool flag = Mathf.Abs(p.x) < W + 3f;
		if (p.age > p.life)
		{
			if (ct.mode == 'F')
			{
				CtBoom(p, o, ct.r, 1f);
				return;
			}
			p.dead = true;
			E("ctpoof", p.x, p.y, 0f, 0f, o.id);
			return;
		}
		if (p.y < -90f || Mathf.Abs(p.x) > W + 160f)
		{
			p.dead = true;
			return;
		}
		if (Walled && Mathf.Abs(p.x) > Wall - 4f)
		{
			p.x = Mathf.Sign(p.x) * (Wall - 4f);
			p.vx = 0f - p.vx;
			p.face = 0f - p.face;
		}
		float num = p.y;
		p.vy -= ct.grav;
		float num2 = p.ctFloor;
		switch (ct.mode)
		{
		case 'Z':
			p.vx *= ((p.age < 34) ? 0.985f : 0.9f);
			p.x += p.vx;
			if (p.age % 20 == 10)
			{
				foreach (Fighter item in f)
				{
					if (!Touchable(p, o, item) || item.Shielding || !CtNear(p, item, p.r))
					{
						continue;
					}
					float num3 = ct.dmg * p.ctMul;
					item.pct += num3;
					item.lastBy = o.id;
					item.lastByTick = tick;
					o.dealt += num3;
					item.CritMark(p.hit, o);
					E("ctpoison", item.x, item.y + 10f, 0f, 0f, item.id);
				}
			}
			return;
		case 'H':
		{
			Fighter fighter = null;
			float num4 = 90f;
			foreach (Fighter item2 in f)
			{
				float num5 = Mathf.Abs(item2.x - p.x) + Mathf.Abs(item2.y + 8f - p.y);
				if (Touchable(p, o, item2) && num5 < num4)
				{
					num4 = num5;
					fighter = item2;
				}
			}
			if (fighter != null && p.age > 8)
			{
				Vector2 vector = new Vector2(fighter.x - p.x, fighter.y + fighter.Height * 0.5f - p.y).normalized * ct.vx;
				p.vx = Mathf.MoveTowards(p.vx, vector.x, 0.07f);
				p.vy = Mathf.MoveTowards(p.vy, vector.y, 0.07f);
			}
			break;
		}
		case 'M':
		case 'R':
		case 'T':
		case 'F':
			if (ct.mode != 'R')
			{
				p.vy -= 0.12f;
			}
			if (p.y + p.vy <= num2 && num >= num2 - 2.5f && flag)
			{
				p.y = num2;
				p.vy = ((ct.hop && ct.mode == 'M') ? 1.15f : 0f);
				p.back = true;
			}
			if (ct.mode == 'R')
			{
				p.r += ct.grow;
			}
			break;
		}
		if (ct.mode != 'T' && ct.mode != 'F')
		{
			p.x += p.vx;
		}
		if (!((ct.mode == 'M' || ct.mode == 'R' || ct.mode == 'T' || ct.mode == 'F') && p.vy == 0f))
		{
			p.y += p.vy;
		}
		if (ct.mode == 'F')
		{
			return;
		}
		if ((ct.mode == 'B' || ct.mode == 'G') && p.vy < 0f && p.y <= 0.8f && num >= -3f && flag)
		{
			p.y = 0.8f;
			if (ct.boom > 0f)
			{
				CtBoom(p, o, ct.boom, 0.8f);
			}
			else
			{
				p.dead = true;
				E("ctpoof", p.x, p.y, 1f, 0f, o.id);
			}
			if (ct.pool)
			{
				CtPool(p, o);
			}
			return;
		}
		if (ct.mode == 'T' && (!p.back || p.age < 26))
		{
			return;
		}
		float num6 = ((ct.mode == 'T') ? (p.r * 0.85f) : p.r);
		foreach (Fighter item3 in f)
		{
			if (!Touchable(p, o, item3) || !CtNear(p, item3, num6))
			{
				continue;
			}
			if (ct.mode == 'T')
			{
				CtBoom(p, o, p.r + 2f, 1f);
				if (ct.poison > 0)
				{
					CtPool(p, o);
				}
				return;
			}
			if (!p.done.Add(item3.id))
			{
				continue;
			}
			float dir = ((Mathf.Abs(p.vx) > 0.1f) ? Mathf.Sign(p.vx) : p.face);
			if (ct.boom > 0f)
			{
				CtBoom(p, o, ct.boom, 1f);
				if (ct.pool)
				{
					CtPool(p, o);
				}
				return;
			}
			CtHurt(p, o, item3, dir, (ct.mode == 'R') ? (1f + (float)p.age * 0.008f) : 1f);
			if (ct.mode == 'P' || ct.mode == 'B' || ct.mode == 'H' || ct.mode == 'G' || ct.mode == 'R')
			{
				p.dead = true;
				E("ctpoof", p.x, p.y, 1f, 0f, o.id);
				if (ct.pool)
				{
					CtPool(p, o);
				}
				return;
			}
		}
	}

	private static bool CtNear(Proj p, Fighter v, float r)
	{
		if (Mathf.Abs(v.x - p.x) < r + 2.6f * v.def.girth)
		{
			return Mathf.Abs(v.y + v.Height * 0.5f - p.y) < r + v.Height * 0.5f;
		}
		return false;
	}

	private static readonly Shot Puddle = new Shot { prop = "", mode = 'Z', r = 9f, dmg = 1.2f, life = 90, max = 9, fx = Fx.Gas, poison = 60 };

	private readonly List<Proj> ctNew = new List<Proj>();

	private void CtPool(Proj p, Fighter o)
	{
		ctNew.Add(new Proj { k = "ct", ct = Puddle, by = o.id, x = p.x, y = Mathf.Max(p.y, 4f), r = Puddle.r, life = Puddle.life, face = p.face, ctMul = o.def.power, hit = CtHit(Puddle, 1f) });
	}

	private void CtFlush()
	{
		if (ctNew.Count > 0)
		{
			proj.AddRange(ctNew);
			ctNew.Clear();
		}
	}
}

public partial class Cpu
{
	private bool ExtraCrit(Fighter T, float dx, float dy, float ax, int dir)
	{
		for (int i = 0; i < 4; i++)
		{
			int num = ((i == 0) ? 3 : ((i == 1) ? 1 : ((i == 2) ? 0 : 2)));
			FaunaMove faunaMove = me.Ct.moves[num];
			Shot shot = faunaMove.shot;
			bool flag;
			float num2 = 0.04f + 0.06f * L;
			switch (faunaMove.kind)
			{
			case 'C':
				flag = T.st == St.Attack && ax < 24f && Mathf.Abs(dy) < 14f;
				num2 *= 1.7f;
				break;
			case 'E':
				flag = ax > 34f && me.pct > 20f && me.Grounded;
				num2 *= 0.5f;
				break;
			case 'W':
				flag = ax < faunaMove.range && Mathf.Abs(dy) < 14f && me.Grounded;
				num2 *= 0.7f;
				break;
			case 'U':
				flag = ax < 14f && dy > -2f && dy < 24f && me.Grounded;
				num2 *= ((dy > 8f) ? 1.3f : 0.35f);
				break;
			case 'Q':
				if (shot.mode == 'T')
				{
					flag = me.Grounded && ax > 16f && !w.proj.Exists((Proj q) => q.ct == shot && q.by == me.id && !q.dead && Mathf.Abs(q.x - me.x) < 26f);
					num2 *= 0.45f;
				}
				else if (shot.mode == 'F')
				{
					flag = me.Grounded && ax < faunaMove.range + 6f && Mathf.Abs(dy) < 16f;
					num2 *= 0.7f;
				}
				else
				{
					flag = ax > 16f && ax < faunaMove.range + 8f && Mathf.Abs(dy) < 16f;
					num2 *= 0.8f;
				}
				break;
			default:
				flag = ax < faunaMove.range + 4f && ax > faunaMove.range * 0.22f && Mathf.Abs(dy) < 11f && me.Grounded && (faunaMove.vel.Length == 0 || Mathf.Abs(me.x + (float)dir * faunaMove.range) < w.W + 12f);
				break;
			}
			if (num == 1 && !me.Grounded)
			{
				flag = false;
			}
			if (flag && Chance(num2))
			{
				if (num == 0 && me.face != dir)
				{
					pad.x = dir;
					return true;
				}
				pad.special = true;
				pad.x = ((num == 1) ? dir : 0);
				pad.y = ((num == 2) ? 1f : ((num == 3) ? (-1f) : 0f));
				return true;
			}
		}
		return false;
	}
}

public partial class GameView
{
	private static readonly Dictionary<string, Mesh> ctMesh = new Dictionary<string, Mesh>();

	private static readonly Color Dirt = new Color(0.45f, 0.32f, 0.2f, 1f);

	private static readonly Color Heal = new Color(0.45f, 1f, 0.55f, 1f);

	public static Mesh CtMesh(string prop)
	{
		if (!ctMesh.TryGetValue(prop, out var value))
		{
			byte[] array = Resources.Read("Props/" + prop + ".msh");
			value = ((array == null) ? null : UnityEngine.Assets.ReadMesh(new BinaryReader(new MemoryStream(array))));
			ctMesh[prop] = value;
		}
		return value;
	}

	private static Color CtFx(Fx fx, Color c)
	{
		switch (fx)
		{
		case Fx.Gas:
			return new Color(0.55f, 0.95f, 0.45f, 1f);
		case Fx.Fire:
			return new Color(1f, 0.55f, 0.15f, 1f);
		case Fx.Ice:
			return new Color(0.75f, 0.94f, 1f, 1f);
		case Fx.Water:
			return new Color(0.4f, 0.8f, 1f, 1f);
		case Fx.Cash:
			return new Color(1f, 0.85f, 0.3f, 1f);
		case Fx.Stone:
			return Dirt;
		default:
			return c;
		}
	}

	private bool CritEvent(Ev e)
	{
		if (e.who < 0 || e.who >= w.f.Count || !(w.f[e.who].Crit || e.k.StartsWith("ct")))
		{
			return false;
		}
		Fighter fighter = w.f[e.who];
		Vector2 v = S(e.x, e.y);
		Color color = (fighter.Crit ? new Color(fighter.def.color.r, fighter.def.color.g, fighter.def.color.b, 1f) : Color.white);
		Critter critter = (fighter.Crit ? fighter.Ct : null);
		switch (e.k)
		{
		case "ifhot":
			Add(1, v, default, 0.4f, 14f, 0.35f, color);
			Burst(v, 14, 12f, 0.12f, color, 3);
			fv[e.who].Flash(color, 1f);
			sfx.Play("k_flash", 0.7f);
			return true;
		case "ifring":
			for (int i = 0; i < 3; i++)
			{
				Add(1, v, default, 0.3f + 0.4f * (float)i, 20f, 0.32f, (i == 1) ? Color.white : color);
			}
			shake = Mathf.Max(shake, 0.25f);
			sfx.Play(critter.smash, 0.8f);
			return true;
		case "ifjet":
			for (int j = 0; j < 2; j++)
			{
				Add(2, v + new Vector2(R(-0.3f, 0.3f), R(-0.3f, 0.3f)), new Vector2((0f - e.p) * R(1f, 3f), R(0f, 2f)), R(0.25f, 0.45f), 0.5f, R(0.2f, 0.35f), (j == 0) ? color : Color.white);
			}
			return true;
		case "ifslam":
			for (int l = 0; l < 2; l++)
			{
				Add(1, v + Vector2.up * 0.2f, default, 0.4f + 0.5f * (float)l, 12f + 10f * e.p, 0.36f, (l == 0) ? Color.white : color);
			}
			Dust(v, 12);
			shake = Mathf.Max(shake, 0.25f + 0.25f * e.p);
			sfx.Play(critter.smash, 1f);
			sfx.Play("o_quake", 0.35f + 0.3f * e.p);
			return true;
		case "ifroar":
			for (int n = 0; n < 4; n++)
			{
				Add(1, v, default, 0.4f + 0.5f * (float)n, 24f, 0.5f, (n % 2 == 0) ? color : Color.white);
			}
			sfx.Play(critter.roar, 1f);
			shake = 0.5f;
			return true;
		case "ifpow":
			sfx.Play("s_punchbig", 0.8f, R(0.9f, 1.1f));
			sfx.Play(critter.swing, 0.6f);
			Add(3, v, default, 0.7f, 6f, 0.14f, Color.white);
			Burst(v, 8, 13f, 0.13f, color, 3);
			shake = Mathf.Max(shake, 0.22f);
			return true;
		case "ctfinish":
			for (int num = 0; num < 4; num++)
			{
				Add(1, v, default, 0.5f + 0.6f * (float)num, 28f, 0.5f, (num % 2 == 0) ? Color.white : color);
			}
			Burst(v, 36, 20f, 0.2f, color, 3);
			Text(critter.word, v + Vector2.up * 2f, 1.2f, color);
			sfx.Play(critter.roar, 0.9f);
			sfx.Play("eruption", 0.7f);
			shake = 0.9f;
			punch = 1f;
			return true;
		case "ctshot":
			sfx.Play(critter.swing, 0.8f, R(0.95f, 1.1f));
			Add(1, v, default, 0.2f, 7f, 0.18f, color);
			return true;
		case "ctpoof":
			Burst(v, 7, 6f, 0.12f, color, 2);
			return true;
		case "ctboom":
		{
			Color color2 = CtFx(e.fx, color);
			Add(1, v, default, 0.3f, e.p * 1.1f, 0.3f, Color.white);
			for (int m = 0; m < 12; m++)
			{
				Add(2, v, new Vector2(R(-9f, 9f), R(-1f, 9f)), 0.5f, 0.8f, R(0.3f, 0.55f), (m % 3 == 0) ? Color.white : color2);
			}
			shake = Mathf.Max(shake, 0.25f);
			sfx.Play((e.fx == Fx.Gas) ? "o_gas" : ((e.fx == Fx.Fire) ? "o_flame" : ((e.fx == Fx.Ice) ? "aw_shatter" : ((e.fx == Fx.Stone) ? "ck_smash" : "o_boom0"))), 0.8f, R(0.95f, 1.1f));
			return true;
		}
		case "ctheal":
			Burst(v, 10, 5f, 0.12f, Heal, 3);
			Text("-" + e.p.ToString("0") + "%", v, 0.7f, Heal);
			sfx.Play("ck_glow1", 0.6f);
			return true;
		case "ctpoison":
			Burst(v, 5, 4f, 0.1f, CtFx(Fx.Gas, color), 2);
			sfx.Play("s_sizzle", 0.25f);
			return true;
		case "ctslow":
			Text("SLOWED", v, 0.65f, CtFx(Fx.Ice, color));
			return true;
		case "ctweak":
			Text("WEAKENED", v, 0.65f, CtFx(Fx.Cash, color));
			return true;
		case "ctdirt":
			for (int num2 = 0; num2 < 4; num2++)
			{
				Add(0, v, new Vector2(R(-4f, 4f), R(2f, 7f)), 0.13f, 0f, R(0.25f, 0.45f), Dirt);
			}
			if (w.tick % 6 == 0)
			{
				sfx.Play("s_drag", 0.4f);
			}
			return true;
		}
		return false;
	}

	private void ExtrasCrit(Fighter q)
	{
		if (!q.dead && q.poisonT > 0 && w.tick % 11 == 0)
		{
			Add(2, S(q.x, q.y) + new Vector2(R(-0.6f, 0.6f), R(0.8f, 1.9f)), new Vector2(0f, 1.4f), 0.16f, 0.2f, 0.5f, CtFx(Fx.Gas, Color.white));
		}
		Color color = new Color(q.def.color.r, q.def.color.g, q.def.color.b, 1f);
		if (q.Crit && !q.dead && q.Overclocked && w.tick % 5 == 0)
		{
			Add(3, S(q.x, q.y) + new Vector2(R(-0.8f, 0.8f), R(0.2f, 1.9f)), new Vector2(0f, R(1f, 3f)), 0.08f, 0f, 0.35f, color);
		}
		FaunaMove art = (q.Crit ? q.Art : null);
		if (art != null && art.beam > 0f && q.ct >= (float)art.hits[0].f0 && q.ct <= (float)(art.hits[0].f1 + 3))
		{
			Vector2 vector = S(q.x + (float)(q.face * 9), q.y + 11f);
			for (int i = 0; i < 14; i++)
			{
				float num = (float)i / 13f * art.beam / 9f;
				ink.Puff(vector + new Vector2((float)q.face * num, 0.06f * Mathf.Sin((float)i + clock * 40f)), 0.42f + 0.1f * Mathf.Sin(clock * 50f + (float)i), (i % 2 == 0) ? color : Color.white, 0.9f, i);
			}
		}
		foreach (Proj item in w.proj)
		{
			if (item.ct == null || item.by != q.id || item.dead)
			{
				continue;
			}
			Shot ct = item.ct;
			Vector2 vector2 = S(item.x, item.y);
			float num2 = Mathf.Clamp01((float)item.age / 8f);
			float num3 = Mathf.Clamp01((float)(item.life - item.age) / 16f);
			if (ct.mode == 'Z')
			{
				Color color2 = (ct.prop == "prop_miasma") ? new Color(0.72f, 0.4f, 1f, 1f) : CtFx(ct.fx, color);
				for (int j = 0; j < 9; j++)
				{
					float f = (float)j * 2.4f + clock * ((j % 2 == 0) ? 0.7f : (-0.5f));
					ink.Puff(vector2 + new Vector2(Mathf.Cos(f), 0.7f * Mathf.Sin(f * 1.3f)) * (item.r / 9f) * (0.25f + 0.09f * (float)(j % 5)), item.r / 9f * (0.36f + 0.05f * (float)(j % 4)), (j % 2 == 0) ? color2 : (color2 * 0.8f), 0.5f * num2 * num3, j * 3);
				}
				if (ct.size <= 0f || ct.prop == "")
				{
					continue;
				}
			}
			Mesh mesh = ((ct.prop == "") ? null : CtMesh(ct.prop));
			if (mesh == null)
			{
				for (int k = 0; k < 5; k++)
				{
					ink.Puff(vector2 + new Vector2(R(-0.2f, 0.2f), R(-0.2f, 0.2f)), item.r / 9f * R(0.5f, 0.9f), (k % 2 == 0) ? CtFx(ct.fx, color) : Color.white, 0.6f * num3, k);
				}
				if (ct.mode == 'V' && w.tick % 3 == 0)
				{
					Add(1, vector2, default, 0.3f, 9f, 0.2f, color);
				}
				continue;
			}
			float num4 = ct.size / 9f * num2 * ((ct.mode == 'R') ? (item.r / ct.r) : 1f);
			float num5 = 0f;
			float num6 = 0f;
			Bounds bounds = mesh.bounds;
			Vector3 pos = new Vector3(vector2.x, vector2.y, -0.25f);
			if (ct.mode == 'M' || ct.mode == 'T' || ct.mode == 'F')
			{
				pos.y += bounds.extents.y * num4;
			}
			if (ct.mode == 'M')
			{
				num5 = 9f * Mathf.Sin((float)item.age * 0.42f);
				pos.y += 0.09f * Mathf.Abs(Mathf.Sin((float)item.age * 0.42f));
			}
			if (ct.mode == 'F' && !ct.flat)
			{
				num4 *= 1f + 0.5f * (float)item.age / (float)item.life + 0.06f * Mathf.Sin((float)item.age * (0.4f + (float)item.age * 0.01f));
			}
			if (ct.mode == 'R')
			{
				num6 = 0f - (float)item.age * 7f * item.face;
			}
			else if (ct.spin != 0f)
			{
				num6 = 0f - (float)item.age * ct.spin * item.face;
			}
			else if (ct.point || ct.prop == "arrow")
			{
				num5 = Mathf.Atan2(item.vy, Mathf.Abs(item.vx)) * 57.29578f * item.face;
			}
			Quaternion q2 = Quaternion.Euler(0f, 0f, num5 + num6) * Quaternion.Euler(0f, (item.face > 0f) ? 90 : (-90), 0f);
			if (ct.flat)
			{
				q2 = Quaternion.Euler(-14f, clock * 90f, 0f);
				if (w.tick % 3 == 0)
				{
					Add(2, vector2 + new Vector2(R(-1f, 1f), 0.1f), new Vector2(0f, R(2f, 5f)), 0.25f, 0.3f, 0.35f, color);
				}
			}
			Graphics.DrawMesh(mesh, Matrix4x4.TRS(pos, q2, Vector3.one * num4), MeshKit.Toon, 0);
			if (ct.mode != 'T' && ct.mode != 'M' && w.tick % 3 == 0)
			{
				Add(2, vector2, new Vector2(R(-0.5f, 0.5f), R(-0.3f, 0.6f)), 0.2f, 0.4f, 0.28f, CtFx(ct.fx, color));
			}
		}
	}

	private void CrashesCrit(Fighter s, Vector2 me)
	{
		if (w.freeze <= 0)
		{
			return;
		}
		float num = Mathf.Clamp01(s.ct / 14f);
		Color color = s.def.color;
		back.Clear();
		back.z = 0f;
		back.Quad(new Vector2(-60f, -40f), new Vector2(-60f, 40f), new Vector2(60f, 40f), new Vector2(60f, -40f), color * 0.16f + new Color(0f, 0f, 0f, 1f));
		for (int i = 0; i < 24; i++)
		{
			float f = (float)i * (float)Math.PI / 12f + clock * 0.25f;
			float f2 = f + (float)Math.PI / 24f;
			back.Quad(Vector2.zero, new Vector2(Mathf.Cos(f), Mathf.Sin(f)) * 60f, new Vector2(Mathf.Cos(f2), Mathf.Sin(f2)) * 60f, Vector2.zero, color * ((i % 2 == 0) ? 0.5f : 0.36f) + new Color(0f, 0f, 0f, 1f));
		}
		back.Disc(Vector2.zero, 4.4f * num, new Color(1f, 1f, 1f, 1f), 48);
		back.Disc(Vector2.zero, 4.1f * num, color * 0.75f + new Color(0f, 0f, 0f, 1f), 48);
		back.Ring(Vector2.zero, 3.4f * num, 0.16f, Color.white, 48);
		back.Upload();
		Graphics.DrawMesh(back.mesh, Matrix4x4.Translate(new Vector3(me.x, me.y + 1.2f, 14f)), fx, 0);
	}
}

public static partial class Bank
{
	private static void CritterSounds()
	{
		for (int i = 0; i < CtDex.All.Length; i++)
		{
			Critter critter = CtDex.All[i];
			string p = critter.id + ".";
			string v = "CT" + critter.no + "_";
			string voice = v + "atk1," + v + "atk2," + v + "atk3," + v + "atk4";
			foreach (string item in new string[9] { "Jab1", "Jab2", "Jab3", "UpTilt", "ForwardAir", "UpAir", "DownTilt", "ForwardTilt", "NeutralAir" })
			{
				A(p + item, null, critter.swing + ":.5:1.15", voice, 0.3f);
			}
			foreach (string item2 in new string[3] { "BackAir", "DownAir", "DashAttack" })
			{
				A(p + item2, null, "s_whifbig:.55", voice, 0.45f);
			}
			A(p + "ForwardSmash", "s_whifbig:.4:.8", critter.smash + ":.8", v + "atk4", 0.9f);
			A(p + "UpSmash", "s_whifbig:.4:.9", critter.smash + ":.7:1.15", v + "atk3", 0.9f);
			A(p + "DownSmash", "s_whifbig:.4:.7", critter.smash + ":.7:.9", v + "atk4", 0.9f);
			A(p + "Grab", null, "s_whif:.5");
			A(p + "Throw", null, "s_whifbig:.6");
			string[] array = new string[4] { "neutral", "side", "up", "down" };
			for (int j = 0; j < 4; j++)
			{
				A(p + "mv_" + critter.moves[j].id, null, critter.swing + ":.6", v + array[j], 1f);
			}
		}
	}
}

/// the texts and clips of the lore screen
public partial class App
{
	private static string[] WithCritters(string[] a, Func<Critter, string> of)
	{
		return a.Concat(CtDex.All.Select(of)).ToArray();
	}

	private static Clip[][] WithCritters(Clip[][] a)
	{
		return a.Concat(CtDex.All.Select((Critter q) => q.moves.Select((FaunaMove m) => new Clip(m.name, m.desc)).ToArray())).ToArray();
	}

	/// their clips are named after them: Lore/CurlyTail_0.mp4
	private static string CtClip(int k, int c)
	{
		int num = Defs.Roster[k] - Defs.CtFirst;
		return (num < 0 || num >= CtDex.All.Length) ? null : (Application.streamingAssetsPath + $"/Lore/{CtDex.All[num].id}_{c}.mp4");
	}
}
