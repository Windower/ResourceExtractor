using System;
using System.Collections.Generic;
using System.Linq;

namespace ResourceExtractor.Serializers;

public class LuaEntry {
	public int Id { get; }
	public HashSet<string> Keys { get; }

	public LuaEntry(Model obj) {
		Id = obj.Id;

		Attributes = [
			.. obj.Fields.Where(key => key.Property.GetValue(obj) is not null).Select(pair => new LuaAttribute(pair.Info.Name, pair.Property.GetValue(obj))),
			.. (obj as ModelObject)?.Where(pair => !pair.Key.StartsWith('_')).OrderBy(pair => pair.Key).Select(pair => new LuaAttribute(pair.Key, pair.Value)) ?? [],
		];

		Keys = [.. Attributes.Select(attribute => attribute.Key)];
	}

	public override string ToString() =>
		$"{{{String.Join(",", Attributes.Select(attr => attr.ToString()))}}}";

	private List<LuaAttribute> Attributes { get; }
}
