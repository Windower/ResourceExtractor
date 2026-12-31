using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace ResourceExtractor;

public class Model {
	[FieldInfo("id")]
	public int Id { get; set; }
	[FieldInfo("en")]
	public string English { get; set; }
	[FieldInfo("ja")]
	public string Japanese { get; set; }
	[FieldInfo("enl")]
	public string EnglishLog { get; set; }
	[FieldInfo("jal")]
	public string JapaneseLog { get; set; }

	public Model(int id) {
		Id = id;

		var type = GetType();
		if (!FieldsCache.TryGetValue(type, out var fields)) {
			fields = [.. type.GetProperties()
				.Select(property => new Field(property, property.GetCustomAttribute<FieldInfoAttribute>()))
				.Where(field => field.Info is not null)
				.Select(field => field.Info.Name is not null ? field : field with { Info = new(MakeFieldName(field.Property.Name)) })
				.OrderBy(field => FieldOrder.IndexOf(field.Property.Name) ?? Int32.MaxValue)
				.ThenBy(field => field.Info.Name)];
			FieldsCache[type] = fields;
		}
		Fields = fields;
	}

	private static readonly string[] FieldOrder = [nameof(Id), nameof(English), nameof(Japanese), nameof(EnglishLog), nameof(JapaneseLog)];

	public Field[] Fields { get; }

	public readonly record struct Field(PropertyInfo Property, FieldInfoAttribute Info);

	private static readonly Dictionary<Type, Field[]> FieldsCache = [];

	private static string MakeFieldName(string input) =>
		new([.. input.SelectMany(c => Char.IsUpper(c) ? new[] { '_', Char.ToLowerInvariant(c) } : [c]).Skip(1)]);

	protected readonly Dictionary<string, object> Map = [];
}

public class ModelObject(int id) : Model(id), IDictionary<string, object>, IReadOnlyDictionary<string, object> {
	public object this[string key] {
		get => FindField(key)?.Property.GetValue(this) ?? Map[key];
		set {
			var field = FindField(key);
			if (field is not null) {
				field.Value.Property.SetValue(this, value);
			} else {
				Map[key] = value;
			}
		}
	}

	public void Add(string key, object value) =>
		this[key] = value;

	public void Remove(string key) =>
		Map.Remove(key);

	public bool ContainsKey(string key) =>
		Map.ContainsKey(key);

	private Field? FindField(string key) {
		foreach (var field in Fields) {
			if (field.Info.Name == key) {
				return field;
			}
		}

		return null;
	}

	public bool TryGetValue(string key, out object result) => Map.TryGetValue(key, out result);
	IEnumerator<KeyValuePair<string, object>> IEnumerable<KeyValuePair<string, object>>.GetEnumerator() => Map.GetEnumerator();

	public ICollection<string> Keys => throw new NotSupportedException();
	public int Count => throw new NotSupportedException();
	public void CopyTo(KeyValuePair<string, object>[] array, int arrayIndex) => throw new NotSupportedException();
	public ICollection<object> Values => throw new NotSupportedException();
	public bool IsReadOnly => throw new NotSupportedException();
	public void Add(KeyValuePair<string, object> item) => throw new NotSupportedException();
	public void Clear() => throw new NotSupportedException();
	public bool Contains(KeyValuePair<string, object> item) => throw new NotSupportedException();
	bool ICollection<KeyValuePair<string, object>>.Remove(KeyValuePair<string, object> item) => throw new NotSupportedException();
	IEnumerator IEnumerable.GetEnumerator() => throw new NotSupportedException();
	bool IDictionary<string, object>.Remove(string key) => throw new NotSupportedException();
	IEnumerable<string> IReadOnlyDictionary<string, object>.Keys => throw new NotSupportedException();
	IEnumerable<object> IReadOnlyDictionary<string, object>.Values => throw new NotSupportedException();
}
