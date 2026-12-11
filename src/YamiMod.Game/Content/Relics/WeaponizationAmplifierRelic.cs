using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Relics;

namespace YamiMod.Game.Content.Relics;

/// <summary>罕见遗物·凶器化增幅器：凶器化伤害 +3。</summary>
[Pool(typeof(Pools.YamiRelicPool))]
public sealed class WeaponizationAmplifierRelic : YamiRelicModel
{
    public override RelicRarity Rarity => RelicRarity.Uncommon;

    public override List<(string, string)> Localization => new()
    {
        ($"{ModEntry.ModId.ToUpperInvariant()}-WEAPONIZATION_AMPLIFIER_RELIC.title", "凶器化增幅器"),
        ($"{ModEntry.ModId.ToUpperInvariant()}-WEAPONIZATION_AMPLIFIER_RELIC.description", "凶器化伤害 +3。")
    };
}
