using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Runtime.InteropServices;

namespace ResourceExtractor;

public static class ExtensionMethods {
	public static R Let<T, R>(this T value, Func<T, R> fn) =>
		fn(value);

	public static int? IndexOf<T>(this IEnumerable<T> enumerable, T search) {
		foreach (var (value, index) in enumerable.Select((value, index) => (value, index))) {
			if (value.Equals(search)) {
				return index;
			}
		}

		return null;
	}

	public static IEnumerable<T> TrimEnd<T>(this IEnumerable<T> enumerable, T value = default) =>
		enumerable.Reverse().SkipWhile(element => element.Equals(value)).Reverse();

	public static void RotateRight(this Span<byte> data, int count) {
		var vectors = MemoryMarshal.Cast<byte, Vector<byte>>(data);
		foreach (ref var v in vectors) {
			v = Vector.ShiftRightLogical(v, count) | Vector.ShiftLeft(v, 8 - count);
		}

		for (var i = vectors.Length * Vector<byte>.Count; i < data.Length; ++i) {
			var b = data[i];
			data[i] = (byte) (b >> count | b << (8 - count));
		}
	}

	public static void Decode(this Span<byte> data) {
		var b2 = data[2];
		var b11 = data[11];
		var b12 = data[12];

		ReadOnlySpan<byte> keys = [7, 1, 6, 2, 5];
		var index = Math.Abs(BitOperations.PopCount(b2) - BitOperations.PopCount(b11) + BitOperations.PopCount(b12)) % 5;
		data.RotateRight(keys[index]);

		data[2] = b2;
		data[11] = b11;
		data[12] = b12;
	}

	public static object Parse(this string value) {
		var str = value;
		if (!str.StartsWith('{')) {
			return
				Int32.TryParse(str, out var resint) ? resint :
				Single.TryParse(str, out var resfloat) ? resfloat :
				Boolean.TryParse(str, out var resbool) ? resbool :
				str;
		}

		str = str[1..^1];
		if (!str.StartsWith('[')) {
			return str.Split(',').Select(Parse).ToList();
		}

		return str.Split(',')
			.Select(kvp => kvp.Split('='))
			.ToDictionary(kvp => Parse(kvp[0][1..^1]), kvp => Parse(kvp[1]));
	}

	public static T? IfPositive<T>(this T value) where T : struct, INumber<T> =>
		value > T.Zero ? value : null;
}
