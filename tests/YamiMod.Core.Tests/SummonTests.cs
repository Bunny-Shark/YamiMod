using YamiMod.Core.Diagnostics;
using YamiMod.Core.Rules;
using YamiMod.Core.State;
using Xunit;

namespace YamiMod.Core.Tests;

public class SummonTests
{
    [Fact]
    public void SummonExpiresAfterListedTurns()
    {
        var state = TestStates.AtDarkness(4);
        state.AddSummon(new SummonState("yami.power.summon.clay_doll", DamagePerTurn: 4, TurnsRemaining: 3, HitsAll: false));

        SummonRules.Tick(state);
        SummonRules.Tick(state);
        Assert.Single(SummonRules.Active(state));

        SummonRules.Tick(state);
        Assert.Empty(SummonRules.Active(state));
        Assert.Empty(state.Summons);
    }
}

public class InvariantTests
{
    [Fact]
    public void FreshState_IsClean()
    {
        Assert.Empty(RuleInvariantChecker.Validate(new YamiCombatState()));
    }

    [Fact]
    public void ExitsCannotExceedEntries()
    {
        var state = TestStates.AtDarkness(5);
        state.ExitCount = 1;

        var issues = RuleInvariantChecker.Validate(state);

        Assert.Contains(issues, i => i.Contains("ExitCount", StringComparison.Ordinal));
    }
}
