namespace ResourceExtractor.Models.Items;

public class Usable : RealItem {
	public Usable(int id, ref SpanReader reader) : base(id, ref reader) {
		CastTime = reader.ReadU16() / 4.0;
		reader.Skip(0x0A); // Unknown 12 - 1B, not entirely known 1A-1D or 1C-1F, https://gist.github.com/z16/b1678ffefc4a6e9d52d6
	}

	[FieldInfo]
	public double CastTime { get; set; }
}
