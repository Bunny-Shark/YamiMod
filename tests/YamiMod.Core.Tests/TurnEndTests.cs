using YamiMod.Core.Commands;
using Xunit;

namespace YamiMod.Core.Tests;

public class TurnEndTests
{
    [Fact]
    public void NineToTen_EntersAndDecaysInTheSameTurnEnd()
    {
        var state = TestStates.AtDarkness(9);

        var result = AdvanceTurnEndCommand.Execute(state, pendingDarknessGain: 1);

        Assert.True(result.EnteredDarkfall);
        Assert.Equal(3, result.DecayApplied);
        Assert.True(state.IsDarkfall);
        Assert.Equal(7, state.Darkness);
    }

    [Fact]
    public void GainInsideDarkfall_IsBlockedAndNotRepaid()
    {
        var state = TestStates.InDarkfallAt(7);

        var result = AdvanceTurnEndCommand.Execute(state, pendingDarknessGain: 3);

        Assert.True(result.PendingGainBlocked);
        Assert.Equal(0, result.PendingGainApplied);

        // 若 +3 生效，应变成 10 再衰减到 7；被禁止后只衰减到 4。
        Assert.Equal(4, state.Darkness);
    }

    [Fact]
    public void DecayToZero_ExitsAndGrantsExhaustion()
    {
        var state = TestStates.InDarkfallAt(2);

        var result = AdvanceTurnEndCommand.Execute(state);

        Assert.True(result.ExitedDarkfall);
        Assert.False(state.IsDarkfall);
        Assert.Equal(0, state.Darkness);
        Assert.True(state.ExhaustionPending);
    }

    [Fact]
    public void NoEntryBelowTen()
    {
        var state = TestStates.AtDarkness(9);

        var result = AdvanceTurnEndCommand.Execute(state, pendingDarknessGain: 0);

        Assert.False(result.EnteredDarkfall);
        Assert.Equal(9, state.Darkness);
        Assert.False(state.IsDarkfall);
    }

    [Fact]
    public void AbyssCoreMakesDecayTwo()
    {
        var state = TestStates.InDarkfallAt(4);
        state.AbyssCoreDeployed = true;

        AdvanceTurnEndCommand.Execute(state);

        Assert.Equal(2, state.Darkness);
        Assert.True(state.IsDarkfall);
    }
}
