using System;
using System.Collections.Generic;
using System.IO;
using System.Numerics.Tensors;

namespace ResourceExtractor;

public static class DialogParser {
	public static List<string> Parse(string path) {
		var bytes = File.ReadAllBytes(Program.GetPath(path));
		var data = bytes.AsSpan()[4..];
		var reader = new SpanReader(data);
		TensorPrimitives.Xor(bytes, (byte) 0x80, bytes);
		var count = reader.ReadI32() / 4;
		reader.Skip(-4);

		var objects = new List<string>(count);
		for (var i = 0; i < count; ++i) {
			objects.Add(ShiftJis.Parse(data[reader.ReadI32()..]));
		}
		return objects;
	}
}
