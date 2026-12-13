using System;
using System.Collections;
using System.Linq;

namespace ResourceExtractor.Serializers;

public record struct LuaAttribute(string Key, object Value) {
	public readonly override string ToString() =>
		FormattableString.Invariant($"{MakeKey(Key)}={MakeValue(Value)}");

	private static string MakeKey(object key) =>
		key is string
			? FormattableString.Invariant($"{key}")
			: FormattableString.Invariant($"[{key}]");

	public static string MakeValue(object value) =>
		value switch {
			string or Enum => $"\"{value.ToString().Replace("\"", "\\\"").Replace("\n", "\\n")}\"",
			IDictionary dictionary => $"{{{String.Join(",", dictionary.Keys.Cast<object>().Select(key => $"{MakeKey(key)}={MakeValue(dictionary[key])}"))}}}",
			IZeroList zlist => $"{{[0]={String.Join(",", zlist.Cast<object>().Select(MakeValue))}}}",
			IEnumerable enumerable => $"{{{String.Join(",", enumerable.Cast<object>().Select(MakeValue))}}}",
			null => "nil",
			_ => FormattableString.Invariant($"{value}").ToLower(),
		};
}
