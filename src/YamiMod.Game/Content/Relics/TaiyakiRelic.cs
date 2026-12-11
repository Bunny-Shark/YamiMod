using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Relics;

namespace YamiMod.Game.Content.Relics;

/// <summary>普通遗物·鲷鱼烧：战斗开始回复 4 HP（角色设计 §5）。</summary>
[Pool(typeof(Pools.YamiRelicPool))]
public sealed class TaiyakiRelic : YamiRelicModel
{
    public override RelicRarity Rarity => RelicRarity.Common;

    public override List<(string, string)> Localization => new()
    {
        ($"{ModEntry.ModId.ToUpperInvariant()}-TAIYAKI_RELIC.title", "鲷鱼烧"),
        ($"{ModEntry.ModId.ToUpperInvariant()}-TAIYAKI_RELIC.description", "战斗开始时，回复 4 点生命。")
    };
}
