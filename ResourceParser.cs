using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using ResourceExtractor.Models;

namespace ResourceExtractor;

public static class ResourceParser {
	private static Dictionary<string, List<Model>> model;

	public static void Initialize(Dictionary<string, List<Model>> model) {
		ResourceParser.model = model;
	}

	private enum StringIndex {
		Name = 0,
		EnglishArticle = 1,
		EnglishLogSingular = 2,
		EnglishLogPlural = 3,
		EnglishDescription = 4,
		EnglishDescription2 = 5,
		JapaneseDescription = 1,
		JapaneseDescription2 = 2,
	}

	private readonly record struct StringField(string Key, StringIndex Index);
	private readonly record struct StringFields(StringField[] English, StringField[] Japanese);

	private static readonly StringFields Basic = new([new("en", StringIndex.Name)], [new("ja", StringIndex.Name)]);

	private static readonly StringFields Roe = new(
		[.. Basic.English,
			new("endesc", StringIndex.EnglishDescription),
			new("endesc2", StringIndex.EnglishDescription2),
		],
		[.. Basic.Japanese,
			new("jadesc", StringIndex.JapaneseDescription),
			new("jadesc2", StringIndex.JapaneseDescription2),
		]
	);

	private enum BlockType {
		ContainerEnd = 0x00,
		ContainerBegin = 0x01,
		SpellData = 0x49,
		AbilityData = 0x53,
	}

	[SuppressMessage("Style", "IDE0032:Use auto property", Justification = "Messes up struct layout")]
	[StructLayout(LayoutKind.Sequential)]
	private readonly struct Header {
		private readonly int id;
		private readonly int size;
		private readonly long padding;

		public int Id => id;
		public int Size => (size >> 3 & ~0xF) - 0x10;
		public BlockType Type => (BlockType) (size & 0x7F);
	}

	public static void ParseMainStream(Span<byte> bytes) {
		var reader = new SpanReader(bytes);
		var header = reader.Read<Header>();

		if (header.Type != BlockType.ContainerBegin) {
			throw new InvalidDataException();
		}

		reader.Skip(header.Size);

		while (header.Type != BlockType.ContainerEnd) {
			header = reader.Read<Header>();
			var block = reader.Position;

			LoadStreamItem(ref reader, header);
			reader.Seek(block + header.Size);
		}
	}

	private static void LoadStreamItem(ref SpanReader reader, Header header) {
		switch (header.Type) {
			case BlockType.ContainerEnd:
				break;
			case BlockType.ContainerBegin:
				reader.Skip(-Unsafe.SizeOf<Header>());
				ParseMainStream(reader.Remaining());
				break;
			case BlockType.SpellData:
				ParseSpells(reader.Remaining(), header.Size);
				break;
			case BlockType.AbilityData:
				ParseAbilities(reader.Remaining(), header.Size);
				break;
		}
	}

	private static ModelObject ParseAbility(ref SpanReader reader) {
		var action = new ModelObject(reader.ReadI16()) {
			["type"] = (AbilityType) reader.ReadU8(),
			["element"] = reader.ReadU8() & 0x07,
			["icon_id"] = reader.ReadI16(),
			["mp_cost"] = reader.ReadI16(),
			["recast_id"] = reader.ReadI16(),
			["targets"] = reader.ReadI16(),
			["tp_cost"] = reader.ReadI16(),
			["_unknown0"] = reader.ReadU8(), // 0x12 for Ready, 0x16 for Ward, 0x17 for Effusion, 0x00 for every other valid ability
			["monster_level"] = reader.ReadI8(),
			["range"] = reader.ReadI8() % 0xF
		};

		action["prefix"] = (AbilityType) action["type"] switch {
			AbilityType.Misc or AbilityType.JobTrait => "/echo",
			AbilityType.JobAbility or AbilityType.CorsairRoll or AbilityType.CorsairShot or AbilityType.Samba or AbilityType.Waltz or AbilityType.Step or AbilityType.Jig or AbilityType.Flourish1 or AbilityType.Flourish2 or AbilityType.Flourish3 or AbilityType.Scholar or AbilityType.Rune or AbilityType.Ward or AbilityType.Effusion => "/jobability",
			AbilityType.WeaponSkill => "/weaponskill",
			AbilityType.MonsterSkill => "/monsterskill",
			AbilityType.PetCommand or AbilityType.BloodPactWard or AbilityType.BloodPactRage or AbilityType.Monster => "/pet",
			_ => "/unknown",
		};

		if ((short) action["tp_cost"] == -1) {
			action["tp_cost"] = 0;
		}

		return action;
	}

	private static void ParseAbilities(Span<byte> bytes, int length) {
		var recasts = new Dictionary<int, ModelObject>();

		const int dataLength = 0x30;
		for (var offset = 0; offset < length; offset += dataLength) {
			var data = bytes.Slice(offset, dataLength);

			data.Decode();

			var reader = new SpanReader(data);
			var action = ParseAbility(ref reader);
			if (action == null) {
				continue;
			}

			model["actions"].Add(action);

			// Job ability
			if (action.Id >= 0x0200 && action.Id < 0x0600) {
				// Add to recast dictionary
				var recast_id = (short) action["recast_id"];
				recasts[recast_id] = new(recast_id) {
					["action_id"] = action.Id - 0x200
				};
			}
		}

		// Remove default value
		recasts.Remove(0);
		model["ability_recasts"].AddRange(recasts.Select(kvp => kvp.Value));
	}

	private static void ParseSpells(Span<byte> bytes, int length) {
		const int dataLength = 0x64;
		for (var offset = 0; offset < length; offset += dataLength) {
			var data = bytes.Slice(offset, dataLength);

			data.Decode();

			var reader = new SpanReader(data);
			var spell = ParseSpell(ref reader);
			if (spell == null) {
				continue;
			}

			model["spells"].Add(spell);
		}
	}

	private static ModelObject ParseSpell(ref SpanReader reader) {
		var id = reader.ReadI16();
		if (id == 0) {
			return null;
		}

		var spell = new ModelObject(id) {
			["type"] = (MagicType) reader.ReadI16(),
			["element"] = reader.ReadU8(),
		};

		reader.Skip(0x01);

		spell["targets"] = reader.ReadU16();
		spell["skill"] = reader.ReadI16();
		spell["mp_cost"] = reader.ReadI16();
		spell["cast_time"] = reader.ReadU8() / 4.0;

		var recast = reader.ReadU8();
		spell["recast"] = recast < 0xB0 || recast % 0x10 != 0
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
		spell["levels"] = levels;

		// SE changed spell recast times in memory to be indexed by spell ID, not recast ID
		spell["_oldrecast"] = reader.ReadI16(); // old spell["recast_id"]
		spell["recast_id"] = spell.Id;

		spell["icon_id_nq"] = reader.ReadI16();
		spell["icon_id"] = reader.ReadI16();
		spell["requirements"] = reader.ReadU8();
		var range = reader.ReadU8();
		spell["range"] = range == 15 ? 0 : range;

		// AoE information?
		spell["_aoe_range"] = reader.ReadU8(); // spell["aoe_range"] : 11 for uncastable AOE enfeebling. 15 for self target spells
		spell["_target_shape"] = reader.ReadU8(); // spell["target_shape"] : Target type. 1 for centered on target. 2 for conal. 3 for 
		spell["_cursor_behavior"] = reader.ReadU8(); // spell["cursor_behavior"] : 1 for self-target non-AoE, 2 for self-target AoE, 5 for self-target AoE that needs an enemy in range, 6 for Geomancy, 8 for Enemy, etc.
		reader.Skip(0x03);

		// Unknown bytes
		spell["_unknown12"] = reader.ReadU8(); // The first and eighth bits are used. 0, 1, 128, and 129 are observed. They're systematic but I can't see what the covariate is.
		spell["_unknown13"] = reader.ReadU8(); // 

		// Another requirements field?
		spell["_unknown14"] = reader.ReadU8(); // 128 if the spell can be stacked with Accession. Seems redundant with the "requirements" field. Takes no other values.
		spell["_unknown15"] = reader.ReadU8(); // 1 for Manifestation, 2 for Enlightenment, 4 for Embrava, 8 for Meteor, 16 for Geo-spells, 32 for -ra spells, 64 for spells that take all MP (Full Cure and Death)

		//Unknown section
		//reader.ReadData(0x0A);
		spell["_unknown16"] = reader.ReadU8();
		spell["_unknown17"] = reader.ReadU8();
		spell["_unknown18"] = reader.ReadU8();
		spell["_unknown19"] = reader.ReadU8();
		spell["_unknown20"] = reader.ReadU8();
		spell["_unknown21"] = reader.ReadU8();
		spell["_unknown22"] = reader.ReadU8();
		spell["_unknown23"] = reader.ReadU8();
		spell["_unknown24"] = reader.ReadU8();
		spell["_unknown25"] = reader.ReadU8();
		spell["_unknown26"] = reader.ReadU16(); // Always 0x0000
		Debug.Assert((ushort)spell["_unknown26"] == 0);

		// These next 3 bytes indicate whether a spell is accessible through Gifts for specific jobs.
		reader.Skip(1); // spells["gift_spell_flags"] : 0x08 WHM, 0x10 BLM, 0x20 RDM, 0x80 PLD
		reader.Skip(1); // spells["gift_spell_flags"] : 0x01 DRK, 0x04 BRD, 0x20 NIN
		reader.Skip(1); // spells["gift_spell_flags"] : 0x10 SCH, 0x20 GEO, 0x40 RUN

		var trail = reader.ReadSpan<byte>(0x4); // 0x00000000
		foreach (var b in trail) {
			Debug.Assert(b == 0);
		}
		Debug.Assert(reader.ReadI8() == -1); // 0xFF, last byte

		spell["prefix"] = (MagicType) spell["type"] switch {
			MagicType.WhiteMagic or MagicType.BlackMagic or MagicType.SummonerPact or MagicType.BlueMagic or MagicType.Geomancy or MagicType.Trust => "/magic",
			MagicType.BardSong => "/song",
			MagicType.Ninjutsu => "/ninjutsu",
			_ => "/unknown",
		};

		return spell;
	}

	public static void ParseBlueMagic(Span<byte> bytes) {
		var spells = model["spells"].Where(spell => spell.Id is >= 0x200 and < 0x300).ToDictionary(spell => spell.Id);
		var reader = new SpanReader(bytes);
		while (!reader.Consumed) {
			var id = 0x200 + reader.ReadU8();
			var points = reader.ReadI8(); // -1 = no spell, 0 = Unbridled Learning
			reader.ReadU8(); // ID dupe
			reader.ReadU8(); // Monster type
			reader.ReadI8(); // Level
			var physical = reader.ReadU8() == 1;

			if (points == -1 || !spells.TryGetValue(id, out var spell)) {
				continue;
			}

			((ModelObject)spell)["blu_points"] = points;
			((ModelObject)spell)["physical"] = physical;
		}
	}

	public static void ParseSegments(Span<byte> bytesEn, Span<byte> bytesJa) {
		const int length = 0x1400;
		for (var offset = 0; offset < bytesEn.Length; offset += length) {
			var dataEn = bytesEn.Slice(offset, length);
			var dataJa = bytesJa.Slice(offset, length);

			dataEn.RotateRight(5);

			// The english and japanese stream contain the same main item data, so only one stream is needed here
			// The only difference is in the string handling, hence readerja is still needed later
			var reader = new SpanReader(dataEn);

			var id = reader.ReadU16();
			if (id == 0) {
				continue;
			}

			var item = new ModelObject(id);

			reader.Skip(0x02); // Unknown 02 - 03 (possibly for future expansion of ID)

			// Parse strings
			if (item.Id >= 0xE000 && item.Id < 0xF000) {
				item.Id -= 0xE000;

				ParseRoeObjective(ref reader, item);
				ParseStrings(ref reader, dataJa, item, Roe);

				model["roe_objectives"].Add(item);
			} else if (item.Id >= 0xF000 && item.Id < 0xF200) {
				item.Id -= 0xF000;

				ParseMonstrosityItem(ref reader, item);
				ParseStrings(ref reader, dataJa, item, Basic);

				model["monstrosity"].Add(item);
			} else if (item.Id >= 0xF200 && item.Id < 0xF600) {
				item.Id -= 0xF200;

				ParseRoeCategory(ref reader, item);
				ParseStrings(ref reader, dataJa, item, Basic);

				model["roe_categories"].Add(item);
			} else if (item.Id >= 0xF600 && item.Id < 0xF614) {
				ParseMapMarkers(ref reader);
			} else {
				model["items"].Add(Segment.Parse(dataEn, dataJa));
			}
		}
	}

	private static void ParseMonstrosityItem(ref SpanReader reader, ModelObject item) {
		var tp_moves = new Dictionary<ushort, sbyte>();
		reader.Skip(0x26); // 04 - 29: Index, padding, name, monster ecosystem
		item["species"] = reader.ReadI16();
		reader.Skip(0x04); // Unknown 2C - 2F
		item["size"] = reader.ReadI16();
		reader.Skip(0x02); // Unknown 32 - 33, always zero
		for (var i = 0x00; i < 0x10; ++i) {
			var move = reader.ReadU16();
			var level = reader.ReadI8();
			if (level != 0 && level != -1 && !tp_moves.ContainsKey(move)) {
				tp_moves.Add(move, level);
			}

			reader.Skip(1); // Unknown byte, possibly padding, or level being a short
		}
		item["tp_moves"] = tp_moves;
	}

	private static void ParseMapMarkers(ref SpanReader reader) {
		for (var i = 0; i < 0x20; ++i) {
			model["map_markers"].Add(new ModelObject(reader.ReadI16()) {
				["type"] = reader.ReadI16(),
				["zone"] = reader.ReadI16(),
				["sub_map"] = reader.ReadU8(),
				["order"] = reader.ReadU8(),
				["x"] = reader.ReadI32() / 1000.0,
				["y"] = reader.ReadI32() / 1000.0,
				["z"] = reader.ReadI32() / 1000.0,
			});
		}
	}

	private static void ParseRoeObjective(ref SpanReader reader, ModelObject item) {
		reader.ReadI32(); // 04 - 07, Date (YYYYMMDD)
		item["repeatable"] = reader.ReadU8() != 0;
		reader.Skip(0x03); // Unknown 09 - 0B
		item["count"] = reader.ReadI32();
		item["sparks"] = reader.ReadI32();
		item["exp"] = reader.ReadI32();
		item["cp"] = reader.ReadI32();
		item["accolades"] = reader.ReadI32();
	}

	private static void ParseRoeCategory(ref SpanReader reader, ModelObject item) {
		var count = reader.ReadI32(); // 04 - 07, Child count

		// 08 - 237, 28 child entries of 0x14 bytes: child ID followed by four requirements
		var children = new List<int>();
		var requirements = new Dictionary<int, Dictionary<string, object>>();
		for (var i = 0; i < count; ++i) {
			var child = reader.ReadI32();
			children.Add(child);

			// Four requirements, high byte is the type, the remaining 24 bits are the value
			requirements[child] = reader.ReadSpan<int>(4).ToArray()
				.Where(requirement => requirement != 0)
				.GroupBy(requirement => requirement >> 24, requirement => requirement & 0xFFFFFF)
				.ToDictionary(values => values.Key switch {
					1 => "objectives",
					4 => "zone",
					6 => "unity_rotation", // 0 - 5 = Shared A - F, 0x100 - 0x103 = leader sets 1 - 4
					7 => "unity_id",
					_ => throw new InvalidDataException("Unknown RoE requirement type."),
				}, values => values.Key == 1 ? (object) values.ToList() : values.Single());
		}

		item["categories"] = children.Where(child => child >= 0xF200).Select(child => child - 0xF200).ToList();
		item["objectives"] = children.Where(child => child < 0xF200).Select(child => child - 0xE000).ToList();
		item["_requirements"] = requirements.Where(pair => pair.Value.Count > 0).ToDictionary();

		reader.Skip((0x1C - count) * 0x14);
	}

	private static void ParseStrings(ref SpanReader readerEn, Span<byte> bytesJa, ModelObject item, StringFields fields) {
		// Advance the japanese reader's position to the same as the english one for string parsing
		var dataJa = bytesJa[readerEn.Position..];
		dataJa.RotateRight(5);
		var readerJa = new SpanReader(dataJa);

		ParseLanguageStrings(ref readerEn, fields.English);
		ParseLanguageStrings(ref readerJa, fields.Japanese);

		void ParseLanguageStrings(ref SpanReader reader, StringField[] languageFields) {
			reader.ReadU32(); // Entry count

			foreach (var field in languageFields) {
				item[field.Key] = DecodeEntry(ref reader, field.Index);
			}
		}
	}

	private static object DecodeEntry(ref SpanReader reader, StringIndex index) {
		var origin = reader.Position;
		reader.Skip(8 * (int) index);
		var dataOffset = reader.ReadI32();
		var dataType = reader.ReadI32();
		reader.Seek(origin + dataOffset - 4);

		try {
			switch (dataType) {
				case 0:
					reader.Skip(0x1C);
					return ShiftJis.Parse(reader.Remaining());
				case 1:
					return reader.ReadI32();
			}
		} finally {
			reader.Seek(origin);
		}

		throw new InvalidDataException("Invalid data type.");
	}
}
