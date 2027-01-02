using System.Collections.Generic;

namespace ResourceExtractor.Models.Abilities;

public class WeaponSkill(int id) : Ability(id) {
	public const int Limit = 0x0200;
	public const int Offset = 0x0000;

	[FieldInfo]
	public sealed override string Prefix { get; set; }

	[FieldInfo]
	public int? Skill { get; set; }
	[FieldInfo]
	public string SkillchainA { get; set; }
	[FieldInfo]
	public string SkillchainB { get; set; }
	[FieldInfo]
	public string SkillchainC { get; set; }

	public static WeaponSkill GetBase(int id) =>
		Fixes.TryGetValue(id, out var fix) ? fix : new(id);

	private static readonly Dictionary<int, WeaponSkill> Fixes = new() {
		[1] = new(1) { Skill = 1, SkillchainA = "Impaction", SkillchainB = "", SkillchainC = "" }, // Combo
		[2] = new(2) { Skill = 1, SkillchainA = "Impaction", SkillchainB = "Reverberation", SkillchainC = "" }, // Shoulder Tackle
		[3] = new(3) { Skill = 1, SkillchainA = "Compression", SkillchainB = "", SkillchainC = "" }, // One Inch Punch
		[4] = new(4) { Skill = 1, SkillchainA = "Detonation", SkillchainB = "", SkillchainC = "" }, // Backhand Blow
		[5] = new(5) { Skill = 1, SkillchainA = "Impaction", SkillchainB = "", SkillchainC = "" }, // Raging Fists
		[6] = new(6) { Skill = 1, SkillchainA = "Liquefaction", SkillchainB = "Impaction", SkillchainC = "" }, // Spinning Attack
		[7] = new(7) { Skill = 1, SkillchainA = "Transfixion", SkillchainB = "Impaction", SkillchainC = "" }, // Howling Fist
		[8] = new(8) { Skill = 1, SkillchainA = "Fragmentation", SkillchainB = "", SkillchainC = "" }, // Dragon Kick
		[9] = new(9) { Skill = 1, SkillchainA = "Gravitation", SkillchainB = "Liquefaction", SkillchainC = "" }, // Asuran Fists
		[10] = new(10) { Skill = 1, SkillchainA = "Light", SkillchainB = "Fusion", SkillchainC = "" }, // Final Heaven
		[11] = new(11) { Skill = 1, SkillchainA = "Fusion", SkillchainB = "Transfixion", SkillchainC = "" }, // Ascetic's Fury
		[12] = new(12) { Skill = 1, SkillchainA = "Gravitation", SkillchainB = "Liquefaction", SkillchainC = "" }, // Stringing Pummel
		[13] = new(13) { Skill = 1, SkillchainA = "Induration", SkillchainB = "Impaction", SkillchainC = "Detonation" }, // Tornado Kick
		[14] = new(14) { Skill = 1, SkillchainA = "Light", SkillchainB = "Fragmentation", SkillchainC = "" }, // Victory Smite
		[15] = new(15) { Skill = 1, SkillchainA = "Fusion", SkillchainB = "Reverberation", SkillchainC = "" }, // Shijin Spiral
		[16] = new(16) { Skill = 2, SkillchainA = "Scission", SkillchainB = "", SkillchainC = "" }, // Wasp Sting
		[17] = new(17) { Skill = 2, SkillchainA = "Scission", SkillchainB = "", SkillchainC = "" }, // Viper Bite
		[18] = new(18) { Skill = 2, SkillchainA = "Reverberation", SkillchainB = "", SkillchainC = "" }, // Shadowstitch
		[19] = new(19) { Skill = 2, SkillchainA = "Detonation", SkillchainB = "", SkillchainC = "" }, // Gust Slash
		[20] = new(20) { Skill = 2, SkillchainA = "Detonation", SkillchainB = "Impaction", SkillchainC = "" }, // Cyclone
		[21] = new(21) { Skill = 2, SkillchainA = "", SkillchainB = "", SkillchainC = "" }, // Energy Steal
		[22] = new(22) { Skill = 2, SkillchainA = "", SkillchainB = "", SkillchainC = "" }, // Energy Drain
		[23] = new(23) { Skill = 2, SkillchainA = "Scission", SkillchainB = "Detonation", SkillchainC = "" }, // Dancing Edge
		[24] = new(24) { Skill = 2, SkillchainA = "Fragmentation", SkillchainB = "", SkillchainC = "" }, // Shark Bite
		[25] = new(25) { Skill = 2, SkillchainA = "Gravitation", SkillchainB = "Transfixion", SkillchainC = "" }, // Evisceration
		[26] = new(26) { Skill = 2, SkillchainA = "Darkness", SkillchainB = "Gravitation", SkillchainC = "" }, // Mercy Stroke
		[27] = new(27) { Skill = 2, SkillchainA = "Fusion", SkillchainB = "Compression", SkillchainC = "" }, // Mandalic Stab
		[28] = new(28) { Skill = 2, SkillchainA = "Fragmentation", SkillchainB = "Distortion", SkillchainC = "" }, // Mordant Rime
		[29] = new(29) { Skill = 2, SkillchainA = "Distortion", SkillchainB = "Scission", SkillchainC = "" }, // Pyrrhic Kleos
		[30] = new(30) { Skill = 2, SkillchainA = "Scission", SkillchainB = "Detonation", SkillchainC = "Impaction" }, // Aeolian Edge
		[31] = new(31) { Skill = 2, SkillchainA = "Darkness", SkillchainB = "Distortion", SkillchainC = "" }, // Rudra's Storm
		[32] = new(32) { Skill = 3, SkillchainA = "Scission", SkillchainB = "", SkillchainC = "" }, // Fast Blade
		[33] = new(33) { Skill = 3, SkillchainA = "Liquefaction", SkillchainB = "", SkillchainC = "" }, // Burning Blade
		[34] = new(34) { Skill = 3, SkillchainA = "Liquefaction", SkillchainB = "Detonation", SkillchainC = "" }, // Red Lotus Blade
		[35] = new(35) { Skill = 3, SkillchainA = "Impaction", SkillchainB = "", SkillchainC = "" }, // Flat Blade
		[36] = new(36) { Skill = 3, SkillchainA = "Scission", SkillchainB = "", SkillchainC = "" }, // Shining Blade
		[37] = new(37) { Skill = 3, SkillchainA = "Scission", SkillchainB = "", SkillchainC = "" }, // Seraph Blade
		[38] = new(38) { Skill = 3, SkillchainA = "Reverberation", SkillchainB = "Impaction", SkillchainC = "" }, // Circle Blade
		[39] = new(39) { Skill = 3, Element = 15, SkillchainA = "", SkillchainB = "", SkillchainC = "" }, // Spirits Within
		[40] = new(40) { Skill = 3, SkillchainA = "Scission", SkillchainB = "Impaction", SkillchainC = "" }, // Vorpal Blade
		[41] = new(41) { Skill = 3, SkillchainA = "Gravitation", SkillchainB = "", SkillchainC = "" }, // Swift Blade
		[42] = new(42) { Skill = 3, SkillchainA = "Fragmentation", SkillchainB = "Scission", SkillchainC = "" }, // Savage Blade
		[43] = new(43) { Skill = 3, SkillchainA = "Light", SkillchainB = "Fusion", SkillchainC = "" }, // Knights of Round
		[44] = new(44) { Skill = 3, SkillchainA = "Fragmentation", SkillchainB = "Distortion", SkillchainC = "" }, // Death Blossom
		[45] = new(45) { Skill = 3, Element = 15, SkillchainA = "Fusion", SkillchainB = "Reverberation", SkillchainC = "" }, // Atonement
		[46] = new(46) { Skill = 3, SkillchainA = "Distortion", SkillchainB = "Scission", SkillchainC = "" }, // Expiacion
		[47] = new(47) { Skill = 3, SkillchainA = "", SkillchainB = "", SkillchainC = "" }, // Sanguine Blade
		[48] = new(48) { Skill = 4, SkillchainA = "Scission", SkillchainB = "", SkillchainC = "" }, // Hard Slash
		[49] = new(49) { Skill = 4, SkillchainA = "Transfixion", SkillchainB = "", SkillchainC = "" }, // Power Slash
		[50] = new(50) { Skill = 4, SkillchainA = "Induration", SkillchainB = "", SkillchainC = "" }, // Frostbite
		[51] = new(51) { Skill = 4, SkillchainA = "Induration", SkillchainB = "Detonation", SkillchainC = "" }, // Freezebite
		[52] = new(52) { Skill = 4, SkillchainA = "Reverberation", SkillchainB = "", SkillchainC = "" }, // Shockwave
		[53] = new(53) { Skill = 4, SkillchainA = "Scission", SkillchainB = "", SkillchainC = "" }, // Crescent Moon
		[54] = new(54) { Skill = 4, SkillchainA = "Scission", SkillchainB = "Impaction", SkillchainC = "" }, // Sickle Moon
		[55] = new(55) { Skill = 4, SkillchainA = "Fragmentation", SkillchainB = "", SkillchainC = "" }, // Spinning Slash
		[56] = new(56) { Skill = 4, SkillchainA = "Fragmentation", SkillchainB = "Distortion", SkillchainC = "" }, // Ground Strike
		[57] = new(57) { Skill = 4, SkillchainA = "Light", SkillchainB = "Fusion", SkillchainC = "" }, // Scourge
		[58] = new(58) { Skill = 4, SkillchainA = "Induration", SkillchainB = "Impaction", SkillchainC = "Detonation" }, // Herculean Slash
		[59] = new(59) { Skill = 4, SkillchainA = "Light", SkillchainB = "Distortion", SkillchainC = "" }, // Torcleaver
		[60] = new(60) { Skill = 4, SkillchainA = "Fragmentation", SkillchainB = "Scission", SkillchainC = "" }, // Resolution
		[61] = new(61) { Skill = 4, SkillchainA = "Light", SkillchainB = "Fragmentation", SkillchainC = "" }, // Dimidiation
		[62] = new(62) { Skill = 4, SkillchainA = "Detonation", SkillchainB = "Compression", SkillchainC = "Distortion" }, // Fimbulvetr
		[64] = new(64) { Skill = 5, SkillchainA = "Detonation", SkillchainB = "Impaction", SkillchainC = "" }, // Raging Axe
		[65] = new(65) { Skill = 5, SkillchainA = "Induration", SkillchainB = "Reverberation", SkillchainC = "" }, // Smash Axe
		[66] = new(66) { Skill = 5, SkillchainA = "Detonation", SkillchainB = "", SkillchainC = "" }, // Gale Axe
		[67] = new(67) { Skill = 5, SkillchainA = "Scission", SkillchainB = "Impaction", SkillchainC = "" }, // Avalanche Axe
		[68] = new(68) { Skill = 5, SkillchainA = "Liquefaction", SkillchainB = "Scission", SkillchainC = "Impaction" }, // Spinning Axe
		[69] = new(69) { Skill = 5, SkillchainA = "Scission", SkillchainB = "", SkillchainC = "" }, // Rampage
		[70] = new(70) { Skill = 5, SkillchainA = "Scission", SkillchainB = "Impaction", SkillchainC = "" }, // Calamity
		[71] = new(71) { Skill = 5, SkillchainA = "Fusion", SkillchainB = "", SkillchainC = "" }, // Mistral Axe
		[72] = new(72) { Skill = 5, SkillchainA = "Fusion", SkillchainB = "Reverberation", SkillchainC = "" }, // Decimation
		[73] = new(73) { Skill = 5, SkillchainA = "Darkness", SkillchainB = "Gravitation", SkillchainC = "" }, // Onslaught
		[74] = new(74) { Skill = 5, SkillchainA = "Gravitation", SkillchainB = "Reverberation", SkillchainC = "" }, // Primal Rend
		[75] = new(75) { Skill = 5, SkillchainA = "Scission", SkillchainB = "Detonation", SkillchainC = "" }, // Bora Axe
		[76] = new(76) { Skill = 5, SkillchainA = "Darkness", SkillchainB = "Fragmentation", SkillchainC = "" }, // Cloudsplitter
		[77] = new(77) { Skill = 5, SkillchainA = "Distortion", SkillchainB = "Detonation", SkillchainC = "" }, // Ruinator
		[78] = new(78) { Skill = 5, SkillchainA = "Liquefaction", SkillchainB = "Impaction", SkillchainC = "Fragmentation" }, // Blitz
		[80] = new(80) { Skill = 6, SkillchainA = "Impaction", SkillchainB = "", SkillchainC = "" }, // Shield Break
		[81] = new(81) { Skill = 6, SkillchainA = "Scission", SkillchainB = "", SkillchainC = "" }, // Iron Tempest
		[82] = new(82) { Skill = 6, SkillchainA = "Reverberation", SkillchainB = "Scission", SkillchainC = "" }, // Sturmwind
		[83] = new(83) { Skill = 6, SkillchainA = "Impaction", SkillchainB = "", SkillchainC = "" }, // Armor Break
		[84] = new(84) { Skill = 6, SkillchainA = "Compression", SkillchainB = "", SkillchainC = "" }, // Keen Edge
		[85] = new(85) { Skill = 6, SkillchainA = "Impaction", SkillchainB = "", SkillchainC = "" }, // Weapon Break
		[86] = new(86) { Skill = 6, SkillchainA = "Induration", SkillchainB = "Reverberation", SkillchainC = "" }, // Raging Rush
		[87] = new(87) { Skill = 6, SkillchainA = "Distortion", SkillchainB = "", SkillchainC = "" }, // Full Break
		[88] = new(88) { Skill = 6, SkillchainA = "Distortion", SkillchainB = "Detonation", SkillchainC = "" }, // Steel Cyclone
		[89] = new(89) { Skill = 6, SkillchainA = "Light", SkillchainB = "Fusion", SkillchainC = "" }, // Metatron Torment
		[90] = new(90) { Skill = 6, SkillchainA = "Fragmentation", SkillchainB = "Scission", SkillchainC = "" }, // King's Justice
		[91] = new(91) { Skill = 6, SkillchainA = "Scission", SkillchainB = "Detonation", SkillchainC = "" }, // Fell Cleave
		[92] = new(92) { Skill = 6, SkillchainA = "Light", SkillchainB = "Fragmentation", SkillchainC = "" }, // Ukko's Fury
		[93] = new(93) { Skill = 6, SkillchainA = "Fusion", SkillchainB = "Compression", SkillchainC = "" }, // Upheaval
		[94] = new(94) { Skill = 6, SkillchainA = "Transfixion", SkillchainB = "Scission", SkillchainC = "Gravitation" }, // Disaster
		[96] = new(96) { Skill = 7, SkillchainA = "Scission", SkillchainB = "", SkillchainC = "" }, // Slice
		[97] = new(97) { Skill = 7, SkillchainA = "Reverberation", SkillchainB = "", SkillchainC = "" }, // Dark Harvest
		[98] = new(98) { Skill = 7, SkillchainA = "Induration", SkillchainB = "Reverberation", SkillchainC = "" }, // Shadow of Death
		[99] = new(99) { Skill = 7, SkillchainA = "Compression", SkillchainB = "Scission", SkillchainC = "" }, // Nightmare Scythe
		[100] = new(100) { Skill = 7, SkillchainA = "Reverberation", SkillchainB = "Scission", SkillchainC = "" }, // Spinning Scythe
		[101] = new(101) { Skill = 7, SkillchainA = "Transfixion", SkillchainB = "Scission", SkillchainC = "" }, // Vorpal Scythe
		[102] = new(102) { Skill = 7, SkillchainA = "Induration", SkillchainB = "", SkillchainC = "" }, // Guillotine
		[103] = new(103) { Skill = 7, SkillchainA = "Distortion", SkillchainB = "", SkillchainC = "" }, // Cross Reaper
		[104] = new(104) { Skill = 7, SkillchainA = "Distortion", SkillchainB = "Scission", SkillchainC = "" }, // Spiral Hell
		[105] = new(105) { Skill = 7, SkillchainA = "Darkness", SkillchainB = "Gravitation", SkillchainC = "" }, // Catastrophe
		[106] = new(106) { Skill = 7, SkillchainA = "Fusion", SkillchainB = "Compression", SkillchainC = "" }, // Insurgency
		[107] = new(107) { Skill = 7, SkillchainA = "Compression", SkillchainB = "Reverberation", SkillchainC = "" }, // Infernal Scythe
		[108] = new(108) { Skill = 7, SkillchainA = "Darkness", SkillchainB = "Distortion", SkillchainC = "" }, // Quietus
		[109] = new(109) { Skill = 7, SkillchainA = "Gravitation", SkillchainB = "Reverberation", SkillchainC = "" }, // Entropy
		[110] = new(110) { Skill = 7, SkillchainA = "Induration", SkillchainB = "Reverberation", SkillchainC = "Fusion" }, // Origin
		[112] = new(112) { Skill = 8, SkillchainA = "Transfixion", SkillchainB = "", SkillchainC = "" }, // Double Thrust
		[113] = new(113) { Skill = 8, SkillchainA = "Transfixion", SkillchainB = "Impaction", SkillchainC = "" }, // Thunder Thrust
		[114] = new(114) { Skill = 8, SkillchainA = "Transfixion", SkillchainB = "Impaction", SkillchainC = "" }, // Raiden Thrust
		[115] = new(115) { Skill = 8, SkillchainA = "Impaction", SkillchainB = "", SkillchainC = "" }, // Leg Sweep
		[116] = new(116) { Skill = 8, SkillchainA = "Compression", SkillchainB = "", SkillchainC = "" }, // Penta Thrust
		[117] = new(117) { Skill = 8, SkillchainA = "Reverberation", SkillchainB = "Transfixion", SkillchainC = "" }, // Vorpal Thrust
		[118] = new(118) { Skill = 8, SkillchainA = "Transfixion", SkillchainB = "Impaction", SkillchainC = "" }, // Skewer
		[119] = new(119) { Skill = 8, SkillchainA = "Fusion", SkillchainB = "", SkillchainC = "" }, // Wheeling Thrust
		[120] = new(120) { Skill = 8, SkillchainA = "Gravitation", SkillchainB = "Induration", SkillchainC = "" }, // Impulse Drive
		[121] = new(121) { Skill = 8, SkillchainA = "Light", SkillchainB = "Distortion", SkillchainC = "" }, // Geirskogul
		[122] = new(122) { Skill = 8, SkillchainA = "Fusion", SkillchainB = "Transfixion", SkillchainC = "" }, // Drakesbane
		[123] = new(123) { Skill = 8, SkillchainA = "Transfixion", SkillchainB = "Scission", SkillchainC = "" }, // Sonic Thrust
		[124] = new(124) { Skill = 8, SkillchainA = "Light", SkillchainB = "Fragmentation", SkillchainC = "" }, // Camlann's Torment
		[125] = new(125) { Skill = 8, SkillchainA = "Gravitation", SkillchainB = "Transfixion", SkillchainC = "" }, // Stardiver
		[126] = new(126) { Skill = 8, SkillchainA = "Transfixion", SkillchainB = "Scission", SkillchainC = "Gravitation" }, // Diarmuid
		[128] = new(128) { Skill = 9, SkillchainA = "Transfixion", SkillchainB = "", SkillchainC = "" }, // Blade: Rin
		[129] = new(129) { Skill = 9, SkillchainA = "Scission", SkillchainB = "", SkillchainC = "" }, // Blade: Retsu
		[130] = new(130) { Skill = 9, SkillchainA = "Reverberation", SkillchainB = "", SkillchainC = "" }, // Blade: Teki
		[131] = new(131) { Skill = 9, SkillchainA = "Induration", SkillchainB = "Detonation", SkillchainC = "" }, // Blade: To
		[132] = new(132) { Skill = 9, SkillchainA = "Impaction", SkillchainB = "Transfixion", SkillchainC = "" }, // Blade: Chi
		[133] = new(133) { Skill = 9, SkillchainA = "Compression", SkillchainB = "", SkillchainC = "" }, // Blade: Ei
		[134] = new(134) { Skill = 9, SkillchainA = "Impaction", SkillchainB = "Detonation", SkillchainC = "" }, // Blade: Jin
		[135] = new(135) { Skill = 9, SkillchainA = "Gravitation", SkillchainB = "", SkillchainC = "" }, // Blade: Ten
		[136] = new(136) { Skill = 9, SkillchainA = "Gravitation", SkillchainB = "Transfixion", SkillchainC = "" }, // Blade: Ku
		[137] = new(137) { Skill = 9, SkillchainA = "Darkness", SkillchainB = "Fragmentation", SkillchainC = "" }, // Blade: Metsu
		[138] = new(138) { Skill = 9, SkillchainA = "Fragmentation", SkillchainB = "Compression", SkillchainC = "" }, // Blade: Kamu
		[139] = new(139) { Skill = 9, SkillchainA = "Reverberation", SkillchainB = "Scission", SkillchainC = "" }, // Blade: Yu
		[140] = new(140) { Skill = 9, SkillchainA = "Darkness", SkillchainB = "Gravitation", SkillchainC = "" }, // Blade: Hi
		[141] = new(141) { Skill = 9, SkillchainA = "Fusion", SkillchainB = "Impaction", SkillchainC = "" }, // Blade: Shun
		[142] = new(142) { Skill = 9, SkillchainA = "Induration", SkillchainB = "Reverberation", SkillchainC = "Fusion" }, // Zesho Meppo
		[144] = new(144) { Skill = 10, SkillchainA = "Transfixion", SkillchainB = "Scission", SkillchainC = "" }, // Tachi: Enpi
		[145] = new(145) { Skill = 10, SkillchainA = "Induration", SkillchainB = "", SkillchainC = "" }, // Tachi: Hobaku
		[146] = new(146) { Skill = 10, SkillchainA = "Transfixion", SkillchainB = "Impaction", SkillchainC = "" }, // Tachi: Goten
		[147] = new(147) { Skill = 10, SkillchainA = "Liquefaction", SkillchainB = "", SkillchainC = "" }, // Tachi: Kagero
		[148] = new(148) { Skill = 10, SkillchainA = "Scission", SkillchainB = "Detonation", SkillchainC = "" }, // Tachi: Jinpu
		[149] = new(149) { Skill = 10, SkillchainA = "Reverberation", SkillchainB = "Impaction", SkillchainC = "" }, // Tachi: Koki
		[150] = new(150) { Skill = 10, SkillchainA = "Induration", SkillchainB = "Detonation", SkillchainC = "" }, // Tachi: Yukikaze
		[151] = new(151) { Skill = 10, SkillchainA = "Distortion", SkillchainB = "Reverberation", SkillchainC = "" }, // Tachi: Gekko
		[152] = new(152) { Skill = 10, SkillchainA = "Fusion", SkillchainB = "Compression", SkillchainC = "" }, // Tachi: Kasha
		[153] = new(153) { Skill = 10, SkillchainA = "Light", SkillchainB = "Fragmentation", SkillchainC = "" }, // Tachi: Kaiten
		[154] = new(154) { Skill = 10, SkillchainA = "Gravitation", SkillchainB = "Induration", SkillchainC = "" }, // Tachi: Rana
		[155] = new(155) { Skill = 10, SkillchainA = "Compression", SkillchainB = "Scission", SkillchainC = "" }, // Tachi: Ageha
		[156] = new(156) { Skill = 10, SkillchainA = "Light", SkillchainB = "Distortion", SkillchainC = "" }, // Tachi: Fudo
		[157] = new(157) { Skill = 10, SkillchainA = "Fragmentation", SkillchainB = "Compression", SkillchainC = "" }, // Tachi: Shoha
		[158] = new(158) { Skill = 10, SkillchainA = "Fusion", SkillchainB = "", SkillchainC = "" }, // Tachi: Suikawari
		[159] = new(159) { Skill = 10, SkillchainA = "Detonation", SkillchainB = "Compression", SkillchainC = "Distortion" }, // Tachi: Mumei
		[160] = new(160) { Skill = 11, SkillchainA = "Impaction", SkillchainB = "", SkillchainC = "" }, // Shining Strike
		[161] = new(161) { Skill = 11, SkillchainA = "Impaction", SkillchainB = "", SkillchainC = "" }, // Seraph Strike
		[162] = new(162) { Skill = 11, SkillchainA = "Reverberation", SkillchainB = "", SkillchainC = "" }, // Brainshaker
		[163] = new(163) { Skill = 11, SkillchainA = "", SkillchainB = "", SkillchainC = "" }, // Starlight
		[164] = new(164) { Skill = 11, SkillchainA = "", SkillchainB = "", SkillchainC = "" }, // Moonlight
		[165] = new(165) { Skill = 11, SkillchainA = "Induration", SkillchainB = "Reverberation", SkillchainC = "" }, // Skullbreaker
		[166] = new(166) { Skill = 11, SkillchainA = "Detonation", SkillchainB = "Impaction", SkillchainC = "" }, // True Strike
		[167] = new(167) { Skill = 11, SkillchainA = "Impaction", SkillchainB = "", SkillchainC = "" }, // Judgment
		[168] = new(168) { Skill = 11, SkillchainA = "Fusion", SkillchainB = "", SkillchainC = "" }, // Hexa Strike
		[169] = new(169) { Skill = 11, SkillchainA = "Fragmentation", SkillchainB = "Compression", SkillchainC = "" }, // Black Halo
		[170] = new(170) { Skill = 11, SkillchainA = "Light", SkillchainB = "Fragmentation", SkillchainC = "" }, // Randgrith
		[171] = new(171) { Skill = 11, SkillchainA = "", SkillchainB = "", SkillchainC = "" }, // Mystic Boon
		[172] = new(172) { Skill = 11, SkillchainA = "Induration", SkillchainB = "Reverberation", SkillchainC = "" }, // Flash Nova
		[173] = new(173) { Skill = 11, SkillchainA = "", SkillchainB = "", SkillchainC = "" }, // Dagan
		[174] = new(174) { Skill = 11, SkillchainA = "Fusion", SkillchainB = "Impaction", SkillchainC = "" }, // Realmrazer
		[175] = new(175) { Skill = 11, SkillchainA = "Darkness", SkillchainB = "Fragmentation", SkillchainC = "" }, // Exudation
		[176] = new(176) { Skill = 12, SkillchainA = "Impaction", SkillchainB = "", SkillchainC = "" }, // Heavy Swing
		[177] = new(177) { Skill = 12, SkillchainA = "Impaction", SkillchainB = "", SkillchainC = "" }, // Rock Crusher
		[178] = new(178) { Skill = 12, SkillchainA = "Detonation", SkillchainB = "Impaction", SkillchainC = "" }, // Earth Crusher
		[179] = new(179) { Skill = 12, SkillchainA = "Compression", SkillchainB = "Reverberation", SkillchainC = "" }, // Starburst
		[180] = new(180) { Skill = 12, SkillchainA = "Compression", SkillchainB = "Reverberation", SkillchainC = "" }, // Sunburst
		[181] = new(181) { Skill = 12, SkillchainA = "Detonation", SkillchainB = "", SkillchainC = "" }, // Shell Crusher
		[182] = new(182) { Skill = 12, SkillchainA = "Liquefaction", SkillchainB = "Impaction", SkillchainC = "" }, // Full Swing
		[183] = new(183) { Skill = 12, SkillchainA = "", SkillchainB = "", SkillchainC = "" }, // Spirit Taker
		[184] = new(184) { Skill = 12, SkillchainA = "Gravitation", SkillchainB = "Reverberation", SkillchainC = "" }, // Retribution
		[185] = new(185) { Skill = 12, SkillchainA = "Darkness", SkillchainB = "Distortion", SkillchainC = "" }, // Gate of Tartarus
		[186] = new(186) { Skill = 12, SkillchainA = "Fragmentation", SkillchainB = "Distortion", SkillchainC = "" }, // Vidohunir
		[187] = new(187) { Skill = 12, SkillchainA = "Fusion", SkillchainB = "Reverberation", SkillchainC = "" }, // Garland of Bliss
		[188] = new(188) { Skill = 12, SkillchainA = "Gravitation", SkillchainB = "Transfixion", SkillchainC = "" }, // Omniscience
		[189] = new(189) { Skill = 12, SkillchainA = "Compression", SkillchainB = "Reverberation", SkillchainC = "" }, // Cataclysm
		[190] = new(190) { Skill = 12, SkillchainA = "", SkillchainB = "", SkillchainC = "" }, // Myrkr
		[191] = new(191) { Skill = 12, SkillchainA = "Gravitation", SkillchainB = "Induration", SkillchainC = "" }, // Shattersoul
		[192] = new(192) { Skill = 25, SkillchainA = "Liquefaction", SkillchainB = "Transfixion", SkillchainC = "" }, // Flaming Arrow
		[193] = new(193) { Skill = 25, SkillchainA = "Reverberation", SkillchainB = "Transfixion", SkillchainC = "" }, // Piercing Arrow
		[194] = new(194) { Skill = 25, SkillchainA = "Liquefaction", SkillchainB = "Transfixion", SkillchainC = "" }, // Dulling Arrow
		[196] = new(196) { Skill = 25, SkillchainA = "Reverberation", SkillchainB = "Transfixion", SkillchainC = "Detonation" }, // Sidewinder
		[197] = new(197) { Skill = 25, SkillchainA = "Induration", SkillchainB = "Transfixion", SkillchainC = "" }, // Blast Arrow
		[198] = new(198) { Skill = 25, SkillchainA = "Fusion", SkillchainB = "", SkillchainC = "" }, // Arching Arrow
		[199] = new(199) { Skill = 25, SkillchainA = "Fusion", SkillchainB = "Transfixion", SkillchainC = "" }, // Empyreal Arrow
		[200] = new(200) { Skill = 25, SkillchainA = "Light", SkillchainB = "Distortion", SkillchainC = "" }, // Namas Arrow
		[201] = new(201) { Skill = 25, SkillchainA = "Reverberation", SkillchainB = "Transfixion", SkillchainC = "" }, // Refulgent Arrow
		[202] = new(202) { Skill = 25, SkillchainA = "Light", SkillchainB = "Fusion", SkillchainC = "" }, // Jishnu's Radiance
		[203] = new(203) { Skill = 25, SkillchainA = "Fragmentation", SkillchainB = "Transfixion", SkillchainC = "" }, // Apex Arrow
		[204] = new(204) { Skill = 25, SkillchainA = "Transfixion", SkillchainB = "Scission", SkillchainC = "Gravitation" }, // Sarv
		[208] = new(208) { Skill = 26, SkillchainA = "Reverberation", SkillchainB = "Transfixion", SkillchainC = "" }, // Hot Shot
		[209] = new(209) { Skill = 26, SkillchainA = "Reverberation", SkillchainB = "Transfixion", SkillchainC = "" }, // Split Shot
		[210] = new(210) { Skill = 26, SkillchainA = "Liquefaction", SkillchainB = "Transfixion", SkillchainC = "" }, // Sniper Shot
		[212] = new(212) { Skill = 26, SkillchainA = "Reverberation", SkillchainB = "Transfixion", SkillchainC = "Detonation" }, // Slug Shot
		[213] = new(213) { Skill = 26, SkillchainA = "Induration", SkillchainB = "Transfixion", SkillchainC = "" }, // Blast Shot
		[214] = new(214) { Skill = 26, SkillchainA = "Fusion", SkillchainB = "", SkillchainC = "" }, // Heavy Shot
		[215] = new(215) { Skill = 26, SkillchainA = "Fusion", SkillchainB = "Transfixion", SkillchainC = "" }, // Detonator
		[216] = new(216) { Skill = 26, SkillchainA = "Darkness", SkillchainB = "Fragmentation", SkillchainC = "" }, // Coronach
		[217] = new(217) { Skill = 26, SkillchainA = "Fragmentation", SkillchainB = "Scission", SkillchainC = "" }, // Trueflight
		[218] = new(218) { Skill = 26, SkillchainA = "Gravitation", SkillchainB = "Transfixion", SkillchainC = "" }, // Leaden Salute
		[219] = new(219) { Skill = 26, SkillchainA = "Induration", SkillchainB = "Impaction", SkillchainC = "Detonation" }, // Numbing Shot
		[220] = new(220) { Skill = 26, SkillchainA = "Darkness", SkillchainB = "Gravitation", SkillchainC = "" }, // Wildfire
		[221] = new(221) { Skill = 26, SkillchainA = "Fusion", SkillchainB = "Reverberation", SkillchainC = "" }, // Last Stand
		[222] = new(222) { Skill = 26, SkillchainA = "Induration", SkillchainB = "Reverberation", SkillchainC = "Fusion" }, // Terminus
		[224] = new(224) { Skill = 2, SkillchainA = "Fragmentation", SkillchainB = "Scission", SkillchainC = "" }, // Exenterator
		[225] = new(225) { Skill = 3, SkillchainA = "Light", SkillchainB = "Distortion", SkillchainC = "" }, // Chant du Cygne
		[226] = new(226) { Skill = 3, SkillchainA = "Gravitation", SkillchainB = "Scission", SkillchainC = "" }, // Requiescat
		[227] = new(227) { Skill = 3, SkillchainA = "Light", SkillchainB = "", SkillchainC = "" }, // Knights of the Rotund
		[228] = new(228) { Skill = 1, SkillchainA = "Light", SkillchainB = "", SkillchainC = "" }, // Final Paradise
		[229] = new(229) { Skill = 3, SkillchainA = "Fusion", SkillchainB = "", SkillchainC = "" }, // Fast Blade II
		[230] = new(230) { Skill = 1, SkillchainA = "Distortion", SkillchainB = "", SkillchainC = "" }, // Dragon Blow
		[231] = new(231) { Skill = 1, SkillchainA = "Detonation", SkillchainB = "Compression", SkillchainC = "Distortion" }, // Maru Kala
		[232] = new(232) { Skill = 2, SkillchainA = "Liquefaction", SkillchainB = "Impaction", SkillchainC = "Fragmentation" }, // Ruthless Stroke
		[233] = new(233) { Skill = 3, SkillchainA = "Detonation", SkillchainB = "Compression", SkillchainC = "Distortion" }, // Imperator
		[234] = new(234) { Skill = 11, SkillchainA = "Transfixion", SkillchainB = "Scission", SkillchainC = "Gravitation" }, // Dagda
		[235] = new(235) { Skill = 12, SkillchainA = "Induration", SkillchainB = "Reverberation", SkillchainC = "Fusion" }, // Oshala
		[238] = new(238) { Skill = 3, SkillchainA = "Light", SkillchainB = "Fragmentation", SkillchainC = "" }, // Uriel Blade
		[239] = new(239) { Skill = 3, SkillchainA = "Light", SkillchainB = "Fusion", SkillchainC = "" }, // Glory Slash
		[240] = new(240) { Skill = 12, SkillchainA = "", SkillchainB = "", SkillchainC = "" }, // Tartarus Torpor
		[241] = new(241) { SkillchainA = "", SkillchainB = "", SkillchainC = "" }, // Netherspikes
		[242] = new(242) { SkillchainA = "", SkillchainB = "", SkillchainC = "" }, // Carnal Nightmare
		[243] = new(243) { SkillchainA = "", SkillchainB = "", SkillchainC = "" }, // Aegis Schism
		[244] = new(244) { SkillchainA = "", SkillchainB = "", SkillchainC = "" }, // Dancing Chains
		[245] = new(245) { SkillchainA = "", SkillchainB = "", SkillchainC = "" }, // Barbed Crescent
		[246] = new(246) { SkillchainA = "", SkillchainB = "", SkillchainC = "" }, // Shackled Fists
		[247] = new(247) { SkillchainA = "", SkillchainB = "", SkillchainC = "" }, // Foxfire
		[248] = new(248) { SkillchainA = "", SkillchainB = "", SkillchainC = "" }, // Grim Halo
		[249] = new(249) { SkillchainA = "", SkillchainB = "", SkillchainC = "" }, // Netherspikes
		[250] = new(250) { SkillchainA = "", SkillchainB = "", SkillchainC = "" }, // Carnal Nightmare
		[251] = new(251) { SkillchainA = "", SkillchainB = "", SkillchainC = "" }, // Aegis Schism
		[252] = new(252) { SkillchainA = "", SkillchainB = "", SkillchainC = "" }, // Dancing Chains
		[253] = new(253) { SkillchainA = "", SkillchainB = "", SkillchainC = "" }, // Barbed Crescent
		[254] = new(254) { SkillchainA = "", SkillchainB = "", SkillchainC = "" }, // Vulcan Shot
		[255] = new(255) { SkillchainA = "", SkillchainB = "", SkillchainC = "" }, // Dimensional Death
	};
}
