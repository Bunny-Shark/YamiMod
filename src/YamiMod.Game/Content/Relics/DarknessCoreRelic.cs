using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Relics;

namespace YamiMod.Game.Content.Relics;

/// <summary>Boss 遗物·Darkness 核心：暗堕中每回合结束自动攻击生命最低的敌人 10 伤。</summary>
[Pool(typeof(Pools.YamiRelicPool))]
public sealed class DarknessCoreRelic : YamiRelicModel
{
    public override RelicRarity Rarity => RelicRarity.Ancient;

    public override List<(string, string)> Localization => new()
    {
        ($"{ModEntry.ModId.ToUpperInvariant()}-DARKNESS_CORE_RELIC.title", "Darkness 核心"),
        ($"{ModEntry.ModId.ToUpperInvariant()}-DARKNESS_CORE_RELIC.description", "暗堕中每回合结束时，自动攻击生命最低的敌人，造成 10 点伤害。")
    };
}
