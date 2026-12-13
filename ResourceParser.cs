using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;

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

	public static void ParseMainStream(Stream stream) {
		var header = stream.Read<Header>();
		var block = stream.Position;

		if (header.Type != BlockType.ContainerBegin) {
			throw new InvalidDataException();
		}

		stream.Position = block + header.Size;

		while (header.Type != BlockType.ContainerEnd) {
			header = stream.Read<Header>();
			block = stream.Position;

			LoadStreamItem(stream, header);
			stream.Position = block + header.Size;
		}
	}

	private static void LoadStreamItem(Stream stream, Header header) {
		switch (header.Type) {
			case BlockType.ContainerEnd:
				break;
			case BlockType.ContainerBegin:
				stream.Position -= Marshal.SizeOf<Header>();
				ParseMainStream(stream);
				break;
			case BlockType.SpellData:
				ParseSpells(stream, header.Size);
				break;
			case BlockType.AbilityData:
				ParseAbilities(stream, header.Size);
				break;
			default:
				Trace.WriteLine(FormattableString.Invariant($"Unknown type [{(int) header.Type:X2}] for ID {header.Id}"));
				break;
		}
	}

	private static ModelObject ParseAbility(BinaryReader reader) {
		var action = new ModelObject(reader.ReadInt16()) {
			["type"] = (AbilityType) reader.ReadByte(),
			["element"] = reader.ReadByte() & 0x07,
			["icon_id"] = reader.ReadInt16(),
			["mp_cost"] = reader.ReadInt16(),
			["recast_id"] = reader.ReadInt16(),
			["targets"] = reader.ReadInt16(),
			["tp_cost"] = reader.ReadInt16(),
			["_unknown0"] = reader.ReadBytes(0x01), // 0x12 for Ready, 0x16 for Ward, 0x17 for Effusion, 0x00 for every other valid ability
			["monster_level"] = reader.ReadSByte(),
			["range"] = reader.ReadSByte() % 0xF
		};

		// Derived data
		action["prefix"] = ((AbilityType) action["type"]).Prefix();

		if ((short) action["tp_cost"] == -1) {
			action["tp_cost"] = 0;
		}

		return action;
	}

	private static void ParseAbilities(Stream stream, int length) {
		var recasts = new Dictionary<int, ModelObject>();

		var data = new byte[0x30];
		for (var i = 0; i < length / data.Length; ++i) {
			stream.Read(data, 0, data.Length);
			var b2 = data[2];
			var b11 = data[11];
			var b12 = data[12];

			data.Decode();

			data[2] = b2;
			data[11] = b11;
			data[12] = b12;

			using var mstream = new MemoryStream(data);
			using var reader = new BinaryReader(mstream, Encoding.ASCII, true);
			var action = ParseAbility(reader);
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

	private static void ParseSpells(Stream stream, int length) {
		var data = new byte[0x64];
		for (var i = 0; i < length / data.Length; ++i) {
			stream.Read(data, 0, data.Length);
			var b2 = data[2];
			var b11 = data[11];
			var b12 = data[12];

			data.Decode();

			data[2] = b2;
			data[11] = b11;
			data[12] = b12;

			using var mstream = new MemoryStream(data);
			using var reader = new BinaryReader(mstream, Encoding.ASCII, true);
			var spell = ParseSpell(reader);
			if (spell == null) {
				continue;
			}

			model["spells"].Add(spell);
		}
	}

	private static ModelObject ParseSpell(BinaryReader reader) {
		var id = reader.ReadInt16();
		if (id == 0) {
			return null;
		}

		var spell = new ModelObject(id) {
			["type"] = (MagicType) reader.ReadInt16(),
			["element"] = reader.ReadByte(),
			["_padding0"] = reader.ReadBytes(0x01),
			["targets"] = reader.ReadUInt16(),
			["skill"] = reader.ReadInt16(),
			["mp_cost"] = reader.ReadInt16(),
			["cast_time"] = reader.ReadByte() / 4.0
		};

		var recast = reader.ReadByte();
		spell["recast"] = recast < 0xB0 || recast % 0x10 != 0
			? recast / 4.0
			: 300 - (recast / 0x10 - 0xB) * 60;
		var levels = new Dictionary<int, int>();
		for (var job = 0; job < 0x18; ++job) {
			var level = reader.ReadInt16();
			if (level != -1) {
				levels[job] = level;
			}
		}

		// Currently the last job slot occasionally mirrors the lowest level that any job learns the spell.
		// May be NPC-related information. This may be removed at some point, if they expand on jobs more
		levels.Remove(0x17);
		spell["levels"] = levels;

		// SE changed spell recast times in memory to be indexed by spell ID, not recast ID
		spell["_oldrecast"] = reader.ReadInt16(); // old spell["recast_id"]
		spell["recast_id"] = spell.Id;

		spell["icon_id_nq"] = reader.ReadInt16();
		spell["icon_id"] = reader.ReadInt16();
		spell["requirements"] = reader.ReadByte();
		var range = reader.ReadByte();
		spell["range"] = range == 15 ? 0 : range;

		// AoE information?
		spell["_aoe_range"] = reader.ReadByte(); // spell["aoe_range"] : 11 for uncastable AOE enfeebling. 15 for self target spells
		spell["_target_shape"] = reader.ReadByte(); // spell["target_shape"] : Target type. 1 for centered on target. 2 for conal. 3 for 
		spell["_cursor_behavior"] = reader.ReadByte(); // spell["cursor_behavior"] : 1 for self-target non-AoE, 2 for self-target AoE, 5 for self-target AoE that needs an enemy in range, 6 for Geomancy, 8 for Enemy, etc.
		reader.ReadBytes(0x03);

		// Unknown bytes
		spell["_unknown12"] = reader.ReadByte(); // The first and eighth bits are used. 0, 1, 128, and 129 are observed. They're systematic but I can't see what the covariate is.
		spell["_unknown13"] = reader.ReadByte(); // 

		// Another requirements field?
		spell["_unknown14"] = reader.ReadByte(); // 128 if the spell can be stacked with Accession. Seems redundant with the "requirements" field. Takes no other values.
		spell["_unknown15"] = reader.ReadByte(); // 1 for Manifestation, 2 for Enlightenment, 4 for Embrava, 8 for Meteor, 16 for Geo-spells, 32 for -ra spells, 64 for spells that take all MP (Full Cure and Death)

		//Unknown section
		//reader.ReadBytes(0x0A);
		spell["_unknown16"] = reader.ReadByte();
		spell["_unknown17"] = reader.ReadByte();
		spell["_unknown18"] = reader.ReadByte();
		spell["_unknown19"] = reader.ReadByte();
		spell["_unknown20"] = reader.ReadByte();
		spell["_unknown21"] = reader.ReadByte();
		spell["_unknown22"] = reader.ReadByte();
		spell["_unknown23"] = reader.ReadByte();
		spell["_unknown24"] = reader.ReadByte();
		spell["_unknown25"] = reader.ReadByte();
		spell["_unknown26"] = reader.ReadUInt16(); // Always 0x0000
		Debug.Assert((ushort)spell["_unknown26"] == 0);

		// These next 3 bytes indicate whether a spell is accessible through Gifts for specific jobs.
		reader.ReadByte(); // spells["gift_spell_flags"] : 0x08 WHM, 0x10 BLM, 0x20 RDM, 0x80 PLD
		reader.ReadByte(); // spells["gift_spell_flags"] : 0x01 DRK, 0x04 BRD, 0x20 NIN
		reader.ReadByte(); // spells["gift_spell_flags"] : 0x10 SCH, 0x20 GEO, 0x40 RUN

		var trail = reader.ReadBytes(0x4); // 0x00000000
		foreach (var b in trail) {
			Debug.Assert(b == 0);
		}
		Debug.Assert(reader.ReadSByte() == -1); // 0xFF, last byte

		// Derived data
		spell["prefix"] = ((MagicType) spell["type"]).Prefix();

		return spell;
	}

	public static void ParseBlueMagic(Stream stream) {
		var spells = model["spells"].Where(spell => spell.Id is >= 0x200 and < 0x300).ToDictionary(spell => spell.Id);
		using var reader = new BinaryReader(stream);
		while (reader.BaseStream.Position != reader.BaseStream.Length) {
			var id = 0x200 + reader.ReadByte();
			var points = reader.ReadSByte(); // -1 = no spell, 0 = Unbridled Learning
			reader.ReadByte(); // ID dupe
			reader.ReadByte(); // Monster type
			reader.ReadSByte(); // Level
			var physical = reader.ReadByte() == 1;

			if (points == -1 || !spells.TryGetValue(id, out var spell)) {
				continue;
			}

			spell["blu_points"] = points;
			spell["physical"] = physical;
		}
	}

	public static void ParseItems(Stream stream, Stream streamja) {
		const int length = 0x1400;
		var data = new byte[length];
		var dataja = new byte[length];
		var count = (int) (stream.Length / length);
		for (var i = 0; i < count; i++) {
			stream.Position = streamja.Position = i * length;

			stream.Read(data, 0, data.Length);
			streamja.Read(dataja, 0, dataja.Length);

			data.RotateRight(5);
			dataja.RotateRight(5);

			using var stringstream = new MemoryStream(data);
			using var stringstreamja = new MemoryStream(dataja);
			using var reader = new BinaryReader(stringstream, Encoding.ASCII, true);
			using var readerja = new BinaryReader(stringstreamja, Encoding.ASCII, true);
			// The english and japanese stream contain the same main item data, so only one stream is needed here
			// The only difference is in the string handling, hence readerja is still needed later
			var item = ParseItem(reader);
			if (item == null) {
				continue;
			}

			// Advance the japanese stream's position to the same as the english one for string parsing
			stringstreamja.Position = stringstream.Position;

			// Parse strings
			if (item.Id >= 0xE000 && item.Id < 0xF000) {
				item.Id -= 0xE000;

				ParseStrings(reader, item, Roe.English);
				ParseStrings(readerja, item, Roe.Japanese);

				model["roe_objectives"].Add(item);
			} else if (item.Id >= 0xF000 && item.Id < 0xF200) {
				item.Id -= 0xF000;

				ParseStrings(reader, item, Basic.English);
				ParseStrings(readerja, item, Basic.Japanese);

				model["monstrosity"].Add(item);
			} else if (item.Id >= 0xF200 && item.Id < 0xF600) {
				item.Id -= 0xF200;

				ParseStrings(reader, item, Basic.English);
				ParseStrings(readerja, item, Basic.Japanese);

				model["roe_categories"].Add(item);
			} else {
				ParseStrings(reader, item, Full.English);
				ParseStrings(readerja, item, Full.Japanese);

				model["items"].Add(item);
			}
		}
	}

	private static ModelObject ParseItem(BinaryReader reader) {
		var id = reader.ReadUInt16();
		if (id is 0) {
			return null;
		}

		var item = new ModelObject(id);

		reader.ReadBytes(0x02); // Unknown 02 - 03 (possibly for future expansion of ID)

		if (item.Id >= 0xE000 && item.Id < 0xF000) {
			ParseRoeObjective(reader, item);
		} else if (item.Id >= 0xF000 && item.Id < 0xF200) {
			ParseMonstrosityItem(reader, item);
		} else if (item.Id >= 0xF200 && item.Id < 0xF600) {
			ParseRoeCategory(reader, item);
		} else if (item.Id == 0xFFFF) {
			ParseGilItem(reader, item);
		} else {
			ParseRealItem(reader, item);
		}

		return item;
	}

	private static void ParseRealItem(BinaryReader reader, ModelObject item) {
		item["flags"] = reader.ReadUInt16();
		reader.ReadBytes(0x02); // Unknown
		item["stack"] = reader.ReadUInt16();
		item["type"] = reader.ReadUInt16();
		item["_sort"] = reader.ReadUInt16(); // AH sorting value, resource ID/Subtype for automaton items
		item["targets"] = reader.ReadUInt16();

		if (item.Id < 0x1000) {
			ParseGeneralItem(reader, item);
		} else if (item.Id < 0x2000) {
			ParseUsableItem(reader, item);
		} else if (item.Id < 0x2200) {
			ParseAutomatonItem(reader, item);
		} else if (item.Id < 0x2800) {
			ParseGeneralItem(reader, item);
		} else if (item.Id < 0x4000) {
			ParseArmorItem(reader, item);
		} else if (item.Id < 0x5A00) {
			ParseWeaponItem(reader, item);
		} else if (item.Id < 0x7000) {
			ParseArmorItem(reader, item);
		} else if (item.Id < 0x7400) {
			ParseMazeItem(reader, item);
		} else if (item.Id < 0x7800) {
			ParseInstinctItem(reader, item);
		} else if (item.Id < 0x7C00) {
			ParseGeneralItem(reader, item);
		} else {
			throw new NotSupportedException("Unknown item ID range.");
		}
	}

	private static void ParseGilItem(BinaryReader reader, ModelObject item) {
		reader.ReadBytes(0x10); // Unknown 06 - 13

		item["category"] = "Gil";
	}

	private static void ParseGeneralItem(BinaryReader reader, ModelObject item) {
		reader.ReadBytes(0x0C); // Unknown 10 - 1B

		item["category"] = "General";
	}

	private static void ParseWeaponItem(BinaryReader reader, ModelObject item) {
		item["level"] = reader.ReadUInt16();
		item["slots"] = reader.ReadUInt16();
		item["races"] = reader.ReadUInt16();
		reader.ReadBytes(0x02);
		item["jobs"] = reader.ReadUInt32();

		var superior_level = reader.ReadByte();
		if (superior_level > 0) {
			item["superior_level"] = superior_level;
		}
		reader.ReadBytes(0x03); // Unknown 1D - 1F
		item["damage"] = reader.ReadUInt16();
		item["delay"] = reader.ReadInt16();
		reader.ReadBytes(0x02); // Weapon DPS
		item["skill"] = reader.ReadByte();

		reader.ReadBytes(0x05); // Unknown 27 - 2B, POLUtils claims that 0x27 is jug size, but seems incorrect
		var max_charges = reader.ReadByte();
		if (max_charges > 0) {
			item["max_charges"] = max_charges;
		}
		var cast_time = reader.ReadByte() / 4.0;
		if (cast_time > 0) {
			item["cast_time"] = cast_time;
		}
		var cast_delay = reader.ReadUInt16();
		if (cast_delay > 0) {
			item["cast_delay"] = cast_delay;
		}
		var recast_delay = reader.ReadUInt32();
		if (recast_delay > 0) {
			item["recast_delay"] = recast_delay;
		}
		reader.ReadBytes(0x02); // Unknown 34 - 35
		var item_level = reader.ReadByte();
		if (item_level > 0) {
			item["item_level"] = item_level;
		}

		reader.ReadBytes(0x05); // Unknown 37 - 3B

		item["category"] = "Weapon";
	}

	private static void ParseArmorItem(BinaryReader reader, ModelObject item) {
		item["level"] = reader.ReadUInt16();
		item["slots"] = reader.ReadUInt16();
		item["races"] = reader.ReadUInt16();
		reader.ReadBytes(0x02);
		item["jobs"] = reader.ReadUInt32();
		var superior_level = reader.ReadByte();
		if (superior_level > 0) {
			item["superior_level"] = superior_level;
		}
		reader.ReadByte(); // Unknown 17

		var shield_size = reader.ReadUInt16();
		if (shield_size > 0) {
			item["shield_size"] = shield_size;
		}
		var max_charges = reader.ReadByte();
		if (max_charges > 0) {
			item["max_charges"] = max_charges;
		}

		var cast_time = reader.ReadByte() / 4.0;
		if (cast_time > 0) {
			item["cast_time"] = cast_time;
		}
		var cast_delay = reader.ReadUInt16();
		if (cast_delay > 0) {
			item["cast_delay"] = cast_delay;
		}
		var recast_delay = reader.ReadUInt32();
		if (recast_delay > 0) {
			item["recast_delay"] = recast_delay;
		}
		reader.ReadBytes(0x02); // Unknown 24 - 25
		var item_level = reader.ReadByte();
		if (item_level > 0) {
			item["item_level"] = item_level;
		}

		reader.ReadBytes(0x05); // Unknown 27 - 2B

		item["category"] = "Armor";
	}

	private static void ParseUsableItem(BinaryReader reader, ModelObject item) {
		item["cast_time"] = reader.ReadUInt16() / 4.0;
		reader.ReadBytes(0x0A); // Unknown 12 - 1B, not entirely known 1A-1D or 1C-1F, https://gist["github"]["com"]/z16/b1678ffefc4a6e9d52d6

		item["category"] = "Usable";
	}

	private static void ParseAutomatonItem(BinaryReader reader, ModelObject item) {
		item["slot"] = reader.ReadByte();
		reader.ReadBytes(0x03); // Unknown 11 - 13, always zero

		var packed = reader.ReadUInt32();
		item["elements"] = new ZeroList<uint>(Enumerable.Range(0, 8).Select(i => packed >> (i * 4) & 0xF));

		reader.ReadBytes(0x04); // Unknown 18 - 1B, always zero

		item["category"] = "Automaton";
	}

	private static void ParseMazeItem(BinaryReader reader, ModelObject item) {
		reader.ReadBytes(0x44); // Unknown 0E - 53

		item["category"] = "Maze";
	}

	private static void ParseInstinctItem(BinaryReader reader, ModelObject item) {
		reader.ReadBytes(0x0C); // Unknown 10 - 1B, constant
		item["cost"] = reader.ReadSByte(); // 1C, -1 = not implemented
		reader.ReadBytes(0x0F); // Unknown 1D - 2B, always zero

		item["category"] = "Instinct";
	}

	private static void ParseMonstrosityItem(BinaryReader reader, ModelObject item) {
		var tp_moves = new Dictionary<ushort, sbyte>();
		reader.ReadBytes(0x26); // 04 - 29: Index, padding, name, monster ecosystem
		item["species"] = reader.ReadInt16();
		reader.ReadBytes(0x04); // Unknown 2C - 2F
		item["size"] = reader.ReadInt16();
		reader.ReadBytes(0x02); // Unknown 32 - 33, always zero
		for (var i = 0x00; i < 0x10; ++i) {
			var move = reader.ReadUInt16();
			var level = reader.ReadSByte();
			if (level != 0 && level != -1 && !tp_moves.ContainsKey(move)) {
				tp_moves.Add(move, level);
			}

			reader.ReadByte(); // Unknown byte, possibly padding, or level being a short
		}
		item["tp_moves"] = tp_moves;
	}

	public static void ParseMapPositions(Stream stream) {
		const int length = 0x1400;
		const int entryLength = 0x14;
		var data = new byte[length];
		var count = (int) (stream.Length / length);
		for (var i = 0; i < count; i++) {
			stream.Position = i * length;
			stream.Read(data, 0, data.Length);

			data.RotateRight(5);

			using var mstream = new MemoryStream(data);
			using var reader = new BinaryReader(mstream, Encoding.ASCII, true);
			reader.ReadBytes(0x04); // Unknown 00 - 03, 00 is the block index, 01 is always 0xF6

			for (var j = 0; j < (length - 0x04) / entryLength; ++j) {
				var position = ParseMapPosition(reader);
				if (position == null) {
					continue;
				}

				model["map_positions"].Add(position);
			}
		}
	}

	private static ModelObject ParseMapPosition(BinaryReader reader) {
		var id = reader.ReadInt16();
		var type = reader.ReadInt16(); // Map icon type, e.g. 0 = Home Point, 2 = Survival Guide, 3 = Waypoint
		var zone = reader.ReadInt16();
		var mapId = reader.ReadByte(); // Which of the zone's maps the icon is shown on
		var index = reader.ReadByte(); // Number within its type, e.g. the Home Point or Waypoint number
		var x = reader.ReadInt32();
		var y = reader.ReadInt32();
		var z = reader.ReadInt32();

		// Unused slots are zeroed out apart from their ID
		if (zone == 0 && x == 0 && y == 0 && z == 0) {
			return null;
		}

		var position = new ModelObject(id) {
			["type"] = type,
			["zone"] = zone,
			["map_id"] = mapId,
			["index"] = index,
			// Coordinates are stored in thousandths of a yalm
			["x"] = x / 1000.0,
			["y"] = y / 1000.0,
			["z"] = z / 1000.0,
		};

		return position;
	}

	private static void ParseRoeObjective(BinaryReader reader, ModelObject item) {
		reader.ReadInt32(); // 04 - 07, Date (YYYYMMDD)
		item["repeatable"] = reader.ReadByte() != 0;
		reader.ReadBytes(0x03); // Unknown 09 - 0B
		item["count"] = reader.ReadInt32();
		item["sparks"] = reader.ReadInt32();
		item["exp"] = reader.ReadInt32();
		item["cp"] = reader.ReadInt32();
		item["accolades"] = reader.ReadInt32();
	}

	private static void ParseRoeCategory(BinaryReader reader, ModelObject item) {
		var count = reader.ReadInt32(); // 04 - 07, Child count

		// 08 - 237, 28 child entries of 0x14 bytes: child ID followed by four requirements
		var children = new List<int>();
		for (var i = 0; i < count; ++i) {
			children.Add(reader.ReadInt32());
			reader.ReadBytes(0x10); // Four requirements, high byte is the type (1 = roe objective, 4 = zone visited, 6 = unknown, Unity only (0 - 5 for Shared A - F, 0x100 - 0x103 for leader objectives), 7 = unity leader), the remaining 24 bits are the value
		}

		item["categories"] = children.Where(child => child >= 0xF200).Select(child => child - 0xF200).ToList();
		item["objectives"] = children.Where(child => child < 0xF200).Select(child => child - 0xE000).ToList();

		reader.ReadBytes((0x1C - count) * 0x14);
	}

	private static void ParseStrings(BinaryReader reader, ModelObject item, StringField[] fields) {
		reader.ReadUInt32(); // Entry count

		foreach (var field in fields) {
			item[field.Key] = DecodeEntry(reader, field.Index);
		}
	}

	private static object DecodeEntry(BinaryReader reader, StringIndex index) {
		var stream = reader.BaseStream;
		var origin = stream.Position;
		reader.ReadBytes(8 * (int) index);
		var dataoffset = reader.ReadInt32();
		var datatype = reader.ReadInt32();
		stream.Position = origin;

		reader.ReadBytes(dataoffset - 4);

		switch (datatype) {
			case 0:
				reader.ReadBytes(0x1C);
				var dataorigin = stream.Position;

				while (stream.Position != stream.Length && reader.ReadByte() != 0) {
				}

				var length = (int) (stream.Position - dataorigin) - 1;
				stream.Position = dataorigin;

				var bytes = reader.ReadBytes(length);
				stream.Position = origin;
				return ShiftJISFF11Encoding.Parse(bytes);

			case 1:
				var value = reader.ReadInt32();
				stream.Position = origin;
				return value;
		}

		return null;
	}
}
