using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace ResourceExtractor;

public static class ResourceParser {
	private static Dictionary<string, List<ModelObject>> model;

	public static void Initialize(Dictionary<string, List<ModelObject>> model) {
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

	private static readonly StringFields Full = new(
		[.. Basic.English,
			new("art", StringIndex.EnglishArticle),
			new("enl", StringIndex.EnglishLogSingular),
			new("enlp", StringIndex.EnglishLogPlural),
			new("endesc", StringIndex.EnglishDescription),
		],
		[.. Basic.Japanese,
			new("jal", StringIndex.Name),
			new("jadesc", StringIndex.JapaneseDescription),
		]
	);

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

		// Derived data
		action["prefix"] = ((AbilityType) action["type"]).Prefix();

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

		// Derived data
		spell["prefix"] = ((MagicType) spell["type"]).Prefix();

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

			spell["blu_points"] = points;
			spell["physical"] = physical;
		}
	}

	public static void ParseBuffs(Stream stream, Stream streamja) {
		const int length = 0x1800;
		var data = new byte[0x280];
		var dataja = new byte[0x280];
		var count = (int) (stream.Length / length);
		for (var i = 0; i < count; i++) {
			stream.Position = streamja.Position = i * length;

			stream.Read(data, 0, data.Length);
			streamja.Read(dataja, 0, dataja.Length);

			data.Decode();
			dataja.Decode();

			using var reader = new BinaryReader(new MemoryStream(data));
			using var readerja = new BinaryReader(new MemoryStream(dataja));

			var buff = new ModelObject(i);

			reader.ReadInt16(); // ID, not always the same as the index
			buff["can_cancel"] = reader.ReadByte() != 0;
			buff["hide_timer"] = reader.ReadByte() != 0;
			readerja.ReadBytes(0x04);

			ParseStrings(reader, buff, [new("endesc", StringIndex.Name)]);
			ParseStrings(readerja, buff, [new("jadesc", StringIndex.Name)]);

			model["buffs"].Add(buff);
		}
	}

	public static void ParseItems(Span<byte> bytesEn, Span<byte> bytesJa) {
		const int length = 0x1400;
		var count = bytesEn.Length / length;
		for (var i = 0; i < count; i++) {
			var start = i * length;
			var end = start + length;
			var dataEn = bytesEn[start .. end];
			var dataJa = bytesJa[start .. end];

			dataEn.RotateRight(5);
			dataJa.RotateRight(5);

			var readerEn = new SpanReader(dataEn);
			var readerJa = new SpanReader(dataJa);

			// The english and japanese stream contain the same main item data, so only one stream is needed here
			// The only difference is in the string handling, hence readerja is still needed later
			var item = ParseItem(ref readerEn);
			if (item == null) {
				continue;
			}

			// Advance the japanese stream's position to the same as the english one for string parsing
			readerJa.Seek(readerEn.Position);

			// Parse strings
			if (item.Id >= 0xE000 && item.Id < 0xF000) {
				item.Id -= 0xE000;

				ParseStrings(ref readerEn, item, Roe.English);
				ParseStrings(ref readerJa, item, Roe.Japanese);

				model["roe_objectives"].Add(item);
			} else if (item.Id >= 0xF000 && item.Id < 0xF200) {
				item.Id -= 0xF000;

				ParseStrings(ref readerEn, item, Basic.English);
				ParseStrings(ref readerJa, item, Basic.Japanese);

				model["monstrosity"].Add(item);
			} else if (item.Id >= 0xF200 && item.Id < 0xF600) {
				item.Id -= 0xF200;

				ParseStrings(ref readerEn, item, Basic.English);
				ParseStrings(ref readerJa, item, Basic.Japanese);

				model["roe_categories"].Add(item);
			} else {
				ParseStrings(ref readerEn, item, Full.English);
				ParseStrings(ref readerJa, item, Full.Japanese);

				model["items"].Add(item);
			}
		}
	}

	private static ModelObject ParseItem(ref SpanReader reader) {
		var id = reader.ReadU16();
		if (id is 0) {
			return null;
		}

		var item = new ModelObject(id);

		reader.Skip(0x02); // Unknown 02 - 03 (possibly for future expansion of ID)

		if (item.Id >= 0xE000 && item.Id < 0xF000) {
			ParseRoeObjective(ref reader, item);
		} else if (item.Id >= 0xF000 && item.Id < 0xF200) {
			ParseMonstrosityItem(ref reader, item);
		} else if (item.Id >= 0xF200 && item.Id < 0xF600) {
			ParseRoeCategory(ref reader, item);
		} else if (item.Id >= 0xF600 && item.Id < 0xF614) {
			ParseMapMarkers(ref reader);
			return null;
		} else if (item.Id == 0xFFFF) {
			ParseGilItem(ref reader, item);
		} else {
			ParseRealItem(ref reader, item);
		}

		return item;
	}

	private static void ParseRealItem(ref SpanReader reader, ModelObject item) {
		item["flags"] = reader.ReadU16();
		reader.Skip(0x02); // Unknown
		item["stack"] = reader.ReadU16();
		item["type"] = reader.ReadU16();
		item["_sort"] = reader.ReadU16(); // AH sorting value, resource ID/Subtype for automaton items
		item["targets"] = reader.ReadU16();

		if (item.Id < 0x1000) {
			ParseGeneralItem(ref reader, item);
		} else if (item.Id < 0x2000) {
			ParseUsableItem(ref reader, item);
		} else if (item.Id < 0x2200) {
			ParseAutomatonItem(ref reader, item);
		} else if (item.Id < 0x2800) {
			ParseGeneralItem(ref reader, item);
		} else if (item.Id < 0x4000) {
			ParseArmorItem(ref reader, item);
		} else if (item.Id < 0x5A00) {
			ParseWeaponItem(ref reader, item);
		} else if (item.Id < 0x7000) {
			ParseArmorItem(ref reader, item);
		} else if (item.Id < 0x7400) {
			ParseMazeItem(ref reader, item);
		} else if (item.Id < 0x7800) {
			ParseInstinctItem(ref reader, item);
		} else if (item.Id < 0x7C00) {
			ParseGeneralItem(ref reader, item);
		} else {
			throw new NotSupportedException("Unknown item ID range.");
		}
	}

	private static void ParseGilItem(ref SpanReader reader, ModelObject item) {
		reader.Skip(0x10); // Unknown 06 - 13

		item["category"] = "Gil";
	}

	private static void ParseGeneralItem(ref SpanReader reader, ModelObject item) {
		reader.Skip(0x0C); // Unknown 10 - 1B

		item["category"] = "General";
	}

	private static void ParseWeaponItem(ref SpanReader reader, ModelObject item) {
		item["level"] = reader.ReadU16();
		item["slots"] = reader.ReadU16();
		item["races"] = reader.ReadU16();
		reader.Skip(0x02);
		item["jobs"] = reader.ReadU32();

		var superior_level = reader.ReadU8();
		if (superior_level > 0) {
			item["superior_level"] = superior_level;
		}
		reader.Skip(0x03); // Unknown 1D - 1F
		item["damage"] = reader.ReadU16();
		item["delay"] = reader.ReadI16();
		reader.Skip(0x02); // Weapon DPS
		item["skill"] = reader.ReadU8();

		reader.Skip(0x05); // Unknown 27 - 2B, POLUtils claims that 0x27 is jug size, but seems incorrect
		var max_charges = reader.ReadU8();
		if (max_charges > 0) {
			item["max_charges"] = max_charges;
		}
		var cast_time = reader.ReadU8() / 4.0;
		if (cast_time > 0) {
			item["cast_time"] = cast_time;
		}
		var cast_delay = reader.ReadU16();
		if (cast_delay > 0) {
			item["cast_delay"] = cast_delay;
		}
		var recast_delay = reader.ReadU32();
		if (recast_delay > 0) {
			item["recast_delay"] = recast_delay;
		}
		reader.Skip(0x02); // Unknown 34 - 35
		var item_level = reader.ReadU8();
		if (item_level > 0) {
			item["item_level"] = item_level;
		}

		reader.Skip(0x05); // Unknown 37 - 3B

		item["category"] = "Weapon";
	}

	private static void ParseArmorItem(ref SpanReader reader, ModelObject item) {
		item["level"] = reader.ReadU16();
		item["slots"] = reader.ReadU16();
		item["races"] = reader.ReadU16();
		reader.Skip(0x02);
		item["jobs"] = reader.ReadU32();
		var superior_level = reader.ReadU8();
		if (superior_level > 0) {
			item["superior_level"] = superior_level;
		}
		reader.ReadU8(); // Unknown 17

		var shield_size = reader.ReadU16();
		if (shield_size > 0) {
			item["shield_size"] = shield_size;
		}
		var max_charges = reader.ReadU8();
		if (max_charges > 0) {
			item["max_charges"] = max_charges;
		}

		var cast_time = reader.ReadU8() / 4.0;
		if (cast_time > 0) {
			item["cast_time"] = cast_time;
		}
		var cast_delay = reader.ReadU16();
		if (cast_delay > 0) {
			item["cast_delay"] = cast_delay;
		}
		var recast_delay = reader.ReadU32();
		if (recast_delay > 0) {
			item["recast_delay"] = recast_delay;
		}
		reader.Skip(0x02); // Unknown 24 - 25
		var item_level = reader.ReadU8();
		if (item_level > 0) {
			item["item_level"] = item_level;
		}

		reader.Skip(0x05); // Unknown 27 - 2B

		item["category"] = "Armor";
	}

	private static void ParseUsableItem(ref SpanReader reader, ModelObject item) {
		item["cast_time"] = reader.ReadU16() / 4.0;
		reader.Skip(0x0A); // Unknown 12 - 1B, not entirely known 1A-1D or 1C-1F, https://gist["github"]["com"]/z16/b1678ffefc4a6e9d52d6

		item["category"] = "Usable";
	}

	private static void ParseAutomatonItem(ref SpanReader reader, ModelObject item) {
		item["slot"] = reader.ReadU8();
		reader.Skip(0x03); // Unknown 11 - 13, always zero

		var packed = reader.ReadU32();
		item["elements"] = new ZeroList<uint>(Enumerable.Range(0, 8).Select(i => packed >> (i * 4) & 0xF));

		reader.Skip(0x04); // Unknown 18 - 1B, always zero

		item["category"] = "Automaton";
	}

	private static void ParseMazeItem(ref SpanReader reader, ModelObject item) {
		reader.Skip(0x44); // Unknown 0E - 53

		item["category"] = "Maze";
	}

	private static void ParseInstinctItem(ref SpanReader reader, ModelObject item) {
		reader.Skip(0x0C); // Unknown 10 - 1B, constant
		item["cost"] = reader.ReadI8(); // 1C, -1 = not implemented
		reader.Skip(0x0F); // Unknown 1D - 2B, always zero

		item["category"] = "Instinct";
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

			reader.ReadU8(); // Unknown byte, possibly padding, or level being a short
		}
		item["tp_moves"] = tp_moves;
	}

	private static void ParseMapMarkers(ref SpanReader reader) {
		for (var i = 0; i < 0x20; ++i) {
			model["map_markers"].Add(new(reader.ReadI16()) {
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
		for (var i = 0; i < count; ++i) {
			children.Add(reader.ReadI32());
			reader.Skip(0x10); // Four requirements, high byte is the type (1 = roe objective, 4 = zone visited, 6 = unknown, Unity only (0 - 5 for Shared A - F, 0x100 - 0x103 for leader objectives), 7 = unity leader), the remaining 24 bits are the value
		}

		item["categories"] = children.Where(child => child >= 0xF200).Select(child => child - 0xF200).ToList();
		item["objectives"] = children.Where(child => child < 0xF200).Select(child => child - 0xE000).ToList();

		reader.Skip((0x1C - count) * 0x14);
	}

	private static void ParseStrings(ref SpanReader reader, ModelObject item, StringField[] fields) {
		reader.ReadU32(); // Entry count

		foreach (var field in fields) {
			item[field.Key] = DecodeEntry(ref reader, field.Index);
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
