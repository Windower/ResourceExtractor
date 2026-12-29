using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Runtime.InteropServices;

namespace ResourceExtractor; 

public class DMsgParser {
	public static List<ModelObject> Parse(Span<byte> bytes, IDictionary<int, string> fields) {
		var reader = new SpanReader(bytes);
		var header = reader.Read<Header>();

		if (header.Format != 0x00000067736D5F64) {
			throw new InvalidOperationException("Invalid data format.");
		}

		if (header.Version != 0x0000000300000003) {
			throw new InvalidOperationException(String.Format(CultureInfo.InvariantCulture, "Invalid format version. [{0:X8}]", header.Version));
		}

		Span<long> table;
		if (header.TableSize != 0) {
			if (header.TableSize != header.Count * 8 || header.EntrySize != 0) {
				throw new InvalidOperationException("Data is corrupt.");
			}

			table = reader.ReadSpan<long>(header.Count);
		} else {
			if (header.DataSize != header.Count * header.EntrySize) {
				throw new InvalidOperationException("Data is corrupt.");
			}

			table = [];
		}

		var data = reader.Remaining();
		reader = new SpanReader(data);

		if (header.Encrypted) {
			for (var i = 0; i < table.Length; ++i) {
				table[i] = ~table[i];
			}

			for (var i = 0; i < data.Length; ++i) {
				data[i] = (byte) ~data[i];
			}
		}

		var objects = new List<ModelObject>(header.Count);

		for (var i = 0; i < header.Count; ++i) {
			var offset = header.TableSize != 0
				? (int) table[i]
				: i * (int) header.EntrySize;

			reader.Seek(offset);
			var count = reader.ReadI32();

			var resource = new ModelObject(i);

			for (var j = 0; j < count; ++j) {
				if (!fields.ContainsKey(j)) {
					continue;
				}

				reader.Seek(offset + j * 8 + 4);
				var entryOffset = reader.ReadI32() + offset;
				var entryType = reader.ReadI32();

				object value;
				switch (entryType) {
					case 0:
						value = ShiftJis.Parse(data[(entryOffset + 0x1C) ..]);
						break;
					case 1:
						reader.Seek(entryOffset);
						value = reader.ReadI32();
						break;
					default:
						value = null;
						break;
				}

				resource[fields[j]] = value;
			}

			objects.Add(resource);
		}

		return objects;
	}

	[SuppressMessage("Style", "IDE0032:Use auto property", Justification = "Messes up struct layout")]
	[StructLayout(LayoutKind.Sequential, Pack = 4, Size = 64)]
	private readonly struct Header {
		private readonly long format;
		private readonly short unknown;
		private readonly byte encrypted;
		private readonly long version;
		private readonly uint filesize;
		private readonly uint headersize;
		private readonly uint tablesize;
		private readonly uint entrysize;
		private readonly int datasize;
		private readonly int count;

		public long Format => format;
		public bool Encrypted => encrypted != 0;
		public long Version => version;
		public uint HeaderSize => headersize;
		public uint TableSize => tablesize;
		public uint EntrySize => entrysize;
		public int DataSize => datasize;
		public int Count => count;
	}
}
