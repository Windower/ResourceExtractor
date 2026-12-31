namespace ResourceExtractor.Models.Items;

public abstract class Item : Segment {
	public Item(int id) : base(id) {
		Category = GetType().Name;
	}

	protected sealed override void ParseEnglishStrings(ref SpanReader reader) {
		Article = (int) DecodeEntry(ref reader, 1);
		EnglishLog = (string) DecodeEntry(ref reader, 2);
		EnglishLogPlural = (string) DecodeEntry(ref reader, 3);
		EnglishDescription = (string) DecodeEntry(ref reader, 4);
	}

	protected sealed override void ParseJapaneseStrings(ref SpanReader reader) {
		JapaneseLog = Japanese;
		JapaneseDescription = (string) DecodeEntry(ref reader, 1);
	}

	[FieldInfo]
	public int? Article { get; set; }
	[FieldInfo]
	public string EnglishLogPlural { get; set; }
	[FieldInfo]
	public string EnglishDescription { get; set; }
	[FieldInfo]
	public string JapaneseDescription { get; set; }

	[FieldInfo]
	public string Category { get; }
}
