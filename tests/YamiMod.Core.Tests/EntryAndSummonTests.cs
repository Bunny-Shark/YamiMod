using YamiMod.Core.Identifiers;
using YamiMod.Core.Models;
using YamiMod.Core.Rules;
using YamiMod.Core.State;
using Xunit;

namespace YamiMod.Core.Tests;

public class EntryAndSummonTests
{
    [Fact]
    public void EntryAmbush_IsFixedTenAndTargetsTheGivenEnemy()
    {
        var target = new CombatEntityId(5);

        var request = EntryAmbushRules.BuildRequest(target, playId: "entry-1");

        Assert.Equal(DamageKind.EntryAmbush, request.Kind);
        Assert.Equal(10, request.BaseDamage);
        Assert.Equal(target, request.Targets.Single());
        Assert.Equal("entry-1", request.PlayId);
    }

    [Fact]
    public void SummonDamage_SingleTargetSummon_UsesLowestHpEnemy()
    {
        var state = new YamiCombatState();
        state.AddSummon(new SummonState("clay", DamagePerTurn: 4, TurnsRemaining: 3, HitsAll: false));

        var enemies = new[]
        {
            new EnemyState(new CombatEntityId(1), 50),
            new EnemyState(new CombatEntityId(2), 20)
        };

        var requests = SummonDamageRules.BuildRequests(state, enemies);

        var request = Assert.Single(requests);
        Assert.Equal(DamageKind.Summon, request.Kind);
        Assert.Equal(4, request.BaseDamage);
        Assert.Equal(new CombatEntityId(2), request.Targets.Single());
    }

    [Fact]
    public void SummonDamage_HitsAll_ExpandsToEveryEnemy()
    {
        var state = new YamiCombatState();
        state.AddSummon(new SummonState("giant", DamagePerTurn: 8, TurnsRemaining: 2, HitsAll: true));

        var enemies = new[]
        {
            new EnemyState(new CombatEntityId(1), 50),
            new EnemyState(new CombatEntityId(3), 30),
            new EnemyState(new CombatEntityId(2), 40)
        };

        var requests = SummonDamageRules.BuildRequests(state, enemies);

        var request = Assert.Single(requests);
        Assert.Equal(3, request.Targets.Count);
        Assert.Equal(new[] { 1, 2, 3 }, request.Targets.Select(id => id.Value));
    }

    [Fact]
    public void ExpiredSummons_AreNotEmitted()
    {
        var state = new YamiCombatState();
        state.AddSummon(new SummonState("expired", DamagePerTurn: 4, TurnsRemaining: 0, HitsAll: false));

        var enemies = new[] { new EnemyState(new CombatEntityId(1), 50) };

        Assert.Empty(SummonDamageRules.BuildRequests(state, enemies));
    }
}
