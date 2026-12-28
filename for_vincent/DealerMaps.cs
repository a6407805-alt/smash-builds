using System;
using System.Collections.Generic;
using UnityEngine;

namespace SMASH;

// THE DEALERSHIPS: three maps. 5 = Max's Auto Lot, 6 = Autobahn West Palm Beach, 7 = Von Stuttgart Motors.
public partial class World
{
	/// called at the start of the constructor, before the floor is added
	private void DealerSize(int map)
	{
		if (map == 5)
		{
			W = 110f;
		}
		if (map == 6)
		{
			W = 96f;
		}
		if (map == 7)
		{
			W = 102f;
		}
	}

	/// called after the floor is added
	private void DealerPlats(int map)
	{
		if (map == 5)
		{
			// two car lifts, and a car hanging from a crane that swings across
			plats.Add(new Plat { x = -64f, y = 28f, hw = 24f });
			plats.Add(new Plat { x = 64f, y = 28f, hw = 24f });
			plats.Add(new Plat { x = 0f, y = 55f, hw = 21f, mx = 40f, spd = 0.006f });
		}
		if (map == 6)
		{
			// one wide balcony low in the middle, two small ones high at the sides
			plats.Add(new Plat { x = -62f, y = 50f, hw = 17f });
			plats.Add(new Plat { x = 62f, y = 50f, hw = 17f });
			plats.Add(new Plat { x = 0f, y = 27f, hw = 30f });
		}
		if (map == 7)
		{
			// a staircase of glass, the top step slides
			plats.Add(new Plat { x = -56f, y = 26f, hw = 21f });
			plats.Add(new Plat { x = 56f, y = 26f, hw = 21f });
			plats.Add(new Plat { x = 0f, y = 52f, hw = 19f, mx = 62f, spd = 0.0045f });
		}
	}

	/// maps where cars drive through
	private bool DealerCars => rules.map == 5 || rules.map == 7;
}

public partial class Stage
{
	private readonly List<Transform[]> tubes = new List<Transform[]>();

	private void DealerTick()
	{
		for (int i = 0; i < tubes.Count; i++)
		{
			Transform[] array = tubes[i];
			for (int j = 0; j < array.Length; j++)
			{
				float num = time * (3.1f + 0.4f * (float)i) + (float)i * 2.3f - (float)j * 0.75f;
				array[j].localRotation = Quaternion.Euler(9f * Mathf.Sin(num * 0.7f), 0f, (float)(4 + j * 5) * Mathf.Sin(num));
			}
		}
	}

	private void Parked(int kind, Vector3 p, float yaw, float size = 1f)
	{
		if (racers == null)
		{
			racers = Resources.LoadAll<Mesh>("Cars");
		}
		GameObject gameObject = new GameObject("parked");
		gameObject.transform.SetParent(transform, stay: false);
		gameObject.transform.localPosition = p;
		gameObject.transform.localRotation = Quaternion.Euler(0f, yaw, 0f);
		gameObject.transform.localScale = Vector3.one * size;
		gameObject.AddComponent<MeshFilter>().sharedMesh = racers[kind % racers.Length];
		gameObject.AddComponent<MeshRenderer>().sharedMaterial = MeshKit.Toon;
	}

	/// a waving inflatable man, four pieces of cloth on top of each other
	private void TubeMan(Vector3 p, Color body, Color dark, float s)
	{
		Transform[] array = new Transform[4];
		Transform parent = transform;
		for (int i = 0; i < 4; i++)
		{
			MeshKit m = new MeshKit { ink = 1.8f };
			float a = 0.52f - 0.05f * (float)i;
			m.Lathe(10, (a, 0f, (i % 2 == 0) ? body : dark), (a * 1.08f, 0.8f, (i % 2 == 0) ? body : dark), (a * 0.95f, 1.6f, (i % 2 == 0) ? body : dark), (0f, 1.62f, body));
			if (i == 2)
			{
				for (int k = -1; k <= 1; k += 2)
				{
					m.Quad(new Vector3((float)k * 0.35f, 0.7f, 0f), new Vector3((float)k * 0.35f, 1.15f, 0f), new Vector3((float)k * 2f, 2.3f, 0f), new Vector3((float)k * 2.1f, 2f, 0f), body);
					m.Quad(new Vector3((float)k * 2.1f, 2f, 0f), new Vector3((float)k * 2f, 2.3f, 0f), new Vector3((float)k * 0.35f, 1.15f, 0f), new Vector3((float)k * 0.35f, 0.7f, 0f), body);
				}
			}
			if (i == 3)
			{
				m.ink = 0f;
				Color white = C("FFFFFF");
				Color black = C("16141E");
				for (int k2 = -1; k2 <= 1; k2 += 2)
				{
					m.Box(new Vector3((float)k2 * 0.16f, 0.95f, -0.4f), new Vector3(0.2f, 0.28f, 0.08f), white);
					m.Box(new Vector3((float)k2 * 0.16f, 0.92f, -0.45f), new Vector3(0.09f, 0.14f, 0.04f), black);
				}
				m.Box(new Vector3(0f, 0.55f, -0.41f), new Vector3(0.42f, 0.14f, 0.08f), black);
				for (int k3 = -2; k3 <= 2; k3++)
				{
					m.Tri(new Vector3((float)k3 * 0.16f - 0.1f, 1.6f, 0f), new Vector3((float)k3 * 0.24f, 2.3f, 0f), new Vector3((float)k3 * 0.16f + 0.1f, 1.6f, 0f), dark);
				}
			}
			Transform t = m.Make("tube" + i, parent).transform;
			t.localPosition = ((i == 0) ? p : new Vector3(0f, 1.55f, 0f));
			if (i == 0)
			{
				t.localScale = Vector3.one * s;
			}
			array[i] = t;
			parent = t;
		}
		tubes.Add(array);
	}

	private void Lamp(MeshKit m, float x, float y, float z, float h, Color post)
	{
		m.Box(new Vector3(x, y + h / 2f, z), new Vector3(0.2f, h, 0.2f), post);
		m.Box(new Vector3(x, y + h, z), new Vector3(2.4f, 0.16f, 0.3f), post);
		m.glow = 1f;
		m.Box(new Vector3(x - 0.9f, y + h - 0.14f, z), new Vector3(0.7f, 0.12f, 0.34f), C("FFF6CF"));
		m.Box(new Vector3(x + 0.9f, y + h - 0.14f, z), new Vector3(0.7f, 0.12f, 0.34f), C("FFF6CF"));
		m.glow = 0f;
	}

	// ---------------------------------------------------------------- 5: MAX'S AUTO LOT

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

	// ---------------------------------------------------------------- 6: AUTOBAHN WEST PALM BEACH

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

	// ---------------------------------------------------------------- 7: VON STUTTGART MOTORS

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
