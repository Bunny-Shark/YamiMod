using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Relics;

namespace YamiMod.Game.Content.Relics;

/// <summary>罕见遗物·纳米修复：每场前 3 次因卡牌效果降低黑暗时，回复 2 HP。</summary>
[Pool(typeof(Pools.YamiRelicPool))]
public sealed class NanoRepairRelic : YamiRelicModel
{
    public override RelicRarity Rarity => RelicRarity.Uncommon;

    public override List<(string, string)> Localization => new()
    {
        ($"{ModEntry.ModId.ToUpperInvariant()}-NANO_REPAIR_RELIC.title", "纳米修复"),
        ($"{ModEntry.ModId.ToUpperInvariant()}-NANO_REPAIR_RELIC.description", "每场战斗前 3 次因卡牌效果使黑暗下降时，回复 2 点生命。")
    };
}
