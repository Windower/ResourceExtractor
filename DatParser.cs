using System;
using System.Collections.Generic;
using System.IO;

namespace ResourceExtractor; 

public static class DatParser {
	public static List<ModelObject> Parse(Span<byte> bytes, IDictionary<int, string> fields) {
		var reader = new SpanReader(bytes);
		var format = reader.ReadU64();

		// DMsg format
		if (format == 0x00000067736D5F64) {
			return DMsgParser.Parse(bytes, fields);
		}

		// Dialog format
		if ((format & 0x10000000) > 0 && format % 0x10000000 == (ulong) reader.Length - 4) {
			return DialogParser.Parse(bytes, fields[0]);
		}

		// Auto-translate files (no specific format)
		if ((format & 0xFFFFFCFF) == 0x00010002) {
			return ATParser.Parse(bytes, fields[0]);
		}

		throw new InvalidDataException("Unknown DAT format.");
	}
}
