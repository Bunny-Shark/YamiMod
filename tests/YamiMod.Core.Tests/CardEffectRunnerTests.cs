using YamiMod.Core.Commands;
using YamiMod.Core.Identifiers;
using YamiMod.Core.Models;
using YamiMod.Core.Rules;
using Xunit;

namespace YamiMod.Core.Tests;

public class CardEffectRunnerTests
{
    private static CardDefinition Slash() => new(
        new ContentId("yami.card.slash"), "斩击", "basic", CardType.Attack, "general",
        Cost: 1, Target: CardTargetPolicy.Enemy, Mechanics: Array.Empty<string>(),
        HasDarkfallEntry: true,
        Normal: CardEffect.Of(EffectAction.Damage(6), EffectAction.Darkness(1)),
        Upgraded: CardEffect.Of(EffectAction.Damage(9), EffectAction.Darkness(1)),
        Darkfall: CardEffect.Of(EffectAction.Damage(9)),
        DarkfallUpgraded: CardEffect.Of(EffectAction.Damage(12)));

    private static CardDefinition Defend() => new(
        new ContentId("yami.card.defend"), "防御", "basic", CardType.Skill, "general",
        Cost: 1, Target: CardTargetPolicy.Self, Mechanics: Array.Empty<string>(),
        HasDarkfallEntry: false,
        Normal: CardEffect.Of(EffectAction.Block(5)),
        Upgraded: CardEffect.Of(EffectAction.Block(8)));

    private static CardDefinition Restraint() => new(
        new ContentId("yami.card.restraint"), "自制", "basic", CardType.Skill, "dark",
        Cost: 0, Target: CardTargetPolicy.Self, Mechanics: new[] { "darkfallException" },
        HasDarkfallEntry: false,
        Normal: CardEffect.Of(EffectAction.Darkness(-2), EffectAction.Block(4)),
        Upgraded: CardEffect.Of(EffectAction.Darkness(-3), EffectAction.Block(6)));

    [Fact]
    public void Slash_DamagesAndRaisesDarkness()
    {
        var env = new FakeEnvironment();
        ChangeDarknessCommand.Execute(env.State, 2, TestStates.TestSource);

        var outcome = new CardEffectRunner().Run(
            Slash(), CardVersion.Normal, CardPlayPlan.Normal(1), env);

        Assert.Equal(6, outcome.DamageTotal);
        Assert.Equal(3, env.State.Darkness);
        Assert.False(outcome.DarkfallPendingEntry);
    }

    [Fact]
    public void Slash_GetsIntervalBonusAtHighDarkness()
    {
        var env = new FakeEnvironment();
        ChangeDarknessCommand.Execute(env.State, 8, TestStates.TestSource);

        var outcome = new CardEffectRunner().Run(
            Slash(), CardVersion.Normal, CardPlayPlan.Normal(1), env);

        Assert.Equal(10, outcome.DamageTotal);
        Assert.Equal(10, env.DamageLog[0].Hits[0].AfterWeapon);
    }

    [Fact]
    public void Slash_AtTenTriggersPendingEntry()
    {
        var env = new FakeEnvironment();
        ChangeDarknessCommand.Execute(env.State, 9, TestStates.TestSource);

        var outcome = new CardEffectRunner().Run(
            Slash(), CardVersion.Normal, CardPlayPlan.Normal(1), env);

        Assert.True(outcome.DarkfallPendingEntry);
        Assert.Equal(10, env.State.Darkness);
    }

    [Fact]
    public void Defend_AddsBlock()
    {
        var env = new FakeEnvironment();

        var outcome = new CardEffectRunner().Run(
            Defend(), CardVersion.Normal, CardPlayPlan.Normal(1), env);

        Assert.Equal(5, outcome.BlockAdded);
        Assert.Equal(5, env.BlockAdded);
    }

    [Fact]
    public void RestraintInDarkfall_LowersDarknessWithoutBlockOrExhaust()
    {
        var env = new FakeEnvironment();
        ChangeDarknessCommand.Execute(env.State, 10, TestStates.TestSource);
        DarkfallRules.Enter(env.State);
        ChangeDarknessCommand.Execute(env.State, -4, TestStates.TestSource);

        var outcome = new CardEffectRunner().Run(
            Restraint(), CardVersion.Normal, CardPlayPlan.Restraint(0), env);

        Assert.Equal(CardExecutionMode.DarkfallRestraint, outcome.Mode);
        Assert.Equal(0, outcome.BlockAdded);
        Assert.False(outcome.Exhausted);
        Assert.Equal(0, outcome.DamageTotal);
        Assert.False(env.Exhausted);
    }

    [Fact]
    public void WeaponizedSkill_ReplacesEntireEffect()
    {
        var card = new CardDefinition(
            new ContentId("yami.card.water_blade"), "水刃", "common", CardType.Skill, "creation",
            Cost: 1, Target: CardTargetPolicy.Self, Mechanics: new[] { "exhaust" },
            HasDarkfallEntry: false,
            Normal: CardEffect.Of(EffectAction.Token(2), EffectAction.Exhaust()),
            Upgraded: CardEffect.Of(EffectAction.Token(3), EffectAction.Exhaust()));

        var env = new FakeEnvironment();
        ChangeDarknessCommand.Execute(env.State, 6, TestStates.TestSource);
        DarkfallRules.Enter(env.State);

        var outcome = new CardEffectRunner().Run(
            card, CardVersion.Normal, CardPlayPlan.Weaponized(1), env);

        Assert.Equal(5, outcome.DamageTotal);
        Assert.Equal(0, env.Tokens);
        Assert.True(outcome.Exhausted);
    }

    [Fact]
    public void WeaponizedSkill_IgnoresStrength()
    {
        var env = new FakeEnvironment();
        env.Strength = 5;

        var outcome = new CardEffectRunner().Run(
            Defend(), CardVersion.Normal, CardPlayPlan.Weaponized(1), env);

        Assert.Equal(5, outcome.DamageTotal);
    }

    [Fact]
    public void DarkfallVersion_UsesTheReplacementEffect()
    {
        var env = new FakeEnvironment();
        ChangeDarknessCommand.Execute(env.State, 10, TestStates.TestSource);
        DarkfallRules.Enter(env.State);
        ChangeDarknessCommand.Execute(env.State, -4, TestStates.TestSource);

        var outcome = new CardEffectRunner().Run(
            Slash(), CardVersion.Darkfall, CardPlayPlan.Normal(1), env);

        // 词条值 9，且不再吃通用 +4。
        Assert.Equal(9, outcome.DamageTotal);
    }

    [Fact]
    public void SummonAction_CreatesSummonState()
    {
        var summons = new[] { new SummonSpec("yami.power.summon.clay_doll", 4, 3, false) };
        var card = new CardDefinition(
            new ContentId("yami.card.clay_doll"), "土偶", "uncommon", CardType.Power, "creation",
            Cost: 2, Target: CardTargetPolicy.Self, Mechanics: Array.Empty<string>(),
            HasDarkfallEntry: false,
            Normal: new CardEffect(Array.Empty<EffectAction>(), summons),
            Upgraded: new CardEffect(Array.Empty<EffectAction>(), summons));

        var env = new FakeEnvironment();

        new CardEffectRunner().Run(card, CardVersion.Normal, CardPlayPlan.Normal(2), env);

        var summon = Assert.Single(env.Summons);
        Assert.Equal(4, summon.DamagePerTurn);
        Assert.Equal(3, summon.TurnsRemaining);
        Assert.False(summon.HitsAll);
    }
}
