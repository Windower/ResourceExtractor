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
				(model["weapon_skills"], model["job_abilities"], model["job_traits"], model["monster_skills"]) = Ability.Parse(reader.Remaining()[.. header.Size]);
				break;
		}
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
