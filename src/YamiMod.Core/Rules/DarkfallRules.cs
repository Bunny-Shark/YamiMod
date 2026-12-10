using YamiMod.Core.State;

namespace YamiMod.Core.Rules;

/// <summary>
/// 暗堕的入场、衰减与统一退出（角色设计 §1.2、§1.8；时序 §4.4、§6.3）。
/// </summary>
public static class DarkfallRules
{
    public const int DefaultDecay = 3;
    public const int EntryAmbushDamage = 10;

    /// <summary>入场只在结算边界检查，这里只回答"该不该"。</summary>
    public static bool ShouldEnter(YamiCombatState state) =>
        !state.IsDarkfall && state.Darkness >= DarknessRules.Max;

    public static bool Enter(YamiCombatState state)
    {
        if (!ShouldEnter(state))
        {
            return false;
        }

        state.IsDarkfall = true;
        state.EntryCount++;
        return true;
    }

    /// <summary>深渊之核已部署时每回合 -2，否则 -3。</summary>
    public static int DecayPerTurn(YamiCombatState state) =>
        state.AbyssCoreDeployed ? 2 : DefaultDecay;

    /// <summary>
    /// 统一退出：移除状态 → 黑暗归零 → 施加虚脱 → 计数。
    /// 清零不计为"因卡牌效果降低黑暗"（角色设计 §1.8）。
    /// </summary>
    public static bool Exit(YamiCombatState state, bool ignoreExhaustion = false)
    {
        if (!state.IsDarkfall)
        {
            return false;
        }

        state.IsDarkfall = false;
        state.Darkness = 0;

        if (!ignoreExhaustion)
        {
            state.ExhaustionPending = true;
        }

        state.ExitCount++;
        return true;
    }
}
