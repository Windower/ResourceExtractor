using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Xml.Linq;
using Microsoft.Win32;
using ResourceExtractor.Serializers;

namespace ResourceExtractor;

internal class Program {
	private static Dictionary<string, List<ModelObject>> model;
	private static readonly string[] categories = [
		"action_messages",
		"actions",
		"ability_recasts",
		"items",
		"job_abilities",
		"job_traits",
		"jobs",
		"monster_skills",
		"monstrosity",
		"roe_categories",
		"roe_objectives",
		"spells",
		"weapon_skills",
	];

	private static readonly Dictionary<string, Dictionary<ushort, Dictionary<int, string>>> DatLut = new() {
		//TODO: Comment in once special char parsing has been added

		//["action_messages"] = new() {
		//	[0x1B73] = new() {
		//		{0, "en"},
		//	},
		//	[0x1B72] = new() {
		//		{0, "ja"},
		//	},
		//},
		["actions"] = new() {
			[0xD995] = new() {
				[0] = "en",
			},
			[0xD91D] = new() {
				[0] = "ja",
			},
		},
		["alterego_points"] = new() {
			[0xD983] = new() {
				[0] = "en",
			},
			[0xD90B] = new() {
				[0] = "ja",
			},
		},
		["augments"] = new() {
			[0xD98C] = new() {
				[0] = "en",
			},
			[0xD914] = new() {
				[0] = "ja",
			},
		},
		["auto_translates"] = new() {
			[0xD971] = new() {
				[0] = "en",
			},
			[0xD8F9] = new() {
				[0] = "ja",
			},
		},
		["buffs"] = new() {
			[0xD9AD] = new() {
				[0] = "en",
				[1] = "enl",
			},
			[0xD935] = new() {
				[0] = "ja",
			},
		},
		["job_points"] = new() {
			[0xD98E] = new() {
				[0] = "en",
			},
			[0xD916] = new() {
				[0] = "ja",
			},
		},
		["jobs"] = new() {
			[0xD8AB] = new() {
				[0] = "en",
			},
			[0xD8AC] = new() {
				[0] = "ens",
			},
			[0xD8F0] = new() {
				[0] = "ja",
			},
		},
		["key_items"] = new() {
			[0xD98F] = new() {
				[0] = "id_en",
				[4] = "en",
				//[6] = "endesc",
			},
			[0xD917] = new() {
				[0] = "id_ja",
				[1] = "ja",
				//[2] = "jadesc",
			},
		},
		["merit_points"] = new() {
			[0xD986] = new() {
				[0] = "en",
			},
			[0xD90E] = new() {
				[0] = "ja",
			},
		},
		["monster_abilities"] = new() {
			[0x1B7B] = new() {
				[0] = "en",
			},
			[0x1B7A] = new() {
				[0] = "ja",
			},
		},
		["mounts"] = new() {
			[0xD981] = new() {
				[0] = "en",
				[1] = "icon_id",
			},
			[0xD909] = new() {
				[0] = "ja",
			},
			[0xD982] = new() {
				[0] = "endesc",
			},
			[0xD90A] = new() {
				[0] = "jadesc",
			},
		},
		["regions"] = new() {
			[0xD966] = new() {
				[0] = "en",
			},
			[0xD8EE] = new() {
				[0] = "ja",
			},
		},
		["spells"] = new() {
			[0xD996] = new() {
				[0] = "en",
			},
			[0xD91E] = new() {
				[0] = "ja",
			},
		},
		["titles"] = new() {
			[0xD998] = new() {
				[0] = "en",
			},
			[0xD920] = new() {
				[0] = "ja",
			},
		},
		["zones"] = new() {
			[0xD8A9] = new() {
				[0] = "en",
			},
			[0xD8AA] = new() {
				[0] = "search",
			},
			[0xD8EF] = new() {
				[0] = "ja",
			},
		},
	};

	private static bool UpdateResourcesRepo { get; set; }
	private static string FfxiDir { get; set; }
	private static string OutDir { get; set; }

	private static void Main(string[] args) {
		try {
			Console.CursorVisible = false;

			Initialize(args);
			Console.WriteLine();

			model = [];
			foreach (var category in categories) {
				model[category] = [];
			}
			foreach (var pair in DatLut) {
				model[pair.Key] = [];
			}

			ResourceParser.Initialize(model);

			LoadItemData(); // Items, Monstrosity
			LoadMainData(); // Abilities, Spells
			LoadBlueMagicData(); // Blue Magic

			ParseStringTables();
			Console.WriteLine();

			PostProcess();
			Console.WriteLine();

			ApplyFixes();
			Console.WriteLine();

			// Clear directories
			if (UpdateResourcesRepo) {
				DisplayMessage("Preparing output directory...");
				try {
					foreach (var file in Directory.EnumerateFiles(OutDir)) {
						File.Delete(file);
					}
					DisplaySuccess();
				} catch {
					DisplayError();
				}
			} else {
				DisplayMessage("Preparing output directory...");
				try {
					Directory.CreateDirectory("resources");
					foreach (var path in new[] { "lua", "xml", "json", "maps" }.Select(dir => "resources/" + dir)) {
						Directory.CreateDirectory(path);
						foreach (var file in Directory.EnumerateFiles(path)) {
							File.Delete(file);
						}
					}
					DisplaySuccess();
				} catch {
					DisplayError();
				}
			}

			WriteData();
			Console.WriteLine();

			if (args.Contains("--maps") || args.Contains("-m")) {
				ExtractMaps();
				Console.WriteLine();
			}

			if (args.Contains("--analysis") || args.Contains("-a")) {
				Analyzer.Analyze(model);
				Console.WriteLine();
			}

			Console.WriteLine("Resource extraction complete!");
		} catch (Exception ex) {
			if (System.Diagnostics.Debugger.IsAttached) {
				throw;
			}
			Console.WriteLine(ex.Message);
			Console.WriteLine(ex.StackTrace);
		} finally {
			Console.CursorVisible = true;
		}
	}

	private static void PostProcess() {
		Console.WriteLine("Post-processing parsed data...");

		var success = false;
		try {
			// Add log names for non-english languages
			foreach (var buff in model["buffs"]) {
				if (buff.Japanese is not null) {
					buff.JapaneseLog = buff.Japanese;
				}
			}

			// Populate ability recast table with proper names
			foreach (var recast in model["ability_recasts"]) {
				foreach (var action in model["actions"]) {
					if (recast.Id != (short) action["recast_id"]) {
						continue;
					}

					recast.English = action.English;
					recast.Japanese = action.Japanese;
					break;
				}
			}

			// Trust party member name defaults:
			foreach (var spell in model["spells"]) {
				if (!(spell.ContainsKey("type") && spell["type"] is MagicType.Trust && spell.English is not null)) {
					continue;
				}

				spell["party_name"] = CultureInfo.InvariantCulture.TextInfo.ToTitleCase(spell.English).Replace(" (UC)", "").Replace(" II", "").Replace(" ", "");
			}

			// Add categories to key items and synchronize IDs between languages for key items
			var category = "";
			var keyItems = new Dictionary<int, ModelObject>();
			for (var i = model["key_items"].Count - 1; i >= 0; --i) {
				var ki = model["key_items"][i];
				if (ki.English.StartsWith('-')) {
					category = ki.English[1..];
				} else if ((int) ki["id_en"] != 0) {
					var en = keyItems.TryGetValue((int) ki["id_en"], out var entry_en) ? entry_en : new ModelObject((int) ki["id_en"]);
					en.English = ki.English;
					en["category"] = category;
					keyItems[en.Id] = en;
				}

				if ((int) ki["id_ja"] != 0) {
					var ja = keyItems.TryGetValue((int) ki["id_ja"], out var entry_ja) ? entry_ja : new ModelObject((int) ki["id_ja"]);
					ja.Japanese = ki.Japanese;
					keyItems[(int) ki["id_ja"]] = ja;
				}
			}
			model["key_items"] = [.. keyItems.Values.OrderBy(key_item => key_item.Id)];

			// The AH sorting value is the resource ID/Subtype for automaton items
			foreach (var item in model["items"]) {
				if (item["category"] is "Automaton") {
					item["subtype"] = item["_sort"];
				}
			}

			// Move item descriptions into separate table
			model["item_descriptions"] = [];
			foreach (var item in model["items"]) {
				var description = new ModelObject(item.Id) {
					English = (string)item["endesc"],
					Japanese = (string)item["jadesc"],
				};

				item.Remove("endesc");
				item.Remove("jadesc");

				model["item_descriptions"].Add(description);
			}

			var ammoSlot = 8;
			var corJobFlag = 1 << 17;
			var rangeSlotSkills = new Dictionary<int, string>() {
				[25] = "Archery",
				[26] = "Marksmanship",
				[48] = "Fishing",
			};
			foreach (var item in model["items"]) {
				if (!item.ContainsKey("slots") || !item.ContainsKey("skill") || !rangeSlotSkills.ContainsKey((byte) item["skill"])) {
					continue;
				}

				var skill = rangeSlotSkills[(byte) item["skill"]];
				var ammo = (ushort) item["slots"] == ammoSlot;
				if (skill == "Archery") {
					if (ammo) {
						item["ammo_type"] = "Arrow";
					} else {
						item["range_type"] = "Bow";
					}
				} else if (skill == "Marksmanship") {
					if (ammo) {
						if (item.Japanese.Contains("ブレット") || item.English.Contains("Bullet")) {
							item["ammo_type"] = "Bullet";
						} else if (item.Japanese.Contains("シェル") || item.English.Contains("Shell")) {
							item["ammo_type"] = "Shell";
						} else if (item.Japanese.Contains("ボルト") || item.English.Contains("Bolt")) {
							item["ammo_type"] = "Bolt";
						}
					} else {
						if ((short) item["delay"] >= 700 && (short) item["delay"] < 999) {
							item["range_type"] = "Cannon";
						} else if ((short) item["delay"] > 450 || ((uint) item["jobs"] & corJobFlag) == corJobFlag) {
							item["range_type"] = "Gun";
						} else {
							item["range_type"] = "Crossbow";
						}
					}
				} else if (skill == "Fishing") {
					if (ammo) {
						item["ammo_type"] = "Bait";
					} else {
						item["range_type"] = "Fishing Rod";
					}
				}
			}

			// Move item grammar into separate table
			model["items_grammar"] = [];
			foreach (var item in model["items"]) {
				if (IsValidObject("items", item)) {
					var grammar = new ModelObject(item.Id) {
						["plural"] = item["enlp"],
						["article"] = item["art"]
					};

					item.Remove("enlp");
					item.Remove("art");

					model["items_grammar"].Add(grammar);
				}
			}

			// Fill in linked auto-translate names
			foreach (var at in model["auto_translates"]) {
				if (!at.English.StartsWith('@')) {
					continue;
				}

				var id = Int32.Parse(at.English[2..], NumberStyles.HexNumber);

				var key = at.English[1] switch {
					'A' => "zones",
					'C' => "spells",
					'J' => "jobs",
					'Y' => "actions",
					_ => throw new InvalidDataException(String.Format("Unknown auto-translate code: {0}", at.English)),
				};
				foreach (var entry in model[key]) {
					if (entry.Id != id) {
						continue;
					}

					at.English = entry.English;
					at.Japanese = entry.Japanese;
					break;
				}
			}

			// Split abilities into categories
			foreach (var action in model["actions"]) {
				// Weapon skill
				if (action.Id >= 0x0000 && action.Id < 0x0200) {
					action.Remove("monster_level");
					action.Remove("mp_cost");
					action.Remove("recast_id");
					action.Remove("tp_cost");
					action.Remove("type");

					model["weapon_skills"].Add(action);
				}
				// Job ability
				else if (action.Id >= 0x0200 && action.Id < 0x0600) {
					action.Id -= 0x0200;

					action.Remove("monster_level");

					model["job_abilities"].Add(action);
				}
				// Job traits
				else if (action.Id >= 0x0600 && action.Id < 0x0700) {
					action.Id -= 0x0600;

					action.Remove("monster_level");
					action.Remove("mp_cost");
					action.Remove("prefix");
					action.Remove("recast_id");
					action.Remove("tp_cost");
					action.Remove("type");

					model["job_traits"].Add(action);
				}
				// Monstrosity
				else if (action.Id >= 0x0700) {
					// Monster skills start at 256
					action.Id -= 0x0600;

					action.Remove("mp_cost");
					action.Remove("recast_id");
					action.Remove("type");

					model["monster_skills"].Add(action);
				}
			}
			model.Remove("actions");


			// Shift monster abilities up by 0x100
			foreach (var monsterAbility in model["monster_abilities"]) {
				monsterAbility.Id += 0x100;
			}

			// Split merit point names/descriptions and filter garbage values
			foreach (var meritPoint in model["merit_points"]) {
				// The first 64 entries contain the category names
				if (meritPoint.Id < 0x40 || meritPoint.English.StartsWith("Meripo")) {
					meritPoint.Id = 0;
					continue;
				}

				// Uneven entries contain the descriptions for the previous entry
				if (meritPoint.Id % 2 != 1) {
					continue;
				}

				model["merit_points"][meritPoint.Id - 1]["endesc"] = meritPoint.English;
				model["merit_points"][meritPoint.Id - 1]["jadesc"] = meritPoint.Japanese;

				meritPoint.Id = 0;
			}

			model["merit_points"].RemoveAll(meritPoint => meritPoint.Id == 0);

			// Split job point names/descriptions and filter garbage values
			foreach (var jobPoint in model["job_points"]) {
				// The first 64 entries contain the category names
				if (jobPoint.Id < 0x40 || jobPoint.English == "カテゴリー名" || jobPoint.English == "ヘルプ文") {
					jobPoint.Id = 0;
					continue;
				}

				// Uneven entries contain the descriptions for the previous entry
				if (jobPoint.Id % 2 != 1) {
					continue;
				}

				model["job_points"][jobPoint.Id - 1]["endesc"] = jobPoint.English;
				model["job_points"][jobPoint.Id - 1]["jadesc"] = jobPoint.Japanese;

				jobPoint.Id = 0;
			}

			model["job_points"].RemoveAll(jobPoint => jobPoint.Id == 0);

			// Split alter ego point names/descriptions and filter garbage values
			using var alterEgoStream = File.OpenRead(GetPath(0x0061));
			using var alterEgoReader = new BinaryReader(alterEgoStream);
			foreach (var alterEgoPoint in model["alterego_points"]) {
				// The first 16 entries contain the category names
				if (alterEgoPoint.Id < 0x10 || alterEgoPoint.English.StartsWith("サブカテゴリ")) {
					alterEgoPoint.Id = 0;
					continue;
				}

				// Uneven entries contain the descriptions for the previous entry
				if (alterEgoPoint.Id % 2 != 1) {
					// The data DAT has one 4-byte record per name
					alterEgoStream.Position = alterEgoPoint.Id / 2 * 4;
					alterEgoReader.ReadInt16(); // menu order
					alterEgoReader.ReadByte(); // 1 = available in menu
					alterEgoPoint["max_level"] = alterEgoReader.ReadByte();
					continue;
				}

				model["alterego_points"][alterEgoPoint.Id - 1]["endesc"] = alterEgoPoint.English;
				model["alterego_points"][alterEgoPoint.Id - 1]["jadesc"] = alterEgoPoint.Japanese;

				alterEgoPoint.Id = 0;
			}

			model["alterego_points"].RemoveAll(alterEgoPoint => alterEgoPoint.Id == 0);

			foreach (var mount in model["mounts"]) {
				mount["prefix"] = "/mount";
			}

			success = true;
		} finally {
			DisplayResult(success);
		}
	}

	private static void WriteData() {
		foreach (var pair in model) {
			Extract(pair.Key, IgnoreStrings.TryGetValue(pair.Key, out var ignore) ? ignore : []);
		}

		if (UpdateResourcesRepo) {
			return;
		}

		var manifest = new XDocument(new XDeclaration("1.0", "utf-8", null), new XElement("manifest"));

		foreach (var pair in model) {
			var element = new XElement("file") {
				Value = pair.Key,
			};
			manifest.Root.Add(element);
		}

		manifest.Root.ReplaceNodes(manifest.Root.Elements().OrderBy(e => e.Value));
		manifest.Save(Path.Combine(OutDir, "resources", "manifest.xml"));
	}

	private static void Initialize(string[] args) {
		UpdateResourcesRepo = args.Contains("--update-repo") || args.Contains("-r");

		InitializeBaseDirectory(args);
		DisplayMessage($"  -> {FfxiDir}");

		InitializeOutDirectory(args);
		DisplayMessage($"  -> {OutDir}");
	}

	private static void InitializeBaseDirectory(string[] args) {
		DisplayMessage("Locating Final Fantasy XI installation directory...");

		var message = (string) null;
		try {
			var windows = OperatingSystem.IsWindows();
			if (windows) {
				using var hklm = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, RegistryView.Registry32);
				using var key = (hklm.OpenSubKey("SOFTWARE\\PlayOnlineUS\\InstallFolder") ?? hklm.OpenSubKey("SOFTWARE\\PlayOnline\\InstallFolder")) ?? hklm.OpenSubKey("SOFTWARE\\PlayOnlineEU\\InstallFolder");
				FfxiDir = key?.GetValue("0001") as string;
			} else {
				FfxiDir = args.FirstOrDefault(arg => arg[0] != '-');
			}

			if (FfxiDir == null) {
				message = windows ? "Unable to locate Final Fantasy XI installation." : "No path provided";
			} else if (!Directory.Exists(FfxiDir)) {
				message = $"Path \"{FfxiDir}\" not found.";
			} else if (!File.Exists(Path.Combine(FfxiDir, "FTABLE.DAT"))) {
				message = $"Path \"{FfxiDir}\" is not a valid FFXI path.";
			}
		} catch {
			message = "Could not determine Final Fantasy XI installation.";
		} finally {
			var success = message is null;
			DisplayResult(success);
			if (!success) {
				DisplayMessage(message);
				Environment.Exit(1);
			}
		}
	}

	private static void InitializeOutDirectory(string[] args) {
		DisplayMessage("Setting output directory...");

		var message = (string) null;
		try {
			var outIndex = args.IndexOf("--out") ?? args.IndexOf("-o");
			if (outIndex == null) {
				OutDir = Directory.GetCurrentDirectory();
				return;
			}

			if (outIndex == args.Length - 1) {
				message = "No output directory provided.";
				return;
			}

			OutDir = args[outIndex.Value + 1];
			if (!UpdateResourcesRepo) {
				Directory.CreateDirectory(OutDir);
				return;
			}

			if (!Directory.Exists(OutDir)) {
				message = "Specified repository directory does not exist.";
			}
		} catch {
			message = "Could not determine output directory.";
		} finally {
			var success = message is null;
			DisplayResult(success);
			if (!success) {
				DisplayMessage(message);
				Environment.Exit(1);
			}
		}
	}

	private static void Extract(string name, string[] ignore) {
		DisplayMessage($"Generating files for {name}...");

		try {
			ignore ??= [];

			var entries = model[name].Where(obj => HasValidName(ignore, obj)).ToImmutableArray();

			if (UpdateResourcesRepo) {
				LuaFile.Write(OutDir, name, entries);
			} else {
				LuaFile.Write(Path.Combine(OutDir, "resources", "lua"), name, entries);
				var xml = new XDocument(new XDeclaration("1.0", "utf-8", null), new XElement(name));
				foreach (var obj in entries) {
					var xmlelement = new XElement("o");
					foreach (var pair in obj) {
						//TODO: Level dictionaries are currently messed up on XML output
						if (pair.Key.StartsWith('_')) {
							continue;
						}

						if (pair.Value is not string && pair.Value is IEnumerable) {
							xmlelement.SetAttributeValue(pair.Key, LuaAttribute.MakeValue(pair.Value));
						} else {
							xmlelement.SetAttributeValue(pair.Key, pair.Value);
						}
					}

					xml.Root.Add(xmlelement);
				}
				xml.Root.ReplaceNodes(xml.Root.Elements().OrderBy(e => (uint) ((int?) e.Attribute("id") ?? 0)));
				xml.Save(Path.Combine(OutDir, "resources", "xml", FormattableString.Invariant($"{name}.xml")));
			}
		} catch {
			DisplayError();
			throw;
		}

		DisplaySuccess();
	}

	private static void ApplyFixes() {
		DisplayMessage("Applying fixes...");
		try {
			using var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("ResourceExtractor.fixes.xml");
			var fixes = XDocument.Load(stream);

			foreach (var fixset in fixes.Root.Elements()) {
				if (!model.TryGetValue(fixset.Name.LocalName, out var data)) {
					data = [];
					model[fixset.Name.LocalName] = data;
				}

				var update = fixset.Element("update");
				if (update != null) {
					foreach (var fix in update.Elements()) {
						var id = Int32.Parse(fix.Attribute("id").Value);

						var element = data.SingleOrDefault(entry => entry.Id == id);
						if (element is null) {
							var entry = new ModelObject(id);

							foreach (var attr in fix.Attributes().Where(attribute => attribute.Name.LocalName is not "id")) {
								entry[attr.Name.LocalName] = attr.Value.Parse();
							}

							data.Add(entry);
							continue;
						}

						foreach (var attr in fix.Attributes()) {
							element[attr.Name.LocalName] = attr.Value.Parse();
						}
					}
				}

				var remove = fixset.Element("remove");
				if (remove == null) {
					continue;
				}

				foreach (var fix in remove.Elements()) {
					data.RemoveAll(entry => entry.Id == Int32.Parse(fix.Attribute("id").Value));
				}
			}
		} catch {
			DisplayError();
			throw;
		}

		DisplaySuccess();
	}

	private static void LoadItemData() {
		model["items"] = [];

		try {
			DisplayMessage("Loading item data...");

			var ids = new[] {
				(0x0049, 0x0004), // General
				(0x004A, 0x0005), // Usable
				(0x004D, 0x0008), // Automaton
				(0x004C, 0x0007), // Armor 1
				(0x004B, 0x0006), // Weapons
				(0x005B, 0x0009), // Gil
				(0xD974, 0xD8FC), // Armor 2
				(0xD973, 0xD8FB), // Maze
				(0xD976, 0xD8FE), // Instincts
				(0xD977, 0xD8FF), // General 2
				(0xD97B, 0xD903), // General 3
				(0xD975, 0xD8FD), // Monstrosity
				(0xD978, 0xD900), // RoE Objectives
				(0xD979, 0xD901), // RoE Categories
			};

			foreach (var (en, ja) in ids) {
				using var streamEn = File.Open(GetPath(en), FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
				using var streamJa = File.Open(GetPath(ja), FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
				ResourceParser.ParseItems(streamEn, streamJa);
			}
		} finally {
			DisplayResult(model["items"].Count != 0);
		}
	}

	private static void LoadMainData() {
		DisplayMessage("Loading main data stream...");
		try {
			using var file = File.OpenRead(GetPath(0x0051));
			ResourceParser.ParseMainStream(file);
		} catch {
			DisplayError();
			throw;
		}

		DisplaySuccess();
	}

	private static void LoadBlueMagicData() {
		DisplayMessage("Loading blue magic data...");
		try {
			using var blueMagic = File.OpenRead(GetPath(0x005A));
			ResourceParser.ParseBlueMagic(blueMagic);
		} catch {
			DisplayError();
			throw;
		}

		DisplaySuccess();
	}

	private static void ParseStringTables() {
		foreach (var pair in DatLut) {
			Console.WriteLine("Loading {0} fields...", pair.Key);
			ParseFields(pair.Key);
		}
	}

	private static void ParseFields(string name) {
		var result = false;

		try {
			ModelObject[] parsed = null;

			foreach (var filepair in DatLut[name]) {
				using var stream = File.OpenRead(GetPath(filepair.Key));
				var single = DatParser.Parse(stream, filepair.Value);
				if (parsed == null) {
					parsed = [.. single];
					continue;
				}

				foreach (var (parsedEntry, singleEntry) in parsed.Zip(single)) {
					parsedEntry.Merge(singleEntry);
				}
			}

			if (parsed == null) {
				throw new InvalidDataException($"Could not parse data for field \"{name}\".");
			}

			if (model[name].Count > 0) {
				foreach (var obj in model[name]) {
					obj.Merge(parsed[obj.Id]);
				}
			} else {
				for (var i = 0; i < parsed.Length; ++i) {
					var obj = new ModelObject(i);

					obj.Merge(parsed[i]);

					model[name].Add(obj);
				}
			}

			result = true;
		} finally {
			DisplayResult(result);
		}
	}

	private static readonly IDictionary<string, string[]> IgnoreStrings = new Dictionary<string, string[]> {
		["buffs"] = ["(None)", "(Imagery)"],
		["titles"] = ["0"],
		["zones"] = ["none"]
	};

	public static bool IsValidObject(string name, ModelObject obj) =>
		HasValidName(IgnoreStrings.TryGetValue(name, out var value) ? value : [], obj);

	private static bool HasValidName(string[] ignore, ModelObject res) =>
		new[] { res.English, res.Japanese }.All(value => value is null || value is string str && !(ignore.Contains(str) || str is "" || str[0] is '.' or '0' or ' ' or '\n' or '#'));

	private static void ExtractMaps() {
		DisplayMessage("Extracting map data...");
		if (!OperatingSystem.IsWindowsVersionAtLeast(7)) {
			DisplayError("Map extraction currently only works on Windows 7 and higher.");
			return;
		}

		try {
			MapParser.Extract(OutDir);
			DisplaySuccess();
		} catch {
			DisplayError();
		}
	}

	public static string GetPath(int id) {
		var ftable = Path.Combine(FfxiDir, "FTABLE.DAT");

		using var fstream = File.OpenRead(ftable);
		fstream.Position = id * 2;
		var file = fstream.ReadByte() | fstream.ReadByte() << 8;
		return Path.Combine(FfxiDir, "ROM",
			String.Format(CultureInfo.InvariantCulture, "{0}", file >> 7),
			String.Format(CultureInfo.InvariantCulture, "{0}.DAT", file & 0x7F));
	}

	public static void DisplayMessage(string message) {
		Console.WriteLine(message);
	}

	public static void DisplayMessage(string message, ConsoleColor color) {
		var backupColor = Console.ForegroundColor;
		Console.ForegroundColor = color;
		Console.WriteLine(message);
		Console.ForegroundColor = backupColor;
	}

	public static void DisplayError(string message = null) {
		DisplayResult("Error!", ConsoleColor.Red);
		if (message != null) {
			Console.WriteLine();
			DisplayMessage($"  {message}", ConsoleColor.Red);
			Console.WriteLine();
		}
	}

	public static void DisplaySuccess() {
		DisplayResult("Done!", ConsoleColor.Green);
	}

	public static void DisplayResult(bool success) {
		if (success) {
			DisplaySuccess();
		} else {
			DisplayError();
		}
	}

	private static void DisplayResult(string result, ConsoleColor color) {
		Console.CursorTop -= 1;
		Console.CursorLeft = Console.BufferWidth - result.Length - 2;
		DisplayMessage($"[{result}]", color);
	}
}
