using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace ResourceExtractor;

public static class WeatherParser {
	// The Vana'diel weather cycle repeats every 2160 days; each day holds three weather IDs
	private const int Days = 2160;
	private const int SlotsPerDay = 3;
	private const int RecordSize = Days * SlotsPerDay;

	// Zone tables index their pattern file with a single byte, so one pattern file holds at most 256 records.
	// Records of the second pattern file are therefore offset by 0x100 to share one resource.
	private const int MaxPatterns = 0x100;

	private readonly record struct Table(int ZoneTableId, int PatternTableId, int FirstZone, int ZoneCount);

	private static readonly Table[] Tables = [
		new(0x1B78, 0x1B79, 0, 100),   // Zones 0-99
		new(0x1B7C, 0x1B7D, 100, 200), // Zones 100-299
	];

	public static void Parse(Dictionary<string, List<ModelObject>> model) {
		for (var tableIndex = 0; tableIndex < Tables.Length; ++tableIndex) {
			var table = Tables[tableIndex];
			var offset = tableIndex * MaxPatterns;

			ParseZoneTable(model["zones"], table, offset);
			ParsePatterns(model["weather_patterns"], table, offset);
		}
	}

	// 256 bytes, no header: byte[zone - FirstZone] = record index into the pattern file
	private static void ParseZoneTable(List<ModelObject> zones, Table table, int offset) {
		using var stream = File.OpenRead(Program.GetPath(table.ZoneTableId));
		var data = new byte[table.ZoneCount];
		stream.ReadExactly(data);

		foreach (var zone in zones) {
			var index = zone.Id - table.FirstZone;
			if (index < 0 || index >= table.ZoneCount) {
				continue;
			}

			zone["weather_pattern"] = data[index] + offset;
		}
	}

	// N records of 6480 bytes: 2160 days x 3 weather IDs in the order normal, common, rare; 0xFF = empty slot
	private static void ParsePatterns(List<ModelObject> patterns, Table table, int offset) {
		using var stream = File.OpenRead(Program.GetPath(table.PatternTableId));
		var count = (int) (stream.Length / RecordSize);
		var data = new byte[RecordSize];

		for (var i = 0; i < count; ++i) {
			stream.ReadExactly(data);

			patterns.Add(new ModelObject(offset + i) {
				["days"] = new ZeroList<byte[]>(Enumerable.Range(0, Days).Select(day => data[(day * SlotsPerDay)..((day + 1) * SlotsPerDay)])),
			});
		}
	}
}
