using System;

namespace ResourceExtractor;

[AttributeUsage(AttributeTargets.Property)]
public class FieldInfoAttribute(string name = null) : Attribute {
	public string Name { get; } = name;
}
