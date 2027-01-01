using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace ResourceExtractor.Models;

public class AutoTranslate(int id) : Model(id) {
	public static List<Model> Parse() {
		var en = ParseStrings("ROM/168/25.DAT");
		var ja = ParseStrings("ROM/168/24.DAT");

		return [.. Enumerable.Range(0, 0x10000).Zip(en, ja).Select(triple => new AutoTranslate(triple.First) {
			English = triple.Second,
			Japanese = triple.Third,
		}).Where(at => at.English is not null)];
	}

	private static List<string> ParseStrings(string path) {
		var bytes = File.ReadAllBytes(Program.GetPath(path));
		var reader = new SpanReader(bytes);
		var objects = new List<string>();
		var previous = -1;
		while (!reader.Consumed) {
			reader.Skip(1);
			var language = reader.ReadU8();
			var id = reader.ReadU8() << 8 | reader.ReadU8();
			while (previous++ < id - 1) {
				objects.Add(null);
			}

			if ((id & 0xFF) == 0) {
				reader.Skip(0x20);
				objects.Add(ShiftJis.Parse(reader.Remaining()));
				reader.Skip(0x28);
			} else {
				objects.Add(ShiftJis.Parse(reader.ReadSpan<byte>(reader.ReadU8())));
				if (language == 1) {
					reader.Skip(reader.ReadU8());
				}
			}
		}
		return objects;
	}
}
