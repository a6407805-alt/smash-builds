using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace SMASH;

/// a map with its own file. Which ones are in is up to MapList.cs
public class ExtraMap
{
	public string name, note, tune;

	/// half the width of the floor
	public float wide = 108f;

	/// cars drive through, when hazards are on
	public bool cars;

	public Action<World> plats;

	public Action<Stage> build;
}

public static partial class ExtraMaps
{
	/// the number of the first extra map
	public static int First = 5;

	public static ExtraMap Of(int map)
	{
		return (map >= First && map < First + All.Length) ? All[map - First] : null;
	}

	/// the game's own list plus the extra maps
	public static string[] Add(string[] own, Func<ExtraMap, string> of)
	{
		First = own.Length;
		return own.Concat(All.Select(of)).ToArray();
	}
}

public partial class World
{
	/// at the start of the constructor, before the floor is added
	private void ExtraSize(int map)
	{
		if (ExtraMaps.Of(map) is ExtraMap extra)
		{
			W = extra.wide;
		}
	}

	/// after the floor is added
	private void ExtraPlats(int map)
	{
		ExtraMaps.Of(map)?.plats(this);
	}

	private bool ExtraCars => ExtraMaps.Of(rules.map)?.cars ?? false;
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
}
