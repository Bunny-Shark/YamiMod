using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models;

namespace YamiMod.Game.Content;

/// <summary>
/// 卡牌基类，继承 BaseLib 的 CustomCardModel。
///
/// 为什么用 BaseLib 而不是直接继承 CardModel（2026-12-10 的教训）：
/// 直接继承 CardModel 时，卡牌在牌堆界面会全部堆在左上角，
/// 因为缺少 BaseLib 约定的本地化键、卡框材质与升级逻辑。
///
/// autoAdd 必须为 true：它负责把卡牌加入角色卡池。
/// 关闭后会抛 "Card ... is not in any card pool!"。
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

    /// <summary>
    /// 这张牌结算后对黑暗值的改变量（角色设计 §3）。
    /// 0 表示不改变。由 CombatLifecyclePatches 统一读取并交给 Core，
    /// 避免每张卡自己写一套增减逻辑。
    /// </summary>
    public virtual int DarknessDelta => 0;

    /// <summary>从卡牌实例取黑暗变化量；非本 mod 的卡返回 0。</summary>
    public static int DarknessDeltaOf(CardModel card) =>
        card is YamiCardModel yami ? yami.DarknessDelta : 0;
}
