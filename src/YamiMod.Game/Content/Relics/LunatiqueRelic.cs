using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Relics;

namespace YamiMod.Game.Content.Relics;

/// <summary>稀有遗物·露娜提克号：回合开始若黑暗 ≥8，获得 1 能量。</summary>
[Pool(typeof(Pools.YamiRelicPool))]
public sealed class LunatiqueRelic : YamiRelicModel
{
    public override RelicRarity Rarity => RelicRarity.Rare;

    public override List<(string, string)> Localization => new()
    {
        ($"{ModEntry.ModId.ToUpperInvariant()}-LUNATIQUE_RELIC.title", "露娜提克号"),
        ($"{ModEntry.ModId.ToUpperInvariant()}-LUNATIQUE_RELIC.description", "回合开始时若黑暗 ≥8，获得 1 点能量。")
    };
}
