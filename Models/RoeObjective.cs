namespace ResourceExtractor.Models;

public class RoeObjective : Segment {
	public RoeObjective(int id, ref SpanReader reader) : base(id - 0xE000) {
		reader.ReadI32(); // 04 - 07, Date (YYYYMMDD)
		Repeatable = reader.ReadU8() != 0;
		reader.Skip(0x03); // Unknown 09 - 0B
		Count = reader.ReadI32();
		Sparks = reader.ReadI32();
		Exp = reader.ReadI32();
		Cp = reader.ReadI32();
		Accolades = reader.ReadI32();
	}

	protected sealed override void ParseEnglishStrings(ref SpanReader reader) {
		EnglishDescription = (string) DecodeEntry(ref reader, 4);
		EnglishDescription2 = (string) DecodeEntry(ref reader, 5);
	}

	protected sealed override void ParseJapaneseStrings(ref SpanReader reader) {
		JapaneseDescription = (string) DecodeEntry(ref reader, 1);
		JapaneseDescription2 = (string) DecodeEntry(ref reader, 2);
	}

	[FieldInfo]
	public bool Repeatable { get; set; }
	[FieldInfo]
	public int Count { get; set; }
	[FieldInfo]
	public int Sparks { get; set; }
	[FieldInfo]
	public int Exp { get; set; }
	[FieldInfo]
	public int Cp { get; set; }
	[FieldInfo]
	public int Accolades { get; set; }

	[FieldInfo("endesc")]
	public string EnglishDescription { get; set; }
	[FieldInfo("endesc2")]
	public string EnglishDescription2 { get; set; }
	[FieldInfo("jadesc")]
	public string JapaneseDescription { get; set; }
	[FieldInfo("jadesc2")]
	public string JapaneseDescription2 { get; set; }
}
