using YamiMod.Core.Models;
using YamiMod.Core.Rules;
using YamiMod.Core.State;
using Xunit;

namespace YamiMod.Core.Tests;

public class CardPlayPlanTests
{
    [Fact]
    public void OutsideDarkfall_IsAlwaysNormal()
    {
        var state = TestStates.AtDarkness(9);

        var plan = CardPlayPlan.For(state, CardType.Skill, isRestraint: false, currentCost: 1);

        Assert.Equal(CardExecutionMode.Normal, plan.Mode);
        Assert.Null(plan.ReplacementDamage);
        Assert.False(plan.ExhaustAfterResolution);
    }

    [Fact]
    public void SkillInDarkfall_IsWeaponized()
    {
        var state = TestStates.InDarkfallAt(8);

        var plan = CardPlayPlan.For(state, CardType.Skill, isRestraint: false, currentCost: 1);

        Assert.Equal(CardExecutionMode.Weaponized, plan.Mode);
        Assert.Equal(5, plan.ReplacementDamage);
        Assert.True(plan.ExhaustAfterResolution);
        Assert.True(plan.SkipOriginalConditions);
    }

    [Fact]
    public void PowerInDarkfall_IsWeaponizedAndNotDeployed()
    {
        var state = TestStates.InDarkfallAt(8);

        var plan = CardPlayPlan.For(state, CardType.Power, isRestraint: false, currentCost: 2);

        Assert.Equal(CardExecutionMode.Weaponized, plan.Mode);
        Assert.Equal(7, plan.ReplacementDamage);
        Assert.True(plan.ExhaustAfterResolution);
    }

    [Fact]
    public void AttackInDarkfall_StaysNormal()
    {
        var state = TestStates.InDarkfallAt(8);

        var plan = CardPlayPlan.For(state, CardType.Attack, isRestraint: false, currentCost: 1);

        Assert.Equal(CardExecutionMode.Normal, plan.Mode);
        Assert.Null(plan.ReplacementDamage);
        Assert.False(plan.SkipOriginalConditions);
    }

    [Fact]
    public void RestraintInDarkfall_IsTheException()
    {
        var state = TestStates.InDarkfallAt(8);

        var plan = CardPlayPlan.For(state, CardType.Skill, isRestraint: true, currentCost: 0);

        Assert.Equal(CardExecutionMode.DarkfallRestraint, plan.Mode);
        Assert.Null(plan.ReplacementDamage);
        Assert.False(plan.ExhaustAfterResolution);
        Assert.False(plan.SkipOriginalConditions);
    }

    [Fact]
    public void WeaponizedDamage_UsesCurrentCostSnapshot()
    {
        // 免费打出不改变快照：1 费技能仍然是 5 伤（时序 §5.1）。
        var plan = CardPlayPlan.Weaponized(1);

        Assert.Equal(5, plan.ReplacementDamage);
        Assert.Equal(1, plan.CurrentCostSnapshot);
    }

    [Theory]
    [InlineData(0, 3)]
    [InlineData(1, 5)]
    [InlineData(2, 7)]
    [InlineData(3, 9)]
    public void WeaponizationDamage_Formula(int cost, int expected)
    {
        Assert.Equal(expected, WeaponizationRules.DamageFor(cost));
    }
}
