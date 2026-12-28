using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace SMASH;

/// the songs of Iron Fauna and Faction Command, shuffled in with the game's own. M = next song
public static class Jukebox
{
	public static readonly (string id, string name, string from)[] Fights = new (string, string, string)[13]
	{
		("if_t_brawl", "BRAWL", "IRON FAUNA"),
		("if_t_fight_bigroom", "BIG ROOM", "IRON FAUNA"),
		("if_t_fight_dnb", "DRUM AND BASS", "IRON FAUNA"),
		("if_t_fight_foundry", "FOUNDRY", "IRON FAUNA"),
		("if_t_fight_industrial", "INDUSTRIAL", "IRON FAUNA"),
		("if_t_fight_overdrive", "OVERDRIVE", "IRON FAUNA"),
		("if_t_fight_scrapheap", "SCRAPHEAP", "IRON FAUNA"),
		("if_t_fight_wobble", "WOBBLE", "IRON FAUNA"),
		("fc_t_ironvigil", "IRON VIGIL", "FACTION COMMAND"),
		("fc_t_oathoftheaccord", "OATH OF THE ACCORD", "FACTION COMMAND"),
		("fc_t_orbitaldescent", "ORBITAL DESCENT", "FACTION COMMAND"),
		("fc_t_siegeline", "SIEGE LINE", "FACTION COMMAND"),
		("fc_t_thelongwatch", "THE LONG WATCH", "FACTION COMMAND")
	};

	public static readonly (string id, string name, string from)[] Menus = new (string, string, string)[6]
	{
		("if_t_menu_theme", "MENU THEME", "IRON FAUNA"),
		("if_t_tournament", "TOURNAMENT", "IRON FAUNA"),
		("if_t_pilots", "PILOTS", "IRON FAUNA"),
		("if_t_garage", "GARAGE", "IRON FAUNA"),
		("if_t_settings", "SETTINGS", "IRON FAUNA"),
		("fc_t_mainmenutheme", "MAIN MENU THEME", "FACTION COMMAND")
	};

	private static readonly List<string> bagF = new List<string>();

	private static readonly List<string> bagM = new List<string>();

	private static string menu;

	private static string last;

	/// not the game's own dice: a song must never change a match
	private static readonly System.Random dice = new System.Random();

	private static string Draw(List<string> bag, (string id, string name, string from)[] from, string own)
	{
		if (bag.Count == 0)
		{
			foreach (var item in from)
			{
				if (Sfx.Exists(item.id))
				{
					bag.Add(item.id);
				}
			}
			bag.Add(own);
			for (int i = bag.Count - 1; i > 0; i--)
			{
				int j = dice.Next(i + 1);
				(bag[i], bag[j]) = (bag[j], bag[i]);
			}
			if (bag.Count > 1 && bag[bag.Count - 1] == last)
			{
				(bag[0], bag[bag.Count - 1]) = (bag[bag.Count - 1], bag[0]);
			}
		}
		last = bag[bag.Count - 1];
		bag.RemoveAt(bag.Count - 1);
		return last;
	}

	/// a new song for a new match; own = the song that comes with the map
	public static string Fight(string own)
	{
		menu = null;
		return Draw(bagF, Fights, own);
	}

	/// the menus keep one song until the next match
	public static string Menu(bool next = false)
	{
		if (menu == null || next)
		{
			menu = Draw(bagM, Menus, "m_menu");
		}
		return menu;
	}

	public static string Title(string id)
	{
		foreach (var item in Fights)
		{
			if (item.id == id)
			{
				return item.name + "   <size=18>" + item.from + "</size>";
			}
		}
		foreach (var item2 in Menus)
		{
			if (item2.id == id)
			{
				return item2.name + "   <size=18>" + item2.from + "</size>";
			}
		}
		return "S.M.A.S.H";
	}
}

public partial class App
{
	private Text songT;

	private float songA;

	private string ownTune = "m_battle";

	private void Song(string id, bool show)
	{
		sfx.Music(id);
		if (show)
		{
			songA = 5f;
			if ((bool)songT)
			{
				Destroy(songT.gameObject);
			}
			songT = Hud.Txt((screen == 2) ? hud.game : hud.menu, Mid, new Vector2(-560f, 500f), new Vector2(760f, 40f), "SONG:  " + Jukebox.Title(id) + Dev.T("   <size=18>(M: NEXT)</size>", ""), 26, Color.white, TextAnchor.MiddleLeft, 2f);
		}
	}

	private void SongTick()
	{
		if ((bool)songT)
		{
			songA -= Time.unscaledDeltaTime;
			songT.color = new Color(1f, 1f, 1f, Mathf.Clamp01(songA));
			if (songA <= 0f)
			{
				Destroy(songT.gameObject);
				songT = null;
			}
		}
		if (Kbd == null || !Kbd[Key.M].wasPressedThisFrame || screen == 3 || screen == 7 || screen == 9 || screen == 12 || demo != null)
		{
			return;
		}
		Song((screen == 2) ? Jukebox.Fight(ownTune) : Jukebox.Menu(next: true), show: true);
	}
}
