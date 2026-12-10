using YamiMod.Core.Commands;
using YamiMod.Core.Diagnostics;
using YamiMod.Core.Models;
using YamiMod.Core.Rules;
using Xunit;

namespace YamiMod.Core.Tests;

public class DarkfallTests
{
    [Fact]
    public void Enter_RequiresTen()
    {
        var state = TestStates.AtDarkness(9);

        Assert.False(DarkfallRules.Enter(state));
        Assert.False(state.IsDarkfall);

        ChangeDarknessCommand.Execute(state, 1, TestStates.TestSource);

        Assert.True(DarkfallRules.Enter(state));
        Assert.True(state.IsDarkfall);
        Assert.Equal(1, state.EntryCount);
        Assert.Equal(10, state.Darkness);
    }

    [Fact]
    public void Enter_IsIdempotentWhileActive()
    {
        var state = TestStates.InDarkfallAt(10);

        Assert.False(DarkfallRules.Enter(state));
        Assert.Equal(1, state.EntryCount);
    }

    [Fact]
    public void Exit_ResetsDarknessAndGrantsExhaustion()
    {
        var state = TestStates.InDarkfallAt(4);

        var exited = ExitDarkfallCommand.Execute(state);

        Assert.True(exited);
        Assert.False(state.IsDarkfall);
        Assert.Equal(0, state.Darkness);
        Assert.True(state.ExhaustionPending);
        Assert.Equal(1, state.ExitCount);
    }

    [Fact]
    public void Exit_WithoutDarkfall_DoesNothing()
    {
        var state = TestStates.AtDarkness(5);

        Assert.False(ExitDarkfallCommand.Execute(state));
        Assert.False(state.ExhaustionPending);
        Assert.Equal(0, state.ExitCount);
    }

    [Fact]
    public void Exit_ImmunityIsConsumedOnce()
    {
        var state = TestStates.InDarkfallAt(10);

        Assert.True(ExitDarkfallCommand.Execute(state, ignoreExhaustion: true));
        Assert.False(state.ExhaustionPending);

        ChangeDarknessCommand.Execute(state, 10, TestStates.TestSource);
        Assert.True(DarkfallRules.Enter(state));

        Assert.True(ExitDarkfallCommand.Execute(state));
        Assert.True(state.ExhaustionPending);
    }

    [Fact]
    public void Decay_IsThreeByDefault()
    {
        var state = TestStates.InDarkfallAt(10);

        var result = AdvanceTurnEndCommand.Execute(state);

        Assert.Equal(3, result.DecayApplied);
        Assert.Equal(7, state.Darkness);
        Assert.True(state.IsDarkfall);
    }

    [Fact]
    public void Decay_IsTwoWithAbyssCore()
    {
        var state = TestStates.InDarkfallAt(4);
        state.AbyssCoreDeployed = true;

        var result = AdvanceTurnEndCommand.Execute(state);

        Assert.Equal(2, result.DecayApplied);
        Assert.Equal(2, state.Darkness);
    }

    [Fact]
    public void Invariants_RejectDarkfallAtZero()
    {
        var state = TestStates.InDarkfallAt(10);
        state.Darkness = 0;

        var issues = RuleInvariantChecker.Validate(state);

        Assert.Contains(issues, i => i.Contains("zero darkness", StringComparison.OrdinalIgnoreCase));
    }
}
