using YamiMod.Core.Commands;
using YamiMod.Core.Rules;
using Xunit;

namespace YamiMod.Core.Tests;

public class ExhaustionTests
{
    [Fact]
    public void ExhaustionReducesNextDrawOnce()
    {
        var state = TestStates.AtDarkness(0);
        state.ExhaustionPending = true;

        Assert.Equal(4, ExhaustionRules.DrawCount(state, baseDraw: 5));
        Assert.False(state.ExhaustionPending);
        Assert.Equal(5, ExhaustionRules.DrawCount(state, baseDraw: 5));
    }

    [Fact]
    public void MultipleGrantsDoNotStack()
    {
        var state = TestStates.AtDarkness(0);
        state.ExhaustionPending = true;
        state.ExhaustionPending = true;

        Assert.Equal(4, ExhaustionRules.DrawCount(state, baseDraw: 5));
    }

    [Theory]
    [InlineData(0, 5)]
    [InlineData(1, 4)]
    [InlineData(2, 3)]
    [InlineData(10, 0)]
    public void VoidCursesSubtractPerCard(int voidCurses, int expected)
    {
        var state = TestStates.AtDarkness(0);

        Assert.Equal(expected, ExhaustionRules.DrawCount(state, baseDraw: 5, voidCurses: voidCurses));
    }

    [Fact]
    public void DrawNeverGoesNegative()
    {
        var state = TestStates.AtDarkness(0);
        state.ExhaustionPending = true;

        Assert.Equal(0, ExhaustionRules.DrawCount(state, baseDraw: 0, voidCurses: 3));
    }
}

public class BeginTurnTests
{
    [Fact]
    public void FirstTurn_DrawsFive()
    {
        var state = TestStates.AtDarkness(2);

        var result = BeginTurnCommand.Execute(state);

        Assert.Equal(1, state.TurnNumber);
        Assert.Equal(5, result.DrawCount);
        Assert.False(result.ExhaustionConsumed);
    }

    [Fact]
    public void Exhaustion_IsConsumedOnTheNextDrawOnly()
    {
        var state = TestStates.AtDarkness(0);
        state.ExhaustionPending = true;

        var first = BeginTurnCommand.Execute(state);
        var second = BeginTurnCommand.Execute(state);

        Assert.True(first.ExhaustionConsumed);
        Assert.Equal(4, first.DrawCount);
        Assert.False(second.ExhaustionConsumed);
        Assert.Equal(5, second.DrawCount);
    }

    [Fact]
    public void TurnStart_ResetsPerTurnTriggers()
    {
        var state = TestStates.AtDarkness(0);
        state.Turn.AttacksPlayed = 3;
        state.Turn.DarknessDownTriggered = true;

        BeginTurnCommand.Execute(state);

        Assert.Equal(0, state.Turn.AttacksPlayed);
        Assert.False(state.Turn.DarknessDownTriggered);
    }
}
