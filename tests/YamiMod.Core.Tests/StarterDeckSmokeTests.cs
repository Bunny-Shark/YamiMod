using YamiMod.Core.Commands;
using YamiMod.Core.Identifiers;
using YamiMod.Core.Models;
using YamiMod.Core.Rules;
using Xunit;

namespace YamiMod.Core.Tests;

/// <summary>
/// 起始牌组闭环：从起始黑暗值一路打到入场，验证数值与入场触发。
/// </summary>
public class StarterDeckSmokeTests
{
    private static CardDefinition Slash() => new(
        new ContentId("yami.card.slash"), "斩击", "basic", CardType.Attack, "general",
        Cost: 1, Target: CardTargetPolicy.Enemy, Mechanics: Array.Empty<string>(),
        HasDarkfallEntry: true,
        Normal: CardEffect.Of(EffectAction.Damage(6), EffectAction.Darkness(1)),
        Upgraded: CardEffect.Of(EffectAction.Damage(9), EffectAction.Darkness(1)));

    private static CardDefinition Transform() => new(
        new ContentId("yami.card.transform"), "变身", "basic", CardType.Skill, "dark",
        Cost: 1, Target: CardTargetPolicy.Self, Mechanics: Array.Empty<string>(),
        HasDarkfallEntry: false,
        Normal: CardEffect.Of(EffectAction.Darkness(2), EffectAction.Draw(1)),
        Upgraded: CardEffect.Of(EffectAction.Darkness(3), EffectAction.Draw(1)));

    private static CardDefinition Dash() => new(
        new ContentId("yami.card.dash"), "突进", "common", CardType.Attack, "dark",
        Cost: 1, Target: CardTargetPolicy.Enemy, Mechanics: Array.Empty<string>(),
        HasDarkfallEntry: true,
        Normal: CardEffect.Of(EffectAction.Damage(5), EffectAction.Darkness(2)),
        Upgraded: CardEffect.Of(EffectAction.Damage(6), EffectAction.Darkness(2)),
        Darkfall: CardEffect.Of(EffectAction.Damage(9)));

    private static CardPlayOutcome Play(
        CardEffectRunner runner,
        FakeEnvironment env,
        CardDefinition card) =>
        runner.Run(card, CardVersion.Normal, CardPlayPlan.Normal(card.Cost), env);

    [Fact]
    public void StarterDeck_ReachesDarkfallWithExpectedDamage()
    {
        var env = new FakeEnvironment();
        ChangeDarknessCommand.Execute(env.State, 2, TestStates.TestSource); // 限制器耳饰

        var runner = new CardEffectRunner();

        Play(runner, env, Slash());   // 黑暗 2 → 3
        Play(runner, env, Slash());   // 黑暗 3 → 4
        Play(runner, env, Transform()); // 黑暗 4 → 6
        Play(runner, env, Slash());   // 黑暗 6 → 7
        Play(runner, env, Slash());   // 黑暗 7 → 8
        Play(runner, env, Slash());   // 黑暗 8 → 9
        var last = Play(runner, env, Dash()); // 黑暗 9 → 10

        // 6 + 6 + 8 + 8 + 10 + 9
        Assert.Equal(47, env.DamageLog.Sum(d => d.TotalHpLoss));
        Assert.Equal(1, env.DrawAdded);
        Assert.Equal(10, env.State.Darkness);
        Assert.True(last.DarkfallPendingEntry);
    }

    [Fact]
    public void EntryProducesTheAmbushRequest()
    {
        var env = new FakeEnvironment();
        ChangeDarknessCommand.Execute(env.State, 10, TestStates.TestSource);

        var entered = EnterDarkfallCommand.Execute(env.State);

        Assert.True(entered.Entered);
        Assert.Equal(10, entered.AmbushDamage);
        Assert.True(env.State.IsDarkfall);

        var ambush = EntryAmbushRules.BuildRequest(env.Enemy);
        Assert.Equal(DamageKind.EntryAmbush, ambush.Kind);
    }
}
