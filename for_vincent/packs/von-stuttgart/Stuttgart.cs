using System;
using System.Collections.Generic;
using UnityEngine;

namespace SMASH;

/// VON STUTTGART MOTORS
public partial class Stage
{
	public static ExtraMap StuttgartMap() => new ExtraMap
	{
		name = "VON STUTTGART MOTORS",
		note = "Midnight luxury: a sliding top step, and valets in a hurry",
		tune = "m_roof",
		wide = 102f,
		cars = true,
		plats = (World w) =>
		{
			// a staircase of glass, the top step slides
			w.plats.Add(new Plat { x = -56f, y = 26f, hw = 21f });
			w.plats.Add(new Plat { x = 56f, y = 26f, hw = 21f });
			w.plats.Add(new Plat { x = 0f, y = 52f, hw = 19f, mx = 62f, spd = 0.0045f });
		},
		build = (Stage s) => s.Stuttgart()
	};

	private void Stuttgart()
	{
		Color black = C("1B1D26");
		Color black2 = C("282B38");
		Color silver = C("BFC6D4");
		Color silver2 = C("8D95A8");
		Color gold = C("E8C27A");
		Color warm = C("FFE2A0");
		Color glass = C("30405E");
		float w = 102f / 9f;
		MeshKit m = new MeshKit { ink = 1.5f };
		m.Box(new Vector3(0f, -0.28f, 0f), new Vector3(w * 2f, 0.56f, 8.4f), silver, black2);
		m.ink = 0f;
		for (int i = 0; i < 12; i++)
		{
			for (int j = 0; j < 4; j++)
			{
				if ((i + j) % 2 == 0)
				{
					m.Box(new Vector3(-w + ((float)i + 0.5f) * w / 6f, 0.006f, -3.15f + (float)j * 2.1f), new Vector3(w / 6f, 0.012f, 2.1f), C("353A4C"));
				}
			}
		}
		m.glow = 1f;
		m.Box(new Vector3(0f, 0.015f, -4.02f), new Vector3(w * 2f, 0.03f, 0.12f), warm);
		m.glow = 0f;
		m.ink = 1.5f;
		m.Box(new Vector3(0f, -1.2f, 0f), new Vector3(w * 2f - 0.8f, 1.3f, 7.8f), black);
		m.Box(new Vector3(0f, -20f, 0.4f), new Vector3(w * 2f - 3f, 36f, 6.4f), glass);
		for (int k = 0; k <= 9; k++)
		{
			m.Box(new Vector3(-w + 1.6f + (float)k * (w * 2f - 3.2f) / 9f, -20f, -2.95f), new Vector3(0.24f, 36f, 0.4f), silver2);
		}
		System.Random random = new System.Random(5);
		m.ink = 0f;
		m.glow = 1f;
		for (int l = 0; l < 9; l++)
		{
			for (int n = 0; n < 9; n++)
			{
				if (random.NextDouble() < 0.55)
				{
					m.Box(new Vector3(-w + 1.6f + ((float)n + 0.5f) * (w * 2f - 3.2f) / 9f, -3.6f - (float)l * 2.7f, -2.85f), new Vector3(1.7f, 1.7f, 0.06f), (random.NextDouble() < 0.7) ? warm : C("A9D4FF"));
				}
			}
		}
		m.glow = 0f;
		m.Make("tower", transform);
		for (int p = 1; p < 4; p++)
		{
			float hw = ((p == 3) ? 19f : 21f) / 9f;
			MeshKit q = new MeshKit { ink = 1.4f };
			q.Box(new Vector3(0f, -0.12f, 0f), new Vector3(hw * 2f, 0.24f, 3f), silver, C("5B6684"));
			q.glow = 1f;
			q.Box(new Vector3(0f, -0.29f, 0f), new Vector3(hw * 2f - 0.3f, 0.08f, 2.7f), (p == 3) ? C("A9D4FF") : warm);
			q.glow = 0f;
			if (p < 3)
			{
				q.Box(new Vector3(0f, -1.55f, 1.2f), new Vector3(0.5f, 2.6f, 0.5f), silver2);
			}
			plat[p] = q.Make("platform" + p, transform).transform;
		}
		// the hall behind: tall columns, a gallery, light bars
		MeshKit g = new MeshKit { ink = 2f };
		g.Box(new Vector3(0f, 7f, 22f), new Vector3(52f, 22f, 4f), black);
		g.Box(new Vector3(0f, -2.4f, 14f), new Vector3(52f, 0.8f, 14f), black2);
		for (int x = 0; x < 8; x++)
		{
			float px = -24.5f + (float)x * 7f;
			g.Box(new Vector3(px, 7f, 18.6f), new Vector3(1.1f, 21f, 1.1f), silver);
			g.Box(new Vector3(px, -1.6f, 18.6f), new Vector3(1.8f, 0.8f, 1.8f), silver2);
			if (x < 7)
			{
				g.Box(new Vector3(px + 3.5f, 4.2f, 19.9f), new Vector3(5f, 11.4f, 0.2f), glass);
				g.ink = 0f;
				g.glow = 1f;
				g.Box(new Vector3(px + 3.5f, 13.4f, 19.7f), new Vector3(4.6f, 0.22f, 0.2f), warm);
				g.Box(new Vector3(px + 1.1f, 4.2f, 19.7f), new Vector3(0.12f, 11f, 0.1f), C("A9D4FF"));
				g.glow = 0f;
				g.ink = 2f;
			}
		}
		g.Box(new Vector3(0f, 17.8f, 18.4f), new Vector3(54f, 1f, 3f), silver);
		g.Box(new Vector3(0f, 9f, 17.6f), new Vector3(24f, 3.6f, 0.6f), black2);
		g.Box(new Vector3(0f, 10.9f, 17.5f), new Vector3(24.6f, 0.24f, 0.9f), gold);
		g.Box(new Vector3(0f, 7.1f, 17.5f), new Vector3(24.6f, 0.24f, 0.9f), gold);
		// the podium with the car nobody can afford
		g.M = Matrix4x4.Translate(new Vector3(0f, -2f, 11.4f));
		g.Lathe(28, (4.6f, 0f, silver2), (4.6f, 0.7f, silver2), (4.1f, 0.7f, black2), (4.1f, 1.2f, silver), (0f, 1.2f, silver));
		g.M = Matrix4x4.identity;
		// hanging lights
		for (int c = 0; c < 9; c++)
		{
			float cx = -20f + (float)c * 5f;
			float len = 3f + (float)(c * 5 % 4) * 1.1f;
			g.ink = 0.8f;
			g.Box(new Vector3(cx, 17.4f - len / 2f, 12f), new Vector3(0.06f, len, 0.06f), silver2);
			g.ink = 0f;
			g.glow = 1f;
			Ball(g, new Vector3(cx, 17.2f - len, 12f), Vector3.one * 0.42f, warm, C("FFC76B"), 10);
			g.glow = 0f;
		}
		// night city
		Color[] night = new Color[3] { C("2B3152"), C("343A60"), C("242A48") };
		for (int b = 0; b < 26; b++)
		{
			float bx = -120f + (float)b * 9.6f;
			float h = 26f + (float)random.NextDouble() * 34f;
			g.ink = 2.4f;
			g.Box(new Vector3(bx, -26f + h / 2f, 56f + (float)(b % 2) * 7f), new Vector3(8f, h, 6f), night[b % 3]);
			g.ink = 0f;
			g.glow = 1f;
			for (int s = 0; s < 14; s++)
			{
				g.Box(new Vector3(bx - 3f + (float)(random.NextDouble() * 6.0), -26f + h - 2f - (float)(s * 2), 52.9f + (float)(b % 2) * 7f), new Vector3(0.9f, 0.8f, 0.1f), (random.NextDouble() < 0.7) ? C("FFD98A") : C("9CCBFF"));
			}
			g.glow = 0f;
		}
		g.glow = 1f;
		for (int st = 0; st < 60; st++)
		{
			float sz = 0.25f + (float)random.NextDouble() * 0.4f;
			g.Box(new Vector3(-150f + (float)random.NextDouble() * 300f, 34f + (float)random.NextDouble() * 60f, 170f), new Vector3(sz, sz, 0.1f), Color.white);
		}
		g.glow = 0f;
		g.Make("hall", transform);
		if (racers == null)
		{
			racers = Resources.LoadAll<Mesh>("Cars");
		}
		GameObject gameObject = new GameObject("the one");
		gameObject.transform.SetParent(transform, stay: false);
		gameObject.transform.localPosition = new Vector3(0f, -0.5f, 11.4f);
		gameObject.transform.localScale = Vector3.one * 1.5f;
		gameObject.AddComponent<MeshFilter>().sharedMesh = racers[4];
		gameObject.AddComponent<MeshRenderer>().sharedMaterial = MeshKit.Toon;
		spin = gameObject.transform;
		for (int k2 = 0; k2 < 4; k2++)
		{
			Parked((k2 % 2 == 0) ? 5 : 3, new Vector3(((k2 < 2) ? (-1f) : 1f) * (11.5f + (float)(k2 % 2) * 7f), -2f, 12f), (k2 < 2) ? 30f : 150f, 1.1f);
		}
		Sign("VON STUTTGART", new Vector3(0f, 9f, 17f), 0.24f, C("F2F4FA"));
		Sign("MOTORS OF DISTINCTION", new Vector3(0f, 5.9f, 17f), 0.1f, C("E8C27A"));
		Sky(new Color(0.9f, 0.93f, 1f), new Vector3(44f, 36f, 0f), new Color(0.13f, 0.14f, 0.27f), 50f, 230f, "070A1C", "1B2145", "4A4376");
	}
}
