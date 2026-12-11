using MegaCrit.Sts2.Core.Entities.Relics;

namespace YamiMod.Game.Content.Relics;

/// <summary>
/// 起始遗物：限制器耳饰（战斗开始黑暗 +2）。
///
/// 必须标 [Pool]：BaseLib 用该特性决定把模型加进哪个池，
/// 缺失会在构造时抛 "must be marked with a PoolAttribute"。
/// </summary>
[BaseLib.Utils.Pool(typeof(Pools.YamiRelicPool))]
public sealed class LimiterEarrings : YamiRelicModel
{
    public override RelicRarity Rarity => RelicRarity.Starter;

    public override List<(string, string)> Localization => new()
    {
        ($"{ModEntry.ModId.ToUpperInvariant()}-LIMITER_EARRINGS.title", "限制器耳饰"),
        ($"{ModEntry.ModId.ToUpperInvariant()}-LIMITER_EARRINGS.description", "战斗开始时，获得 2 点黑暗。")
    };
}
