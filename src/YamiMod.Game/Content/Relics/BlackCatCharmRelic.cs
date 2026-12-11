using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Relics;

namespace YamiMod.Game.Content.Relics;

/// <summary>普通遗物·黑猫挂饰：每场第一次受击获得 1 层飞行（角色设计 §5）。</summary>
[Pool(typeof(Pools.YamiRelicPool))]
public sealed class BlackCatCharmRelic : YamiRelicModel
{
    public override RelicRarity Rarity => RelicRarity.Common;

    public override List<(string, string)> Localization => new()
    {
        ($"{ModEntry.ModId.ToUpperInvariant()}-BLACK_CAT_CHARM_RELIC.title", "黑猫挂饰"),
        ($"{ModEntry.ModId.ToUpperInvariant()}-BLACK_CAT_CHARM_RELIC.description", "每场战斗第一次受击时，获得 1 层飞行。")
    };
}
