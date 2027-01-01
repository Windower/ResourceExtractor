namespace ResourceExtractor.Models.Items;

public abstract class RealItem : Item {
	public RealItem(int id, ref SpanReader reader) : base(id) {
		Flags = reader.ReadU16();
		reader.Skip(0x02); // Unknown
		Stack = reader.ReadU16();
		Type = reader.ReadU16();
		Sort = reader.ReadU16(); // AH sorting value, resource ID/Subtype for automaton items
		Targets = reader.ReadU16();
	}

	[FieldInfo]
	public ushort Flags { get; set; }
	[FieldInfo]
	public ushort Stack { get; set; }
	[FieldInfo]
	public ushort Type { get; set; }
	public ushort Sort { get; set; }
	[FieldInfo]
	public ushort Targets { get; set; }
}
