using YamiMod.Core.Models;
using YamiMod.Core.Rules;
using YamiMod.Core.State;

namespace YamiMod.Core.Commands;

public readonly record struct TurnEndResult(
    int DarknessBefore,
    bool WasDarkfallOnStart,
    int PendingGainApplied,
    bool PendingGainBlocked,
    bool EnteredDarkfall,
    int DecayApplied,
    bool ExitedDarkfall,
    int DarknessAfter);

/// <summary>
/// 回合结束队列中的黑暗部分（时序 §4.5 第 3–5 步）：
/// 汇总允许获得的黑暗 → 入场检查 → 衰减 → 退出检查。
/// 召唤物与遗物伤害由适配层在第 2 步先执行。
/// </summary>
public static class AdvanceTurnEndCommand
{
    public static TurnEndResult Execute(YamiCombatState state, int pendingDarknessGain = 0)
    {
        var before = state.Darkness;
        var wasDarkfall = state.IsDarkfall;
        var applied = 0;
        var blocked = false;

        if (pendingDarknessGain > 0)
        {
            var change = DarknessRules.Change(state, pendingDarknessGain, RuleSource.TurnEnd());
            applied = change.Applied;
            blocked = change.BlockedByDarkfall;
        }

        // 本阶段稍后入场，仍然执行本回合衰减（角色设计 §1.7）。
        var entered = DarkfallRules.Enter(state);

        var decay = 0;
        if (state.IsDarkfall)
        {
            decay = DarkfallRules.DecayPerTurn(state);
            DarknessRules.Change(state, -decay, RuleSource.TurnEnd());
        }

        var exited = false;
        if (state.IsDarkfall && state.Darkness <= 0)
        {
            exited = DarkfallRules.Exit(state);
        }

        return new TurnEndResult(
            before,
            wasDarkfall,
            applied,
            blocked,
            entered,
            decay,
            exited,
            state.Darkness);
    }
}
