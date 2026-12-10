using YamiMod.Core.Rules;
using YamiMod.Core.State;

namespace YamiMod.Core.Commands;

public readonly record struct TurnStartResult(
    int TurnNumber,
    int DrawCount,
    bool ExhaustionConsumed);

/// <summary>
/// 回合开始：重置每回合触发标记，计算抽牌数并消耗虚脱（时序 §4.2）。
/// </summary>
public static class BeginTurnCommand
{
    public static TurnStartResult Execute(
        YamiCombatState state,
        int baseDraw = 5,
        int voidCurses = 0)
    {
        state.TurnNumber++;
        state.Turn.Reset();

        var hadExhaustion = state.ExhaustionPending;
        var draw = ExhaustionRules.DrawCount(state, baseDraw, voidCurses);

        return new TurnStartResult(
            state.TurnNumber,
            draw,
            ExhaustionConsumed: hadExhaustion && !state.ExhaustionPending);
    }
}
