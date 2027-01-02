using System;
using System.Collections.Generic;
using System.IO;
using ResourceExtractor.Models.Abilities;

namespace ResourceExtractor.Models;

public abstract class Ability(int id) : Model(id) {
	public static (List<Model>, List<Model>, List<Model>, List<Model>) Parse(Span<byte> bytes) {
		const int length = 0x30;
		var en = new DMsgTable("ROM/181/72.DAT");
		var ja = new DMsgTable("ROM/181/68.DAT");
		var weaponSkills = new List<Model>(WeaponSkill.Limit);
		var jobAbilities = new List<Model>(JobAbility.Limit);
		var jobTraits = new List<Model>(JobTrait.Limit);
		var monsterSkills = new List<Model>(bytes.Length / length - JobTrait.Limit);
		for (var offset = 0; offset < bytes.Length; offset += length) {
			var data = bytes.Slice(offset, length);

			data.Decode();

			var reader = new SpanReader(data);
			var id = reader.ReadI16();

			var (ability, collection) = Disambiguate(id);
			ability.English = en[id].GetString(0);
			ability.Japanese = ja[id].GetString(0);
			ability.Parse(ref reader);
			collection.Add(ability);

			(Ability, List<Model>) Disambiguate(int id) =>
				id switch {
					< WeaponSkill.Limit => (WeaponSkill.GetBase(id - WeaponSkill.Offset), weaponSkills),
					< JobAbility.Limit => (JobAbility.GetBase(id - JobAbility.Offset), jobAbilities),
					< JobTrait.Limit => (JobTrait.GetBase(id - JobTrait.Offset), jobTraits),
					< MonsterSkill.Limit => (MonsterSkill.GetBase(id - MonsterSkill.Offset), monsterSkills),
					_ => throw new InvalidDataException($"Ability ID out of range: {id}"),
				};
		}
		return (weaponSkills, jobAbilities, jobTraits, monsterSkills);
	}

	protected void Parse(ref SpanReader reader) {
		Type = (AbilityType) reader.ReadU8();
		var element = reader.ReadU8();
		Element ??= element & 0x07;
		IconId = reader.ReadI16();
		MpCost = reader.ReadI16();
		RecastId = reader.ReadI16();
		Targets = reader.ReadI16();
		TpCost = reader.ReadI16();
		Unknown = reader.ReadU8(); // 0x12 for Ready, 0x16 for Ward, 0x17 for Effusion, 0x00 for every other valid ability
		MonsterLevel = reader.ReadI8();
		Range = reader.ReadI8() % 0xF;

		Prefix = Type switch {
			AbilityType.Misc or AbilityType.JobTrait => "/echo",
			AbilityType.JobAbility or AbilityType.CorsairRoll or AbilityType.CorsairShot or AbilityType.Samba or AbilityType.Waltz or AbilityType.Step or AbilityType.Jig or AbilityType.Flourish1 or AbilityType.Flourish2 or AbilityType.Flourish3 or AbilityType.Scholar or AbilityType.Rune or AbilityType.Ward or AbilityType.Effusion => "/jobability",
			AbilityType.WeaponSkill => "/weaponskill",
			AbilityType.MonsterSkill => "/monsterskill",
			AbilityType.PetCommand or AbilityType.BloodPactWard or AbilityType.BloodPactRage or AbilityType.Monster => "/pet",
			_ => "/unknown",
		};

		if (TpCost == -1) {
			TpCost = 0;
		}
	}

	[FieldInfo]
	public int? Element { get; set; }
	[FieldInfo]
	public short IconId { get; set; }
	[FieldInfo]
	public short Targets { get; set; }
	[FieldInfo]
	public int Range { get; set; }

	public virtual AbilityType Type { get; set; }
	public virtual short MpCost { get; set; }
	public virtual short RecastId { get; set; }
	public virtual short TpCost { get; set; }
	public virtual sbyte MonsterLevel { get; set; }
	public virtual string Prefix { get; set; }

	public byte Unknown { get; set; }
}
