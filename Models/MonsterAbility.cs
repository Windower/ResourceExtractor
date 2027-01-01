using System.Collections.Generic;
using System.Linq;

namespace ResourceExtractor.Models;

public class MonsterAbility(int id) : Model(id) {
	public static List<Model> Parse() {
		var en = DialogParser.Parse("ROM/27/80.DAT");
		var ja = DialogParser.Parse("ROM/27/79.DAT");

		return [.. Enumerable.Range(0x100, 0x10000).Zip(en, ja).Select(triple => {
			if (!Fixes.TryGetValue(triple.First, out var ability)) {
				ability = new(triple.First);
			}
			ability.English = triple.Second;
			ability.Japanese = triple.Third;
			return ability;
		})];
	}

	[FieldInfo]
	public string SkillchainA { get; set; }
	[FieldInfo]
	public string SkillchainB { get; set; }
	[FieldInfo]
	public string SkillchainC { get; set; }

	private static readonly Dictionary<int, MonsterAbility> Fixes = new() {
		[829] = new(829) { SkillchainA = "Fragmentation", SkillchainB = "Scission", SkillchainC = "" }, // Great Wheel
		[830] = new(830) { SkillchainA = "Light", SkillchainB = "Fusion", SkillchainC = "" }, // Light Blade
		[838] = new(838) { SkillchainA = "Darkness", SkillchainB = "Distortion", SkillchainC = "" }, // Howling Moon
		[839] = new(839) { SkillchainA = "Darkness", SkillchainB = "Distortion", SkillchainC = "" }, // Howling Moon
		[938] = new(938) { SkillchainA = "Reverberation", SkillchainB = "Impaction", SkillchainC = "" }, // Circle Blade
		[939] = new(939) { SkillchainA = "Gravitation", SkillchainB = "", SkillchainC = "" }, // Swift Blade
		[940] = new(940) { SkillchainA = "Scission", SkillchainB = "", SkillchainC = "" }, // Rampage
		[941] = new(941) { SkillchainA = "Scission", SkillchainB = "Impaction", SkillchainC = "" }, // Calamity
		[943] = new(943) { SkillchainA = "Scission", SkillchainB = "Impaction", SkillchainC = "" }, // Vorpal Blade
		[944] = new(944) { SkillchainA = "Reverberation", SkillchainB = "Scission", SkillchainC = "" }, // Spinning Scythe
		[945] = new(945) { SkillchainA = "Induration", SkillchainB = "", SkillchainC = "" }, // Guillotine
		[946] = new(946) { SkillchainA = "Induration", SkillchainB = "Detonation", SkillchainC = "" }, // Tachi: Yukikaze
		[947] = new(947) { SkillchainA = "Distortion", SkillchainB = "Reverberation", SkillchainC = "" }, // Tachi: Gekko
		[948] = new(948) { SkillchainA = "Fusion", SkillchainB = "Compression", SkillchainC = "" }, // Tachi: Kasha
		[951] = new(951) { SkillchainA = "Scission", SkillchainB = "Detonation", SkillchainC = "" }, // Hurricane Wing
		[953] = new(953) { SkillchainA = "Light", SkillchainB = "Fusion", SkillchainC = "" }, // Dragon Breath
		[956] = new(956) { SkillchainA = "Scission", SkillchainB = "Detonation", SkillchainC = "" }, // Hurricane Wing
		[968] = new(968) { SkillchainA = "Liquefaction", SkillchainB = "Detonation", SkillchainC = "" }, // Red Lotus Blade
		[969] = new(969) { SkillchainA = "Impaction", SkillchainB = "", SkillchainC = "" }, // Flat Blade
		[970] = new(970) { SkillchainA = "Fragmentation", SkillchainB = "Scission", SkillchainC = "" }, // Savage Blade
		[973] = new(973) { SkillchainA = "Liquefaction", SkillchainB = "Detonation", SkillchainC = "" }, // Red Lotus Blade
		[975] = new(975) { SkillchainA = "Scission", SkillchainB = "Impaction", SkillchainC = "" }, // Vorpal Blade
		[979] = new(979) { SkillchainA = "Transfixion", SkillchainB = "", SkillchainC = "" }, // Power Slash
		[980] = new(980) { SkillchainA = "Induration", SkillchainB = "Detonation", SkillchainC = "" }, // Freezebite
		[981] = new(981) { SkillchainA = "Fragmentation", SkillchainB = "Distortion", SkillchainC = "" }, // Ground Strike
		[985] = new(985) { SkillchainA = "Darkness", SkillchainB = "Gravitation", SkillchainC = "" }, // Stellar Burst
		[986] = new(986) { SkillchainA = "Distortion", SkillchainB = "Reverberation", SkillchainC = "" }, // Vortex
		[987] = new(987) { SkillchainA = "Reverberation", SkillchainB = "", SkillchainC = "" }, // Shockwave
		[1027] = new(1027) { SkillchainA = "Impaction", SkillchainB = "", SkillchainC = "" }, // Combo
		[1029] = new(1029) { SkillchainA = "Compression", SkillchainB = "", SkillchainC = "" }, // One-Ilm Punch
		[1030] = new(1030) { SkillchainA = "Detonation", SkillchainB = "", SkillchainC = "" }, // Backhand Blow
		[1031] = new(1031) { SkillchainA = "Liquefaction", SkillchainB = "Impaction", SkillchainC = "" }, // Spinning Attack
		[1032] = new(1032) { SkillchainA = "Transfixion", SkillchainB = "Impaction", SkillchainC = "" }, // Howling Fist
		[1033] = new(1033) { SkillchainA = "Fragmentation", SkillchainB = "", SkillchainC = "" }, // Dragon Kick
		[1034] = new(1034) { SkillchainA = "Gravitation", SkillchainB = "Liquefaction", SkillchainC = "" }, // Asuran Fists
		[1039] = new(1039) { SkillchainA = "Scission", SkillchainB = "Detonation", SkillchainC = "" }, // Hurricane Wing
		[1041] = new(1041) { SkillchainA = "Light", SkillchainB = "Fusion", SkillchainC = "" }, // Dragon Breath
		[1088] = new(1088) { SkillchainA = "Fusion", SkillchainB = "Impaction", SkillchainC = "" }, // Goblin Rush
		[1089] = new(1089) { SkillchainA = "Liquefaction", SkillchainB = "", SkillchainC = "" }, // Bomb Toss
		[1090] = new(1090) { SkillchainA = "Liquefaction", SkillchainB = "", SkillchainC = "" }, // Bomb Toss
		[1188] = new(1188) { SkillchainA = "Light", SkillchainB = "Fusion", SkillchainC = "" }, // Final Heaven
		[1189] = new(1189) { SkillchainA = "Darkness", SkillchainB = "Gravitation", SkillchainC = "" }, // Mercy Stroke
		[1190] = new(1190) { SkillchainA = "Light", SkillchainB = "Fusion", SkillchainC = "" }, // Knights of Round
		[1191] = new(1191) { SkillchainA = "Light", SkillchainB = "Fusion", SkillchainC = "" }, // Scourge
		[1192] = new(1192) { SkillchainA = "Darkness", SkillchainB = "Gravitation", SkillchainC = "" }, // Onslaught
		[1193] = new(1193) { SkillchainA = "Light", SkillchainB = "Fusion", SkillchainC = "" }, // Metatron Torment
		[1194] = new(1194) { SkillchainA = "Darkness", SkillchainB = "Gravitation", SkillchainC = "" }, // Catastrophe
		[1195] = new(1195) { SkillchainA = "Light", SkillchainB = "Distortion", SkillchainC = "" }, // Geirskogul
		[1196] = new(1196) { SkillchainA = "Darkness", SkillchainB = "Fragmentation", SkillchainC = "" }, // Blade: Metsu
		[1197] = new(1197) { SkillchainA = "Light", SkillchainB = "Fragmentation", SkillchainC = "" }, // Tachi: Kaiten
		[1198] = new(1198) { SkillchainA = "Light", SkillchainB = "Fragmentation", SkillchainC = "" }, // Randgrith
		[1199] = new(1199) { SkillchainA = "Darkness", SkillchainB = "Distortion", SkillchainC = "" }, // Gate of Tartarus
		[1200] = new(1200) { SkillchainA = "Light", SkillchainB = "Distortion", SkillchainC = "" }, // Namas (??)
		[1201] = new(1201) { SkillchainA = "Darkness", SkillchainB = "Fragmentation", SkillchainC = "" }, // Coronach
		[1390] = new(1390) { SkillchainA = "Transfixion", SkillchainB = "Scission", SkillchainC = "" }, // Amatsu: Torimai
		[1391] = new(1391) { SkillchainA = "Scission", SkillchainB = "Detonation", SkillchainC = "" }, // Amatsu: Kazakiri
		[1392] = new(1392) { SkillchainA = "Induration", SkillchainB = "Detonation", SkillchainC = "" }, // Amatsu: Yukiarashi
		[1393] = new(1393) { SkillchainA = "Distortion", SkillchainB = "Reverberation", SkillchainC = "" }, // Amatsu: Tsukioboro
		[1394] = new(1394) { SkillchainA = "Fusion", SkillchainB = "Compression", SkillchainC = "" }, // Amatsu: Hanaikusa
		[1395] = new(1395) { SkillchainA = "Darkness", SkillchainB = "Fragmentation", SkillchainC = "" }, // Amatsu: Tsukikage
		[1397] = new(1397) { SkillchainA = "Light", SkillchainB = "Distortion", SkillchainC = "" }, // Oisoya
		[1444] = new(1444) { SkillchainA = "Scission", SkillchainB = "Impaction", SkillchainC = "" }, // Vorpal Blade
		[1476] = new(1476) { SkillchainA = "Liquefaction", SkillchainB = "Detonation", SkillchainC = "" }, // Red Lotus Blade
		[1477] = new(1477) { SkillchainA = "Impaction", SkillchainB = "", SkillchainC = "" }, // Flat Blade
		[1478] = new(1478) { SkillchainA = "Fragmentation", SkillchainB = "Scission", SkillchainC = "" }, // Savage Blade
		[1481] = new(1481) { SkillchainA = "Liquefaction", SkillchainB = "Detonation", SkillchainC = "" }, // Red Lotus Blade
		[1483] = new(1483) { SkillchainA = "Scission", SkillchainB = "Impaction", SkillchainC = "" }, // Vorpal Blade
		[1489] = new(1489) { SkillchainA = "Induration", SkillchainB = "Detonation", SkillchainC = "Impaction" }, // Nullifying Dropkick
		[1490] = new(1490) { SkillchainA = "Light", SkillchainB = "Fragmentation", SkillchainC = "" }, // Auroral Uppercut
		[1508] = new(1508) { SkillchainA = "Light", SkillchainB = "Fusion", SkillchainC = "" }, // Luminous Lance
		[1510] = new(1510) { SkillchainA = "Fusion", SkillchainB = "Transfixion", SkillchainC = "" }, // Revelation
		[1517] = new(1517) { SkillchainA = "Fusion", SkillchainB = "Impaction", SkillchainC = "" }, // Goblin Rush
		[1520] = new(1520) { SkillchainA = "Darkness", SkillchainB = "Distortion", SkillchainC = "" }, // Howling Moon
		[1586] = new(1586) { SkillchainA = "Transfixion", SkillchainB = "", SkillchainC = "" }, // Wild Oats
		[1618] = new(1618) { SkillchainA = "Liquefaction", SkillchainB = "", SkillchainC = "" }, // Uppercut
		[1737] = new(1737) { SkillchainA = "Scission", SkillchainB = "Impaction", SkillchainC = "" }, // Vorpal Blade
		[1854] = new(1854) { SkillchainA = "Darkness", SkillchainB = "Gravitation", SkillchainC = "" }, // Stellar Burst
		[1914] = new(1914) { SkillchainA = "Fragmentation", SkillchainB = "Scission", SkillchainC = "" }, // Great Wheel
		[1936] = new(1936) { SkillchainA = "Darkness", SkillchainB = "Gravitation", SkillchainC = "" }, // Shibaraku
		[1940] = new(1940) { SkillchainA = "Induration", SkillchainB = "Detonation", SkillchainC = "" }, // Chimera Ripper
		[1941] = new(1941) { SkillchainA = "Scission", SkillchainB = "Impaction", SkillchainC = "" }, // String Clipper
		[1942] = new(1942) { SkillchainA = "Liquefaction", SkillchainB = "Transfixion", SkillchainC = "" }, // Arcuballista
		[1943] = new(1943) { SkillchainA = "Reverberation", SkillchainB = "Impaction", SkillchainC = "" }, // Slapstick
		[1982] = new(1982) { SkillchainA = "Induration", SkillchainB = "Detonation", SkillchainC = "Impaction" }, // Nullifying Dropkick
		[1983] = new(1983) { SkillchainA = "Light", SkillchainB = "Fragmentation", SkillchainC = "" }, // Auroral Uppercut
		[1998] = new(1998) { SkillchainA = "Transfixion", SkillchainB = "", SkillchainC = "" }, // Hane Fubuki
		[2001] = new(2001) { SkillchainA = "Reverberation", SkillchainB = "Impaction", SkillchainC = "" }, // Happobarai
		[2065] = new(2065) { SkillchainA = "Compression", SkillchainB = "Reverberation", SkillchainC = "" }, // Cannibal Blade
		[2066] = new(2066) { SkillchainA = "Impaction", SkillchainB = "Transfixion", SkillchainC = "" }, // Daze
		[2067] = new(2067) { SkillchainA = "Scission", SkillchainB = "Detonation", SkillchainC = "" }, // Knockout
		[2088] = new(2088) { SkillchainA = "Light", SkillchainB = "Distortion", SkillchainC = "" }, // Victory Beacon
		[2089] = new(2089) { SkillchainA = "Light", SkillchainB = "Fusion", SkillchainC = "" }, // Salamander Flame
		[2090] = new(2090) { SkillchainA = "Light", SkillchainB = "Fragmentation", SkillchainC = "" }, // Typhonic Arrow
		[2091] = new(2091) { SkillchainA = "Darkness", SkillchainB = "Fragmentation", SkillchainC = "" }, // Meteoric Impact
		[2092] = new(2092) { SkillchainA = "Darkness", SkillchainB = "Distortion", SkillchainC = "" }, // Scouring Bubbles
		[2134] = new(2134) { SkillchainA = "Light", SkillchainB = "Distortion", SkillchainC = "" }, // Victory Beacon
		[2135] = new(2135) { SkillchainA = "Light", SkillchainB = "Fusion", SkillchainC = "" }, // Salamander Flame
		[2136] = new(2136) { SkillchainA = "Light", SkillchainB = "Fragmentation", SkillchainC = "" }, // Typhonic Arrow
		[2137] = new(2137) { SkillchainA = "Darkness", SkillchainB = "Fragmentation", SkillchainC = "" }, // Meteoric Impact
		[2138] = new(2138) { SkillchainA = "Darkness", SkillchainB = "Distortion", SkillchainC = "" }, // Scouring Bubbles
		[2140] = new(2140) { SkillchainA = "Distortion", SkillchainB = "Reverberation", SkillchainC = "" }, // Peacebreaker
		[2272] = new(2272) { SkillchainA = "Reverberation", SkillchainB = "Impaction", SkillchainC = "" }, // Bear Killer
		[2273] = new(2273) { SkillchainA = "Light", SkillchainB = "Fragmentation", SkillchainC = "" }, // Uriel Blade
		[2274] = new(2274) { SkillchainA = "Distortion", SkillchainB = "Detonation", SkillchainC = "" }, // Spine Chiller
		[2278] = new(2278) { SkillchainA = "Light", SkillchainB = "Fusion", SkillchainC = "" }, // Glory Slash
		[2280] = new(2280) { SkillchainA = "Light", SkillchainB = "Fragmentation", SkillchainC = "" }, // Iainuki
		[2299] = new(2299) { SkillchainA = "Fragmentation", SkillchainB = "", SkillchainC = "" }, // Bone Crusher
		[2300] = new(2300) { SkillchainA = "Gravitation", SkillchainB = "", SkillchainC = "" }, // Armor Piercer
		[2301] = new(2301) { SkillchainA = "Fusion", SkillchainB = "Liquefaction", SkillchainC = "" }, // Magic Mortar
		[2386] = new(2386) { SkillchainA = "Fragmentation", SkillchainB = "Distortion", SkillchainC = "" }, // Cobra Clamp
		[2444] = new(2444) { SkillchainA = "Fragmentation", SkillchainB = "Scission", SkillchainC = "" }, // Dancer's Fury
		[2445] = new(2445) { SkillchainA = "Distortion", SkillchainB = "Reverberation", SkillchainC = "" }, // Whirling Edge
		[2468] = new(2468) { SkillchainA = "Fragmentation", SkillchainB = "Distortion", SkillchainC = "" }, // King Cobra Clamp
		[2469] = new(2469) { SkillchainA = "Scission", SkillchainB = "", SkillchainC = "" }, // Wasp Sting
		[2470] = new(2470) { SkillchainA = "Scission", SkillchainB = "Detonation", SkillchainC = "" }, // Dancing Edge
		[2472] = new(2472) { SkillchainA = "Reverberation", SkillchainB = "Impaction", SkillchainC = "" }, // Songbird Swoop
		[2476] = new(2476) { SkillchainA = "Fragmentation", SkillchainB = "", SkillchainC = "" }, // Gyre Strike
		[2477] = new(2477) { SkillchainA = "Gravitation", SkillchainB = "Induration", SkillchainC = "" }, // Stag's Charge
		[2478] = new(2478) { SkillchainA = "Light", SkillchainB = "Distortion", SkillchainC = "" }, // Orcsbane
		[2479] = new(2479) { SkillchainA = "Reverberation", SkillchainB = "Impaction", SkillchainC = "" }, // Temblor Blade
		[2486] = new(2486) { SkillchainA = "Darkness", SkillchainB = "", SkillchainC = "" }, // Salvation Scythe
		[2487] = new(2487) { SkillchainA = "Darkness", SkillchainB = "", SkillchainC = "" }, // Salvation Scythe
		[2588] = new(2588) { SkillchainA = "Scission", SkillchainB = "Detonation", SkillchainC = "" }, // Debonair Rush
		[2589] = new(2589) { SkillchainA = "Light", SkillchainB = "Fragmentation", SkillchainC = "" }, // Iridal Pierce
		[2590] = new(2590) { SkillchainA = "Gravitation", SkillchainB = "Reverberation", SkillchainC = "" }, // Lunar Revolution
		[2594] = new(2594) { SkillchainA = "Darkness", SkillchainB = "Gravitation", SkillchainC = "" }, // Quietus Sphere
		[2743] = new(2743) { SkillchainA = "Distortion", SkillchainB = "Scission", SkillchainC = "" }, // String Shredder
		[2744] = new(2744) { SkillchainA = "Fusion", SkillchainB = "Impaction", SkillchainC = "" }, // Armor Shatterer
		[2891] = new(2891) { SkillchainA = "Reverberation", SkillchainB = "Transfixion", SkillchainC = "" }, // Grapeshot
		[2892] = new(2892) { SkillchainA = "Fusion", SkillchainB = "Impaction", SkillchainC = "" }, // Pirate Pummel
		[2893] = new(2893) { SkillchainA = "Fusion", SkillchainB = "Compression", SkillchainC = "" }, // Powder Keg
		[2894] = new(2894) { SkillchainA = "Light", SkillchainB = "Distortion", SkillchainC = "" }, // Walk the Plank
		[2895] = new(2895) { SkillchainA = "Fusion", SkillchainB = "Compression", SkillchainC = "" }, // Knuckle Sandwich
		[2896] = new(2896) { SkillchainA = "Fragmentation", SkillchainB = "Distortion", SkillchainC = "" }, // Imperial Authority
		[2897] = new(2897) { SkillchainA = "Darkness", SkillchainB = "Gravitation", SkillchainC = "" }, // Sixth Element
		[2898] = new(2898) { SkillchainA = "Light", SkillchainB = "Fusion", SkillchainC = "" }, // Shield Subverter
		[2899] = new(2899) { SkillchainA = "Liquefaction", SkillchainB = "Transfixion", SkillchainC = "" }, // Shining Summer Samba
		[2900] = new(2900) { SkillchainA = "Liquefaction", SkillchainB = "Scission", SkillchainC = "Impaction" }, // Lovely Miracle Waltz
		[2901] = new(2901) { SkillchainA = "Fusion", SkillchainB = "Transfixion", SkillchainC = "" }, // Neo Crystal Jig
		[2902] = new(2902) { SkillchainA = "Gravitation", SkillchainB = "Reverberation", SkillchainC = "" }, // Super Crusher Jig
		[3161] = new(3161) { SkillchainA = "Detonation", SkillchainB = "Impaction", SkillchainC = "" }, // Camaraderie of the Crevasse
		[3162] = new(3162) { SkillchainA = "Fusion", SkillchainB = "Impaction", SkillchainC = "" }, // Into the Light
		[3163] = new(3163) { SkillchainA = "Fragmentation", SkillchainB = "Compression", SkillchainC = "" }, // Arduous Decision
		[3164] = new(3164) { SkillchainA = "Light", SkillchainB = "Distortion", SkillchainC = "" }, // 12 Blades of Remorse
		[3168] = new(3168) { SkillchainA = "Liquefaction", SkillchainB = "Transfixion", SkillchainC = "" }, // Aurous Charge
		[3169] = new(3169) { SkillchainA = "Fragmentation", SkillchainB = "Compression", SkillchainC = "" }, // Howling Gust
		[3170] = new(3170) { SkillchainA = "Fusion", SkillchainB = "Transfixion", SkillchainC = "" }, // Righteous Rasp
		[3171] = new(3171) { SkillchainA = "Gravitation", SkillchainB = "Reverberation", SkillchainC = "" }, // Starward Yowl
		[3172] = new(3172) { SkillchainA = "Light", SkillchainB = "Fragmentation", SkillchainC = "" }, // Stalking Prey
		[3176] = new(3176) { SkillchainA = "Light", SkillchainB = "Distortion", SkillchainC = "" }, // Chant du Cygne
		[3179] = new(3179) { SkillchainA = "Light", SkillchainB = "Distortion", SkillchainC = "" }, // Chant du Cygne
		[3185] = new(3185) { SkillchainA = "Darkness", SkillchainB = "Fragmentation", SkillchainC = "" }, // Cloudsplitter
		[3188] = new(3188) { SkillchainA = "Light", SkillchainB = "Distortion", SkillchainC = "" }, // Tachi: Fudo
		[3189] = new(3189) { SkillchainA = "Fragmentation", SkillchainB = "Distortion", SkillchainC = "" }, // King Cobra Clamp
		[3190] = new(3190) { SkillchainA = "Liquefaction", SkillchainB = "Detonation", SkillchainC = "" }, // Red Lotus Blade
		[3192] = new(3192) { SkillchainA = "Scission", SkillchainB = "Impaction", SkillchainC = "" }, // Vorpal Blade
		[3197] = new(3197) { SkillchainA = "Fragmentation", SkillchainB = "Distortion", SkillchainC = "" }, // Ground Strike
		[3198] = new(3198) { SkillchainA = "Reverberation", SkillchainB = "Transfixion", SkillchainC = "" }, // Grapeshot
		[3199] = new(3199) { SkillchainA = "Fusion", SkillchainB = "Impaction", SkillchainC = "" }, // Pirate Pummel
		[3200] = new(3200) { SkillchainA = "Fusion", SkillchainB = "Compression", SkillchainC = "" }, // Powder Keg
		[3201] = new(3201) { SkillchainA = "Light", SkillchainB = "Distortion", SkillchainC = "" }, // Walk the Plank
		[3202] = new(3202) { SkillchainA = "Light", SkillchainB = "Fragmentation", SkillchainC = "" }, // Uriel Blade
		[3203] = new(3203) { SkillchainA = "Darkness", SkillchainB = "Distortion", SkillchainC = "" }, // Scouring Bubbles
		[3204] = new(3204) { SkillchainA = "Darkness", SkillchainB = "Fragmentation", SkillchainC = "" }, // Amatsu: Tsukikage
		[3213] = new(3213) { SkillchainA = "Distortion", SkillchainB = "Reverberation", SkillchainC = "" }, // Vortex
		[3214] = new(3214) { SkillchainA = "Light", SkillchainB = "Fusion", SkillchainC = "" }, // Light Blade
		[3215] = new(3215) { SkillchainA = "Distortion", SkillchainB = "Reverberation", SkillchainC = "" }, // Peacebreaker
		[3216] = new(3216) { SkillchainA = "Liquefaction", SkillchainB = "Detonation", SkillchainC = "" }, // Red Lotus Blade
		[3217] = new(3217) { SkillchainA = "Fragmentation", SkillchainB = "Scission", SkillchainC = "" }, // Savage Blade
		[3231] = new(3231) { SkillchainA = "Scission", SkillchainB = "Detonation", SkillchainC = "" }, // Debonair Rush
		[3232] = new(3232) { SkillchainA = "Light", SkillchainB = "Fragmentation", SkillchainC = "" }, // Iridal Pierce
		[3233] = new(3233) { SkillchainA = "Gravitation", SkillchainB = "Reverberation", SkillchainC = "" }, // Lunar Revolution
		[3234] = new(3234) { SkillchainA = "Induration", SkillchainB = "Detonation", SkillchainC = "Impaction" }, // Nullifying Dropkick
		[3235] = new(3235) { SkillchainA = "Light", SkillchainB = "Fragmentation", SkillchainC = "" }, // Auroral Uppercut
		[3236] = new(3236) { SkillchainA = "Fusion", SkillchainB = "Compression", SkillchainC = "" }, // Knuckle Sandwich
		[3237] = new(3237) { SkillchainA = "Light", SkillchainB = "Distortion", SkillchainC = "" }, // Victory Beacon
		[3238] = new(3238) { SkillchainA = "Light", SkillchainB = "Fusion", SkillchainC = "" }, // Salamander Flame
		[3239] = new(3239) { SkillchainA = "Light", SkillchainB = "Fragmentation", SkillchainC = "" }, // Typhonic Arrow
		[3240] = new(3240) { SkillchainA = "Darkness", SkillchainB = "Fragmentation", SkillchainC = "" }, // Meteoric Impact
		[3243] = new(3243) { SkillchainA = "Fragmentation", SkillchainB = "Distortion", SkillchainC = "" }, // Imperial Authority
		[3244] = new(3244) { SkillchainA = "Darkness", SkillchainB = "Gravitation", SkillchainC = "" }, // Sixth Element
		[3245] = new(3245) { SkillchainA = "Light", SkillchainB = "Fusion", SkillchainC = "" }, // Shield Subverter
		[3252] = new(3252) { SkillchainA = "Scission", SkillchainB = "Detonation", SkillchainC = "" }, // Bisection
		[3253] = new(3253) { SkillchainA = "Gravitation", SkillchainB = "Transfixion", SkillchainC = "" }, // Leaden Salute
		[3254] = new(3254) { SkillchainA = "Compression", SkillchainB = "", SkillchainC = "" }, // Akimbo Shot
		[3255] = new(3255) { SkillchainA = "Darkness", SkillchainB = "Distortion", SkillchainC = "" }, // Grisly Horizon
		[3256] = new(3256) { SkillchainA = "Transfixion", SkillchainB = "", SkillchainC = "" }, // Hane Fubuki
		[3257] = new(3257) { SkillchainA = "Darkness", SkillchainB = "Gravitation", SkillchainC = "" }, // Shibaraku
		[3259] = new(3259) { SkillchainA = "Reverberation", SkillchainB = "Impaction", SkillchainC = "" }, // Happobarai
		[3261] = new(3261) { SkillchainA = "Liquefaction", SkillchainB = "", SkillchainC = "" }, // Bomb Toss
		[3262] = new(3262) { SkillchainA = "Fusion", SkillchainB = "Impaction", SkillchainC = "" }, // Goblin Rush
		[3263] = new(3263) { SkillchainA = "Reverberation", SkillchainB = "Impaction", SkillchainC = "" }, // Bear Killer
		[3264] = new(3264) { SkillchainA = "Darkness", SkillchainB = "", SkillchainC = "" }, // Salvation Scythe
		[3283] = new(3283) { SkillchainA = "Gravitation", SkillchainB = "Transfixion", SkillchainC = "" }, // Iniquitous Stab
		[3284] = new(3284) { SkillchainA = "Detonation", SkillchainB = "Impaction", SkillchainC = "" }, // Shockstorm Edge
		[3285] = new(3285) { SkillchainA = "Darkness", SkillchainB = "Distortion", SkillchainC = "" }, // Choreographed Carnage
		[3286] = new(3286) { SkillchainA = "Fusion", SkillchainB = "Reverberation", SkillchainC = "" }, // Lock and Load
		[3292] = new(3292) { SkillchainA = "Fragmentation", SkillchainB = "", SkillchainC = "" }, // Gyre Strike
		[3293] = new(3293) { SkillchainA = "Gravitation", SkillchainB = "Induration", SkillchainC = "" }, // Stag's Charge
		[3294] = new(3294) { SkillchainA = "Light", SkillchainB = "Distortion", SkillchainC = "" }, // Orcsbane
		[3295] = new(3295) { SkillchainA = "Reverberation", SkillchainB = "Impaction", SkillchainC = "" }, // Songbird Swoop
		[3296] = new(3296) { SkillchainA = "Reverberation", SkillchainB = "Impaction", SkillchainC = "" }, // Temblor Blade
		[3297] = new(3297) { SkillchainA = "Fragmentation", SkillchainB = "Distortion", SkillchainC = "" }, // Cobra Clamp
		[3303] = new(3303) { SkillchainA = "Gravitation", SkillchainB = "Transfixion", SkillchainC = "" }, // Feast of Arrows
		[3305] = new(3305) { SkillchainA = "Fusion", SkillchainB = "Compression", SkillchainC = "" }, // Regurgitated Swarm
		[3306] = new(3306) { SkillchainA = "Gravitation", SkillchainB = "Induration", SkillchainC = "" }, // Setting the Stage
		[3307] = new(3307) { SkillchainA = "Darkness", SkillchainB = "Gravitation", SkillchainC = "" }, // Last Laugh
		[3310] = new(3310) { SkillchainA = "Fragmentation", SkillchainB = "Scission", SkillchainC = "" }, // Dancer's Fury
		[3311] = new(3311) { SkillchainA = "Distortion", SkillchainB = "Reverberation", SkillchainC = "" }, // Whirling Edge
		[3314] = new(3314) { SkillchainA = "Detonation", SkillchainB = "Impaction", SkillchainC = "" }, // True Strike
		[3315] = new(3315) { SkillchainA = "Fusion", SkillchainB = "", SkillchainC = "" }, // Hexa Strike
		[3322] = new(3322) { SkillchainA = "Fusion", SkillchainB = "Impaction", SkillchainC = "" }, // Critical Mass
		[3323] = new(3323) { SkillchainA = "Light", SkillchainB = "Fusion", SkillchainC = "" }, // Fiery Tailings
		[3336] = new(3336) { SkillchainA = "Darkness", SkillchainB = "Distortion", SkillchainC = "" }, // Howling Moon
		[3337] = new(3337) { SkillchainA = "Gravitation", SkillchainB = "Transfixion", SkillchainC = "" }, // Lunar Bay
		[3351] = new(3351) { SkillchainA = "Transfixion", SkillchainB = "", SkillchainC = "" }, // Wild Oats
		[3356] = new(3356) { SkillchainA = "Liquefaction", SkillchainB = "", SkillchainC = "" }, // Uppercut
		[3381] = new(3381) { SkillchainA = "Fragmentation", SkillchainB = "Transfixion", SkillchainC = "" }, // Frenzied Thrust
		[3382] = new(3382) { SkillchainA = "Gravitation", SkillchainB = "Scission", SkillchainC = "" }, // Sinner's Cross
		[3383] = new(3383) { SkillchainA = "Fusion", SkillchainB = "Compression", SkillchainC = "" }, // Open Coffin
		[3385] = new(3385) { SkillchainA = "Darkness", SkillchainB = "Distortion", SkillchainC = "" }, // Hemocladis
		[3411] = new(3411) { SkillchainA = "Transfixion", SkillchainB = "", SkillchainC = "" }, // Power Slash
		[3412] = new(3412) { SkillchainA = "Induration", SkillchainB = "Detonation", SkillchainC = "" }, // Freezebite
		[3413] = new(3413) { SkillchainA = "Impaction", SkillchainB = "", SkillchainC = "" }, // Combo
		[3414] = new(3414) { SkillchainA = "Compression", SkillchainB = "", SkillchainC = "" }, // One-Ilm Punch
		[3415] = new(3415) { SkillchainA = "Transfixion", SkillchainB = "Impaction", SkillchainC = "" }, // Howling Fist
		[3416] = new(3416) { SkillchainA = "Fragmentation", SkillchainB = "", SkillchainC = "" }, // Dragon Kick
		[3417] = new(3417) { SkillchainA = "Gravitation", SkillchainB = "Liquefaction", SkillchainC = "" }, // Asuran Fists
		[3418] = new(3418) { SkillchainA = "Transfixion", SkillchainB = "Scission", SkillchainC = "" }, // Amatsu: Torimai
		[3419] = new(3419) { SkillchainA = "Scission", SkillchainB = "Detonation", SkillchainC = "" }, // Amatsu: Kazakiri
		[3420] = new(3420) { SkillchainA = "Induration", SkillchainB = "Detonation", SkillchainC = "" }, // Amatsu: Yukiarashi
		[3421] = new(3421) { SkillchainA = "Distortion", SkillchainB = "Reverberation", SkillchainC = "" }, // Amatsu: Tsukioboro
		[3422] = new(3422) { SkillchainA = "Fusion", SkillchainB = "Compression", SkillchainC = "" }, // Amatsu: Hanaikusa
		[3423] = new(3423) { SkillchainA = "Scission", SkillchainB = "", SkillchainC = "" }, // Wasp Sting
		[3424] = new(3424) { SkillchainA = "Scission", SkillchainB = "Detonation", SkillchainC = "" }, // Dancing Edge
		[3425] = new(3425) { SkillchainA = "Impaction", SkillchainB = "", SkillchainC = "" }, // Flat Blade
		[3431] = new(3431) { SkillchainA = "Scission", SkillchainB = "", SkillchainC = "" }, // Fast Blade
		[3432] = new(3432) { SkillchainA = "Fragmentation", SkillchainB = "Scission", SkillchainC = "" }, // Savage Blade
		[3434] = new(3434) { SkillchainA = "Gravitation", SkillchainB = "Scission", SkillchainC = "" }, // Tachi: Kamai
		[3435] = new(3435) { SkillchainA = "Light", SkillchainB = "Fragmentation", SkillchainC = "" }, // Iainuki
		[3436] = new(3436) { SkillchainA = "Transfixion", SkillchainB = "Impaction", SkillchainC = "" }, // Tachi: Goten
		[3437] = new(3437) { SkillchainA = "Fusion", SkillchainB = "Compression", SkillchainC = "" }, // Tachi: Kasha
		[3438] = new(3438) { SkillchainA = "Light", SkillchainB = "Fusion", SkillchainC = "" }, // Dragon Breath
		[3439] = new(3439) { SkillchainA = "Scission", SkillchainB = "Detonation", SkillchainC = "" }, // Hurricane Wing
		[3445] = new(3445) { SkillchainA = "Detonation", SkillchainB = "Impaction", SkillchainC = "" }, // Merciless Strike
		[3448] = new(3448) { SkillchainA = "Liquefaction", SkillchainB = "", SkillchainC = "" }, // Uppercut
		[3454] = new(3454) { SkillchainA = "Light", SkillchainB = "Fusion", SkillchainC = "" }, // Coming Up Roses
		[3466] = new(3466) { SkillchainA = "Induration", SkillchainB = "", SkillchainC = "" }, // Paralyzing Microtube
		[3467] = new(3467) { SkillchainA = "Liquefaction", SkillchainB = "Detonation", SkillchainC = "" }, // Silencing Microtube
		[3468] = new(3468) { SkillchainA = "Gravitation", SkillchainB = "Induration", SkillchainC = "" }, // Binding Microtube
		[3469] = new(3469) { SkillchainA = "Light", SkillchainB = "Fusion", SkillchainC = "" }, // Twirling Dervish
		[3470] = new(3470) { SkillchainA = "Fragmentation", SkillchainB = "Scission", SkillchainC = "" }, // Great Wheel
		[3471] = new(3471) { SkillchainA = "Light", SkillchainB = "Fusion", SkillchainC = "" }, // Light Blade
		[3472] = new(3472) { SkillchainA = "Distortion", SkillchainB = "Reverberation", SkillchainC = "" }, // Vortex
		[3473] = new(3473) { SkillchainA = "Darkness", SkillchainB = "Gravitation", SkillchainC = "" }, // Stellar Burst
		[3487] = new(3487) { SkillchainA = "Reverberation", SkillchainB = "Transfixion", SkillchainC = "Detonation" }, // Sidewinder
		[3488] = new(3488) { SkillchainA = "Fusion", SkillchainB = "", SkillchainC = "" }, // Arching Arrow
		[3489] = new(3489) { SkillchainA = "Darkness", SkillchainB = "Gravitation", SkillchainC = "" }, // Stellar Arrow
		[3490] = new(3490) { SkillchainA = "Fragmentation", SkillchainB = "Distortion", SkillchainC = "" }, // Lux Arrow
		[3491] = new(3491) { SkillchainA = "Reverberation", SkillchainB = "Transfixion", SkillchainC = "" }, // Grapeshot
		[3492] = new(3492) { SkillchainA = "Fusion", SkillchainB = "Impaction", SkillchainC = "" }, // Pirate Pummel
		[3493] = new(3493) { SkillchainA = "Fusion", SkillchainB = "Compression", SkillchainC = "" }, // Powder Keg
		[3494] = new(3494) { SkillchainA = "Light", SkillchainB = "Distortion", SkillchainC = "" }, // Walk the Plank
		[3495] = new(3495) { SkillchainA = "Fragmentation", SkillchainB = "Distortion", SkillchainC = "" }, // Ground Strike
		[3496] = new(3496) { SkillchainA = "Light", SkillchainB = "Fragmentation", SkillchainC = "" }, // Hollow Smite
		[3497] = new(3497) { SkillchainA = "Darkness", SkillchainB = "Distortion", SkillchainC = "" }, // Sarva's Storm
		[3498] = new(3498) { SkillchainA = "Darkness", SkillchainB = "Distortion", SkillchainC = "" }, // Sarva's Storm
		[3499] = new(3499) { SkillchainA = "Light", SkillchainB = "Fragmentation", SkillchainC = "" }, // Soturi's Fury
		[3500] = new(3500) { SkillchainA = "Light", SkillchainB = "Fragmentation", SkillchainC = "" }, // Celidon's Torment
		[3501] = new(3501) { SkillchainA = "Light", SkillchainB = "Distortion", SkillchainC = "" }, // Tachi: Mudo
		[3502] = new(3502) { SkillchainA = "", SkillchainB = "", SkillchainC = "" }, // Nott
		[3503] = new(3503) { SkillchainA = "Darkness", SkillchainB = "Gravitation", SkillchainC = "" }, // Justicebreaker
		[3536] = new(3536) { SkillchainA = "Distortion", SkillchainB = "Detonation", SkillchainC = "" }, // Spine Chiller
		[3537] = new(3537) { SkillchainA = "Darkness", SkillchainB = "Gravitation", SkillchainC = "" }, // Quietus Sphere
		[3538] = new(3538) { SkillchainA = "Fusion", SkillchainB = "Compression", SkillchainC = "" }, // Null Blast
		[3542] = new(3542) { SkillchainA = "Light", SkillchainB = "Distortion", SkillchainC = "" }, // Oisoya
		[3543] = new(3543) { SkillchainA = "Fusion", SkillchainB = "Compression", SkillchainC = "" }, // Knuckle Sandwich
		[3544] = new(3544) { SkillchainA = "Distortion", SkillchainB = "Reverberation", SkillchainC = "" }, // Whirling Edge
		[3551] = new(3551) { SkillchainA = "Gravitation", SkillchainB = "Transfixion", SkillchainC = "" }, // Lunar Bay
		[3556] = new(3556) { SkillchainA = "Impaction", SkillchainB = "", SkillchainC = "" }, // Amatsu: Fuga
		[3557] = new(3557) { SkillchainA = "Induration", SkillchainB = "", SkillchainC = "" }, // Amatsu: Kyori
		[3558] = new(3558) { SkillchainA = "Reverberation", SkillchainB = "Impaction", SkillchainC = "" }, // Amatsu: Hanadoki
		[3559] = new(3559) { SkillchainA = "Liquefaction", SkillchainB = "", SkillchainC = "" }, // Amatsu: Choun
		[3560] = new(3560) { SkillchainA = "Light", SkillchainB = "Fragmentation", SkillchainC = "" }, // Amatsu: Gachirin
		[3561] = new(3561) { SkillchainA = "Fusion", SkillchainB = "", SkillchainC = "" }, // Amatsu: Suien
		[3579] = new(3579) { SkillchainA = "Distortion", SkillchainB = "Scission", SkillchainC = "" }, // Expunge Magic
		[3580] = new(3580) { SkillchainA = "Fusion", SkillchainB = "Reverberation", SkillchainC = "" }, // Harmonic Displacement
		[3581] = new(3581) { SkillchainA = "Fragmentation", SkillchainB = "Compression", SkillchainC = "" }, // Sight Unseen
		[3582] = new(3582) { SkillchainA = "Gravitation", SkillchainB = "Liquefaction", SkillchainC = "" }, // Darkest Hour
		[3585] = new(3585) { SkillchainA = "Light", SkillchainB = "Fusion", SkillchainC = "" }, // Naakual's Vengeance
		[3591] = new(3591) { SkillchainA = "Compression", SkillchainB = "Scission", SkillchainC = "" }, // Tartaric Sigil
		[3592] = new(3592) { SkillchainA = "Fusion", SkillchainB = "Transfixion", SkillchainC = "" }, // Null Field
		[3593] = new(3593) { SkillchainA = "Distortion", SkillchainB = "Detonation", SkillchainC = "" }, // Alabaster Burst
		[3594] = new(3594) { SkillchainA = "Gravitation", SkillchainB = "Scission", SkillchainC = "" }, // Noble Frenzy
		[3595] = new(3595) { SkillchainA = "Fragmentation", SkillchainB = "Scission", SkillchainC = "" }, // Fulminous Fury
		[3596] = new(3596) { SkillchainA = "Light", SkillchainB = "Distortion", SkillchainC = "" }, // No Quarter
		[3611] = new(3611) { SkillchainA = "Light", SkillchainB = "Fusion", SkillchainC = "" }, // Inexorable Strike
		[3617] = new(3617) { SkillchainA = "Gravitation", SkillchainB = "Transfixion", SkillchainC = "" }, // Feast of Arrows
		[3618] = new(3618) { SkillchainA = "Fusion", SkillchainB = "Compression", SkillchainC = "" }, // Regurgitated Swarm
		[3619] = new(3619) { SkillchainA = "Gravitation", SkillchainB = "Induration", SkillchainC = "" }, // Setting the Stage
		[3620] = new(3620) { SkillchainA = "Darkness", SkillchainB = "Gravitation", SkillchainC = "" }, // Last Laugh
		[3621] = new(3621) { SkillchainA = "Light", SkillchainB = "Fusion", SkillchainC = "" }, // Luminous Lance
		[3623] = new(3623) { SkillchainA = "Fusion", SkillchainB = "Transfixion", SkillchainC = "" }, // Revelation
		[3632] = new(3632) { SkillchainA = "Fragmentation", SkillchainB = "Transfixion", SkillchainC = "" }, // Frenzied Thrust
		[3633] = new(3633) { SkillchainA = "Gravitation", SkillchainB = "Scission", SkillchainC = "" }, // Sinner's Cross
		[3634] = new(3634) { SkillchainA = "Fusion", SkillchainB = "Compression", SkillchainC = "" }, // Open Coffin
		[3636] = new(3636) { SkillchainA = "Darkness", SkillchainB = "Distortion", SkillchainC = "" }, // Hemocladis
		[3637] = new(3637) { SkillchainA = "Liquefaction", SkillchainB = "Transfixion", SkillchainC = "" }, // Shining Summer Samba
		[3638] = new(3638) { SkillchainA = "Liquefaction", SkillchainB = "Scission", SkillchainC = "Impaction" }, // Lovely Miracle Waltz
		[3639] = new(3639) { SkillchainA = "Fusion", SkillchainB = "Transfixion", SkillchainC = "" }, // Neo Crystal Jig
		[3640] = new(3640) { SkillchainA = "Gravitation", SkillchainB = "Reverberation", SkillchainC = "" }, // Super Crusher Jig
		[3645] = new(3645) { SkillchainA = "Light", SkillchainB = "Fusion", SkillchainC = "" }, // Inexorable Strike
		[3647] = new(3647) { SkillchainA = "Detonation", SkillchainB = "Impaction", SkillchainC = "" }, // Merciless Strike
		[3653] = new(3653) { SkillchainA = "Compression", SkillchainB = "Scission", SkillchainC = "" }, // Tartaric Sigil
		[3654] = new(3654) { SkillchainA = "Fusion", SkillchainB = "Transfixion", SkillchainC = "" }, // Null Field
		[3655] = new(3655) { SkillchainA = "Distortion", SkillchainB = "Detonation", SkillchainC = "" }, // Alabaster Burst
		[3656] = new(3656) { SkillchainA = "Gravitation", SkillchainB = "Scission", SkillchainC = "" }, // Noble Frenzy
		[3657] = new(3657) { SkillchainA = "Fragmentation", SkillchainB = "Scission", SkillchainC = "" }, // Fulminous Fury
		[3658] = new(3658) { SkillchainA = "Light", SkillchainB = "Distortion", SkillchainC = "" }, // No Quarter
		[3677] = new(3677) { SkillchainA = "Detonation", SkillchainB = "Impaction", SkillchainC = "" }, // Camaraderie of the Crevasse
		[3678] = new(3678) { SkillchainA = "Fusion", SkillchainB = "Impaction", SkillchainC = "" }, // Into the Light
		[3679] = new(3679) { SkillchainA = "Fragmentation", SkillchainB = "Compression", SkillchainC = "" }, // Arduous Decision
		[3680] = new(3680) { SkillchainA = "Light", SkillchainB = "Distortion", SkillchainC = "" }, // 12 Blades of Remorse
		[3684] = new(3684) { SkillchainA = "Liquefaction", SkillchainB = "Transfixion", SkillchainC = "" }, // Aurous Charge
		[3685] = new(3685) { SkillchainA = "Fragmentation", SkillchainB = "Compression", SkillchainC = "" }, // Howling Gust
		[3686] = new(3686) { SkillchainA = "Fusion", SkillchainB = "Transfixion", SkillchainC = "" }, // Righteous Rasp
		[3687] = new(3687) { SkillchainA = "Gravitation", SkillchainB = "Reverberation", SkillchainC = "" }, // Starward Yowl
		[3688] = new(3688) { SkillchainA = "Light", SkillchainB = "Fragmentation", SkillchainC = "" }, // Stalking Prey
		[3691] = new(3691) { SkillchainA = "Fusion", SkillchainB = "", SkillchainC = "" }, // Bludgeon
		[3692] = new(3692) { SkillchainA = "Distortion", SkillchainB = "", SkillchainC = "" }, // Deal Out
		[3699] = new(3699) { SkillchainA = "Distortion", SkillchainB = "Scission", SkillchainC = "" }, // Expunge Magic
		[3700] = new(3700) { SkillchainA = "Fusion", SkillchainB = "Reverberation", SkillchainC = "" }, // Harmonic Displacement
		[3701] = new(3701) { SkillchainA = "Fragmentation", SkillchainB = "Compression", SkillchainC = "" }, // Sight Unseen
		[3702] = new(3702) { SkillchainA = "Gravitation", SkillchainB = "Liquefaction", SkillchainC = "" }, // Darkest Hour
		[3705] = new(3705) { SkillchainA = "Light", SkillchainB = "Fusion", SkillchainC = "" }, // Naakual's Vengeance
		[3706] = new(3706) { SkillchainA = "", SkillchainB = "", SkillchainC = "" }, // Cross Reaver
		[3707] = new(3707) { SkillchainA = "Reverberation", SkillchainB = "Impaction", SkillchainC = "" }, // Circle Blade
		[3708] = new(3708) { SkillchainA = "Gravitation", SkillchainB = "", SkillchainC = "" }, // Swift Blade
		[3709] = new(3709) { SkillchainA = "Light", SkillchainB = "Distortion", SkillchainC = "" }, // Chant du Cygne
		[3711] = new(3711) { SkillchainA = "Scission", SkillchainB = "Impaction", SkillchainC = "" }, // Vorpal Blade
		[3713] = new(3713) { SkillchainA = "Light", SkillchainB = "Distortion", SkillchainC = "" }, // Chant du Cygne
		[3715] = new(3715) { SkillchainA = "Scission", SkillchainB = "", SkillchainC = "" }, // Rampage
		[3716] = new(3716) { SkillchainA = "Scission", SkillchainB = "Impaction", SkillchainC = "" }, // Calamity
		[3718] = new(3718) { SkillchainA = "Darkness", SkillchainB = "Fragmentation", SkillchainC = "" }, // Cloudsplitter
		[3719] = new(3719) { SkillchainA = "Reverberation", SkillchainB = "Scission", SkillchainC = "" }, // Spinning Scythe
		[3721] = new(3721) { SkillchainA = "Induration", SkillchainB = "", SkillchainC = "" }, // Guillotine
		[3722] = new(3722) { SkillchainA = "Induration", SkillchainB = "Detonation", SkillchainC = "" }, // Tachi: Yukikaze
		[3723] = new(3723) { SkillchainA = "Distortion", SkillchainB = "Reverberation", SkillchainC = "" }, // Tachi: Gekko
		[3725] = new(3725) { SkillchainA = "Fusion", SkillchainB = "Compression", SkillchainC = "" }, // Tachi: Kasha
		[3726] = new(3726) { SkillchainA = "Light", SkillchainB = "Distortion", SkillchainC = "" }, // Tachi: Fudo
		[3732] = new(3732) { SkillchainA = "Impaction", SkillchainB = "", SkillchainC = "" }, // Amatsu: Fuga
		[3733] = new(3733) { SkillchainA = "Induration", SkillchainB = "", SkillchainC = "" }, // Amatsu: Kyori
		[3734] = new(3734) { SkillchainA = "Reverberation", SkillchainB = "Impaction", SkillchainC = "" }, // Amatsu: Hanadoki
		[3735] = new(3735) { SkillchainA = "Liquefaction", SkillchainB = "", SkillchainC = "" }, // Amatsu: Choun
		[3736] = new(3736) { SkillchainA = "Light", SkillchainB = "Fragmentation", SkillchainC = "" }, // Amatsu: Gachirin
		[3737] = new(3737) { SkillchainA = "Fusion", SkillchainB = "", SkillchainC = "" }, // Amatsu: Suien
		[3738] = new(3738) { SkillchainA = "", SkillchainB = "", SkillchainC = "" }, // Rise From Ashes
		[3740] = new(3740) { SkillchainA = "Light", SkillchainB = "Fusion", SkillchainC = "" }, // Final Exam
		[3741] = new(3741) { SkillchainA = "Darkness", SkillchainB = "Gravitation", SkillchainC = "" }, // Doctor's Orders
		[3742] = new(3742) { SkillchainA = "Fragmentation", SkillchainB = "Transfixion", SkillchainC = "" }, // Empirical Research
		[3743] = new(3743) { SkillchainA = "Distortion", SkillchainB = "Scission", SkillchainC = "" }, // Lesson in Pain
		[3840] = new(3840) { SkillchainA = "Reverberation", SkillchainB = "", SkillchainC = "" }, // Foot Kick
		[3842] = new(3842) { SkillchainA = "Impaction", SkillchainB = "", SkillchainC = "" }, // Whirl Claws
		[3843] = new(3843) { SkillchainA = "Detonation", SkillchainB = "", SkillchainC = "" }, // Head Butt
		[3845] = new(3845) { SkillchainA = "Transfixion", SkillchainB = "", SkillchainC = "" }, // Wild Oats
		[3846] = new(3846) { SkillchainA = "Scission", SkillchainB = "", SkillchainC = "" }, // Leaf Dagger
		[3849] = new(3849) { SkillchainA = "Impaction", SkillchainB = "", SkillchainC = "" }, // Razor Fang
		[3850] = new(3850) { SkillchainA = "Scission", SkillchainB = "", SkillchainC = "" }, // Claw Cyclone
		[3851] = new(3851) { SkillchainA = "Impaction", SkillchainB = "", SkillchainC = "" }, // Tail Blow
		[3853] = new(3853) { SkillchainA = "Reverberation", SkillchainB = "", SkillchainC = "" }, // Blockhead
		[3854] = new(3854) { SkillchainA = "Liquefaction", SkillchainB = "", SkillchainC = "" }, // Brain Crush
		[3857] = new(3857) { SkillchainA = "Impaction", SkillchainB = "", SkillchainC = "" }, // Lamb Chop
		[3859] = new(3859) { SkillchainA = "Reverberation", SkillchainB = "", SkillchainC = "" }, // Sheep Charge
		[3863] = new(3863) { SkillchainA = "Scission", SkillchainB = "", SkillchainC = "" }, // Big Scissors
		[3866] = new(3866) { SkillchainA = "Transfixion", SkillchainB = "", SkillchainC = "" }, // Needleshot
		[3867] = new(3867) { SkillchainA = "Darkness", SkillchainB = "Fragmentation", SkillchainC = "" }, // ??? Needles
		[3868] = new(3868) { SkillchainA = "Compression", SkillchainB = "", SkillchainC = "" }, // Frogkick
		[3875] = new(3875) { SkillchainA = "Reverberation", SkillchainB = "", SkillchainC = "" }, // Power Attack
		[3877] = new(3877) { SkillchainA = "Detonation", SkillchainB = "", SkillchainC = "" }, // Rhino Attack
		[3885] = new(3885) { SkillchainA = "Detonation", SkillchainB = "", SkillchainC = "" }, // Mandibular Bite
		[3891] = new(3891) { SkillchainA = "Impaction", SkillchainB = "", SkillchainC = "" }, // Nimble Snap
		[3892] = new(3892) { SkillchainA = "Impaction", SkillchainB = "", SkillchainC = "" }, // Cyclotail
		[3894] = new(3894) { SkillchainA = "Liquefaction", SkillchainB = "", SkillchainC = "" }, // Double Claw
		[3895] = new(3895) { SkillchainA = "Reverberation", SkillchainB = "", SkillchainC = "" }, // Grapple
		[3897] = new(3897) { SkillchainA = "Impaction", SkillchainB = "", SkillchainC = "" }, // Spinning Top
		[3900] = new(3900) { SkillchainA = "Compression", SkillchainB = "", SkillchainC = "" }, // Suction
		[3904] = new(3904) { SkillchainA = "Impaction", SkillchainB = "", SkillchainC = "" }, // Sudden Lunge
		[3905] = new(3905) { SkillchainA = "Scission", SkillchainB = "", SkillchainC = "" }, // Spiral Spin
		[3909] = new(3909) { SkillchainA = "Liquefaction", SkillchainB = "", SkillchainC = "" }, // Scythe Tail
		[3910] = new(3910) { SkillchainA = "Induration", SkillchainB = "", SkillchainC = "" }, // Ripper Fang
		[3911] = new(3911) { SkillchainA = "Darkness", SkillchainB = "Gravitation", SkillchainC = "" }, // Chomp Rush
		[3915] = new(3915) { SkillchainA = "Reverberation", SkillchainB = "", SkillchainC = "" }, // Back Heel
		[3919] = new(3919) { SkillchainA = "Liquefaction", SkillchainB = "", SkillchainC = "" }, // Tortoise Stomp
		[3922] = new(3922) { SkillchainA = "Gravitation", SkillchainB = "Liquefaction", SkillchainC = "" }, // Wing Slap
		[3923] = new(3923) { SkillchainA = "Scission", SkillchainB = "", SkillchainC = "" }, // Beak Lunge
		[3925] = new(3925) { SkillchainA = "Transfixion", SkillchainB = "", SkillchainC = "" }, // Recoil Dive
		[3927] = new(3927) { SkillchainA = "Scission", SkillchainB = "", SkillchainC = "" }, // Sensilla Blades
		[3928] = new(3928) { SkillchainA = "Distortion", SkillchainB = "Detonation", SkillchainC = "" }, // Tegmina Buffet
		[3930] = new(3930) { SkillchainA = "Fusion", SkillchainB = "Reverberation", SkillchainC = "" }, // Swooping Frenzy
		[3931] = new(3931) { SkillchainA = "Induration", SkillchainB = "", SkillchainC = "" }, // Sweeping Gouge
		[3933] = new(3933) { SkillchainA = "Light", SkillchainB = "Distortion", SkillchainC = "" }, // Pentapeck
		[3934] = new(3934) { SkillchainA = "Impaction", SkillchainB = "", SkillchainC = "" }, // Tickling Tendrils
		[3938] = new(3938) { SkillchainA = "Compression", SkillchainB = "", SkillchainC = "" }, // Somersault
		[3941] = new(3941) { SkillchainA = "Transfixion", SkillchainB = "", SkillchainC = "" }, // Pecking Flurry
		[3942] = new(3942) { SkillchainA = "Transfixion", SkillchainB = "", SkillchainC = "" }, // Sickle Slash
		[4050] = new(4050) { SkillchainA = "Transfixion", SkillchainB = "", SkillchainC = "" }, // Wild Oats
		[4124] = new(4124) { SkillchainA = "Liquefaction", SkillchainB = "", SkillchainC = "" }, // Bomb Toss
		[4158] = new(4158) { SkillchainA = "Darkness", SkillchainB = "Fragmentation", SkillchainC = "" }, // Blade: Metsu
		[4211] = new(4211) { SkillchainA = "Gravitation", SkillchainB = "Transfixion", SkillchainC = "" }, // Iniquitous Stab
		[4212] = new(4212) { SkillchainA = "Detonation", SkillchainB = "Impaction", SkillchainC = "" }, // Shockstorm Edge
		[4213] = new(4213) { SkillchainA = "Darkness", SkillchainB = "Distortion", SkillchainC = "" }, // Choreographed Carnage
		[4214] = new(4214) { SkillchainA = "Fusion", SkillchainB = "Reverberation", SkillchainC = "" }, // Lock and Load
	};
}
