using System;
using System.Collections.Generic;

namespace ResourceExtractor;

public class ATParser {
	public static List<ModelObject> Parse(Span<byte> bytes, string key) {
		var reader = new SpanReader(bytes);
		var objects = new List<ModelObject>();
		while (!reader.Consumed) {
			reader.Skip(1);
			var language = reader.ReadU8();
			var id = reader.ReadU8() << 8 | reader.ReadU8();

			var entry = new ModelObject(id);

			string name;

			if ((id & 0xFF) == 0) {
				reader.Skip(0x20);
				name = ShiftJis.Parse(reader.Remaining());
				reader.Skip(0x28);
			} else {
				name = ShiftJis.Parse(reader.ReadSpan<byte>(reader.ReadU8()));
				if (language == 1) {
					reader.Skip(reader.ReadU8());
				}
			}

			entry[key] = name;

			objects.Add(entry);
		}
		return objects;
	}
}
