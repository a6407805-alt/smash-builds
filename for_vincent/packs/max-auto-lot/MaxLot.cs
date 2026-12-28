using System;
using System.Collections.Generic;
using UnityEngine;

namespace SMASH;

/// MAX'S AUTO LOT
public partial class Stage
{
	public static ExtraMap MaxLotMap() => new ExtraMap
	{
		name = "MAX'S AUTO LOT",
		note = "Car lifts, a crane, and test drives that do not stop",
		tune = "music_stage",
		wide = 110f,
		cars = true,
		plats = (World w) =>
		{
			// two car lifts, and a car hanging from a crane that swings across
			w.plats.Add(new Plat { x = -64f, y = 28f, hw = 24f });
			w.plats.Add(new Plat { x = 64f, y = 28f, hw = 24f });
			w.plats.Add(new Plat { x = 0f, y = 55f, hw = 21f, mx = 40f, spd = 0.006f });
		},
		build = (Stage s) => s.MaxLot()
	};

	private void MaxLot()
	{
		Color asphalt = C("4A5162");
		Color asphalt2 = C("555D70");
		Color line = C("F6F3E8");
		Color wall = C("C9C3B4");
		Color wall2 = C("9E9788");
		Color navy = C("23407E");
		Color teal = C("1FA7A0");
		Color orange = C("FF8A2B");
		Color white = C("FBF7EC");
		Color steel = C("7C8799");
		Color dark = C("20242F");
		Color glass = C("9ED8EA");
		float w = 110f / 9f;
		MeshKit m = new MeshKit { ink = 1.6f };
		m.Box(new Vector3(0f, -0.3f, 0f), new Vector3(w * 2f, 0.6f, 8.4f), white, asphalt);
		m.ink = 0f;
		for (int i = 0; i < 6; i++)
		{
			m.Box(new Vector3(-w + 1.6f + (float)i * 4.2f, 0.006f, 0f), new Vector3(2.1f, 0.012f, 8.3f), asphalt2);
		}
		for (int j = 0; j <= 8; j++)
		{
			m.Box(new Vector3(-w + 0.8f + (float)j * (w * 2f - 1.6f) / 8f, 0.014f, 2.4f), new Vector3(0.12f, 0.02f, 3.4f), line);
		}
		m.Box(new Vector3(0f, 0.014f, -3.4f), new Vector3(w * 2f - 0.4f, 0.02f, 0.16f), C("FFC93C"));
		for (int k = 0; k < 16; k++)
		{
			m.Box(new Vector3(-w + (float)k * w / 8f + w / 16f, -0.3f, -4.22f), new Vector3(w / 16f, 0.6f, 0.05f), (k % 2 == 0) ? orange : teal);
		}
		m.ink = 1.6f;
		// the parking garage underneath
		for (int l = 0; l < 8; l++)
		{
			float y = -1.5f - (float)l * 3.4f;
			m.Box(new Vector3(0f, y, 0f), new Vector3(w * 2f - 1.2f, 0.9f, 7.6f), (l % 2 == 0) ? wall : wall2);
			m.Box(new Vector3(0f, y - 1.6f, 1.6f), new Vector3(w * 2f - 2.4f, 2.6f, 4f), dark);
			for (int n = 0; n < 6; n++)
			{
				m.Box(new Vector3(-w + 1.4f + (float)n * (w * 2f - 2.8f) / 5f, y - 1.7f, -3.1f), new Vector3(0.7f, 2.6f, 0.7f), wall);
			}
			m.glow = 1f;
			for (int n2 = 0; n2 < 5; n2++)
			{
				m.Box(new Vector3(-w + 3.6f + (float)n2 * (w * 2f - 2.8f) / 5f, y - 0.62f, -1.4f), new Vector3(1.5f, 0.1f, 0.3f), C("FFEFB0"));
			}
			m.glow = 0f;
		}
		m.Make("lot", transform);
		for (int c = 0; c < 4; c++)
		{
			Parked(1 + c % 5, new Vector3(-w + 3.6f + (float)c * 5.2f, -4.45f, -1.6f), 8f + (float)(c * 30), 0.9f);
			Parked(2 + c % 4, new Vector3(-w + 5.2f + (float)c * 4.6f, -7.85f, -1.6f), 172f, 0.9f);
		}
		// platforms
		for (int p = 1; p < 4; p++)
		{
			float hw = ((p == 3) ? 21f : 24f) / 9f;
			MeshKit q = new MeshKit { ink = 1.5f };
			q.Box(new Vector3(0f, -0.14f, 0.3f), new Vector3(hw * 2f, 0.28f, 3.8f), (p == 3) ? C("FFC93C") : orange, steel);
			q.ink = 0f;
			for (int s = 0; s < 8; s++)
			{
				q.Quad(new Vector3(-hw + (float)s * hw / 4f, -0.27f, -1.62f), new Vector3(-hw + (float)s * hw / 4f + 0.18f, -0.01f, -1.62f), new Vector3(-hw + (float)s * hw / 4f + 0.45f, -0.01f, -1.62f), new Vector3(-hw + (float)s * hw / 4f + 0.27f, -0.27f, -1.62f), dark);
			}
			q.ink = 1.5f;
			if (p < 3)
			{
				q.Box(new Vector3(0f, -1.6f, 1.3f), new Vector3(0.7f, 2.9f, 0.7f), steel);
				q.Box(new Vector3(0f, -2.9f, 1.3f), new Vector3(2.4f, 0.35f, 1.6f), dark);
			}
			else
			{
				for (int e = -1; e <= 1; e += 2)
				{
					Vector3 a = new Vector3((float)e * (hw - 0.3f), 0f, 1.9f);
					Vector3 b = new Vector3(0f, 4.6f, 1.9f);
					q.Quad(a - Vector3.right * 0.05f, b - Vector3.right * 0.05f, b + Vector3.right * 0.05f, a + Vector3.right * 0.05f, dark);
				}
				q.Box(new Vector3(0f, 4.8f, 1.9f), new Vector3(0.6f, 0.6f, 0.4f), C("FFC93C"));
				q.Box(new Vector3(0f, 20f, 1.9f), new Vector3(0.12f, 30f, 0.12f), dark);
			}
			plat[p] = q.Make("platform" + p, transform).transform;
		}
		// the dealership behind, one step down
		MeshKit g = new MeshKit { ink = 0f };
		g.Quad(new Vector3(-90f, -3f, 6f), new Vector3(-90f, -3f, 60f), new Vector3(90f, -3f, 60f), new Vector3(90f, -3f, 6f), C("6B7386"));
		g.Quad(new Vector3(-90f, -40f, 6f), new Vector3(-90f, -3f, 6f), new Vector3(90f, -3f, 6f), new Vector3(90f, -40f, 6f), C("8C8678"));
		for (int r = 0; r < 26; r++)
		{
			g.Box(new Vector3(-37f + (float)r * 3f, -2.98f, 10.5f), new Vector3(0.14f, 0.02f, 5f), line);
		}
		g.ink = 2f;
		g.Box(new Vector3(0f, 1.6f, 25f), new Vector3(46f, 9.2f, 10f), white);
		g.Box(new Vector3(0f, 6.4f, 24.8f), new Vector3(47f, 0.9f, 11f), teal);
		g.Box(new Vector3(-9f, 4.4f, 22f), new Vector3(13f, 14.8f, 8f), navy);
		g.Box(new Vector3(-9f, 12.1f, 22f), new Vector3(13.8f, 0.8f, 8.8f), orange);
		for (int x = 0; x < 6; x++)
		{
			g.Box(new Vector3(2.6f + (float)x * 3.5f, 0.6f, 19.9f), new Vector3(3f, 5.4f, 0.3f), glass);
			g.ink = 0f;
			g.Quad(new Vector3(1.6f + (float)x * 3.5f, -1.6f, 19.7f), new Vector3(2.6f + (float)x * 3.5f, 3.2f, 19.7f), new Vector3(3.1f + (float)x * 3.5f, 3.2f, 19.7f), new Vector3(2.1f + (float)x * 3.5f, -1.6f, 19.7f), C("E4F8FF"));
			g.ink = 2f;
		}
		g.Box(new Vector3(-9f, 0.2f, 17.9f), new Vector3(5f, 6f, 0.3f), glass);
		g.Box(new Vector3(-9f, 0.2f, 17.7f), new Vector3(0.16f, 6f, 0.2f), white);
		// service doors
		g.Box(new Vector3(-19.4f, 0f, 19.9f), new Vector3(5.4f, 5.8f, 0.3f), steel);
		for (int s2 = 0; s2 < 5; s2++)
		{
			g.Box(new Vector3(-19.4f, -2f + (float)s2 * 1.1f, 19.7f), new Vector3(5f, 0.12f, 0.1f), dark);
		}
		int[] sides = new int[2] { -1, 1 };
		foreach (int e2 in sides)
		{
			Lamp(g, (float)e2 * 16f, -3f, 8f, 12f, steel);
			Lamp(g, (float)e2 * 30f, -3f, 13f, 12f, steel);
		}
		// pennants between the lamp posts
		g.ink = 0.6f;
		Color[] flag = new Color[4] { orange, teal, C("FFC93C"), white };
		for (int f = 0; f < 30; f++)
		{
			float u = (float)f / 30f;
			float u2 = (float)(f + 1) / 30f;
			Vector3 a2 = new Vector3(-16f + 32f * u, 8.6f - 2.6f * Mathf.Sin(u * (float)Math.PI), 8f);
			Vector3 b2 = new Vector3(-16f + 32f * u2, 8.6f - 2.6f * Mathf.Sin(u2 * (float)Math.PI), 8f);
			g.Tri(a2, b2, (a2 + b2) / 2f + Vector3.down * 0.95f, flag[f % 4]);
			g.Tri(b2, a2, (a2 + b2) / 2f + Vector3.down * 0.95f, flag[f % 4]);
		}
		// skyline and clouds
		System.Random random = new System.Random(21);
		g.ink = 2.4f;
		for (int h = 0; h < 22; h++)
		{
			float x2 = -80f + (float)h * 7.6f;
			float h2 = 6f + (float)random.NextDouble() * 13f;
			g.Box(new Vector3(x2, -3f + h2 / 2f, 52f + (float)(h % 2) * 5f), new Vector3(6.4f, h2, 5f), (h % 3 == 0) ? C("A9C4D8") : ((h % 3 == 1) ? C("BCD3E2") : C("97B5CC")));
		}
		g.ink = 0f;
		g.glow = 0.4f;
		for (int c2 = 0; c2 < 9; c2++)
		{
			for (int c3 = 0; c3 < 3; c3++)
			{
				g.Box(new Vector3(-88f + (float)c2 * 22f + (float)c3 * 3.5f, 24f + (float)(c2 * 5 % 4) * 5f + (float)c3 * 1.1f - (float)(c3 * c3) * 0.6f, 100f), new Vector3(13f - (float)c3 * 2.4f, 1.9f, 0.2f), white);
			}
		}
		g.Make("dealership", transform);
		for (int k4 = 0; k4 < 12; k4++)
		{
			Parked(1 + k4 * 3 % 5, new Vector3(-35.5f + (float)k4 * 6f, -3f, 10.5f), (k4 % 2 == 0) ? 90f : (-90f), 0.95f);
		}
		Sign("MAX'S", new Vector3(-9f, 9.5f, 17.5f), 0.27f, C("FFD23E"));
		Sign("AUTO LOT", new Vector3(-9f, 6.5f, 17.5f), 0.17f, Color.white);
		Sign("NO HAGGLE.  JUST HITS.", new Vector3(11.4f, 5f, 19.4f), 0.13f, C("23407E"));
		TubeMan(new Vector3(-20.5f, -3f, 8.6f), C("FF4F5E"), C("C92B44"), 1.45f);
		TubeMan(new Vector3(20.5f, -3f, 8.6f), C("3BC46B"), C("1F9150"), 1.45f);
		Sky(new Color(1f, 0.97f, 0.9f), new Vector3(46f, 34f, 0f), new Color(0.72f, 0.86f, 0.95f), 60f, 260f, "2E7FD6", "8CCBF2", "E6F6FF");
	}
}
