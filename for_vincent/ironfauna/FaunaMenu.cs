using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace SMASH;

// the two Iron Fauna pages behind the character screen: the hangar (which mech) and the Dojo (which specials)
public partial class App
{
	private int dojoSlot;

	private static readonly Color Deck = new Color(0.06f, 0.08f, 0.11f);

	private static Color StyleCol(string s)
	{
		switch (s)
		{
		case "WRESTLING":
			return new Color(0.55f, 0.42f, 0.04f);
		case "BOXING":
			return new Color(0.55f, 0.12f, 0.14f);
		case "MUAY THAI":
			return new Color(0.6f, 0.3f, 0.06f);
		case "KARATE":
			return new Color(0.05f, 0.42f, 0.5f);
		case "JUDO + BJJ":
			return new Color(0.36f, 0.18f, 0.55f);
		default:
			return new Color(0.16f, 0.42f, 0.2f);
		}
	}

	private void Tile(Vector2 at, Vector2 size, Color c, Action a, out Transform t)
	{
		Image image = Hud.Img(hud.menu, Mid, at, size, c);
		image.raycastTarget = true;
		image.gameObject.AddComponent<Button>().onClick.AddListener(() =>
		{
			a();
		});
		items.Add((image.rectTransform, a));
		t = image.transform;
	}

	private void SetMech(int q, int k)
	{
		if (slots[q].cpu)
		{
			slots[q].skin = k;
		}
		else
		{
			Reskin(slots[q].dev, k - slots[q].skin);
		}
	}

	private void MechMenu(int q)
	{
		if (!slots[q].on || slots[q].def != Defs.If)
		{
			Select();
			return;
		}
		Skins.Cam = cam;
		Page(31, Deck, "CHOOSE YOUR MECH", Select);
		int skin = slots[q].skin % 10;
		for (int i = 0; i < 10; i++)
		{
			int k = i;
			Def def = Defs.Mechs[i];
			Vector2 at = new Vector2((float)(i % 5 - 2) * 362f, 250f - (float)(i / 5) * 336f);
			if (i == skin)
			{
				Hud.Img(hud.menu, Mid, at, new Vector2(358f, 332f), new Color(0.25f, 0.92f, 1f));
			}
			Tile(at, new Vector2(346f, 320f), def.color * 0.42f + new Color(0.03f, 0.03f, 0.05f, 1f), () =>
			{
				sfx.Play("o_select", 0.6f);
				sfx.Voice("IF_m" + (k + 1));
				SetMech(q, k);
				MechMenu(q);
			}, out var t);
			Hud.Img(t, Mid, new Vector2(0f, 30f), new Vector2(240f, 240f), Color.white, Skins.Face("IronFauna", i));
			Hud.Img(t, Mid, new Vector2(0f, -124f), new Vector2(346f, 72f), new Color(0.03f, 0.04f, 0.07f, 0.92f));
			Hud.Txt(t, Mid, new Vector2(0f, -110f), new Vector2(340f, 40f), (i + 1) + "  " + FaunaDex.Mechs[i], 32, Color.white, TextAnchor.MiddleCenter, 2f);
			Hud.Txt(t, Mid, new Vector2(0f, -141f), new Vector2(340f, 26f), FaunaDex.Roles[i], 19, new Color(0.65f, 0.95f, 1f), TextAnchor.MiddleCenter, 1f);
		}
		string text = "";
		for (int j = 0; j < 4; j++)
		{
			text = text + ((j > 0) ? "      " : "") + FaunaDex.Slots[j] + ": " + FaunaDex.Pick(skin, slots[q].cpu ? 0u : FaunaDex.Saved(skin), j).name;
		}
		Hud.Txt(hud.menu, Mid, new Vector2(0f, -290f), new Vector2(1860f, 40f), text, 23, Gd, TextAnchor.MiddleCenter, 2f);
		if (!slots[q].cpu)
		{
			Btn(new Vector2(-330f, -380f), new Vector2(620f, 90f), "DOJO: CHANGE MOVES", 44, new Color(0.05f, 0.42f, 0.5f), () =>
			{
				dojoSlot = 0;
				Dojo(q);
			});
			Btn(new Vector2(330f, -380f), new Vector2(620f, 90f), "DONE", 50, Rd, Select);
			sel = ((sel == 0) ? skin : sel);
			return;
		}
		Btn(new Vector2(0f, -380f), new Vector2(620f, 90f), "DONE", 50, Rd, Select);
		sel = skin;
	}

	private void Dojo(int q)
	{
		int mech = slots[q].skin % 10;
		uint kit = FaunaDex.Saved(mech);
		Page(32, Deck, "THE DOJO:  " + FaunaDex.Mechs[mech], () =>
		{
			MechMenu(q);
		});
		string[] array = new string[4] { "press special", "side + special", "up + special", "down + special" };
		for (int i = 0; i < 4; i++)
		{
			int k = i;
			bool flag = i == dojoSlot;
			Vector2 at = new Vector2((float)i * 462f - 693f, 352f);
			if (flag)
			{
				Hud.Img(hud.menu, Mid, at, new Vector2(454f, 140f), new Color(0.25f, 0.92f, 1f));
			}
			Tile(at, new Vector2(444f, 130f), flag ? new Color(0.05f, 0.32f, 0.4f) : new Color(0.14f, 0.17f, 0.23f), () =>
			{
				sfx.Play("o_move", 0.6f);
				dojoSlot = k;
				Dojo(q);
			}, out var t);
			Hud.Txt(t, Mid, new Vector2(0f, 38f), new Vector2(430f, 34f), FaunaDex.Slots[i] + "  (" + array[i] + ")", 24, new Color(0.65f, 0.95f, 1f), TextAnchor.MiddleCenter, 1f);
			string name = FaunaDex.Pick(mech, kit, i).name;
			Hud.Txt(t, Mid, new Vector2(0f, -14f), new Vector2(430f, 60f), name, (name.Length > 22) ? 26 : 32, Color.white, TextAnchor.MiddleCenter, 2f);
		}
		List<FaunaMove> list = FaunaDex.Of(dojoSlot);
		FaunaMove faunaMove = FaunaDex.Pick(mech, kit, dojoSlot);
		for (int j = 0; j < list.Count; j++)
		{
			FaunaMove m = list[j];
			Vector2 at2 = new Vector2((float)(j % 3 - 1) * 616f, 236f - (float)(j / 3) * 84f);
			if (m == faunaMove)
			{
				Hud.Img(hud.menu, Mid, at2, new Vector2(606f, 78f), new Color(0.25f, 0.92f, 1f));
			}
			Tile(at2, new Vector2(596f, 68f), StyleCol(m.style), () =>
			{
				sfx.Play("jx_clamp", 0.7f);
				FaunaDex.Save(mech, FaunaDex.With(FaunaDex.Saved(mech), dojoSlot, m));
				int num = sel;
				Dojo(q);
				sel = num;
			}, out var t2);
			Hud.Txt(t2, Mid, new Vector2(-66f, 0f), new Vector2(440f, 60f), m.name, (m.name.Length > 24) ? 25 : 29, Color.white, TextAnchor.MiddleLeft, 2f);
			Hud.Txt(t2, Mid, new Vector2(212f, 0f), new Vector2(156f, 40f), m.style, 19, new Color(1f, 1f, 1f, 0.8f), TextAnchor.MiddleRight, 1f);
		}
		Text about = Hud.Txt(hud.menu, Mid, new Vector2(0f, -306f), new Vector2(1840f, 50f), "", 31, Gd, TextAnchor.MiddleCenter, 2f);
		about.text = About(faunaMove);
		onSel = () =>
		{
			int num2 = sel - 4;
			about.text = About((num2 >= 0 && num2 < list.Count) ? list[num2] : faunaMove);
		};
		Btn(new Vector2(-330f, -400f), new Vector2(620f, 84f), "BACK TO THIS MECH'S OWN MOVES", 31, new Color(0.35f, 0.1f, 0.14f), () =>
		{
			FaunaDex.Save(mech, 0u);
			Dojo(q);
		});
		Btn(new Vector2(330f, -400f), new Vector2(620f, 84f), "DONE", 48, Rd, () =>
		{
			MechMenu(q);
		});
		sel = 4 + list.IndexOf(faunaMove);
		static string About(FaunaMove m2)
		{
			return m2.name + ":  " + m2.desc;
		}
	}
}
