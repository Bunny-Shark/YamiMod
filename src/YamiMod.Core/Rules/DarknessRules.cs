using YamiMod.Core.Models;
using YamiMod.Core.State;

namespace YamiMod.Core.Rules;

public readonly record struct DarknessChange(
    int Requested,
    int Applied,
    int Before,
    int After,
    bool BlockedByDarkfall);

/// <summary>
/// 黑暗值是唯一权威资源，只能通过这里修改（技术设计 §5.1）。
/// </summary>
public static class DarknessRules
{
    public const int Min = 0;
    public const int Max = 10;

    /// <summary>
    /// 暗堕期间的增长直接丢弃：不排队、不补发（角色设计 §1.2、时序 §6.1）。
    /// </summary>
    public static DarknessChange Change(YamiCombatState state, int delta, RuleSource source)
    {
        var before = state.Darkness;

        if (delta > 0 && state.IsDarkfall)
        {
            return new DarknessChange(delta, 0, before, before, BlockedByDarkfall: true);
        }

        var after = Math.Clamp(before + delta, Min, Max);
        state.Darkness = after;
        return new DarknessChange(delta, after - before, before, after, BlockedByDarkfall: false);
    }

    /// <summary>人形：未处于暗堕且黑暗 ≤3（角色设计 §1.9）。</summary>
    public static bool IsHumanForm(YamiCombatState state) =>
        !state.IsDarkfall && state.Darkness <= 3;
}
