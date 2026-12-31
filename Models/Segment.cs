using System;
using System.IO;
using ResourceExtractor.Models.Items;

namespace ResourceExtractor.Models;

public abstract class Segment(int id) : ModelObject(id) {
	public static Segment Parse(Span<byte> bytesEn, Span<byte> bytesJa) {
		var reader = new SpanReader(bytesEn);
		var id = reader.ReadU16();

		reader.Skip(0x02); // Unknown 02 - 03 (possibly for future expansion of ID)

		var model = Disambiguate(id, ref reader);
		ParseStrings(ref reader, bytesJa, model);
		return model;

		static Segment Disambiguate(int id, ref SpanReader reader) {
			return id switch {
				< 0x1000 => new General(id, ref reader),
				< 0x2000 => new Usable(id, ref reader),
				< 0x2200 => new Automaton(id, ref reader),
				< 0x2800 => new General(id, ref reader),
				< 0x4000 => new Armor(id, ref reader),
				< 0x5A00 => new Weapon(id, ref reader),
				< 0x7000 => new Armor(id, ref reader),
				< 0x7400 => new Maze(id, ref reader),
				< 0x7800 => new Instinct(id, ref reader),
				< 0x7C00 => new General(id, ref reader),
				< 0xF000 => new RoeObjective(id, ref reader),
				< 0xF200 => new Monstrosity(id, ref reader),
				< 0xF600 => new RoeCategory(id, ref reader),
				0xFFFF => new Gil(id, ref reader),
				_ => throw new NotSupportedException("Unknown item ID range."),
			};
		}
	}

	private static void ParseStrings(ref SpanReader readerEn, Span<byte> bytesJa, Segment segment) {
		// Advance the japanese reader's position to the same as the english one for string parsing
		var dataJa = bytesJa[readerEn.Position..];
		dataJa.RotateRight(5);
		var readerJa = new SpanReader(dataJa);

		readerEn.ReadU32(); // Entry count
		readerJa.ReadU32(); // Entry count

		segment.English = (string) DecodeEntry(ref readerEn, 0);
		segment.Japanese = (string) DecodeEntry(ref readerJa, 0);

		segment.ParseEnglishStrings(ref readerEn);
		segment.ParseJapaneseStrings(ref readerJa);
	}

	protected static object DecodeEntry(ref SpanReader reader, int index) {
		var origin = reader.Position;
		reader.Skip(8 * index);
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

	protected virtual void ParseEnglishStrings(ref SpanReader reader) {
	}
	protected virtual void ParseJapaneseStrings(ref SpanReader reader) {
	}
}
