namespace ResourceExtractor.Models.Abilities;

public class JobTrait(int id) : Ability(id) {
	public const int Limit = 0x0700;
	public const int Offset = 0x0600;

	public static JobTrait GetBase(int id) =>
		new(id);
}
