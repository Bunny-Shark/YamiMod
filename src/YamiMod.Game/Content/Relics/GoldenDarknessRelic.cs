using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Relics;

namespace YamiMod.Game.Content.Relics;

/// <summary>稀有遗物·金色之闇：暗堕中攻击 +2 武装；每场第一次退出暗堕免虚脱。</summary>
[Pool(typeof(Pools.YamiRelicPool))]
public sealed class GoldenDarknessRelic : YamiRelicModel
{
    public override RelicRarity Rarity => RelicRarity.Rare;

    public override List<(string, string)> Localization => new()
    {
        ($"{ModEntry.ModId.ToUpperInvariant()}-GOLDEN_DARKNESS_RELIC.title", "金色之闇"),
        ($"{ModEntry.ModId.ToUpperInvariant()}-GOLDEN_DARKNESS_RELIC.description", "暗堕中攻击牌 +2 武装加成；每场第一次退出暗堕不获得虚脱。")
    };
}
