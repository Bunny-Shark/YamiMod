using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Relics;

namespace YamiMod.Game.Content.Relics;

/// <summary>稀有遗物·星球级装甲：暗堕中每回合获得 6 格挡。</summary>
[Pool(typeof(Pools.YamiRelicPool))]
public sealed class PlanetaryArmorRelic : YamiRelicModel
{
    public override RelicRarity Rarity => RelicRarity.Rare;

    public override List<(string, string)> Localization => new()
    {
        ($"{ModEntry.ModId.ToUpperInvariant()}-PLANETARY_ARMOR_RELIC.title", "星球级装甲"),
        ($"{ModEntry.ModId.ToUpperInvariant()}-PLANETARY_ARMOR_RELIC.description", "暗堕中每回合结束时获得 6 点格挡。")
    };
}
