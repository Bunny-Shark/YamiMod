using YamiMod.Core.Rules;
using YamiMod.Core.State;

namespace YamiMod.Core.Models;

public enum CardType
{
    Attack,
    Skill,
    Power,
    Curse
}

public enum CardExecutionMode
{
    Normal,
    Weaponized,
    DarkfallRestraint
}

/// <summary>
/// 出牌计划：先决定执行模式，再按最终模式检查条件与目标（技术设计 §8.1）。
/// 凶器化必须跳过原牌条件，因此 <see cref="SkipOriginalConditions"/> 单独标记。
/// </summary>
public sealed record CardPlayPlan(
    CardExecutionMode Mode,
    int CurrentCostSnapshot,
    int? ReplacementDamage,
    bool ExhaustAfterResolution,
    bool SkipOriginalConditions)
{
    public static CardPlayPlan Normal(int cost) =>
        new(CardExecutionMode.Normal, cost, null, false, false);

    public static CardPlayPlan Weaponized(int cost) =>
        new(CardExecutionMode.Weaponized,
            cost,
            WeaponizationRules.DamageFor(cost),
            ExhaustAfterResolution: true,
            SkipOriginalConditions: true);

    public static CardPlayPlan Restraint(int cost) =>
        new(CardExecutionMode.DarkfallRestraint, cost, null, false, false);

    /// <summary>
    /// 判定顺序：暗堕 → 自制例外 → 技能/能力凶器化 → 攻击牌正常结算。
    /// </summary>
    public static CardPlayPlan For(
        YamiCombatState state,
        CardType type,
        bool isRestraint,
        int currentCost)
    {
        if (!state.IsDarkfall)
        {
            return Normal(currentCost);
        }

        if (isRestraint)
        {
            return Restraint(currentCost);
        }

        return type is CardType.Skill or CardType.Power
            ? Weaponized(currentCost)
            : Normal(currentCost);
    }
}
