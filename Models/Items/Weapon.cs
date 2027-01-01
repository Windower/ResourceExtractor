namespace ResourceExtractor.Models.Items;

public class Weapon : RealItem {
	public Weapon(int id, ref SpanReader reader) : base(id, ref reader) {
		Level = reader.ReadU16();
		Slots = reader.ReadU16();
		Races = reader.ReadU16();
		reader.Skip(0x02);
		Jobs = reader.ReadU32();
		SuperiorLevel = reader.ReadU8().IfPositive();

		reader.Skip(0x03); // Unknown 1D - 1F
		Damage = reader.ReadU16();
		Delay = reader.ReadI16();
		reader.Skip(0x02); // Weapon DPS
		Skill = reader.ReadU8();
		reader.Skip(0x05); // Unknown 27 - 2B, POLUtils claims that 0x27 is jug size, but seems incorrect

		MaxCharges = reader.ReadU8().IfPositive();
		CastTime = (reader.ReadU8() / 4.0).IfPositive();
		CastDelay = reader.ReadU16().IfPositive();
		RecastDelay = reader.ReadU32().IfPositive();
		reader.Skip(0x02); // Unknown 34 - 35
		ItemLevel = reader.ReadU8().IfPositive();

		reader.Skip(0x05); // Unknown 37 - 3B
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
	public ushort Damage { get; set; }
	[FieldInfo]
	public short Delay { get; set; }
	[FieldInfo]
	public byte Skill { get; set; }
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

	[FieldInfo]
	public string RangeType { get; set; }
	[FieldInfo]
	public string AmmoType { get; set; }
}
