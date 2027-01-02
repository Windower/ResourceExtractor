using System;
using System.Collections.Generic;
using System.Globalization;

namespace ResourceExtractor.Models;

public class Spell : Model {
	public static List<Model> Parse(Span<byte> bytes) {
		const int length = 0x64;
		var en = new DMsgTable("ROM/181/73.DAT");
		var ja = new DMsgTable("ROM/181/69.DAT");
		var spells = new List<Model>(bytes.Length / length);
		for (var offset = 0; offset < bytes.Length; offset += length) {
			var data = bytes.Slice(offset, length);

			data.Decode();

			var reader = new SpanReader(data);
			var id = reader.ReadI16();
			if (id == 0) {
				continue;
			}

			var spell = Fixes.TryGetValue(id, out var fix) ? fix : new(id);
			spell.English = en[id].GetString(0);
			spell.Japanese = ja[id].GetString(0);
			spell.Parse(ref reader);
			spells.Add(spell);
		}
		return spells;
	}

	private void Parse(ref SpanReader reader) {
		Type = (MagicType) reader.ReadI16();
		Element = reader.ReadU8();

		reader.Skip(0x01);

		Targets = reader.ReadU16();
		Skill = reader.ReadI16();
		MpCost = reader.ReadI16();
		CastTime = reader.ReadU8() / 4.0;

		var recast = reader.ReadU8();
		Recast = recast < 0xB0 || recast % 0x10 != 0
			? recast / 4.0
			: 300 - (recast / 0x10 - 0xB) * 60;
		var levels = new Dictionary<int, int>();
		for (var job = 0; job < 0x18; ++job) {
			var level = reader.ReadI16();
			if (level != -1) {
				levels[job] = level;
			}
		}

		// Currently the last job slot occasionally mirrors the lowest level that any job learns the spell.
		// May be NPC-related information. This may be removed at some point, if they expand on jobs more
		levels.Remove(0x17);
		Levels = levels;

		// SE changed spell recast times in memory to be indexed by spell ID, not recast ID
		OldRecast = reader.ReadI16();
		RecastId = Id;

		IconIdNq = reader.ReadI16();
		IconId = reader.ReadI16();
		Requirements = reader.ReadU8();
		var range = reader.ReadU8();
		Range = range == 15 ? 0 : range;

		// AoE information?
		AoeRange = reader.ReadU8(); // 11 for uncastable AOE enfeebling. 15 for self target spells
		TargetShape = reader.ReadU8(); // Target type. 1 for centered on target. 2 for conal. 3 for 
		CursorBehavior = reader.ReadU8(); // 1 for self-target non-AoE, 2 for self-target AoE, 5 for self-target AoE that needs an enemy in range, 6 for Geomancy, 8 for Enemy, etc.
		reader.Skip(0x03);

		// Unknown bytes
		reader.ReadU8(); // The first and eighth bits are used. 0, 1, 128, and 129 are observed. They're systematic but I can't see what the covariate is.
		reader.ReadU8(); // 

		// Another requirements field?
		reader.ReadU8(); // 128 if the spell can be stacked with Accession. Seems redundant with the "requirements" field. Takes no other values.
		reader.ReadU8(); // 1 for Manifestation, 2 for Enlightenment, 4 for Embrava, 8 for Meteor, 16 for Geo-spells, 32 for -ra spells, 64 for spells that take all MP (Full Cure and Death)

		reader.Skip(0x0A);
		reader.ReadU16(); // Zero

		// These next 3 bytes indicate whether a spell is accessible through Gifts for specific jobs.
		reader.Skip(1); // 0x08 WHM, 0x10 BLM, 0x20 RDM, 0x80 PLD
		reader.Skip(1); // 0x01 DRK, 0x04 BRD, 0x20 NIN
		reader.Skip(1); // 0x10 SCH, 0x20 GEO, 0x40 RUN

		reader.Skip(0x4); // Zero
		reader.Skip(1); // 0xFF, last byte

		Prefix = Type switch {
			MagicType.WhiteMagic or MagicType.BlackMagic or MagicType.SummonerPact or MagicType.BlueMagic or MagicType.Geomancy or MagicType.Trust => "/magic",
			MagicType.BardSong => "/song",
			MagicType.Ninjutsu => "/ninjutsu",
			_ => "/unknown",
		};

		if (Type is MagicType.Trust && English is not null) {
			PartyName ??= CultureInfo.InvariantCulture.TextInfo.ToTitleCase(English).Replace(" (UC)", "").Replace(" II", "").Replace(" ", "");
		}
	}

	[FieldInfo]
	public MagicType Type { get; set; }
	[FieldInfo]
	public byte Element { get; set; }
	[FieldInfo]
	public ushort Targets { get; set; }
	[FieldInfo]
	public short Skill { get; set; }
	[FieldInfo]
	public short MpCost { get; set; }
	[FieldInfo]
	public double CastTime { get; set; }
	[FieldInfo]
	public double Recast { get; set; }
	[FieldInfo]
	public Dictionary<int, int> Levels { get; set; }
	[FieldInfo]
	public int RecastId { get; set; }
	[FieldInfo]
	public short IconIdNq { get; set; }
	[FieldInfo]
	public short IconId { get; set; }
	[FieldInfo]
	public byte Requirements { get; set; }
	[FieldInfo]
	public int Range { get; set; }
	[FieldInfo]
	public string Prefix { get; set; }
	[FieldInfo]
	public sbyte? BluPoints { get; set; }
	[FieldInfo]
	public bool? Physical { get; set; }

	[FieldInfo]
	public int? Duration { get; set; }
	[FieldInfo]
	public int? Status { get; set; }
	[FieldInfo]
	public bool? Unlearnable { get; set; }
	[FieldInfo]
	public int[] Overwrites { get; set; }
	[FieldInfo]
	public int? Model { get; set; }
	[FieldInfo]
	public string PartyName { get; set; }

	public short OldRecast { get; set; }
	public byte AoeRange { get; set; }
	public byte TargetShape { get; set; }
	public byte CursorBehavior { get; set; }

	private Spell(int id) : base(id) {
	}

	private static readonly Dictionary<int, Spell> Fixes = new() {
		[23] = new(23) { Duration = 60, Status = 134 }, // Dia
		[24] = new(24) { Duration = 120, Status = 134, Overwrites = [ 23, 230 ] }, // Dia II
		[25] = new(25) { Duration = 180, Status = 134, Overwrites = [ 23, 24, 230, 231 ] }, // Dia III
		[26] = new(26) { Duration = 90, Status = 134, Unlearnable = true, Overwrites = [ 23, 24, 25, 230, 231, 232 ] }, // Dia IV
		[27] = new(27) { Duration = 90, Status = 134, Unlearnable = true, Overwrites = [ 23, 24, 25, 26, 230, 231, 232 ] }, // Dia V
		[31] = new(31) { Unlearnable = true }, // Banish IV
		[32] = new(32) { Unlearnable = true }, // Banish V
		[34] = new(34) { Unlearnable = true }, // Diaga II
		[35] = new(35) { Unlearnable = true }, // Diaga III
		[36] = new(36) { Unlearnable = true }, // Diaga IV
		[37] = new(37) { Unlearnable = true }, // Diaga V
		[40] = new(40) { Unlearnable = true }, // Banishga III
		[41] = new(41) { Unlearnable = true }, // Banishga IV
		[42] = new(42) { Unlearnable = true }, // Banishga V
		[43] = new(43) { Duration = 1800, Status = 40 }, // Protect
		[44] = new(44) { Duration = 1800, Status = 40, Overwrites = [ 43 ] }, // Protect II
		[45] = new(45) { Duration = 1800, Status = 40, Overwrites = [ 43, 44 ] }, // Protect III
		[46] = new(46) { Duration = 1800, Status = 40, Overwrites = [ 43, 44, 45 ] }, // Protect IV
		[47] = new(47) { Duration = 1800, Status = 40, Overwrites = [ 43, 44, 45, 46 ] }, // Protect V
		[48] = new(48) { Duration = 1800, Status = 41 }, // Shell
		[49] = new(49) { Duration = 1800, Status = 41, Overwrites = [ 48 ] }, // Shell II
		[50] = new(50) { Duration = 1800, Status = 41, Overwrites = [ 48, 49 ] }, // Shell III
		[51] = new(51) { Duration = 1800, Status = 41, Overwrites = [ 48, 49, 50 ] }, // Shell IV
		[52] = new(52) { Duration = 1800, Status = 41, Overwrites = [ 48, 49, 50, 51 ] }, // Shell V
		[53] = new(53) { Duration = 300, Status = 36 }, // Blink
		[54] = new(54) { Duration = 300, Status = 37 }, // Stoneskin
		[55] = new(55) { Duration = 600, Status = 39 }, // Aquaveil
		[56] = new(56) { Duration = 180, Status = 13 }, // Slow
		[57] = new(57) { Duration = 180, Status = 33, Overwrites = [ 845 ] }, // Haste
		[58] = new(58) { Duration = 120, Status = 4 }, // Paralyze
		[59] = new(59) { Duration = 120, Status = 6 }, // Silence
		[60] = new(60) { Duration = 480, Status = 100, Overwrites = [ 61, 62, 63, 64, 65 ] }, // Barfire
		[61] = new(61) { Duration = 480, Status = 101, Overwrites = [ 60, 62, 63, 64, 65 ] }, // Barblizzard
		[62] = new(62) { Duration = 480, Status = 102, Overwrites = [ 60, 61, 63, 64, 65 ] }, // Baraero
		[63] = new(63) { Duration = 480, Status = 103, Overwrites = [ 60, 61, 62, 64, 65 ] }, // Barstone
		[64] = new(64) { Duration = 480, Status = 104, Overwrites = [ 60, 61, 62, 63, 65 ] }, // Barthunder
		[65] = new(65) { Duration = 480, Status = 105, Overwrites = [ 60, 61, 62, 63, 64 ] }, // Barwater
		[66] = new(66) { Duration = 480, Status = 100, Overwrites = [ 67, 68, 69, 70, 71 ] }, // Barfira
		[67] = new(67) { Duration = 480, Status = 101, Overwrites = [ 66, 68, 69, 70, 71 ] }, // Barblizzara
		[68] = new(68) { Duration = 480, Status = 102, Overwrites = [ 66, 67, 69, 70, 71 ] }, // Baraera
		[69] = new(69) { Duration = 480, Status = 103, Overwrites = [ 66, 67, 68, 70, 71 ] }, // Barstonra
		[70] = new(70) { Duration = 480, Status = 104, Overwrites = [ 66, 67, 68, 69, 71 ] }, // Barthundra
		[71] = new(71) { Duration = 480, Status = 105, Overwrites = [ 66, 67, 68, 69, 70 ] }, // Barwatera
		[72] = new(72) { Duration = 480, Status = 106 }, // Barsleep
		[73] = new(73) { Duration = 480, Status = 107 }, // Barpoison
		[74] = new(74) { Duration = 480, Status = 108 }, // Barparalyze
		[75] = new(75) { Duration = 480, Status = 109 }, // Barblind
		[76] = new(76) { Duration = 480, Status = 110 }, // Barsilence
		[77] = new(77) { Duration = 480, Status = 111 }, // Barpetrify
		[78] = new(78) { Duration = 480, Status = 112 }, // Barvirus
		[79] = new(79) { Duration = 180, Status = 13, Overwrites = [ 56, 344, 345, 346 ] }, // Slow II
		[80] = new(80) { Duration = 120, Status = 4, Overwrites = [ 58, 341, 342, 343 ] }, // Paralyze II
		[84] = new(84) { Duration = 480, Status = 286 }, // Baramnesia
		[85] = new(85) { Duration = 480, Status = 286 }, // Baramnesra
		[86] = new(86) { Duration = 480, Status = 106 }, // Barsleepra
		[87] = new(87) { Duration = 480, Status = 107 }, // Barpoisonra
		[88] = new(88) { Duration = 480, Status = 108 }, // Barparalyzra
		[89] = new(89) { Duration = 480, Status = 109 }, // Barblindra
		[90] = new(90) { Duration = 480, Status = 110 }, // Barsilencera
		[91] = new(91) { Duration = 480, Status = 111 }, // Barpetra
		[92] = new(92) { Duration = 480, Status = 112 }, // Barvira
		[96] = new(96) { Duration = 180, Status = 275 }, // Auspice
		[97] = new(97) { Duration = 60, Status = 403 }, // Reprisal
		[98] = new(98) { Duration = 90, Status = 2, Overwrites = [ 253 ] }, // Repose
		[99] = new(99) { Duration = 180, Status = 181, Overwrites = [ 99, 113, 114, 115, 116, 117, 118, 119 ] }, // Sandstorm
		[100] = new(100) { Duration = 180, Status = 94, Overwrites = [ 100, 101, 102, 103, 104, 105 ] }, // Enfire
		[101] = new(101) { Duration = 180, Status = 95, Overwrites = [ 100, 101, 102, 103, 104, 105 ] }, // Enblizzard
		[102] = new(102) { Duration = 180, Status = 96, Overwrites = [ 100, 101, 102, 103, 104, 105 ] }, // Enaero
		[103] = new(103) { Duration = 180, Status = 97, Overwrites = [ 100, 101, 102, 103, 104, 105 ] }, // Enstone
		[104] = new(104) { Duration = 180, Status = 98, Overwrites = [ 100, 101, 102, 103, 104, 105 ] }, // Enthunder
		[105] = new(105) { Duration = 180, Status = 99, Overwrites = [ 100, 101, 102, 103, 104, 105 ] }, // Enwater
		[106] = new(106) { Duration = 180, Status = 116 }, // Phalanx
		[107] = new(107) { Duration = 240, Status = 116 }, // Phalanx II
		[108] = new(108) { Duration = 75, Status = 42 }, // Regen
		[109] = new(109) { Duration = 150, Status = 43 }, // Refresh
		[110] = new(110) { Duration = 60, Status = 42 }, // Regen II
		[111] = new(111) { Duration = 60, Status = 42 }, // Regen III
		[112] = new(112) { Duration = 12, Status = 156 }, // Flash
		[113] = new(113) { Duration = 180, Status = 183, Overwrites = [ 99, 113, 114, 115, 116, 117, 118, 119 ] }, // Rainstorm
		[114] = new(114) { Duration = 180, Status = 180, Overwrites = [ 99, 113, 114, 115, 116, 117, 118, 119 ] }, // Windstorm
		[115] = new(115) { Duration = 180, Status = 178, Overwrites = [ 99, 113, 114, 115, 116, 117, 118, 119 ] }, // Firestorm
		[116] = new(116) { Duration = 180, Status = 179, Overwrites = [ 99, 113, 114, 115, 116, 117, 118, 119 ] }, // Hailstorm
		[117] = new(117) { Duration = 180, Status = 182, Overwrites = [ 99, 113, 114, 115, 116, 117, 118, 119 ] }, // Thunderstorm
		[118] = new(118) { Duration = 180, Status = 185, Overwrites = [ 99, 113, 114, 115, 116, 117, 118, 119 ] }, // Voidstorm
		[119] = new(119) { Duration = 180, Status = 184, Overwrites = [ 99, 113, 114, 115, 116, 117, 118, 119 ] }, // Aurorastorm
		[125] = new(125) { Duration = 1800, Status = 40 }, // Protectra
		[126] = new(126) { Duration = 1800, Status = 40, Overwrites = [ 125 ] }, // Protectra II
		[127] = new(127) { Duration = 1800, Status = 40, Overwrites = [ 125, 126 ] }, // Protectra III
		[128] = new(128) { Duration = 1800, Status = 40, Overwrites = [ 125, 126, 127 ] }, // Protectra IV
		[129] = new(129) { Duration = 1800, Status = 40, Overwrites = [ 125, 126, 127, 128 ] }, // Protectra V
		[130] = new(130) { Duration = 1800, Status = 41 }, // Shellra
		[131] = new(131) { Duration = 1800, Status = 41, Overwrites = [ 130 ] }, // Shellra II
		[132] = new(132) { Duration = 1800, Status = 41, Overwrites = [ 130, 131 ] }, // Shellra III
		[133] = new(133) { Duration = 1800, Status = 41, Overwrites = [ 130, 131, 132 ] }, // Shellra IV
		[134] = new(134) { Duration = 1800, Status = 41, Overwrites = [ 130, 131, 132, 133 ] }, // Shellra V
		[135] = new(135) { Duration = 3600, Status = 113 }, // Reraise
		[136] = new(136) { Duration = 600, Status = 69 }, // Invisible
		[137] = new(137) { Duration = 600, Status = 71 }, // Sneak
		[138] = new(138) { Duration = 600, Status = 70 }, // Deodorize
		[141] = new(141) { Duration = 3600, Status = 113 }, // Reraise II
		[142] = new(142) { Duration = 3600, Status = 113 }, // Reraise III
		[177] = new(177) { Unlearnable = true }, // Firaga IV
		[178] = new(178) { Unlearnable = true }, // Firaga V
		[182] = new(182) { Unlearnable = true }, // Blizzaga IV
		[183] = new(183) { Unlearnable = true }, // Blizzaga V
		[187] = new(187) { Unlearnable = true }, // Aeroga IV
		[188] = new(188) { Unlearnable = true }, // Aeroga V
		[192] = new(192) { Unlearnable = true }, // Stonega IV
		[193] = new(193) { Unlearnable = true }, // Stonega V
		[197] = new(197) { Unlearnable = true }, // Thundaga IV
		[198] = new(198) { Unlearnable = true }, // Thundaga V
		[202] = new(202) { Unlearnable = true }, // Waterga IV
		[203] = new(203) { Unlearnable = true }, // Waterga V
		[216] = new(216) { Duration = 120, Status = 12 }, // Gravity
		[217] = new(217) { Duration = 120, Status = 12, Overwrites = [ 216 ] }, // Gravity II
		[220] = new(220) { Duration = 90, Status = 3 }, // Poison
		[221] = new(221) { Duration = 120, Status = 3, Overwrites = [ 220, 350, 351, 352 ] }, // Poison II
		[222] = new(222) { Status = 3, Unlearnable = true, Overwrites = [ 220, 221, 350, 351, 352 ] }, // Poison III
		[223] = new(223) { Status = 3, Unlearnable = true, Overwrites = [ 220, 221, 222, 350, 351, 352 ] }, // Poison IV
		[224] = new(224) { Status = 3, Unlearnable = true, Overwrites = [ 220, 221, 222, 223, 350, 351, 352 ] }, // Poison V
		[226] = new(226) { Unlearnable = true }, // Poisonga II
		[227] = new(227) { Unlearnable = true }, // Poisonga III
		[228] = new(228) { Unlearnable = true }, // Poisonga IV
		[229] = new(229) { Unlearnable = true }, // Poisonga V
		[230] = new(230) { Duration = 60, Status = 135, Overwrites = [ 23 ] }, // Bio
		[231] = new(231) { Duration = 120, Status = 135, Overwrites = [ 23, 24, 230 ] }, // Bio II
		[232] = new(232) { Duration = 30, Status = 135, Overwrites = [ 23, 24, 25, 230, 231 ] }, // Bio III
		[233] = new(233) { Duration = 30, Status = 135, Unlearnable = true, Overwrites = [ 23, 24, 25, 230, 231, 232 ] }, // Bio IV
		[234] = new(234) { Duration = 30, Status = 135, Unlearnable = true, Overwrites = [ 23, 24, 25, 230, 231, 232, 233 ] }, // Bio V
		[235] = new(235) { Duration = 90, Status = 128, Overwrites = [ 236 ] }, // Burn
		[236] = new(236) { Duration = 90, Status = 129, Overwrites = [ 237 ] }, // Frost
		[237] = new(237) { Duration = 90, Status = 130, Overwrites = [ 238 ] }, // Choke
		[238] = new(238) { Duration = 90, Status = 131, Overwrites = [ 239 ] }, // Rasp
		[239] = new(239) { Duration = 90, Status = 132, Overwrites = [ 240 ] }, // Shock
		[240] = new(240) { Duration = 90, Status = 133, Overwrites = [ 235 ] }, // Drown
		[244] = new(244) { Unlearnable = true }, // Meteor II
		[249] = new(249) { Duration = 180, Status = 34 }, // Blaze Spikes
		[250] = new(250) { Duration = 180, Status = 35 }, // Ice Spikes
		[251] = new(251) { Duration = 180, Status = 38 }, // Shock Spikes
		[253] = new(253) { Duration = 60, Status = 2 }, // Sleep
		[254] = new(254) { Duration = 180, Status = 5 }, // Blind
		[255] = new(255) { Duration = 30, Status = 7 }, // Break
		[256] = new(256) { Unlearnable = true }, // Virus
		[257] = new(257) { Status = 9, Unlearnable = true }, // Curse
		[258] = new(258) { Duration = 60, Status = 11 }, // Bind
		[259] = new(259) { Duration = 90, Status = 2, Overwrites = [ 253, 273 ] }, // Sleep II
		[265] = new(265) { Unlearnable = true }, // Tractor II
		[273] = new(273) { Duration = 60, Status = 2 }, // Sleepga
		[274] = new(274) { Duration = 90, Status = 2, Overwrites = [ 253, 273 ] }, // Sleepga II
		[276] = new(276) { Duration = 180, Status = 5, Overwrites = [ 254, 347, 348, 349 ] }, // Blind II
		[277] = new(277) { Duration = 180, Status = 173 }, // Dread Spikes
		[278] = new(278) { Duration = 230, Status = 186 }, // Geohelix
		[279] = new(279) { Duration = 230, Status = 186 }, // Hydrohelix
		[280] = new(280) { Duration = 230, Status = 186 }, // Anemohelix
		[281] = new(281) { Duration = 230, Status = 186 }, // Pyrohelix
		[282] = new(282) { Duration = 230, Status = 186 }, // Cryohelix
		[283] = new(283) { Duration = 230, Status = 186 }, // Ionohelix
		[284] = new(284) { Duration = 230, Status = 186 }, // Noctohelix
		[285] = new(285) { Duration = 230, Status = 186 }, // Luminohelix
		[286] = new(286) { Duration = 180, Status = 21 }, // Addle
		[287] = new(287) { Duration = 300, Status = 407 }, // Klimaform
		[308] = new(308) { Duration = 180, Status = 289 }, // Animus Augeo
		[309] = new(309) { Duration = 180, Status = 171 }, // Animus Minuo
		[310] = new(310) { Duration = 180, Status = 274 }, // Enlight
		[311] = new(311) { Duration = 180, Status = 288 }, // Endark
		[312] = new(312) { Duration = 180, Status = 277, Overwrites = [ 100, 101, 102, 103, 104, 105, 312, 313, 314, 315, 316, 317 ] }, // Enfire II
		[313] = new(313) { Duration = 180, Status = 278, Overwrites = [ 100, 101, 102, 103, 104, 105, 312, 313, 314, 315, 316, 317 ] }, // Enblizzard II
		[314] = new(314) { Duration = 180, Status = 279, Overwrites = [ 100, 101, 102, 103, 104, 105, 312, 313, 314, 315, 316, 317 ] }, // Enaero II
		[315] = new(315) { Duration = 180, Status = 280, Overwrites = [ 100, 101, 102, 103, 104, 105, 312, 313, 314, 315, 316, 317 ] }, // Enstone II
		[316] = new(316) { Duration = 180, Status = 281, Overwrites = [ 100, 101, 102, 103, 104, 105, 312, 313, 314, 315, 316, 317 ] }, // Enthunder II
		[317] = new(317) { Duration = 180, Status = 282, Overwrites = [ 100, 101, 102, 103, 104, 105, 312, 313, 314, 315, 316, 317 ] }, // Enwater II
		[318] = new(318) { Duration = 420, Status = 71 }, // Monomi: Ichi
		[319] = new(319) { Duration = 120, Status = 147 }, // Aisha: Ichi
		[338] = new(338) { Duration = 900 }, // Utsusemi: Ichi
		[339] = new(339) { Duration = 900 }, // Utsusemi: Ni
		[340] = new(340) { Duration = 900 }, // Utsusemi: San
		[341] = new(341) { Duration = 90, Status = 4 }, // Jubaku: Ichi
		[342] = new(342) { Status = 4, Unlearnable = true, Overwrites = [ 341 ] }, // Jubaku: Ni
		[343] = new(343) { Status = 4, Unlearnable = true, Overwrites = [ 341, 342 ] }, // Jubaku: San
		[344] = new(344) { Status = 13 }, // Hojo: Ichi
		[345] = new(345) { Status = 13, Overwrites = [ 344 ] }, // Hojo: Ni
		[346] = new(346) { Status = 13, Unlearnable = true, Overwrites = [ 344, 345 ] }, // Hojo: San
		[347] = new(347) { Duration = 180, Status = 5 }, // Kurayami: Ichi
		[348] = new(348) { Duration = 240, Status = 5, Overwrites = [ 347 ] }, // Kurayami: Ni
		[349] = new(349) { Status = 5, Unlearnable = true, Overwrites = [ 347, 348 ] }, // Kurayami: San
		[350] = new(350) { Duration = 60, Status = 3 }, // Dokumori: Ichi
		[351] = new(351) { Status = 3, Unlearnable = true, Overwrites = [ 350 ] }, // Dokumori: Ni
		[352] = new(352) { Status = 3, Unlearnable = true, Overwrites = [ 350, 351 ] }, // Dokumori: San
		[353] = new(353) { Duration = 420, Status = 69 }, // Tonko: Ichi
		[354] = new(354) { Duration = 600, Status = 69 }, // Tonko: Ni
		[356] = new(356) { Unlearnable = true }, // Paralyga
		[357] = new(357) { Unlearnable = true }, // Slowga
		[358] = new(358) { Unlearnable = true }, // Hastega
		[359] = new(359) { Unlearnable = true }, // Silencega
		[360] = new(360) { Unlearnable = true }, // Dispelga
		[361] = new(361) { Unlearnable = true }, // Blindga
		[362] = new(362) { Unlearnable = true }, // Bindga
		[363] = new(363) { Unlearnable = true }, // Sleepga
		[364] = new(364) { Unlearnable = true }, // Sleepga II
		[365] = new(365) { Duration = 30, Status = 7 }, // Breakga
		[366] = new(366) { Status = 12, Unlearnable = true }, // Graviga
		[368] = new(368) { Duration = 60, Status = 192 }, // Foe Requiem
		[369] = new(369) { Duration = 120, Status = 192, Overwrites = [ 368 ] }, // Foe Requiem II
		[370] = new(370) { Duration = 120, Status = 192, Overwrites = [ 368, 369 ] }, // Foe Requiem III
		[371] = new(371) { Duration = 120, Status = 192, Overwrites = [ 368, 369, 370 ] }, // Foe Requiem IV
		[372] = new(372) { Duration = 120, Status = 192, Overwrites = [ 368, 369, 370, 371 ] }, // Foe Requiem V
		[373] = new(373) { Duration = 120, Status = 192, Overwrites = [ 368, 369, 370, 371, 372 ] }, // Foe Requiem VI
		[374] = new(374) { Duration = 120, Status = 192, Overwrites = [ 368, 369, 370, 371, 372, 373 ] }, // Foe Requiem VII
		[375] = new(375) { Duration = 120, Status = 192, Unlearnable = true, Overwrites = [ 368, 369, 370, 371, 372, 373, 374 ] }, // Foe Requiem VIII
		[376] = new(376) { Duration = 30, Status = 2 }, // Horde Lullaby
		[377] = new(377) { Duration = 60, Status = 2, Overwrites = [ 376, 463 ] }, // Horde Lullaby II
		[378] = new(378) { Duration = 120, Status = 195 }, // Army's Paeon
		[379] = new(379) { Duration = 120, Status = 195 }, // Army's Paeon II
		[380] = new(380) { Duration = 120, Status = 195 }, // Army's Paeon III
		[381] = new(381) { Duration = 120, Status = 195 }, // Army's Paeon IV
		[382] = new(382) { Duration = 120, Status = 195 }, // Army's Paeon V
		[383] = new(383) { Duration = 120, Status = 195 }, // Army's Paeon VI
		[384] = new(384) { Duration = 120, Status = 195, Unlearnable = true }, // Army's Paeon VII
		[385] = new(385) { Duration = 120, Status = 195, Unlearnable = true }, // Army's Paeon VIII
		[386] = new(386) { Duration = 120, Status = 196 }, // Mage's Ballad
		[387] = new(387) { Duration = 120, Status = 196 }, // Mage's Ballad II
		[388] = new(388) { Duration = 120, Status = 196 }, // Mage's Ballad III
		[389] = new(389) { Duration = 120, Status = 197 }, // Knight's Minne
		[390] = new(390) { Duration = 120, Status = 197 }, // Knight's Minne II
		[391] = new(391) { Duration = 120, Status = 197 }, // Knight's Minne III
		[392] = new(392) { Duration = 120, Status = 197 }, // Knight's Minne IV
		[393] = new(393) { Duration = 120, Status = 197 }, // Knight's Minne V
		[394] = new(394) { Duration = 120, Status = 198 }, // Valor Minuet
		[395] = new(395) { Duration = 120, Status = 198 }, // Valor Minuet II
		[396] = new(396) { Duration = 120, Status = 198 }, // Valor Minuet III
		[397] = new(397) { Duration = 120, Status = 198 }, // Valor Minuet IV
		[398] = new(398) { Duration = 120, Status = 198 }, // Valor Minuet V
		[399] = new(399) { Duration = 120, Status = 199 }, // Sword Madrigal
		[400] = new(400) { Duration = 120, Status = 199 }, // Blade Madrigal
		[401] = new(401) { Duration = 120, Status = 200 }, // Hunter's Prelude
		[402] = new(402) { Duration = 120, Status = 200 }, // Archer's Prelude
		[403] = new(403) { Duration = 120, Status = 201 }, // Sheepfoe Mambo
		[404] = new(404) { Duration = 120, Status = 201 }, // Dragonfoe Mambo
		[405] = new(405) { Duration = 120, Status = 202 }, // Fowl Aubade
		[406] = new(406) { Duration = 120, Status = 203 }, // Herb Pastoral
		[407] = new(407) { Duration = 120, Status = 204, Unlearnable = true }, // Chocobo Hum
		[408] = new(408) { Duration = 120, Status = 205 }, // Shining Fantasia
		[409] = new(409) { Duration = 120, Status = 206 }, // Scop's Operetta
		[410] = new(410) { Duration = 120, Status = 206 }, // Puppet's Operetta
		[411] = new(411) { Duration = 120, Status = 206, Unlearnable = true }, // Jester's Operetta
		[412] = new(412) { Duration = 120, Status = 207 }, // Gold Capriccio
		[413] = new(413) { Duration = 120, Status = 208, Unlearnable = true }, // Devotee Serenade
		[414] = new(414) { Duration = 120, Status = 209 }, // Warding Round
		[415] = new(415) { Duration = 120, Status = 210 }, // Goblin Gavotte
		[416] = new(416) { Duration = 120, Status = 211, Unlearnable = true }, // Cactuar Fugue
		[417] = new(417) { Duration = 120, Status = 214 }, // Honor March
		[418] = new(418) { Duration = 120, Status = 213 }, // Protected Aria
		[419] = new(419) { Duration = 120, Status = 214 }, // Advancing March
		[420] = new(420) { Duration = 120, Status = 214 }, // Victory March
		[421] = new(421) { Duration = 120, Status = 194 }, // Battlefield Elegy
		[422] = new(422) { Duration = 180, Status = 194, Overwrites = [ 421 ] }, // Carnage Elegy
		[423] = new(423) { Duration = 240, Status = 194, Unlearnable = true, Overwrites = [ 421, 422 ] }, // Massacre Elegy
		[424] = new(424) { Duration = 120, Status = 215 }, // Sinewy Etude
		[425] = new(425) { Duration = 120, Status = 215 }, // Dextrous Etude
		[426] = new(426) { Duration = 120, Status = 215 }, // Vivacious Etude
		[427] = new(427) { Duration = 120, Status = 215 }, // Quick Etude
		[428] = new(428) { Duration = 120, Status = 215 }, // Learned Etude
		[429] = new(429) { Duration = 120, Status = 215 }, // Spirited Etude
		[430] = new(430) { Duration = 120, Status = 215 }, // Enchanting Etude
		[431] = new(431) { Duration = 120, Status = 215 }, // Herculean Etude
		[432] = new(432) { Duration = 120, Status = 215 }, // Uncanny Etude
		[433] = new(433) { Duration = 120, Status = 215 }, // Vital Etude
		[434] = new(434) { Duration = 120, Status = 215 }, // Swift Etude
		[435] = new(435) { Duration = 120, Status = 215 }, // Sage Etude
		[436] = new(436) { Duration = 120, Status = 215 }, // Logical Etude
		[437] = new(437) { Duration = 120, Status = 215 }, // Bewitching Etude
		[438] = new(438) { Duration = 120, Status = 216 }, // Fire Carol
		[439] = new(439) { Duration = 120, Status = 216 }, // Ice Carol
		[440] = new(440) { Duration = 120, Status = 216 }, // Wind Carol
		[441] = new(441) { Duration = 120, Status = 216 }, // Earth Carol
		[442] = new(442) { Duration = 120, Status = 216 }, // Lightning Carol
		[443] = new(443) { Duration = 120, Status = 216 }, // Water Carol
		[444] = new(444) { Duration = 120, Status = 216 }, // Light Carol
		[445] = new(445) { Duration = 120, Status = 216 }, // Dark Carol
		[446] = new(446) { Duration = 120, Status = 216 }, // Fire Carol II
		[447] = new(447) { Duration = 120, Status = 216 }, // Ice Carol II
		[448] = new(448) { Duration = 120, Status = 216 }, // Wind Carol II
		[449] = new(449) { Duration = 120, Status = 216 }, // Earth Carol II
		[450] = new(450) { Duration = 120, Status = 216 }, // Lightning Carol II
		[451] = new(451) { Duration = 120, Status = 216 }, // Water Carol II
		[452] = new(452) { Duration = 120, Status = 216 }, // Light Carol II
		[453] = new(453) { Duration = 120, Status = 216 }, // Dark Carol II
		[454] = new(454) { Duration = 60, Status = 217 }, // Fire Threnody
		[455] = new(455) { Duration = 60, Status = 217 }, // Ice Threnody
		[456] = new(456) { Duration = 60, Status = 217 }, // Wind Threnody
		[457] = new(457) { Duration = 60, Status = 217 }, // Earth Threnody
		[458] = new(458) { Duration = 60, Status = 217 }, // Ltng. Threnody
		[459] = new(459) { Duration = 60, Status = 217 }, // Water Threnody
		[460] = new(460) { Duration = 60, Status = 217 }, // Light Threnody
		[461] = new(461) { Duration = 60, Status = 217 }, // Dark Threnody
		[463] = new(463) { Duration = 30, Status = 2 }, // Foe Lullaby
		[464] = new(464) { Duration = 120, Status = 218 }, // Goddess's Hymnus
		[465] = new(465) { Duration = 120, Status = 219, Overwrites = [ 465, 467 ] }, // Chocobo Mazurka
		[466] = new(466) { Duration = 30, Status = 14 }, // Maiden's Virelai
		[467] = new(467) { Duration = 120, Status = 219, Overwrites = [ 465, 467 ] }, // Raptor Mazurka
		[468] = new(468) { Duration = 120, Status = 220 }, // Foe Sirvente
		[469] = new(469) { Duration = 120, Status = 221 }, // Adventurer's Dirge
		[470] = new(470) { Duration = 120, Status = 222 }, // Sentinel's Scherzo
		[471] = new(471) { Duration = 60, Status = 2, Overwrites = [ 376, 463 ] }, // Foe Lullaby II
		[472] = new(472) { Duration = 120, Status = 223 }, // Pining Nocturne
		[473] = new(473) { Duration = 150, Status = 43 }, // Refresh II
		[476] = new(476) { Duration = 300, Status = 289 }, // Crusade
		[477] = new(477) { Duration = 60, Status = 42 }, // Regen IV
		[478] = new(478) { Duration = 90, Status = 228 }, // Embrava
		[479] = new(479) { Duration = 300, Status = 119 }, // Boost-STR
		[480] = new(480) { Duration = 300, Status = 120 }, // Boost-DEX
		[481] = new(481) { Duration = 300, Status = 121 }, // Boost-VIT
		[482] = new(482) { Duration = 300, Status = 122 }, // Boost-AGI
		[483] = new(483) { Duration = 300, Status = 123 }, // Boost-INT
		[484] = new(484) { Duration = 300, Status = 124 }, // Boost-MND
		[485] = new(485) { Duration = 300, Status = 86 }, // Boost-CHR
		[486] = new(486) { Duration = 300, Status = 119 }, // Gain-STR
		[487] = new(487) { Duration = 300, Status = 120 }, // Gain-DEX
		[488] = new(488) { Duration = 300, Status = 121 }, // Gain-VIT
		[489] = new(489) { Duration = 300, Status = 122 }, // Gain-AGI
		[490] = new(490) { Duration = 300, Status = 123 }, // Gain-INT
		[491] = new(491) { Duration = 300, Status = 124 }, // Gain-MND
		[492] = new(492) { Duration = 300, Status = 125 }, // Gain-CHR
		[493] = new(493) { Duration = 180, Status = 432 }, // Temper
		[495] = new(495) { Duration = 180, Status = 170 }, // Adloquium
		[503] = new(503) { Unlearnable = true }, // Impact
		[504] = new(504) { Duration = 60, Status = 42 }, // Regen V
		[505] = new(505) { Duration = 300, Status = 289 }, // Gekka: Ichi
		[506] = new(506) { Duration = 300, Status = 171 }, // Yain: Ichi
		[507] = new(507) { Duration = 300, Status = 290 }, // Myoshu: Ichi
		[508] = new(508) { Status = 168 }, // Yurin: Ichi
		[509] = new(509) { Duration = 300, Status = 227 }, // Kakka: Ichi
		[510] = new(510) { Duration = 60, Status = 471 }, // Migawari: Ichi
		[511] = new(511) { Duration = 180, Status = 33, Overwrites = [ 57, 845, 846 ] }, // Haste II
		[513] = new(513) { Status = 41 }, // Venom Shell
		[517] = new(517) { Duration = 900, Status = 37 }, // Metallic Body
		[530] = new(530) { Duration = 300, Status = 33 }, // Refueling
		[538] = new(538) { Duration = 60, Status = 190 }, // Memento Mori
		[547] = new(547) { Duration = 90, Status = 93 }, // Cocoon
		[548] = new(548) { Duration = 90, Status = 565 }, // Filamented Hold
		[574] = new(574) { Duration = 30, Status = 92 }, // Feather Barrier
		[576] = new(576) { Duration = 90, Status = 2 }, // Yawn
		[582] = new(582) { Duration = 120, Status = 6 }, // Chaotic Eye
		[584] = new(584) { Duration = 60, Status = 2 }, // Sheep Song
		[613] = new(613) { Duration = 180, Status = 93 }, // Reactor Cool
		[614] = new(614) { Duration = 120, Status = 191 }, // Saline Coat
		[615] = new(615) { Duration = 750, Status = 38 }, // Plasma Charge
		[632] = new(632) { Duration = 900, Status = 37 }, // Diamondhide
		[636] = new(636) { Duration = 180 }, // Warm-Up
		[641] = new(641) { Status = 73 }, // Hysteric Barrage
		[642] = new(642) { Duration = 90 }, // Amplification
		[644] = new(644) { Duration = 90, Status = 4 }, // Mind Blast
		[647] = new(647) { Duration = 900, Status = 36 }, // Zephyr Mantle
		[648] = new(648) { Duration = 30, Status = 7 }, // Regurgitation
		[655] = new(655) { Duration = 90, Status = 91 }, // Triumphant Roar
		[660] = new(660) { Duration = 90, Status = 565 }, // Cimicine Discharge
		[661] = new(661) { Duration = 300, Status = 33 }, // Animating Wail
		[662] = new(662) { Duration = 300, Status = 43 }, // Battery Charge
		[664] = new(664) { Duration = 90, Status = 42 }, // Regeneration
		[668] = new(668) { Duration = 900, Status = 152 }, // Magic Barrier
		[671] = new(671) { Duration = 60 }, // Auroral Drape (Status={5,6})
		[674] = new(674) { Duration = 180, Status = 45 }, // Fantod
		[678] = new(678) { Duration = 90, Status = 2 }, // Dream Flower
		[679] = new(679) { Duration = 300, Status = 36 }, // Occultation
		[682] = new(682) { Duration = 60, Status = 31 }, // Delta Thrust
		[685] = new(685) { Duration = 180, Status = 116 }, // Barrier Tusk
		[696] = new(696) { Duration = 180, Status = 486 }, // O. Counterstance
		[699] = new(699) { Duration = 120, Status = 146 }, // Barbed Crescent
		[700] = new(700) { Duration = 90, Status = 91 }, // Nat. Meditation
		[703] = new(703) { Duration = 180, Status = 565 }, // Embalming Earth
		[704] = new(704) { Duration = 60, Status = 4 }, // Paralyzing Triad
		[705] = new(705) { Duration = 180, Status = 133 }, // Foul Waters
		[708] = new(708) { Duration = 90, Status = 12 }, // Subduction
		[710] = new(710) { Duration = 300, Status = 33 }, // Erratic Flutter
		[716] = new(716) { Duration = 30, Status = 540 }, // Nectarous Deluge
		[717] = new(717) { Duration = 120, Status = 149 }, // Sweeping Gouge
		[719] = new(719) { Duration = 180, Status = 128 }, // Searing Tempest
		[720] = new(720) { Duration = 3, Status = 28 }, // Spectral Floe
		[722] = new(722) { Duration = 60, Status = 7 }, // Entomb
		[723] = new(723) { Duration = 60, Status = 147 }, // Saurian Slide
		[724] = new(724) { Duration = 60, Status = 135 }, // Palling Salvo
		[726] = new(726) { Duration = 180, Status = 147 }, // Scouring Spate
		[727] = new(727) { Duration = 300, Status = 6 }, // Silent Storm
		[728] = new(728) { Duration = 90, Status = 149, Overwrites = [ 717 ] }, // Tenebral Crush
		[736] = new(736) { Duration = 8, Status = 10 }, // Thunderbolt
		[737] = new(737) { Duration = 90, Status = 93 }, // Harden Shell
		[738] = new(738) { Duration = 30, Status = 28 }, // Absolute Terror
		[739] = new(739) { Duration = 90, Status = 128 }, // Gates of Hades
		[740] = new(740) { Duration = 60, Status = 149, Overwrites = [ 717, 728 ] }, // Tourbillion
		[741] = new(741) { Duration = 300, Status = 150 }, // Pyric Bulwark
		[742] = new(742) { Duration = 60 }, // Bilgestorm (Status={146,147,149})
		[745] = new(745) { Status = 91 }, // Carcharian Verve
		[746] = new(746) { Duration = 12, Status = 28 }, // Blistering Roar
		[750] = new(750) { Duration = 180, Status = 604 }, // Mighty Guard
		[751] = new(751) { Duration = 60, Status = 15 }, // Cruel Joke
		[752] = new(752) { Duration = 60, Status = 31 }, // Cesspool
		[768] = new(768) { Duration = 180, Status = 539 }, // Indi-Regen
		[769] = new(769) { Duration = 180, Status = 540 }, // Indi-Poison
		[770] = new(770) { Duration = 180, Status = 541 }, // Indi-Refresh
		[771] = new(771) { Duration = 180, Status = 580 }, // Indi-Haste
		[772] = new(772) { Duration = 180, Status = 542 }, // Indi-STR
		[773] = new(773) { Duration = 180, Status = 543 }, // Indi-DEX
		[774] = new(774) { Duration = 180, Status = 544 }, // Indi-VIT
		[775] = new(775) { Duration = 180, Status = 545 }, // Indi-AGI
		[776] = new(776) { Duration = 180, Status = 546 }, // Indi-INT
		[777] = new(777) { Duration = 180, Status = 547 }, // Indi-MND
		[778] = new(778) { Duration = 180, Status = 548 }, // Indi-CHR
		[779] = new(779) { Duration = 180, Status = 549 }, // Indi-Fury
		[780] = new(780) { Duration = 180, Status = 550 }, // Indi-Barrier
		[781] = new(781) { Duration = 180, Status = 551 }, // Indi-Acumen
		[782] = new(782) { Duration = 180, Status = 552 }, // Indi-Fend
		[783] = new(783) { Duration = 180, Status = 553 }, // Indi-Precision
		[784] = new(784) { Duration = 180, Status = 554 }, // Indi-Voidance
		[785] = new(785) { Duration = 180, Status = 555 }, // Indi-Focus
		[786] = new(786) { Duration = 180, Status = 556 }, // Indi-Attunement
		[787] = new(787) { Duration = 180, Status = 557 }, // Indi-Wilt
		[788] = new(788) { Duration = 180, Status = 558 }, // Indi-Fraility
		[789] = new(789) { Duration = 180, Status = 559 }, // Indi-Fade
		[790] = new(790) { Duration = 180, Status = 560 }, // Indi-Malaise
		[791] = new(791) { Duration = 180, Status = 561 }, // Indi-Slip
		[792] = new(792) { Duration = 180, Status = 562 }, // Indi-Torpor
		[793] = new(793) { Duration = 180, Status = 563 }, // Indi-Vex
		[794] = new(794) { Duration = 180, Status = 564 }, // Indi-Languor
		[795] = new(795) { Duration = 180, Status = 565 }, // Indi-Slow
		[796] = new(796) { Duration = 180, Status = 566 }, // Indi-Paralysis
		[797] = new(797) { Duration = 180, Status = 567 }, // Indi-Gravity
		[798] = new(798) { Status = 539 }, // Geo-Regen
		[840] = new(840) { Duration = 30, Status = 568 }, // Foil
		[841] = new(841) { Duration = 300, Status = 148 }, // Distract
		[842] = new(842) { Duration = 300, Status = 148, Overwrites = [ 841 ] }, // Distract II
		[843] = new(843) { Duration = 300, Status = 404 }, // Frazzle
		[844] = new(844) { Duration = 300, Status = 404, Overwrites = [ 843 ] }, // Frazzle II
		[845] = new(845) { Duration = 180, Status = 581, Overwrites = [ 57 ] }, // Flurry
		[846] = new(846) { Duration = 180, Status = 581, Overwrites = [ 57, 511, 845 ] }, // Flurry II
		[848] = new(848) { Duration = 3600, Status = 113 }, // Reraise IV
		[855] = new(855) { Duration = 180, Status = 274 }, // Enlight II
		[856] = new(856) { Duration = 180, Status = 288 }, // Endark II
		[857] = new(857) { Duration = 180, Status = 592, Overwrites = [ 857, 858, 859, 860, 861, 862, 863, 864 ] }, // Sandstorm II
		[858] = new(858) { Duration = 180, Status = 594, Overwrites = [ 857, 858, 859, 860, 861, 862, 863, 864 ] }, // Rainstorm II
		[859] = new(859) { Duration = 180, Status = 591, Overwrites = [ 857, 858, 859, 860, 861, 862, 863, 864 ] }, // Windstorm II
		[860] = new(860) { Duration = 180, Status = 589, Overwrites = [ 857, 858, 859, 860, 861, 862, 863, 864 ] }, // Firestorm II
		[861] = new(861) { Duration = 180, Status = 590, Overwrites = [ 857, 858, 859, 860, 861, 862, 863, 864 ] }, // Hailstorm II
		[862] = new(862) { Duration = 180, Status = 593, Overwrites = [ 857, 858, 859, 860, 861, 862, 863, 864 ] }, // Thunderstorm II
		[863] = new(863) { Duration = 180, Status = 596, Overwrites = [ 857, 858, 859, 860, 861, 862, 863, 864 ] }, // Voidstorm II
		[864] = new(864) { Duration = 180, Status = 595, Overwrites = [ 857, 858, 859, 860, 861, 862, 863, 864 ] }, // Aurorastorm II
		[871] = new(871) { Duration = 90, Status = 217, Overwrites = [ 454, 455, 456, 457, 458, 459, 460, 461, 872, 873, 874, 875, 876, 877, 878 ] }, // Fire Threnody II
		[872] = new(872) { Duration = 90, Status = 217, Overwrites = [ 454, 455, 456, 457, 458, 459, 460, 461, 871, 873, 874, 875, 876, 877, 878 ] }, // Ice Threnody II
		[873] = new(873) { Duration = 90, Status = 217, Overwrites = [ 454, 455, 456, 457, 458, 459, 460, 461, 871, 872, 874, 875, 876, 877, 878 ] }, // Wind Threnody II
		[874] = new(874) { Duration = 90, Status = 217, Overwrites = [ 454, 455, 456, 457, 458, 459, 460, 461, 871, 872, 873, 875, 876, 877, 878 ] }, // Earth Threnody II
		[875] = new(875) { Duration = 90, Status = 217, Overwrites = [ 454, 455, 456, 457, 458, 459, 460, 461, 871, 872, 873, 874, 876, 877, 878 ] }, // Ltng. Threnody II
		[876] = new(876) { Duration = 90, Status = 217, Overwrites = [ 454, 455, 456, 457, 458, 459, 460, 461, 871, 872, 873, 874, 875, 877, 878 ] }, // Water Threnody II
		[877] = new(877) { Duration = 90, Status = 217, Overwrites = [ 454, 455, 456, 457, 458, 459, 460, 461, 871, 872, 873, 874, 875, 876, 878 ] }, // Light Threnody II
		[878] = new(878) { Duration = 90, Status = 217, Overwrites = [ 454, 455, 456, 457, 458, 459, 460, 461, 871, 872, 873, 874, 875, 876, 877 ] }, // Dark Threnody II
		[879] = new(879) { Duration = 300, Status = 597 }, // Inundation
		[882] = new(882) { Duration = 300, Status = 148, Overwrites = [ 841, 842 ] }, // Distract III
		[883] = new(883) { Duration = 300, Status = 404, Overwrites = [ 843, 844 ] }, // Frazzle III
		[884] = new(884) { Duration = 180, Status = 21, Overwrites = [ 286 ] }, // Addle II
		[885] = new(885) { Duration = 230, Status = 186, Overwrites = [ 278, 279, 280, 281, 282, 283, 284, 285 ] }, // Geohelix II
		[886] = new(886) { Duration = 230, Status = 186, Overwrites = [ 278, 279, 280, 281, 282, 283, 284, 285 ] }, // Hydrohelix II
		[887] = new(887) { Duration = 230, Status = 186, Overwrites = [ 278, 279, 280, 281, 282, 283, 284, 285 ] }, // Anemohelix II
		[888] = new(888) { Duration = 230, Status = 186, Overwrites = [ 278, 279, 280, 281, 282, 283, 284, 285 ] }, // Pyrohelix II
		[889] = new(889) { Duration = 230, Status = 186, Overwrites = [ 278, 279, 280, 281, 282, 283, 284, 285 ] }, // Cryohelix II
		[890] = new(890) { Duration = 230, Status = 186, Overwrites = [ 278, 279, 280, 281, 282, 283, 284, 285 ] }, // Ionohelix II
		[891] = new(891) { Duration = 230, Status = 186, Overwrites = [ 278, 279, 280, 281, 282, 283, 284, 285 ] }, // Noctohelix II
		[892] = new(892) { Duration = 230, Status = 186, Overwrites = [ 278, 279, 280, 281, 282, 283, 284, 285 ] }, // Luminohelix II
		[894] = new(894) { Duration = 150, Status = 43 }, // Refresh III
		[895] = new(895) { Duration = 180, Status = 432 }, // Temper II
		[896] = new(896) { Model = 3000 }, // Shantotto
		[897] = new(897) { Model = 3001 }, // Naji
		[898] = new(898) { Model = 3002 }, // Kupipi
		[899] = new(899) { Model = 3003 }, // Excenmille
		[900] = new(900) { Model = 3004 }, // Ayame
		[901] = new(901) { Model = 3005 }, // Nanaa Mihgo
		[902] = new(902) { Model = 3006 }, // Curilla
		[903] = new(903) { Model = 3007 }, // Volker
		[904] = new(904) { Model = 3008 }, // Ajido-Marujido
		[905] = new(905) { Model = 3009 }, // Trion
		[906] = new(906) { Model = 3010 }, // Zeid
		[907] = new(907) { Model = 3011 }, // Lion
		[908] = new(908) { Model = 3012 }, // Tenzen
		[909] = new(909) { Model = 3013 }, // Mihli Aliapoh
		[910] = new(910) { Model = 3014 }, // Valaineral
		[911] = new(911) { Model = 3015 }, // Joachim
		[912] = new(912) { Model = 3016 }, // Naja Salaheem
		[913] = new(913) { Model = 3017 }, // Prishe
		[914] = new(914) { Model = 3018 }, // Ulmia
		[915] = new(915) { Model = 3019 }, // Shikaree Z
		[916] = new(916) { Model = 3020 }, // Cherukiki
		[917] = new(917) { Model = 3021 }, // Iron Eater
		[918] = new(918) { Model = 3022 }, // Gessho
		[919] = new(919) { Model = 3023 }, // Gadalar
		[920] = new(920) { Model = 3024 }, // Rainemard
		[921] = new(921) { Model = 3025 }, // Ingrid
		[922] = new(922) { Model = 3026 }, // Lehko Habhoka
		[923] = new(923) { Model = 3027 }, // Nashmeira
		[924] = new(924) { Model = 3028 }, // Zazarg
		[925] = new(925) { Model = 3029 }, // Ovjang
		[926] = new(926) { Model = 3030 }, // Mnejing
		[927] = new(927) { Model = 3031 }, // Sakura
		[928] = new(928) { Model = 3032 }, // Luzaf
		[929] = new(929) { Model = 3033 }, // Najelith
		[930] = new(930) { Model = 3034 }, // Aldo
		[931] = new(931) { Model = 3035 }, // Moogle
		[932] = new(932) { Model = 3036 }, // Fablinix
		[933] = new(933) { Model = 3037 }, // Maat
		[934] = new(934) { Model = 3038 }, // D. Shantotto
		[935] = new(935) { Model = 3039 }, // Star Sibyl
		[936] = new(936) { Model = 3040 }, // Karaha-Baruha
		[937] = new(937) { Model = 3041 }, // Cid
		[938] = new(938) { Model = 3042 }, // Gilgamesh
		[939] = new(939) { Model = 3043 }, // Areuhat
		[940] = new(940) { Model = 3044 }, // Semih Lafihna
		[941] = new(941) { Model = 3045 }, // Elivira
		[942] = new(942) { Model = 3046 }, // Noillurie
		[943] = new(943) { Model = 3047 }, // Lhu Mhakaracca
		[944] = new(944) { Model = 3048 }, // Ferreous Coffin
		[945] = new(945) { Model = 3049 }, // Lilisette
		[946] = new(946) { Model = 3050 }, // Mumor
		[947] = new(947) { Model = 3051 }, // Uka Totlihn
		[948] = new(948) { Model = 3053 }, // Klara
		[949] = new(949) { Model = 3054 }, // Romaa Mihgo
		[950] = new(950) { Model = 3055 }, // Kuyin Hathdenna
		[951] = new(951) { Model = 3056 }, // Rahal
		[952] = new(952) { Model = 3057 }, // Koru-Moru
		[953] = new(953) { Model = 3058 }, // Pieuje (UC)
		[954] = new(954) { Model = 3060, PartyName = "InvincibleShld" }, // I. Shield (UC)
		[955] = new(955) { Model = 3061 }, // Apururu (UC)
		[956] = new(956) { Model = 3062, PartyName = "JakohWahcondalo" }, // Jakoh (UC)
		[957] = new(957) { Model = 3059 }, // Flaviria (UC)
		[958] = new(958) { Model = 3067 }, // Babban
		[959] = new(959) { Model = 3068 }, // Abenzio
		[960] = new(960) { Model = 3069 }, // Rughadjeen
		[961] = new(961) { Model = 3070 }, // Kukki-Chebukki
		[962] = new(962) { Model = 3071 }, // Margret
		[963] = new(963) { Model = 3072 }, // Chacharoon
		[964] = new(964) { Model = 3073 }, // Lhe Lhangavo
		[965] = new(965) { Model = 3074 }, // Arciela
		[966] = new(966) { Model = 3075 }, // Mayakov
		[967] = new(967) { Model = 3076 }, // Qultada
		[968] = new(968) { Model = 3077 }, // Adelheid
		[969] = new(969) { Model = 3078 }, // Amchuchu
		[970] = new(970) { Model = 3079 }, // Brygid
		[971] = new(971) { Model = 3080 }, // Mildaurion
		[972] = new(972) { Model = 3087 }, // Halver
		[973] = new(973) { Model = 3088 }, // Rongelouts
		[974] = new(974) { Model = 3089 }, // Leonoyne
		[975] = new(975) { Model = 3090 }, // Maximilian
		[976] = new(976) { Model = 3091 }, // Kayeel-Payeel
		[977] = new(977) { Model = 3092 }, // Robel-Akbel
		[978] = new(978) { Model = 3093 }, // Kupofried
		[979] = new(979) { Model = 3094 }, // Selh'teus
		[980] = new(980) { Model = 3095 }, // Yoran-Oran (UC)
		[981] = new(981) { Model = 3096 }, // Sylvie (UC)
		[982] = new(982) { Model = 3098 }, // Abquhbah
		[983] = new(983) { Model = 3099 }, // Balamor
		[984] = new(984) { Model = 3100 }, // August
		[985] = new(985) { Model = 3101 }, // Rosulatia
		[986] = new(986) { Model = 3103 }, // Teodor
		[987] = new(987) { Model = 3105 }, // Ullegore
		[988] = new(988) { Model = 3106 }, // Makki-Chebukki
		[989] = new(989) { Model = 3107 }, // King of Hearts
		[990] = new(990) { Model = 3108 }, // Morimar
		[991] = new(991) { Model = 3109 }, // Darrcuiln
		[992] = new(992) { Model = 3113, PartyName = "ArkHM" }, // AAHM
		[993] = new(993) { Model = 3114, PartyName = "ArkEV" }, // AAEV
		[994] = new(994) { Model = 3115, PartyName = "ArkMR" }, // AAMR
		[995] = new(995) { Model = 3116, PartyName = "ArkTT" }, // AATT
		[996] = new(996) { Model = 3117, PartyName = "ArkGK" }, // AAGK
		[997] = new(997) { Model = 3111 }, // Iroha
		[998] = new(998) { Model = 3118 }, // Ygnas
		[999] = new(999) { Model = 3120 }, // Monberaux
		[1002] = new(1002) { Model = 3119 }, // Cornelia
		[1003] = new(1003) { Model = 3121 }, // Matsui-P
		[1004] = new(1004) { Model = 3052, PartyName = "Excenmille" }, // Excenmille [S]
		[1005] = new(1005) { Model = 3063 }, // Ayame (UC)
		[1006] = new(1006) { Model = 3064 }, // Maat (UC)
		[1007] = new(1007) { Model = 3065 }, // Aldo (UC)
		[1008] = new(1008) { Model = 3066, PartyName = "NajaSalaheem" }, // Naja (UC)
		[1009] = new(1009) { Model = 3081 }, // Lion II
		[1010] = new(1010) { Model = 3086 }, // Zeid II
		[1011] = new(1011) { Model = 3082 }, // Prishe II
		[1012] = new(1012) { Model = 3083 }, // Nashmeira II
		[1013] = new(1013) { Model = 3084 }, // Lilisette II
		[1014] = new(1014) { Model = 3097 }, // Tenzen II
		[1015] = new(1015) { Model = 3104 }, // Mumor II
		[1016] = new(1016) { Model = 3102 }, // Ingrid II
		[1017] = new(1017) { Model = 3085 }, // Arciela II
		[1018] = new(1018) { Model = 3112 }, // Iroha II
		[1019] = new(1019) { Model = 3110 }, // Shantotto II
	};
}
