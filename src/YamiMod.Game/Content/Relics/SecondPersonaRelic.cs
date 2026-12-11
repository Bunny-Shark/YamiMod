using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Relics;

namespace YamiMod.Game.Content.Relics;

/// <summary>罕见遗物·第二人格：每场第一次进入暗堕时抽 3。</summary>
[Pool(typeof(Pools.YamiRelicPool))]
public sealed class SecondPersonaRelic : YamiRelicModel
{
    public override RelicRarity Rarity => RelicRarity.Uncommon;

    public override List<(string, string)> Localization => new()
    {
        ($"{ModEntry.ModId.ToUpperInvariant()}-SECOND_PERSONA_RELIC.title", "第二人格"),
        ($"{ModEntry.ModId.ToUpperInvariant()}-SECOND_PERSONA_RELIC.description", "每场战斗第一次进入暗堕时，抽 3 张牌。")
    };
}
