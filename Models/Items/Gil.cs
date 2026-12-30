namespace ResourceExtractor.Models.Items;

public class Gil : Item {
	public Gil(int id, ref SpanReader reader) : base(id) {
		reader.Skip(0x10); // Unknown 06 - 13
	}
}
