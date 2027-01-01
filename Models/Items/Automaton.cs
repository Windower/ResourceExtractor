using System.Linq;

namespace ResourceExtractor.Models.Items;

public class Automaton : RealItem {
	public Automaton(int id, ref SpanReader reader) : base(id, ref reader) {
		Subtype = Sort;
		Slot = reader.ReadU8();
		reader.Skip(0x03); // Unknown 11 - 13, always zero

		var packed = reader.ReadU32();
		Elements = new(Enumerable.Range(0, 8).Select(i => packed >> (i * 4) & 0xF));

		reader.Skip(0x04); // Unknown 18 - 1B, always zero
	}

	[FieldInfo]
	public ushort Subtype { get; set; }
	[FieldInfo]
	public byte Slot { get; set; }
	[FieldInfo]
	public ZeroList<uint> Elements { get; set; }
}
