using YamiMod.Core.State;

namespace YamiMod.Core.Rules;

/// <summary>
/// 虚脱：只影响下一次基础抽牌，结算后移除，多次获得不叠加（角色设计 §1.4）。
/// </summary>
public static class ExhaustionRules
{
    public const int DrawPenalty = 1;

    /// <summary>
    /// 计算本回合抽牌数并消耗虚脱。虚空诅咒按张计算。
    /// </summary>
    public static int DrawCount(YamiCombatState state, int baseDraw, int voidCurses = 0)
    {
        var draw = baseDraw;

        if (state.ExhaustionPending)
        {
            draw -= DrawPenalty;
            state.ExhaustionPending = false;
        }

        draw -= voidCurses;
        return Math.Max(0, draw);
    }
}
