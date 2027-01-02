using System.Collections.Generic;
using System.Linq;
using ResourceExtractor.Models.Abilities;

namespace ResourceExtractor.Models;

public class AbilityRecast(int id) : Model(id) {
	public static List<Model> Parse(IEnumerable<JobAbility> abilities) =>
		[.. abilities.Where(ability => ability.English is not ".").GroupBy(ability => ability.RecastId).Select(group => {
			if (!Fixes.TryGetValue(group.Key, out var recast)) {
				recast = new(group.Key);
			}

			recast.English ??= group.Single().English;
			recast.Japanese ??= group.Single().Japanese;
			recast.ActionIds = [.. group.Select(ability => ability.Id)];

			return recast;
		}).DistinctBy(recast => recast.Id)];

	[FieldInfo]
	public int[] ActionIds { get; set; }

	private static readonly Dictionary<int, AbilityRecast> Fixes = new() {
		[0] = new(0) { English = "SP Ability", Japanese = "SPアビリティ" },
		[6] = new(6) { English = "Warrior's Charge", Japanese = "ウォリアーチャージ" },
		[10] = new(10) { English = "Rune Enchantment", Japanese = "エンチャントルーン" },
		[12] = new(12) { English = "Cascade", Japanese = "カスケード" },
		[60] = new(60) { English = "Steal", Japanese = "ぬすむ" },
		[69] = new(69) { English = "Accomp./Collab.", Japanese = "アカンプリス/コラボレーター" },
		[101] = new(101) { English = "Stay/Heel/Leave", Japanese = "まってろ/もどれ/かえれ" },
		[102] = new(102) { English = "Sic/Ready", Japanese = "ほんきだせ/しじをさせろ" },
		[126] = new(126) { English = "Unlimited/Double Shot", Japanese = "エンドレスショット/ダブルショット" },
		[173] = new(173) { English = "Blood Pact: Rage", Japanese = "契約の履行:幻術" },
		[174] = new(174) { English = "Blood Pact: Ward", Japanese = "契約の履行:験術" },
		[193] = new(193) { English = "Phantom Roll", Japanese = "ファントムロール" },
		[195] = new(195) { English = "Quick Draw", Japanese = "クイックドロー" },
		[210] = new(210) { English = "Maneuvers", Japanese = "マニューバ" },
		[215] = new(215) { English = "Healing Waltz", Japanese = "ヒーリングワルツ" },
		[216] = new(216) { English = "Sambas", Japanese = "サンバモード" },
		[218] = new(218) { English = "Jigs", Japanese = "ジグモード" },
		[220] = new(220) { English = "Steps", Japanese = "ステップ" },
		[221] = new(221) { English = "Flourishes I", Japanese = "フラリッシュI" },
		[222] = new(222) { English = "Flourishes II", Japanese = "フラリッシュII" },
		[226] = new(226) { English = "Flourishes III", Japanese = "フラリッシュIII" },
		[231] = new(231) { English = "Stratagems", Japanese = "戦術魔道書" },
		[244] = new(244) { English = "Ecl.Attr./Last.Eman.", Japanese = "サークルエンリッチ/エンデュアエマネイト" },
		[254] = new(254) { English = "SP Ability II", Japanese = "SPアビリティII" },
		[255] = new(255) { English = "Ready", Japanese = "しじをさせろ" },
	};
}
