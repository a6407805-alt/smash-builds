using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace SMASH;

/// developer tools for the critters: every move on a dummy, and matches against everybody
public static class CritterTests
{
	public static void Moves()
	{
		int num = 0;
		for (int c = 0; c < CtDex.All.Length; c++)
		{
			string line = "";
			string[] names = Defs.All[Defs.CtFirst + c].moves.Keys.Where((string q) => q != "Throw" && q != "Grab").ToArray();
			foreach (string mv in names)
			{
				float best = 0f;
				string bad = "";
				foreach (float gap in new float[] { 8f, 12f, 16f, 22f, 34f })
				{
					World world = new World(new Rules { seed = 5u, stocks = 9, map = 2, hazards = false });
					world.Add(Defs.CtFirst + c, cpu: true, 8, 0, "a");
					world.Add(6, cpu: true, 8, 1, "b");
					world.Begin();
					world.countdown = 0;
					world.nextOrb = world.nextItem = 99999;
					Pad[] pads = new Pad[2];
					Fighter a = world.f[0];
					Fighter b = world.f[1];
					try
					{
						for (int i = 0; i < 260; i++)
						{
							if (i == 30)
							{
								float dir = mv == "BackAir" ? -1f : 1f;
								a.x = -10f;
								b.x = -10f + gap * dir;
								a.y = b.y = 0f;
								a.face = 1;
								b.face = -1;
								a.vx = b.vx = 0f;
								b.pct = 0f;
								if (mv.EndsWith("Air"))
								{
									a.plat = -1;
									a.y = mv == "DownAir" ? 16f : 1f;
									a.vy = mv == "DownAir" ? 0.6f : 1.2f;
									if (mv == "UpAir")
									{
										b.plat = -1;
										b.y = 24f;
										b.vy = 0.8f;
									}
								}
								if (mv == "UpTilt" || mv == "UpSmash")
								{
									b.x = a.x + gap * 0.3f;
								}
								a.CritTest(mv);
							}
							if (i > 30 && mv.StartsWith("mv_") && a.Art != null && a.Art.kind == 'C' && i == 40)
							{
								b.CritTest("Jab3");
							}
							world.countdown = 0;
							world.Step(pads);
							world.ev.Clear();
							if (float.IsNaN(a.x) || float.IsNaN(b.x))
							{
								bad = "NaN";
							}
						}
						if (a.st == St.Attack && a.move != null && a.move.name == mv)
						{
							bad += " stuck";
						}
					}
					catch (Exception ex)
					{
						bad = "CRASH " + ex.ToString().Split('\n').Take(3).Aggregate((string p, string q) => p + q);
					}
					best = Mathf.Max(best, b.pct);
				}
				FaunaMove art = FaunaDex.By(mv);
				if (best <= 0f && !(art != null && art.heal > 0f))
				{
					bad += " no damage";
				}
				if (bad != "")
				{
					num++;
				}
				line += $"  {mv.Replace("mv_ct_" + CtDex.All[c].id, "S")} {best:0.0}{(bad != "" ? " [" + bad + "]" : "")}";
			}
			Debug.Log("PIG " + CtDex.All[c].id + line);
		}
		Debug.Log("PIG CRITTER MOVES problems: " + num);
	}

	/// somebody (a person, no buttons pressed) grabs a CPU: does it end by itself, and does every throw work?
	public static void Grabs()
	{
		int bad = 0, runs = 0, sum = 0, cnt = 0, quick = 0;
		string[] how = { "idle", "F", "B", "U", "D", "mash", "punch" };
		Dictionary<string, int> fails = new Dictionary<string, int>();
		string first = null;
		for (int a = 0; a < Defs.All.Length; a++)
		for (int b = 0; b < Defs.All.Length; b++)
		{
			if (a < Defs.CtFirst && b < Defs.CtFirst) continue;
			for (int k = 0; k < how.Length; k++)
			for (int lit = 0; lit < 2; lit++)
			{
				string res = "";
				int took = -1;
				try
				{
					World w = new World(new Rules { seed = 5u, stocks = 9, map = 2, hazards = false });
					w.Add(a, cpu: false, 8, 0, "a");
					w.Add(b, cpu: true, 8, 1, "b");
					w.Begin();
					w.nextOrb = w.nextItem = 99999;
					Fighter p = w.f[0], q = w.f[1];
					Pad[] pads = new Pad[2];
					Cpu brain = new Cpu(q);
					for (int i = 0; i < 40; i++) { w.countdown = 0; w.Step(pads); w.ev.Clear(); }
					p.x = 0f; q.x = 9f; p.y = q.y = 0f; p.face = 1; q.face = -1; p.vx = q.vx = 0f; q.pct = 34f; p.pct = 72f;
					if (lit == 1) q.crash = true;
					bool got = p.GrabTest(q);
					if (!got) continue;
					runs++;
					for (int i = 0; i < 900; i++)
					{
						Pad d = default(Pad);
						if (i > 12)
						{
							int f = p.face;
							if (k == 1) d.x = f; else if (k == 2) d.x = -f; else if (k == 3) d.y = 1f; else if (k == 4) d.y = -1f;
							else if (k == 5) d.attack = i % 6 == 0;
							else if (k == 6) d.special = i % 6 == 0;
							if (k >= 1 && k <= 4 && i > 40) d = default(Pad);
						}
						pads[0] = d;
						pads[1] = brain.Think();
						w.countdown = 0;
						w.Step(pads); w.ev.Clear();
						if (q.st != St.Held && p.st != St.Holding) { took = i; if (k == 0) { sum += i; cnt++; if (i < 20) quick++; if (i > 400) Debug.Log(Defs.All[a].id + ">" + Defs.All[b].id + " " + i); } break; }
					}
					if (took < 0) res = "STUCK " + p.st + "/" + q.st + " grip " + q.Grip + " t " + p.t + "/" + q.t;
				}
				catch (Exception ex) { res = "CRASH " + string.Join(" ", ex.ToString().Split('\n').Take(4)); }
				if (res != "")
				{
					bad++;
					string key = Defs.All[a].id + " " + how[k] + " " + res.Substring(0, 5);
					fails[key] = fails.TryGetValue(key, out int n0) ? n0 + 1 : 1;
					if (first == null || bad < 8) Debug.Log(Defs.All[a].id + " grabs " + Defs.All[b].id + " " + how[k] + " lit" + lit + ": " + res);
				}
			}
		}
		foreach (KeyValuePair<string, int> kv in fails.OrderByDescending((KeyValuePair<string, int> z) => z.Value).Take(60)) Debug.Log(kv.Key + " x" + kv.Value);
		Debug.Log("idle avg " + sum / Mathf.Max(1, cnt) + " quick " + quick + "/" + cnt);
		Debug.Log("grabs " + runs + " bad " + bad);
	}

	/// a sloppy human (grabs a lot, random buttons) against the CPU: does anybody ever get stuck?
	public static void Stuck(int n)
	{
		Dictionary<string, int> found = new Dictionary<string, int>();
		int games = 0, errs = 0;
		for (int g = 0; g < n; g++)
		{
			System.Random r = new System.Random(g * 7 + 1);
			int a = Defs.CtFirst + r.Next(15);
			int b = g % 3 == 0 ? 33 : g % 3 == 1 ? Defs.CtFirst + r.Next(15) : r.Next(Defs.All.Length);
			World w = new World(new Rules { seed = (uint)(g + 1), stocks = 3, map = r.Next(8), hazards = true });
			w.Add(a, cpu: false, 8, 0, "a");
			w.Add(b, cpu: true, 3 + r.Next(7), 1, "b");
			w.Begin();
			w.countdown = 0;
			Cpu brain = new Cpu(w.f[1]);
			Pad[] pads = new Pad[2];
			Pad d = default(Pad);
			int left = 0;
			games++;
			int[] still = new int[2];
			string[] last = new string[2];
			string[] trail = new string[2] { "", "" };
			for (int i = 0; i < 60 * 150 && !w.over; i++)
			{
				if (left-- <= 0)
				{
					d = default(Pad);
					left = 2 + r.Next(22);
					Fighter q = w.f[1], p = w.f[0];
					int roll = r.Next(12);
					if (roll < 5) d.x = Mathf.Sign(q.x - p.x);
					else if (roll < 7) d.x = r.Next(3) - 1;
					if (r.Next(5) == 0) d.y = r.Next(3) - 1;
					switch (r.Next(9)) { case 0: case 1: d.grab = true; break; case 2: d.attack = true; break; case 3: d.special = true; break; case 4: d.jump = true; break; case 5: d.shield = true; break; }
				}
				pads[0] = d;
				try
				{
					pads[1] = brain.Think();
					w.Step(pads);
				}
				catch (Exception ex)
				{
					errs++;
					string k = "ERR " + string.Join(" ", ex.ToString().Split('\n').Take(4));
					found[k] = found.TryGetValue(k, out int z) ? z + 1 : 1;
					break;
				}
				w.ev.Clear();
				bool hit = false;
				for (int j = 0; j < 2; j++)
				{
					Fighter q = w.f[j];
					string now = q.st + ":" + (q.st == St.Attack ? q.move?.name : "");
					if (now != last[j]) { trail[j] = (trail[j] + " > " + now); if (trail[j].Length > 160) trail[j] = trail[j].Substring(trail[j].Length - 160); last[j] = now; still[j] = 0; }
					else if (w.freeze <= 0) still[j]++;
					if (still[j] == 900 && !q.dead && q.st != St.Shield && !(j == 0 && (q.st == St.Idle || q.st == St.Ledge)))
					{
						string k = q.def.id + (j == 0 ? "(me) " : "(cpu) ") + now + " vs " + w.f[1 - j].def.id;
						if (!found.ContainsKey(k) && found.Count < 25) Debug.Log("STUCK g" + g + " tick " + w.tick + " " + k + " clip " + q.animName + " t" + q.t + " ct" + q.ct + " stun" + q.stun + " hl" + q.hitlag + " trail" + trail[j]);
						found[k] = found.TryGetValue(k, out int z) ? z + 1 : 1;
						hit = true;
					}
				}
				if (hit) break;
			}
		}
		foreach (KeyValuePair<string, int> kv in found.OrderByDescending((KeyValuePair<string, int> z) => z.Value).Take(40)) Debug.Log(kv.Value + "x " + kv.Key);
		Debug.Log("stuck test games " + games + " errors " + errs + " kinds " + found.Count);
	}

	public static void Matches(int n)
	{
		int[] win = new int[CtDex.All.Length];
		int[] all = new int[CtDex.All.Length];
		int bad = 0;
		Dictionary<string, float> dmg = new Dictionary<string, float>();
		for (int c = 0; c < CtDex.All.Length; c++)
		{
			foreach (int foe in Defs.Roster)
			{
				if (foe == Defs.CtFirst + c)
				{
					continue;
				}
				for (int j = 0; j < n; j++)
				{
					World world = new World(new Rules { seed = (uint)(j * 31 + foe * 7 + c * 101 + 5), stocks = 3, wombo = true, map = (j + c + foe) % 8 });
					world.Add(Defs.CtFirst + c, cpu: true, 8, 0, "a");
					world.Add(foe, cpu: true, 8, 1, "b");
					try
					{
						Cpu[] cpu = new Cpu[2] { new Cpu(world.f[0]), new Cpu(world.f[1]) };
						world.Begin();
						world.countdown = 0;
						Pad[] pads = new Pad[2];
						int t = 0;
						while (!world.over && t++ < 60 * 420)
						{
							pads[0] = cpu[0].Think();
							pads[1] = cpu[1].Think();
							world.Step(pads);
							world.ev.Clear();
							if (float.IsNaN(world.f[0].x) || float.IsNaN(world.f[1].x))
							{
								throw new Exception("NaN");
							}
						}
						all[c]++;
						if (world.winner == 0)
						{
							win[c]++;
						}
					}
					catch (Exception ex)
					{
						if (bad++ < 6)
						{
							Debug.Log("PIG CRASHED " + CtDex.All[c].id + " vs " + Defs.All[foe].id + " " + ex);
						}
					}
				}
			}
			Debug.Log($"PIG {CtDex.All[c].id,-20} {win[c]}/{all[c]} = {100f * win[c] / Mathf.Max(1, all[c]):0}%");
		}
		Debug.Log("PIG CRITTER MATCHES " + all.Sum() + ", errors " + bad);
	}
}

public partial class Fighter
{
	public void CritTest(string mv)
	{
		hotMove = false;
		Attack(mv);
	}
}
