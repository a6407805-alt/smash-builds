using System.Collections.Generic;

namespace SMASH;

/// who the critters are: the texts of the lore screen
public static partial class CtDex
{
	public static readonly string[] Nick = new string[17]
	{
		"\"Never Lost a Snack\"",
		"\"It Was Like That When I Found It\"",
		"\"Chill\"",
		"\"Ooh, Shiny\"",
		"\"Trust Me, I Am a Toad\"",
		"\"It Was Cold\"",
		"\"Who Threw That?\"",
		"\"Tithe or Else\"",
		"\"You Look Delicious\"",
		"\"Hail Me\"",
		"\"Strength in Bunnies\"",
		"\"No Worries\"",
		"\"Do Not Smell Me\"",
		"\"Read Page Six\"",
		"\"Sign Here\"",
		"\"Do Not Turn On the Light\"",
		"\"Quack\""
	};

	public static readonly string[] Bio = new string[17]
	{
		"Curly Tail leads the biggest warband in the forest, and he feeds it by winning. The golden sword, the axe, the gauntlet, the crown: every piece came from a fight somebody else started and he finished. He gets hungry fast. When he is hungry he charges, and when he is full he charges a bit slower.",
		"Everybody fights in the forest, and nobody thinks about who cleans up afterwards. The Necromouser does. He waits until it is quiet, pushes his cauldron out, and goes home with company. He will tell you he is not brave, and he is right. That is what the skeletons are for.",
		"The Glacier Kingdom started as one cold rock and one penguin who said it was his. The rock is bigger now. He walks slowly, he speaks slowly, and then he lies down on his belly and nobody can catch him. He does not hold a grudge. He holds a grudge very well, in fact, but he keeps it on ice.",
		"Nobody knows who made the Cockatrice, and nobody has admitted it. Head of a rooster, tail of a lizard, brain of neither. It saw something shiny once and has been running ever since. The gems go into the gizzard and do things to it. It does not know they are magic. It thinks they are snacks.",
		"The Toad Herbalist has a cure for everything, and most of it is worse than what you had. He grows his own mushrooms in his own hat. The bag has a green bottle, a greener bottle, and one he will not talk about. If your skin tingles, that means it is working. He is not saying what is working.",
		"Every squirrel hides acorns for the winter. This one worked out that a burning acorn keeps you warm right now. The forest had some opinions about that, and then there was less forest. He is quick, he is thin, and he smells like a campfire. Please do not stand on anything that looks wet.",
		"Three tanukis, stacked. The one at the bottom carries the drum, the one in the middle plays it, and the one on top picks your pocket. There is a leaf on the floor. It is only a leaf. You can step on it. Really. They have a shrine full of coins and every single one of them used to be yours.",
		"The Platy-Pope speaks softly, and the crusaders do not. His pilgrims walked across the whole forest to hear him, and he thanked them and passed around a plate. Faith can move mountains, he says, and a big enough beam of light can move everything else. Donations are voluntary. Nobody has tested that.",
		"She started as an egg nobody noticed. Then something small went missing, and then something bigger. Every meal teaches her a new trick: wings, claws, a silk that does not let go. She is very polite about it. She waits until you have finished your sentence before she wraps you.",
		"The Republic fell a long time ago, and nobody told the Consul. He found some old walls, called them a fortress, and shouted until a legion turned up. Now he has archers, a shield wall and a cannon he is not supposed to fire indoors. He greets every sunrise in person. It is louder than you think.",
		"One rabbit is a pet. Two rabbits are a plan. Nobody has counted the Millions, because every time somebody tries, there are more of them. They chose a king because he was the one who stood still. He has a crown, a cape and a catapult, and they climb into the catapult themselves. They like it.",
		"He has walked every river in the forest with a shop on his back, and he has never once been in a hurry. Tea, crates, gold, whatever you need. People have attacked him. He sat down. It went badly for them, and he was very nice about it afterwards. They are all guests now. They buy things.",
		"It was the prettiest flower in the garden, so somebody leaned in to smell it. There is no garden now. The Briar does not move much, because it does not have to. The thorns do the walking. If a seed lands near your foot, do not look at it to see what grows. Go.",
		"Faust joined the cult for the robes. He stayed for the library. There is one book in it that opens by itself, and he reads aloud from it, and things come out of the floor to listen. He has made some deals. He is behind on some payments. The thing with the horns says he has until the end of the match.",
		"Mole does the digging and Shrew does the talking. Between them they own a tunnel under everything you have. They are not criminals. They have paperwork. Somewhere on page nine you agreed to this, and there is your paw print. The briefcase is heavy for a reason, and it comes back to them every time.",
		"He was sent to map a place nobody had mapped, and then the lights went out. He cannot see. The scanner sees for him, one dot at a time, and lately the dots have been in the shape of somebody standing behind him. The suit is heavy, the gun has six barrels, and he keeps both hands on it. Please do not ask him what is in the room.",
		"You had one when you were small. It sat on the edge of the bath and it looked at you. It is bigger now. It never walks while you are watching, and every time you blink it is a little closer. It is not angry. It just wants to know why you stopped playing. If you hear a quack behind you, it is already too late to be brave."
	};

	public static string[] Join(string[] a, string[] b)
	{
		List<string> list = new List<string>(a);
		for (int i = 0; i < All.Length; i++)
		{
			list.Add((b != null) ? b[i] : ((All[i].series == "Critters") ? "BOARD GAME: CRITTERS OF CALAMITY" : ((All[i].id == "Surveyor") ? "RoR2 mod: THE SURVEYOR" : "G.H.O.S.T: HAZARD LEVEL 4")));
		}
		return list.ToArray();
	}
}

public partial class App
{
	private static Clip[][] WithCritters(Clip[][] a)
	{
		List<Clip[]> list = new List<Clip[]>(a);
		foreach (Critter critter in CtDex.All)
		{
			List<Clip> list2 = new List<Clip>();
			foreach (FaunaMove move in critter.moves)
			{
				list2.Add(new Clip(move.name, move.desc));
			}
			list.Add(list2.ToArray());
		}
		return list.ToArray();
	}
}
