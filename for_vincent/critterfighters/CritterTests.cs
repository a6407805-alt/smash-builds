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

	public static void Matches(int n)
	{
		int[] win = new int[15];
		int[] all = new int[15];
		int bad = 0;
		Dictionary<string, float> dmg = new Dictionary<string, float>();
		for (int c = 0; c < 15; c++)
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
