namespace ResourceExtractor.Models.Items;

public class General : RealItem {
	public General(int id, ref SpanReader reader) : base(id, ref reader) {
		reader.Skip(0x0C); // Unknown 10 - 1B
	}
}
