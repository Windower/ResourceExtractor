namespace ResourceExtractor.Models.Items;

public class Armor : RealItem {
	public Armor(int id, ref SpanReader reader) : base(id, ref reader) {
		Level = reader.ReadU16();
		Slots = reader.ReadU16();
		Races = reader.ReadU16();
		reader.Skip(0x02);
		Jobs = reader.ReadU32();
		SuperiorLevel = reader.ReadU8().IfPositive();

		reader.ReadU8(); // Unknown 17
		ShieldSize = reader.ReadU16().IfPositive();

		MaxCharges = reader.ReadU8().IfPositive();
		CastTime = (reader.ReadU8() / 4.0).IfPositive();
		CastDelay = reader.ReadU16().IfPositive();
		RecastDelay = reader.ReadU32().IfPositive();
		reader.Skip(0x02); // Unknown 24 - 25
		ItemLevel = reader.ReadU8().IfPositive();

		reader.Skip(0x05); // Unknown 27 - 2B
	}

	[FieldInfo]
	public ushort Level { get; set; }
	[FieldInfo]
	public ushort Slots { get; set; }
	[FieldInfo]
	public ushort Races { get; set; }
	[FieldInfo]
	public uint Jobs { get; set; }
	[FieldInfo]
	public byte? SuperiorLevel { get; set; }
	[FieldInfo]
	public ushort? ShieldSize { get; set; }
	[FieldInfo]
	public byte? MaxCharges { get; set; }
	[FieldInfo]
	public double? CastTime { get; set; }
	[FieldInfo]
	public ushort? CastDelay { get; set; }
	[FieldInfo]
	public uint? RecastDelay { get; set; }
	[FieldInfo]
	public byte? ItemLevel { get; set; }
}
