using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace ResourceExtractor;

public class ModelObject : IDictionary<string, object>, IReadOnlyDictionary<string, object> {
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

	public ModelObject(int id) {
		Id = id;

		var type = GetType();
		if (!FieldsCache.TryGetValue(type, out var fields)) {
			fields = [.. type.GetProperties()
				.Select(property => new Field(property, property.GetCustomAttribute<FieldInfoAttribute>()))
				.Where(field => field.Info is not null)
				.Select(field => field.Info.Name is not null ? field : field with { Info = new(MakeFieldName(field.Property.Name)) })];
			FieldsCache[type] = fields;
		}
		Fields = fields;
	}

	public object this[string key] {
		get {
			var field = FindField(key);
			return field is null ? map[key] : field.Value.Property.GetValue(this);
		}
		set {
			var field = FindField(key);
			if (field is not null) {
				field.Value.Property.SetValue(this, value);
			} else {
				map[key] = value;
			}
		}
	}

	public void Add(string key, object value) =>
		this[key] = value;

	public void Remove(string key) =>
		map.Remove(key);

	public bool ContainsKey(string key) =>
		map.ContainsKey(key);

	public Field[] Fields { get; }

	public readonly record struct Field(PropertyInfo Property, FieldInfoAttribute Info);

	private Field? FindField(string key) {
		foreach (var field in Fields) {
			if (field.Info.Name == key) {
				return field;
			}
		}

		return null;
	}

	private static readonly Dictionary<Type, Field[]> FieldsCache = [];

	private static string MakeFieldName(string input) =>
		new([.. input.SelectMany(c => Char.IsUpper(c) ? new[] { '_', Char.ToLowerInvariant(c) } : [c]).Skip(1)]);

	private readonly IDictionary<string, object> map = new Dictionary<string, object>();

	public bool TryGetValue(string key, out object result) => map.TryGetValue(key, out result);
	IEnumerator<KeyValuePair<string, object>> IEnumerable<KeyValuePair<string, object>>.GetEnumerator() => map.GetEnumerator();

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
