using YamiMod.Core.Commands;
using YamiMod.Core.Identifiers;
using YamiMod.Core.Models;
using YamiMod.Core.Rules;
using YamiMod.Core.State;

namespace YamiMod.Core.Tests;

internal static class TestStates
{
    public static readonly RuleSource TestSource =
        RuleSource.Card(new ContentId("yami.card.test"));

    public static YamiCombatState AtDarkness(int darkness)
    {
        var state = new YamiCombatState();
        ChangeDarknessCommand.Execute(state, darkness, TestSource);
        return state;
    }

    /// <summary>构造一个指定黑暗值的暗堕状态（先满值入场，再降下来）。</summary>
    public static YamiCombatState InDarkfallAt(int darkness)
    {
        var state = AtDarkness(DarknessRules.Max);
        DarkfallRules.Enter(state);
        ChangeDarknessCommand.Execute(state, darkness - DarknessRules.Max, TestSource);
        return state;
    }
}
