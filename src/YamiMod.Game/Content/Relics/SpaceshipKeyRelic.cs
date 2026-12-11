using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Relics;

namespace YamiMod.Game.Content.Relics;

/// <summary>罕见遗物·宇宙船钥匙：每回合第一次打出技能牌时抽 1。</summary>
[Pool(typeof(Pools.YamiRelicPool))]
public sealed class SpaceshipKeyRelic : YamiRelicModel
{
    public override RelicRarity Rarity => RelicRarity.Uncommon;

    public override List<(string, string)> Localization => new()
    {
        ($"{ModEntry.ModId.ToUpperInvariant()}-SPACESHIP_KEY_RELIC.title", "宇宙船钥匙"),
        ($"{ModEntry.ModId.ToUpperInvariant()}-SPACESHIP_KEY_RELIC.description", "每回合第一次打出技能牌时，抽 1 张牌。")
    };
}
