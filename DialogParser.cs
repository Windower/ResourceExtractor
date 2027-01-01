using System;
using System.Collections.Generic;
using System.Numerics.Tensors;
using System.Runtime.InteropServices;

namespace ResourceExtractor;

public class DialogParser {
	public static List<ModelObject> Parse(Span<byte> bytes, string key) {
		var reader = new SpanReader(bytes);
		var header = reader.Read<Header>();
		// First valid value was included in the header to get the table size
		reader.Skip(-4);

		var data = reader.Remaining();
		TensorPrimitives.Xor(data, (byte) 0x80, data);

		var objects = new List<ModelObject>(header.TableSize);
		for (var i = 0; i < header.TableSize; ++i) {
			objects.Add(new(i) {
				{key, ShiftJis.Parse(data[reader.ReadI32() ..])}
			});
		}
		return objects;
	}

	[StructLayout(LayoutKind.Sequential, Pack = 4, Size = 8)]
	private readonly struct Header {
		public int FileSize => field - 0x10000000;
		public int TableSize => (int) (field ^ 0x80808080) / 4;
	}
}
