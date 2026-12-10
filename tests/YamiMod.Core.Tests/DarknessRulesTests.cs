using YamiMod.Core.Commands;
using YamiMod.Core.Rules;
using Xunit;

namespace YamiMod.Core.Tests;

public class DarknessRulesTests
{
    [Fact]
    public void Change_ClampsAtTen()
    {
        var state = TestStates.AtDarkness(8);

        var change = ChangeDarknessCommand.Execute(state, 15, TestStates.TestSource);

        Assert.Equal(10, change.After);
        Assert.Equal(2, change.Applied);
        Assert.Equal(10, state.Darkness);
    }

    [Fact]
    public void Change_ClampsAtZero()
    {
        var state = TestStates.AtDarkness(3);

        var change = ChangeDarknessCommand.Execute(state, -10, TestStates.TestSource);

        Assert.Equal(0, change.After);
        Assert.Equal(-3, change.Applied);
    }

    [Fact]
    public void Change_IsBlockedInsideDarkfall()
    {
        var state = TestStates.InDarkfallAt(7);

        var change = ChangeDarknessCommand.Execute(state, 3, TestStates.TestSource);

        Assert.True(change.BlockedByDarkfall);
        Assert.Equal(0, change.Applied);
        Assert.Equal(7, state.Darkness);
    }

    [Fact]
    public void Change_AllowsDecreaseInsideDarkfall()
    {
        var state = TestStates.InDarkfallAt(7);

        var change = ChangeDarknessCommand.Execute(state, -2, TestStates.TestSource);

        Assert.False(change.BlockedByDarkfall);
        Assert.Equal(5, state.Darkness);
    }

    [Theory]
    [InlineData(0, true)]
    [InlineData(3, true)]
    [InlineData(4, false)]
    public void IsHumanForm_RequiresLowDarknessAndNoDarkfall(int darkness, bool expected)
    {
        var state = TestStates.AtDarkness(darkness);

        Assert.Equal(expected, DarknessRules.IsHumanForm(state));
    }

    [Fact]
    public void IsHumanForm_FalseInsideDarkfall()
    {
        var state = TestStates.InDarkfallAt(2);

        Assert.False(DarknessRules.IsHumanForm(state));
    }
}
