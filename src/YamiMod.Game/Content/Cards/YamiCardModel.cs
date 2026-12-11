using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Entities.Cards;

namespace YamiMod.Game.Content;

/// <summary>
/// 卡牌基类，继承 BaseLib 的 CustomCardModel。
///
/// 为什么用 BaseLib 而不是直接继承 CardModel（2026-12-10 的教训）：
/// 直接继承 CardModel 时，卡牌在牌组界面会全部堆在左上角，
/// 因为缺少 BaseLib 约定的本地化键、卡框材质与升级逻辑。
///
/// autoAdd 必须为 true：它负责把卡牌加入角色卡池。
/// 关闭后会抛 "Card ... is not in any card pool!"，牌组界面卡牌堆在左上角。
/// [Pool] 特性只是显式声明归属，不能替代 autoAdd。
/// </summary>
public abstract class YamiCardModel : CustomCardModel
{
    protected YamiCardModel(
        int baseCost,
        CardType type,
        CardRarity rarity,
        TargetType target)
        : base(baseCost, type, rarity, target, showInCardLibrary: true, autoAdd: true)
    {
    }
}
