namespace ResourceExtractor.Models;

public class KeyItem(int id) : Model(id) {
	[FieldInfo]
	public string Category { get; set; }
}
