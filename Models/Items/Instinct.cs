namespace ResourceExtractor.Models.Items;

public class Instinct : RealItem {
	public Instinct(int id, ref SpanReader reader) : base(id, ref reader) {
		reader.Skip(0x0C); // Unknown 10 - 1B, constant
		Cost = reader.ReadI8(); // 1C, -1 = not implemented
		reader.Skip(0x0F); // Unknown 1D - 2B, always zero
	}

	[FieldInfo]
	public sbyte Cost { get; set; }
}
