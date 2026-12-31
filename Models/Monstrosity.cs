using System.Collections.Generic;

namespace ResourceExtractor.Models;

public class Monstrosity : Segment {
	public Monstrosity(int id, ref SpanReader reader) : base(id - 0xF000) {
		var tp_moves = new Dictionary<ushort, sbyte>();
		reader.Skip(0x26); // 04 - 29: Index, padding, name, monster ecosystem
		Species = reader.ReadI16();
		reader.Skip(0x04); // Unknown 2C - 2F
		Size = reader.ReadI16();
		reader.Skip(0x02); // Unknown 32 - 33, always zero
		for (var i = 0x00; i < 0x10; ++i) {
			var move = reader.ReadU16();
			var level = reader.ReadI8();
			if (level != 0 && level != -1 && !tp_moves.ContainsKey(move)) {
				tp_moves.Add(move, level);
			}

			reader.Skip(1); // Unknown byte, possibly padding, or level being a short
		}
		TpMoves = tp_moves;
	}

	[FieldInfo]
	public short Species { get; set; }
	[FieldInfo]
	public short Size { get; set; }
	[FieldInfo]
	public Dictionary<ushort, sbyte> TpMoves { get; set; }
}
