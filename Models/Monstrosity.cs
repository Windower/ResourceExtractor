using System.Collections.Generic;

namespace ResourceExtractor.Models;

public class Monstrosity : Segment {
	public Monstrosity(int id, ref SpanReader reader) : base(id - 0xF000) {
		reader.Skip(0x26); // 04 - 29: Index, padding, name, monster ecosystem
		Species = reader.ReadI16();
		reader.Skip(0x04); // Unknown 2C - 2F
		Size = reader.ReadI16();
		reader.Skip(0x02); // Unknown 32 - 33, always zero
		for (var i = 0x00; i < 0x10; ++i) {
			var move = reader.ReadU16();
			var level = reader.ReadI8();
			if (level != 0 && level != -1 && !TpMoves.ContainsKey(move)) {
				TpMoves.Add(move, level);
			}

			reader.Skip(1); // Unknown byte, possibly padding, or level being a short
		}
		Unlearnable = Unlearnables.Contains(Id) ? true : null;
	}

	[FieldInfo]
	public short Species { get; set; }
	[FieldInfo]
	public short Size { get; set; }
	[FieldInfo]
	public Dictionary<ushort, sbyte> TpMoves { get; set; } = [];
	[FieldInfo]
	public bool? Unlearnable { get; set; }

	private static readonly HashSet<int> Unlearnables = [
		14, // Yztarg
		24, // Belladonna
		25, // Leafkin
		26, // Snapweed
		39, // Mantis
		40, // Kulox
		41, // Twitherym
		42, // Chapuli
		50, // Matamata
		51, // Worm
		55, // Botulus
		59, // Acuex
		67, // Pteraketos
		68, // Craklaw
		77, // Harpeia
		78, // Tulfaire
		264, // Lucerewe
		265, // Ovim
		270, // Bipedal Gnole
		273, // Flowering Treant
		274, // Scarlet-tinged Treant
		275, // Barren Treant
		276, // Necklaced Treant
		286, // Enlightened Mandragora
		306, // Coiled Wamouracampa
		311, // Vermilion Mantis
		312, // Russet Mantis
		326, // Vermilion Worm
		327, // Onyx Worm
		328, // Entozoon
		361, // Vermilion Harpeia
		362, // Alabaster Harpeia
	];
}
