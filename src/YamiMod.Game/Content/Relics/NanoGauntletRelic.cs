using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Relics;

namespace YamiMod.Game.Content.Relics;

/// <summary>普通遗物·纳米拳套：每回合第一张攻击牌 +2 武装加成（角色设计 §5）。</summary>
[Pool(typeof(Pools.YamiRelicPool))]
public sealed class NanoGauntletRelic : YamiRelicModel
{
    public override RelicRarity Rarity => RelicRarity.Common;

    public override List<(string, string)> Localization => new()
    {
        ($"{ModEntry.ModId.ToUpperInvariant()}-NANO_GAUNTLET_RELIC.title", "纳米拳套"),
        ($"{ModEntry.ModId.ToUpperInvariant()}-NANO_GAUNTLET_RELIC.description", "每回合第一张攻击牌获得 2 点武装加成。")
    };
}
