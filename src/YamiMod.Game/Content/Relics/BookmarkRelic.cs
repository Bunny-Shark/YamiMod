using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Relics;

namespace YamiMod.Game.Content.Relics;

/// <summary>普通遗物·书签：战斗开始抽 1 张牌（角色设计 §5）。</summary>
[Pool(typeof(Pools.YamiRelicPool))]
public sealed class BookmarkRelic : YamiRelicModel
{
    public override RelicRarity Rarity => RelicRarity.Common;

    public override List<(string, string)> Localization => new()
    {
        ($"{ModEntry.ModId.ToUpperInvariant()}-BOOKMARK_RELIC.title", "书签"),
        ($"{ModEntry.ModId.ToUpperInvariant()}-BOOKMARK_RELIC.description", "战斗开始时，抽 1 张牌。")
    };
}
