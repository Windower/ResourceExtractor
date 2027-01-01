namespace ResourceExtractor.Models.Items;

public class Maze : RealItem {
	public Maze(int id, ref SpanReader reader) : base(id, ref reader) {
		reader.Skip(0x44); // Unknown 0E - 53
	}
}
