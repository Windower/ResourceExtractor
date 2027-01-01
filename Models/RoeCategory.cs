using System.Collections.Generic;
using System.Linq;

namespace ResourceExtractor.Models;

public class RoeCategory : Segment {
	public RoeCategory(int id, ref SpanReader reader) : base(id - 0xF200) {
		var count = reader.ReadI32(); // 04 - 07, Child count

		// 08 - 237, 28 child entries of 0x14 bytes: child ID followed by four requirements
		var children = new List<int>(count);
		for (var i = 0; i < count; ++i) {
			children.Add(reader.ReadI32());
			reader.Skip(0x10); // Four requirements, high byte is the type (1 = roe objective, 4 = zone visited, 6 = unknown, Unity only (0 - 5 for Shared A - F, 0x100 - 0x103 for leader objectives), 7 = unity leader), the remaining 24 bits are the value
		}

		Categories = [.. children.Where(child => child >= 0xF200).Select(child => child - 0xF200)];
		Objectives = [.. children.Where(child => child < 0xF200).Select(child => child - 0xE000)];

		reader.Skip((0x1C - count) * 0x14);
	}

	[FieldInfo]
	public List<int> Categories { get; set; }
	[FieldInfo]
	public List<int> Objectives { get; set; }
}
