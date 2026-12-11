using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Relics;

namespace YamiMod.Game.Content.Relics;

/// <summary>稀有遗物·限制器解除：战斗开始黑暗 +2；进入暗堕时全体 8 伤。</summary>
[Pool(typeof(Pools.YamiRelicPool))]
public sealed class LimiterReleaseRelic : YamiRelicModel
{
    public override RelicRarity Rarity => RelicRarity.Rare;

    public override List<(string, string)> Localization => new()
    {
        ($"{ModEntry.ModId.ToUpperInvariant()}-LIMITER_RELEASE_RELIC.title", "限制器解除"),
        ($"{ModEntry.ModId.ToUpperInvariant()}-LIMITER_RELEASE_RELIC.description", "战斗开始时获得 2 点黑暗；进入暗堕时对所有敌人造成 8 点伤害。")
    };
}
