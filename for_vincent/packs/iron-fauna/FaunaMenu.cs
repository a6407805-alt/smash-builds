using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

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
			Vector2 at2 = new Vector2((j % 2 == 0) ? -697f : -235f, 240f - (float)(j / 2) * 64f);
			if (m == faunaMove)
			{
				Hud.Img(hud.menu, Mid, at2, new Vector2(456f, 60f), new Color(0.25f, 0.92f, 1f));
			}
			Tile(at2, new Vector2(446f, 50f), StyleCol(m.style), () =>
			{
				sfx.Play("jx_clamp", 0.7f);
				FaunaDex.Save(mech, FaunaDex.With(FaunaDex.Saved(mech), dojoSlot, m));
				int num = sel;
				Dojo(q);
				sel = num;
			}, out var t2);
			Hud.Txt(t2, Mid, new Vector2(0f, 0f), new Vector2(424f, 46f), m.name, (m.name.Length > 25) ? 23 : 27, Color.white, TextAnchor.MiddleLeft, 2f);
		}
		// the clip of the move under the hand, and what it does
		Image rim = Hud.Img(hud.menu, Mid, new Vector2(465f, 48f), new Vector2(812f, 462f), Color.white);
		Hud.Img(hud.menu, Mid, new Vector2(465f, 48f), new Vector2(800f, 450f), new Color(0.03f, 0.04f, 0.07f));
		MakeVid();
		Raw(hud.menu, new Vector2(465f, 48f), new Vector2(800f, 450f), vidT);
		Text head = Hud.Txt(hud.menu, Mid, new Vector2(465f, -210f), new Vector2(900f, 44f), "", 36, Color.white, TextAnchor.MiddleCenter, 2f);
		Text about = Hud.Txt(hud.menu, Mid, new Vector2(465f, -256f), new Vector2(930f, 40f), "", 27, Gd, TextAnchor.MiddleCenter, 2f);
		Text facts = Hud.Txt(hud.menu, Mid, new Vector2(465f, -308f), new Vector2(930f, 60f), "", 23, new Color(0.65f, 0.95f, 1f), TextAnchor.MiddleCenter, 1f);
		FaunaMove shown = null;
		onSel = () =>
		{
			int num2 = sel - 4;
			FaunaMove m2 = (num2 >= 0 && num2 < list.Count) ? list[num2] : faunaMove;
			if (m2 == shown)
			{
				return;
			}
			shown = m2;
			rim.color = StyleCol(m2.style) * 1.5f + new Color(0f, 0f, 0f, 1f);
			head.text = m2.name + "   <size=22>" + m2.style + "</size>";
			about.text = m2.desc;
			facts.text = FaunaDex.Facts(m2);
			vid.Stop();
			vid.url = Application.streamingAssetsPath + "/Lore/dojo_" + m2.id + ".mp4";
			vid.Play();
		};
		Btn(new Vector2(-330f, -410f), new Vector2(620f, 84f), "BACK TO THIS MECH'S OWN MOVES", 31, new Color(0.35f, 0.1f, 0.14f), () =>
		{
			FaunaDex.Save(mech, 0u);
			Dojo(q);
		});
		Btn(new Vector2(330f, -410f), new Vector2(620f, 84f), "DONE", 48, Rd, () =>
		{
			MechMenu(q);
		});
		sel = 4 + list.IndexOf(faunaMove);
		onSel();
	}

	private void MakeVid()
	{
		if ((bool)vid)
		{
			return;
		}
		vid = gameObject.AddComponent<VideoPlayer>();
		vidT = new RenderTexture(640, 360, 0);
		vid.renderMode = VideoRenderMode.RenderTexture;
		vid.targetTexture = vidT;
		vid.isLooping = true;
		vid.playOnAwake = false;
		vid.audioOutputMode = VideoAudioOutputMode.None;
		vid.errorReceived += (VideoPlayer v, string e) =>
		{
			Debug.LogWarning("SMASH video: " + e);
		};
	}
}

public static partial class FaunaDex
{
	/// how much a clean hit takes off in a match (measured: average of the ten mechs, all hits landing)
	private static readonly Dictionary<string, int> Real = new Dictionary<string, int>
	{
		["double_jab_cross"] = 15, ["dempsey_roll"] = 19, ["liver_blow"] = 14, ["wing_chun_chain"] = 14, ["one_inch_palm"] = 21,
		["piston_haymaker"] = 28, ["switch_kick"] = 16, ["question_kick"] = 19, ["tomahawk_over"] = 22, ["teep_launcher"] = 11,
		["spinning_elbow"] = 21, ["spinning_backfist"] = 18, ["side_kick"] = 17, ["meteor_lariat"] = 18, ["chokeslam"] = 20,
		["clinch_knees"] = 20, ["clothesline"] = 20, ["spear"] = 21, ["rocket_dropkick"] = 22, ["flying_side"] = 20,
		["superman_elbow"] = 21, ["spinning_back"] = 20, ["seoi_nage"] = 18, ["uchi_mata"] = 18, ["angle_slam"] = 20,
		["powerbomb"] = 24, ["german_suplex"] = 20, ["suplex"] = 18, ["rope_rebound"] = 24, ["double_leg"] = 14,
		["giant_swing"] = 20, ["flying_armbar"] = 18, ["gazelle_punch"] = 18, ["corkscrew_upper"] = 21, ["bolo_uppercut"] = 24,
		["flying_knee"] = 16, ["crane_kick"] = 22, ["tornado_540"] = 21, ["dragon_upper"] = 16, ["hurricanrana"] = 17,
		["rolling_thunder"] = 22, ["meia_lua"] = 20, ["flying_scissor"] = 16, ["pin_cover"] = 11, ["ddt"] = 18,
		["backbreaker"] = 18, ["elbow_drop"] = 22, ["stunner"] = 18, ["frog_splash"] = 27, ["piledriver"] = 27,
		["boston_crab"] = 16, ["sharpshooter"] = 18, ["anaconda_vice"] = 17, ["philly_counter"] = 19, ["axe_kick"] = 21,
		["osoto_gari"] = 14, ["kimura_lock"] = 17, ["rear_naked"] = 21, ["drunken_sweep"] = 13, ["seismic_stomp"] = 28
	};

	/// the short line under a clip in the Dojo: damage and what is special about the move
	public static string Facts(FaunaMove m)
	{
		List<string> list = new List<string>();
		if (Real.TryGetValue(m.id, out var pct))
		{
			bool part = m.id == "corkscrew_upper" || m.id == "tornado_540" || m.id == "rolling_thunder";
			list.Add((part ? "DAMAGE: UP TO " : "DAMAGE: ABOUT ") + pct + "%");
		}
		switch (m.kind)
		{
		case 'G':
			list.Add("GRAB: GOES THROUGH SHIELDS");
			break;
		case 'C':
			list.Add("COUNTER: ONLY WORKS WHEN THEY HIT YOU");
			break;
		case 'N':
			list.Add("BEST ON A FIGHTER WHO IS DOWN");
			break;
		case 'D':
			list.Add("SHOCKWAVE ON LANDING");
			break;
		}
		if (m.up)
		{
			list.Add("CARRIES YOU UP");
		}
		int num = 0;
		float num2 = 0f;
		bool flag = false;
		foreach (Hit hit in m.hits)
		{
			num = Mathf.Max(num, hit.stun);
			num2 = Mathf.Max(num2, hit.shield);
			flag |= hit.meteor;
		}
		if (num > 0)
		{
			list.Add("STUNS");
		}
		if (num2 > 0f)
		{
			list.Add("HURTS SHIELDS");
		}
		if (flag)
		{
			list.Add("SPIKES IN THE AIR");
		}
		if (m.armor0 >= 0)
		{
			list.Add("ARMOR: HITS DON'T STOP IT");
		}
		if (m.inv0 >= 0)
		{
			list.Add("DODGES HITS");
		}
		if (m.low)
		{
			list.Add("DUCKS UNDER HIGH HITS");
		}
		if (m.lame > 0)
		{
			list.Add("SLOWS THEM");
		}
		if (m.weak > 0)
		{
			list.Add("WEAKENS THEIR HITS");
		}
		return string.Join("   \u2022   ", list);
	}
}
