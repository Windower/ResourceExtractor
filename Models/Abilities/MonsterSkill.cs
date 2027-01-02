using System;

namespace ResourceExtractor.Models.Abilities;

public class MonsterSkill(int id) : Ability(id) {
	public const int Limit = Int32.MaxValue;
	public const int Offset = 0x0600;

	[FieldInfo]
	public sealed override short TpCost { get; set; }
	[FieldInfo]
	public sealed override sbyte MonsterLevel { get; set; }
	[FieldInfo]
	public sealed override string Prefix { get; set; }

	public static MonsterSkill GetBase(int id) =>
		new(id);
}
