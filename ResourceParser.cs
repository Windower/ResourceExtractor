using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using ResourceExtractor.Models;

namespace ResourceExtractor;

public static class ResourceParser {
	private static Dictionary<string, List<Model>> model;

	public static void Initialize(Dictionary<string, List<Model>> model) {
		ResourceParser.model = model;
	}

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

	public static void ParseActionStream(Span<byte> bytes) {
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
				ParseActionStream(reader.Remaining());
				break;
			case BlockType.SpellData:
				model["spells"] = Spell.Parse(reader.Remaining()[.. header.Size]);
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

	public static void ParseBlueMagic(Span<byte> bytes) {
		var spells = model["spells"].OfType<Spell>().Where(spell => spell.Id is >= 0x200 and < 0x300).ToDictionary(spell => spell.Id);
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

			spell.BluPoints = points;
			spell.Physical = physical;
		}
	}

	public static List<Model> ParseSegments(params (string En, string Ja)[] paths) {
		const int length = 0x1400;
		var list = new List<Model>(length * paths.Length);
		foreach (var (en, ja) in paths) {
			var bytesEn = File.ReadAllBytes(Program.GetPath(en));
			var bytesJa = File.ReadAllBytes(Program.GetPath(ja));
			bytesEn.RotateRight(5);
			bytesJa.RotateRight(5);

			for (var offset = 0; offset < bytesEn.Length; offset += length) {
				var dataEn = bytesEn.AsSpan().Slice(offset, length);

				var reader = new SpanReader(dataEn);
				var id = reader.ReadU16();
				if (id == 0) {
					continue;
				}

				var dataJa = bytesJa.AsSpan().Slice(offset, length);
				list.Add(Segment.Parse(dataEn, dataJa));
			}
		}
		return list;
	}

	public static void ParseMapMarkers(Span<byte> bytes) {
		const int length = 0x1400;
		bytes.RotateRight(5);
		for (var offset = 0; offset < bytes.Length; offset += length) {
			var data = bytes.Slice(offset + 4, length - 4);

			var reader = new SpanReader(data);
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
	}
}
