using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using System.Xml.Linq;
using Microsoft.Win32;
using ResourceExtractor.Serializers;

namespace ResourceExtractor;

internal class Program {
	private static dynamic model;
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
		"item_descriptions",
		"spell_descriptions",
		"blue_magic_descriptions",
		"weapon_skill_descriptions",
		"job_ability_descriptions",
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
			[0xD9B5] = new() {
				[0] = "endesc",
			},
			[0xD93D] = new() {
				[0] = "jadesc",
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
				[6] = "endesc",
			},
			[0xD917] = new() {
				[0] = "id_ja",
				[1] = "ja",
				[2] = "jadesc",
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
		["command_descriptions"] = new() {
			[0xD987] = new() {
				[0] = "en",
			},
			[0xD90F] = new() {
				[0] = "ja",
			},
		},
		["spell_descriptions"] = new() {
			[0xD9B6] = new() {
				[0] = "endesc",
			},
			[0xD93E] = new() {
				[0] = "jadesc",
			},
		},
		["blue_magic_descriptions"] = new() {
			[0xD985] = new() {
				[0] = "en",
			},
			[0xD90D] = new() {
				[0] = "ja",
			},
		},
		["trust_interactions"] = new() {
			[0xD98D] = new() {
				[0] = "en",
			},
			[0xD915] = new() {
				[0] = "ja",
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

			model = new ModelObject();
			foreach (var category in categories) {
				model[category] = new List<dynamic>();
			}
			foreach (var pair in DatLut) {
				model[pair.Key] = new List<dynamic>();
			}

			ResourceParser.Initialize(model);

			LoadItemData(); // Items, Monstrosity
			LoadMainData(); // Abilities, Spells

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
			foreach (var buff in model.buffs) {
				if (buff.ContainsKey("ja")) {
					buff.jal = buff.ja;
				}
			}

			// Populate ability recast table with proper names
			foreach (var recast in model.ability_recasts) {
				foreach (var action in model.actions) {
					if (recast.id != action.recast_id) {
						continue;
					}

					recast.en = action.en;
					recast.ja = action.ja;
					break;
				}
			}

			// Trust party member name defaults:
			foreach (var spell in model.spells) {
				if (!(spell.ContainsKey("type") && spell.type == MagicType.Trust && spell.ContainsKey("en"))) {
					continue;
				}

				spell.party_name = CultureInfo.InvariantCulture.TextInfo.ToTitleCase(spell.en).Replace(" (UC)", "").Replace(" II", "").Replace(" ", "");
			}

			// Add categories to key items and synchronize IDs between languages for key items
			var category = "";
			var keyItems = new Dictionary<int, dynamic>();
			for (var i = model.key_items.Count - 1; i >= 0; --i) {
				dynamic ki = model.key_items[i];
				if (ki.en.StartsWith("-")) {
					category = ki.en.Substring(1);
				} else if (ki.id_en != 0) {
					dynamic en = keyItems.TryGetValue(ki.id_en, out dynamic entry_en) ? entry_en : new ModelObject();
					en.id = ki.id_en;
					en.en = ki.en;
					en.category = category;
					if (ki.ContainsKey("endesc")) {
						en.endesc = ki.endesc;
					}
					if (ki.ContainsKey("jadesc")) {
						en.jadesc = ki.jadesc;
					}
					keyItems[en.id] = en;
				}

				if (ki.id_ja != 0) {
					dynamic ja = keyItems.TryGetValue(ki.id_ja, out dynamic entry_ja) ? entry_ja : new ModelObject();
					ja.id = ki.id_ja;
					ja.ja = ki.ja;
					ja.category = category;
					keyItems[ki.id_ja] = ja;
				}
			}
			model.key_items = keyItems.Values.OrderBy(key_item => key_item.id).ToArray();

			// The AH sorting value is the resource ID/Subtype for automaton items
			foreach (var item in model.items) {
				if (item.category == "Automaton") {
					item.subtype = item._sort;
				}
			}

			// Move item descriptions into separate table
			model.item_descriptions = new List<dynamic>();
			foreach (var item in model.items) {
				dynamic description = new ModelObject();
				description.id = item.id;
				description.en = item.ContainsKey("endesc") ? item.endesc : null;
				description.ja = item.ContainsKey("jadesc") ? item.jadesc : null;

				item.endesc = null;
				item.jadesc = null;

				model.item_descriptions.Add(description);
			}

			var ammoSlot = 8;
			var corJobFlag = 1 << 17;
			var rangeSlotSkills = new Dictionary<uint, string>() {
				[25] = "Archery",
				[26] = "Marksmanship",
				[48] = "Fishing",
			};
			foreach (var item in model.items) {
				if (!item.ContainsKey("slots") || !item.ContainsKey("skill") || !rangeSlotSkills.ContainsKey(item.skill)) {
					continue;
				}

				var skill = rangeSlotSkills[item.skill];
				var ammo = item.slots == ammoSlot;
				if (skill == "Archery") {
					if (ammo) {
						item.ammo_type = "Arrow";
					} else {
						item.range_type = "Bow";
					}
				} else if (skill == "Marksmanship") {
					if (ammo) {
						if (item.ja.Contains("ブレット") || item.en.Contains("Bullet")) {
							item.ammo_type = "Bullet";
						} else if (item.ja.Contains("シェル") || item.en.Contains("Shell")) {
							item.ammo_type = "Shell";
						} else if (item.ja.Contains("ボルト") || item.en.Contains("Bolt")) {
							item.ammo_type = "Bolt";
						}
					} else {
						if (item.delay >= 700 && item.delay < 999) {
							item.range_type = "Cannon";
						} else if (item.delay > 450 || (item.jobs & corJobFlag) == corJobFlag) {
							item.range_type = "Gun";
						} else {
							item.range_type = "Crossbow";
						}
					}
				} else if (skill == "Fishing") {
					if (ammo) {
						item.ammo_type = "Bait";
					} else {
						item.range_type = "Fishing Rod";
					}
				}
			}

			// Move item grammar into separate table
			model.items_grammar = new List<dynamic>();
			foreach (var item in model.items) {
				if (item.en != "." && (item.id < 29681 || item.id > 29693)) {
					dynamic grammar = new ModelObject();
					grammar.id = item.id;
					grammar.plural = item.enlp;
					grammar.article = item.art;

					item.art = null;
					item.enlp = null;

					model.items_grammar.Add(grammar);
				}
			}

			// Fill in linked auto-translate names
			foreach (var at in model.auto_translates) {
				if (!at.en.StartsWith("@")) {
					continue;
				}

				var id = Int32.Parse(at.en.Substring(2), NumberStyles.HexNumber);

				var key = (char) at.en[1] switch {
					'A' => "zones",
					'C' => "spells",
					'J' => "jobs",
					'Y' => "actions",
					_ => throw new InvalidDataException(String.Format("Unknown auto-translate code: {0}", at.en)),
				};
				dynamic item = null;
				foreach (var i in model[key]) {
					if (i.id != id) {
						continue;
					}

					item = i;
					break;
				}

				if (item != null) {
					at.en = item.en;
					at.ja = item.ja;
				} else {
					//throw new InvalidDataException(string.Format("Unknown auto-translate ID for {0}: {1}", key, id));
				}
			}

			// Split abilities into categories
			foreach (var action in model.actions) {
				// Weapon skill
				if (action.id >= 0x0000 && action.id < 0x0200) {
					action.monster_level = null;
					action.mp_cost = null;
					action.recast_id = null;
					action.tp_cost = null;
					action.type = null;

					model.weapon_skills.Add(action);
				}
				// Job ability
				else if (action.id >= 0x0200 && action.id < 0x0600) {
					action.id -= 0x0200;

					action.monster_level = null;

					model.job_abilities.Add(action);
				}
				// Job traits
				else if (action.id >= 0x0600 && action.id < 0x0700) {
					action.id -= 0x0600;

					action.monster_level = null;
					action.mp_cost = null;
					action.prefix = null;
					action.recast_id = null;
					action.tp_cost = null;
					action.type = null;

					model.job_traits.Add(action);
				}
				// Monstrosity
				else if (action.id >= 0x0700) {
					// Monster skills start at 256
					action.id -= 0x0600;

					action.mp_cost = null;
					action.recast_id = null;
					action.type = null;

					model.monster_skills.Add(action);
				}
			}
			model.actions = null;


			// Shift monster abilities up by 0x100
			foreach (var monsterAbility in model.monster_abilities) {
				monsterAbility.id += 0x100;
			}

			// Split merit point names/descriptions and filter garbage values
			foreach (var meritPoint in model.merit_points) {
				// The first 64 entries contain the category names
				if (meritPoint.id < 0x40 || meritPoint.en.StartsWith("Meripo")) {
					meritPoint.id = 0;
					continue;
				}

				// Uneven entries contain the descriptions for the previous entry
				if (meritPoint.id % 2 != 1) {
					continue;
				}

				model.merit_points[meritPoint.id - 1].endesc = meritPoint.en;
				model.merit_points[meritPoint.id - 1].jadesc = meritPoint.ja;

				meritPoint.id = 0;
			}

			((List<dynamic>) model.merit_points).RemoveAll(meritPoint => meritPoint.id == 0);

			// Split job point names/descriptions and filter garbage values
			foreach (var jobPoint in model.job_points) {
				// The first 64 entries contain the category names
				if (jobPoint.id < 0x40 || jobPoint.en == "カテゴリー名" || jobPoint.en == "ヘルプ文") {
					jobPoint.id = 0;
					continue;
				}

				// Uneven entries contain the descriptions for the previous entry
				if (jobPoint.id % 2 != 1) {
					continue;
				}

				model.job_points[jobPoint.id - 1].endesc = jobPoint.en;
				model.job_points[jobPoint.id - 1].jadesc = jobPoint.ja;

				jobPoint.id = 0;
			}

			((List<dynamic>) model.job_points).RemoveAll(jobPoint => jobPoint.id == 0);

			foreach (var mount in model.mounts) {
				mount.prefix = "/mount";
			}

			// Mark Vana'Bout objectives, identified by a "(VB)"/"(VBD)" name suffix or a plaudits reward in either description page
			foreach (var objective in model.roe_objectives) {
				foreach (var key in new[] { "en", "ja" }) {
					if ((bool) objective.ContainsKey(key) && objective[key] is string name && VanaBoutPattern.IsMatch(name)) {
						objective[key] = VanaBoutPattern.Replace(name, "");
						objective.vb = true;
					}
				}

				foreach (var key in new[] { "endesc", "endesc2" }) {
					if ((bool) objective.ContainsKey(key) && objective[key] is string description && PlauditsPattern.Match(description) is { Success: true } match) {
						objective.plaudits = Int32.Parse(match.Groups[1].Value, CultureInfo.InvariantCulture);
						objective.vb = true;
						break;
					}
				}
			}

			model.spell_descriptions = new List<dynamic>();
			foreach (var spell in model.spells) {
				dynamic description = new ModelObject();
				description.id = spell.id;
				description.en = spell.ContainsKey("endesc") ? spell.endesc : null;
				description.ja = spell.ContainsKey("jadesc") ? spell.jadesc : null;
				model.spell_descriptions.Add(description);
			}

			model.weapon_skill_descriptions = new List<dynamic>();
			model.job_ability_descriptions = new List<dynamic>();
			foreach (var action in model.weapon_skills) {
				dynamic description = new ModelObject();
				description.id = action.id;
				description.en = action.ContainsKey("endesc") ? action.endesc : null;
				description.ja = action.ContainsKey("jadesc") ? action.jadesc : null;
				model.weapon_skill_descriptions.Add(description);
			}
			foreach (var action in model.job_abilities) {
				dynamic description = new ModelObject();
				description.id = action.id;
				description.en = action.ContainsKey("endesc") ? action.endesc : null;
				description.ja = action.ContainsKey("jadesc") ? action.jadesc : null;
				model.job_ability_descriptions.Add(description);
			}

			success = true;
		} finally {
			DisplayResult(success);
		}
	}

	private static void WriteData() {
		foreach (var pair in model) {
			Extract(pair.Key, IgnoreStrings.TryGetValue((string) pair.Key, out var ignore) ? ignore : []);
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

		var message = (string)null;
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
		DisplayMessage("Generating files for " + name + "...");

		try {
			ignore ??= [];

			var entries = ((IList<dynamic>) model[name]).Where(obj => HasValidName(ignore, obj)).ToImmutableArray();
			if (UpdateResourcesRepo) {
				LuaFile.Write(OutDir, name, entries);
			} else {
				LuaFile.Write(Path.Combine(OutDir, "resources", "lua"), name, entries);
				var xml = new XDocument(new XDeclaration("1.0", "utf-8", null), new XElement(name));
				foreach (var obj in entries) {
					var xmlelement = new XElement("o");
					foreach (var pair in obj) {
						//TODO: Level dictionaries are currently messed up on XML output
						if (pair.Key.StartsWith("_")) {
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
				if (!model.ContainsKey(fixset.Name.LocalName)) {
					model[fixset.Name.LocalName] = new List<dynamic>();
				}
				var data = (List<dynamic>) model[fixset.Name.LocalName];

				var update = fixset.Element("update");
				if (update != null) {
					foreach (var fix in update.Elements()) {
						var elements = data.Where(e => e.id == Convert.ToInt32(fix.Attribute("id").Value, CultureInfo.InvariantCulture)).ToList();

						if (!elements.Any()) {
							dynamic el = new ModelObject();

							foreach (var attr in fix.Attributes()) {
								el[attr.Name.LocalName] = attr.Value.Parse();
							}

							data.Add(el);
							continue;
						}

						var element = elements.Single();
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
					data.RemoveAll(x => x.id == Convert.ToInt32(fix.Attribute("id").Value, CultureInfo.InvariantCulture));
				}
			}
		} catch {
			DisplayError();
			throw;
		}

		DisplaySuccess();
	}

	private static void LoadItemData() {
		model.items = new List<dynamic>();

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
			DisplayResult(model.items.Count != 0);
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

	private static void ParseStringTables() {
		foreach (var pair in DatLut) {
			Console.WriteLine("Loading {0} fields...", pair.Key);
			ParseFields(pair.Key);
		}
	}

	private static void ParseFields(string name) {
		var result = false;

		try {
			dynamic[] parsed = null;

			foreach (var filepair in DatLut[name]) {
				using var stream = File.OpenRead(GetPath(filepair.Key));
				var single = DatParser.Parse(stream, filepair.Value);
				if (parsed == null) {
					parsed = single;
					continue;
				}

				for (var i = 0; i < Math.Min(parsed.Length, single.Length); ++i) {
					parsed[i].Merge(single[i]);
				}
			}

			if (parsed == null) {
				throw new InvalidDataException($"Could not parse data for field \"{name}\".");
			}

			if (model[name].Count > 0) {
				foreach (var obj in model[name]) {
					obj.Merge(parsed[obj.id]);
				}
			} else {
				for (var i = 0; i < parsed.Length; ++i) {
					dynamic obj = new ModelObject();
					obj.id = i;

					obj.Merge(parsed[i]);

					model[name].Add(obj);
				}
			}

			if (name == "spell_descriptions" && model.spells != null) {
				foreach (var spell in model.spells) {
					if (spell.id >= 0 && spell.id < parsed.Length) {
						spell.Merge(parsed[spell.id]);
					}
				}
			}

			result = true;
		} finally {
			DisplayResult(result);
		}
	}

	private static readonly Regex VanaBoutPattern = new(@"\s*\(VBD?\)$");
	private static readonly Regex PlauditsPattern = new(@"special reward:\s*(\d+)\s+plaudits", RegexOptions.IgnoreCase);

	private static readonly IDictionary<string, string[]> IgnoreStrings = new Dictionary<string, string[]> {
		["buffs"] = ["(None)", "(Imagery)"],
		["titles"] = ["0"],
		["zones"] = ["none"]
	};

	internal static bool IsValidObject(string name, dynamic obj) =>
		HasValidName(IgnoreStrings.TryGetValue(name, out var value) ? value : [], obj);

	private static bool HasValidName(string[] ignore, ModelObject res) =>
		new[] { "en", "ja" }.All(key => !res.TryGetValue(key, out var value) || value is string str && !(ignore.Contains(str) || str is "" || str[0] is '.' or '0' or ' ' or '\n' or '#'));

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
