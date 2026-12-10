using YamiMod.Core.Rules;
using YamiMod.Core.State;

namespace YamiMod.Core.Diagnostics;

/// <summary>
/// 开发模式不变量检查。测试环境直接失败；游戏环境记录详细日志（技术设计 §5.2）。
/// </summary>
public static class RuleInvariantChecker
{
    public static IReadOnlyList<string> Validate(YamiCombatState state)
    {
        var issues = new List<string>();

        if (state.Darkness < DarknessRules.Min || state.Darkness > DarknessRules.Max)
        {
            issues.Add($"Darkness out of range: {state.Darkness}");
        }

        if (state.FlightStacks < 0)
        {
            issues.Add($"Flight stacks negative: {state.FlightStacks}");
        }

        if (state.ExitCount > state.EntryCount)
        {
            issues.Add($"ExitCount ({state.ExitCount}) exceeds EntryCount ({state.EntryCount})");
        }

        if (state.IsDarkfall && state.Darkness == 0)
        {
            issues.Add("Darkfall active with zero darkness; exit was not applied");
        }

        return issues;
    }
}
