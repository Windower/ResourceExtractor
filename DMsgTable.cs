using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Numerics.Tensors;
using System.Runtime.InteropServices;

namespace ResourceExtractor;

public class DMsgTable {
	private readonly byte[] Bytes;
	private readonly int[] Offsets;

	public DMsgTable(string path) {
		Bytes = File.ReadAllBytes(Program.GetPath(path));

		var reader = new SpanReader(Bytes);
		var header = reader.Read<Header>();

		if (header.Format != 0x00000067736D5F64) {
			throw new InvalidOperationException("Invalid data format.");
		}

		if (header.Version != 0x0000000300000003) {
			throw new InvalidOperationException($"Invalid format version. [{header.Version:X8}]");
		}

		if (header.Encrypted) {
			TensorPrimitives.OnesComplement(Bytes, Bytes);
		}

		Offsets = new int[header.Count];

		if (header.TableSize is not 0) {
			var table = reader.ReadSpan<Entry>(header.Count);
			for (var i = 0; i < header.Count; ++i) {
				Offsets[i] = table[i].Offset + header.TableSize + header.HeaderSize;
			}
		} else {
			for (var i = 0; i < header.Count; ++i) {
				Offsets[i] = i * header.EntrySize + header.HeaderSize;
			}
		}
	}

	public List<ModelObject> Parse(Dictionary<int, string> fields) =>
		[.. Offsets.Select((offset, id) => {
			var obj = new ModelObject(id);
			foreach (var (index, name) in fields) {
				obj[name] = this[id].Get(index);
			}
			return obj;
		})];

	public DMsg this[int id] =>
		new(Bytes, Offsets[id]);

	public readonly record struct DMsg(byte[] Bytes, int Offset) {
		public string GetString(int index) {
			var reader = new SpanReader(Bytes);
			Position(ref reader, index);
			return ShiftJis.Parse(reader.Remaining()[0x1C ..]);
		}

		public int GetInteger(int index) {
			var reader = new SpanReader(Bytes);
			Position(ref reader, index);
			return reader.ReadI32();
		}

		public object Get(int index) {
			var reader = new SpanReader(Bytes);
			reader.Seek(Offset + index * 8 + 8);
			var type = reader.ReadI32();
			reader.Seek(Offset);
			return type switch {
				0 => GetString(index),
				1 => GetInteger(index),
				_ => throw new InvalidDataException($"Unexpected field type {type}"),
			};
		}

		private void Position(ref SpanReader reader, int index) {
			reader.Seek(Offset + index * 8 + 4);
			reader.Seek(reader.ReadI32() + Offset);
		}
	}

	private readonly record struct Entry(int Offset, int Size);

	[StructLayout(LayoutKind.Sequential, Pack = 4, Size = 64)]
	private readonly struct Header {
		public long Format { get; }
		public short Unknown { get; }
		public bool Encrypted { get; }
		public long Version { get; }
		public int FileSize { get; }
		public int HeaderSize { get; }
		public int TableSize { get; }
		public int EntrySize { get; }
		public int DataSize { get; }
		public int Count { get; }
	}
}
