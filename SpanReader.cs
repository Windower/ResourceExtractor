using System;
using System.Buffers.Binary;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace ResourceExtractor;

public ref struct SpanReader(Span<byte> data) {
	public int Position { get; private set; } = 0;
	public int Length { get; } = data.Length;
	public readonly bool Consumed => Position == Length;

	public sbyte ReadI8() =>
		(sbyte) ReadBytes(1)[0];

	public byte ReadU8() =>
		ReadBytes(1)[0];

	public short ReadI16() =>
		BinaryPrimitives.ReadInt16LittleEndian(ReadBytes(sizeof(short)));

	public ushort ReadU16() =>
		BinaryPrimitives.ReadUInt16LittleEndian(ReadBytes(sizeof(ushort)));

	public int ReadI32() =>
		BinaryPrimitives.ReadInt32LittleEndian(ReadBytes(sizeof(int)));

	public uint ReadU32() =>
		BinaryPrimitives.ReadUInt32LittleEndian(ReadBytes(sizeof(uint)));

	public long ReadI64() =>
		BinaryPrimitives.ReadInt64LittleEndian(ReadBytes(sizeof(long)));

	public ulong ReadU64() =>
		BinaryPrimitives.ReadUInt64LittleEndian(ReadBytes(sizeof(ulong)));

	public T Read<T>() where T : unmanaged =>
		MemoryMarshal.Read<T>(ReadBytes(Unsafe.SizeOf<T>()));

	public Span<T> ReadSpan<T>(int count) where T : unmanaged =>
		MemoryMarshal.Cast<byte, T>(ReadBytes(count * Unsafe.SizeOf<T>()));

	public readonly Span<byte> Remaining() =>
		Data[Position ..];

	public void Seek(int count) {
		Position = count;
	}

	public void Skip(int count) {
		Position += count;
	}

	private Span<byte> ReadBytes(int count) {
		var result = Data[Position .. (Position + count)];
		Skip(count);
		return result;
	}

	private readonly Span<byte> Data = data;
}
