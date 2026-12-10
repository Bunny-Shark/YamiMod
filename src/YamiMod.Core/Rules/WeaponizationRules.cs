using YamiMod.Core.Models;
using YamiMod.Core.State;

namespace YamiMod.Core.Rules;

/// <summary>
/// 凶器化：暗堕中打出技能 / 能力时，用伤害替换原效果（角色设计 §1.3）。
/// </summary>
public static class WeaponizationRules
{
    public const int BaseDamage = 3;
    public const int CostMultiplier = 2;

    /// <summary>只读卡面当前费用，不读本次实际支付的能量（时序 §5.1）。</summary>
    public static int DamageFor(int currentCost) =>
        BaseDamage + (currentCost * CostMultiplier);

    public static bool Applies(YamiCombatState state, CardType type, bool isRestraint) =>
        state.IsDarkfall && !isRestraint && type is CardType.Skill or CardType.Power;
}
