using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace ResourceExtractor;

public static class WeatherParser {
	private const int Years = 6; // The length of the weather cycle
	private const int SlotsPerDay = 3; // Normal, common, rare
	private const int DaysPerMonth = 30;
	private const int MonthsPerYear = 12;
	private const int Days = DaysPerMonth * MonthsPerYear * Years;
	private const int RecordSize = Days * SlotsPerDay;

	private readonly record struct Table(string ZoneTablePath, string PatternTablePath, int FirstZone, int ZoneCount);

	private static readonly Table[] Tables = [
		new("ROM/27/77.DAT", "ROM/27/78.DAT", 0, 100),
		new("ROM/188/66.DAT", "ROM/188/67.DAT", 100, 200),
	];

	public static void Parse(Dictionary<string, List<ModelObject>> model) {
		foreach (var (index, table) in Tables.Index()) {
			var offset = index * 0x100;

			ParseZoneTable(model["zones"], table, offset);
			ParsePatterns(model["weather_patterns"], table, offset);
		}
	}

	private static void ParseZoneTable(List<ModelObject> zones, Table table, int offset) {
		using var stream = File.OpenRead(Program.GetPath(table.ZoneTablePath));
		var data = new byte[0x100];
		stream.Read(data);

		foreach (var zone in zones) {
			var index = zone.Id - table.FirstZone;
			if (index < 0 || index >= table.ZoneCount) {
				continue;
			}

			zone["weather_pattern"] = data[index] + offset;
		}
	}

	private static void ParsePatterns(List<ModelObject> patterns, Table table, int offset) {
		var file = File.ReadAllBytes(Program.GetPath(table.PatternTablePath));
		patterns.AddRange(file.Chunk(RecordSize).Select((raw, index) => new ModelObject(offset + index) {
			["days"] = new ZeroList<ZeroList<sbyte?>>(raw
				.Select(b => b == 0xFF ? null : (sbyte?) b)
				.Chunk(SlotsPerDay)
				.Select(slots => new ZeroList<sbyte?>(slots.TrimEnd()))),
		}));
	}
}
