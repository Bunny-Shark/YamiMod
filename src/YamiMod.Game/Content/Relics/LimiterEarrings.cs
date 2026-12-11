using BaseLib.Abstracts;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Relics;

namespace YamiMod.Game.Content.Relics;

/// <summary>
/// 起始遗物：限制器耳饰（战斗开始黑暗 +2）。
///
/// 必须标 [Pool]：BaseLib 用该特性决定把模型加进哪个池，
/// 缺失会在构造时抛 "must be marked with a PoolAttribute"。
/// </summary>
[Pool(typeof(Pools.YamiRelicPool))]
public sealed class LimiterEarrings : CustomRelicModel
{
    public override RelicRarity Rarity => RelicRarity.Starter;
}
