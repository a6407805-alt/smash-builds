using System;
using System.Collections.Generic;
using UnityEngine;

namespace SMASH;

/// AUTOBAHN WEST PALM
public partial class Stage
{
	public static ExtraMap WestPalmMap() => new ExtraMap
	{
		name = "AUTOBAHN WEST PALM",
		note = "Florida showroom on the beach: low balcony, no hazards",
		tune = "m_beach",
		wide = 96f,
		cars = false,
		plats = (World w) =>
		{
			// one wide balcony low in the middle, two small ones high at the sides
			w.plats.Add(new Plat { x = -62f, y = 50f, hw = 17f });
			w.plats.Add(new Plat { x = 62f, y = 50f, hw = 17f });
			w.plats.Add(new Plat { x = 0f, y = 27f, hw = 30f });
		},
		build = (Stage s) => s.WestPalm()
	};

	private void WestPalm()
	{
		Color marble = C("F4F1EC");
		Color marble2 = C("E2DDD6");
		Color red = C("E0263C");
		Color dark = C("23262E");
		Color frame = C("B9C0CA");
		Color glass = C("7CC6DC");
		Color glass2 = C("5BAAC6");
		Color sand = C("F3DDA8");
		float w = 96f / 9f;
		MeshKit m = new MeshKit { ink = 1.5f };
		m.Box(new Vector3(0f, -0.25f, 0f), new Vector3(w * 2f, 0.5f, 8.4f), marble);
		m.ink = 0f;
		for (int i = 0; i < 12; i++)
		{
			for (int j = 0; j < 4; j++)
			{
				if ((i + j) % 2 == 0)
				{
					m.Box(new Vector3(-w + ((float)i + 0.5f) * w / 6f, 0.006f, -3.15f + (float)j * 2.1f), new Vector3(w / 6f, 0.012f, 2.1f), marble2);
				}
			}
		}
		m.glow = 1f;
		m.Box(new Vector3(0f, -0.42f, -4.24f), new Vector3(w * 2f, 0.12f, 0.06f), red);
		m.glow = 0f;
		m.ink = 1.5f;
		m.Box(new Vector3(0f, -1.1f, 0f), new Vector3(w * 2f - 0.8f, 1.2f, 7.6f), dark);
		// a glass showroom floor under the fight
		m.Box(new Vector3(0f, -4f, 1.4f), new Vector3(w * 2f - 3f, 4.6f, 4.4f), C("DDEBF0"));
		for (int k = 0; k <= 8; k++)
		{
			m.Box(new Vector3(-w + 1.4f + (float)k * (w * 2f - 2.8f) / 8f, -4f, -2.9f), new Vector3(0.22f, 4.6f, 0.3f), frame);
		}
		m.Box(new Vector3(0f, -6.6f, 0f), new Vector3(w * 2f - 0.8f, 0.6f, 7.6f), marble);
		m.Box(new Vector3(0f, -24f, 0.6f), new Vector3(w * 2f - 5f, 34f, 5.6f), marble2);
		for (int l = 0; l < 6; l++)
		{
			m.Box(new Vector3(0f, -9f - (float)l * 3.4f, -2.3f), new Vector3(w * 2f - 6f, 1.7f, 0.2f), glass2);
		}
		m.Make("showroom", transform);
		for (int c = 0; c < 4; c++)
		{
			Parked((c % 2 == 0) ? 4 : 5, new Vector3(-7.6f + (float)c * 5.1f, -6.2f, -1.5f), (c % 2 == 0) ? 14f : 166f, 0.95f);
		}
		for (int p = 1; p < 4; p++)
		{
			float hw = ((p == 3) ? 30f : 17f) / 9f;
			MeshKit q = new MeshKit { ink = 1.4f };
			q.Box(new Vector3(0f, -0.13f, 0f), new Vector3(hw * 2f, 0.26f, 3f), marble, C("FFFFFF"));
			q.glow = 1f;
			q.Box(new Vector3(0f, -0.13f, -1.53f), new Vector3(hw * 2f - 0.2f, 0.09f, 0.05f), red);
			q.glow = 0f;
			if (p == 3)
			{
				for (int e = -1; e <= 1; e += 2)
				{
					q.Box(new Vector3((float)e * (hw - 0.5f), -1.55f, 1.2f), new Vector3(0.26f, 2.85f, 0.26f), frame);
				}
				q.Box(new Vector3(0f, 0.55f, 1.4f), new Vector3(hw * 2f, 0.9f, 0.06f), glass);
				q.Box(new Vector3(0f, 1.05f, 1.4f), new Vector3(hw * 2f, 0.1f, 0.14f), frame);
			}
			else
			{
				q.Box(new Vector3(0f, -2.8f, 1.5f), new Vector3(0.36f, 5.5f, 0.36f), frame);
			}
			plat[p] = q.Make("platform" + p, transform).transform;
		}
		// the building: white wings, glass front, red ribbon
		MeshKit g = new MeshKit { ink = 2f };
		g.Box(new Vector3(0f, 3.8f, 19f), new Vector3(34f, 12.6f, 9f), marble);
		g.Box(new Vector3(0f, 10.4f, 18.6f), new Vector3(36f, 1f, 11f), dark);
		g.Box(new Vector3(0f, 6.4f, 14.3f), new Vector3(35f, 0.5f, 1.4f), marble);
		for (int x = 0; x < 11; x++)
		{
			for (int y = 0; y < 2; y++)
			{
				float px = -15f + (float)x * 3f;
				float py = 0.8f + (float)y * 7.4f - ((y == 1) ? 0.1f : 0f);
				g.Box(new Vector3(px, py + ((y == 0) ? 1f : 0f), 14.35f), new Vector3(2.7f, (y == 0) ? 6.6f : 2.6f, 0.2f), (x + y) % 2 == 0 ? glass : glass2);
				g.ink = 0f;
				g.Quad(new Vector3(px - 1f, py - 1f, 14.2f), new Vector3(px - 0.1f, py + 1.2f, 14.2f), new Vector3(px + 0.4f, py + 1.2f, 14.2f), new Vector3(px - 0.5f, py - 1f, 14.2f), C("DDF6FF"));
				g.ink = 2f;
			}
		}
		g.glow = 1f;
		g.Box(new Vector3(0f, 9.7f, 13.05f), new Vector3(36f, 0.18f, 0.1f), red);
		g.glow = 0f;
		// a terrace, the beach and the sea
		g.Box(new Vector3(0f, -2.9f, 14f), new Vector3(70f, 0.6f, 12f), marble2);
		g.ink = 0f;
		Color[] sea = new Color[4] { C("2FD0C8"), C("1FB6C6"), C("1795BE"), C("2079AE") };
		g.Quad(new Vector3(-220f, -6f, 8f), new Vector3(-220f, -6f, 34f), new Vector3(220f, -6f, 34f), new Vector3(220f, -6f, 8f), sand);
		g.Quad(new Vector3(-220f, -60f, 8f), new Vector3(-220f, -6f, 8f), new Vector3(220f, -6f, 8f), new Vector3(220f, -60f, 8f), C("DDBB7C"));
		float[] z = new float[5] { 34f, 50f, 80f, 130f, 240f };
		for (int s = 0; s < 4; s++)
		{
			g.Quad(new Vector3(-240f, -5.95f, z[s]), new Vector3(-240f, -5.95f, z[s + 1]), new Vector3(240f, -5.95f, z[s + 1]), new Vector3(240f, -5.95f, z[s]), sea[s]);
			g.Box(new Vector3(0f, -5.9f, z[s] + 0.4f), new Vector3(480f, 0.05f, 0.5f), C("EFFFFB"));
		}
		Color[] condo = new Color[4] { C("FFF3E0"), C("FFD9C2"), C("D6F0EA"), C("FFE9A8") };
		for (int b = 0; b < 12; b++)
		{
			if (b == 5 || b == 6)
			{
				continue;
			}
			float bx = -60f + (float)b * 10.8f;
			float h = 13f + (float)(b * 7 % 5) * 4.4f;
			g.ink = 2.2f;
			g.Box(new Vector3(bx, -6f + h / 2f, 40f + (float)(b % 2) * 5f), new Vector3(8f, h, 6f), condo[b % 4]);
			g.ink = 0f;
			for (int f = 0; f < (int)(h / 2.4f) - 1; f++)
			{
				g.Box(new Vector3(bx, -4f + (float)f * 2.4f, 36.8f + (float)(b % 2) * 5f), new Vector3(7f, 1f, 0.2f), glass2);
			}
		}
		g.glow = 0.4f;
		for (int c2 = 0; c2 < 7; c2++)
		{
			for (int c3 = 0; c3 < 3; c3++)
			{
				g.Box(new Vector3(-80f + (float)c2 * 26f + (float)c3 * 3.4f, 25f + (float)(c2 * 3 % 4) * 5f + (float)c3 * 1.2f - (float)(c3 * c3) * 0.7f, 120f), new Vector3(14f - (float)c3 * 2.6f, 1.8f, 0.2f), C("FFFFFF"));
			}
		}
		g.glow = 0f;
		g.Make("building", transform);
		MeshKit t = new MeshKit();
		Palm(t, new Vector3(-19f, -2.6f, 9.4f), 11f, 1.8f, 3);
		Palm(t, new Vector3(19f, -2.6f, 9.4f), 11.6f, -1.8f, 5);
		Palm(t, new Vector3(-27f, -6f, 16f), 14f, 2.4f, 7);
		Palm(t, new Vector3(27f, -6f, 16f), 13f, -2.4f, 4);
		t.Make("palms", transform);
		for (int k2 = 0; k2 < 4; k2++)
		{
			Parked((k2 % 2 == 0) ? 5 : 3, new Vector3(((k2 < 2) ? (-1f) : 1f) * (13f + (float)(k2 % 2) * 6f), -2.6f, 10f), (k2 < 2) ? 25f : 155f);
		}
		Sign("AUTOBAHN", new Vector3(0f, 12.6f, 13.6f), 0.3f, C("23262E"));
		Sign("WEST PALM BEACH", new Vector3(0f, 7.5f, 13.3f), 0.13f, C("23262E"));
		Sky(new Color(1f, 0.97f, 0.88f), new Vector3(48f, 40f, 0f), new Color(0.7f, 0.9f, 0.95f), 70f, 280f, "1787D8", "6FD0EE", "DDF8F6");
	}
}
