using YamiMod.Core.Identifiers;
using YamiMod.Core.Models;
using YamiMod.Core.Rules;
using Xunit;

namespace YamiMod.Core.Tests;

public class DamageRulesTests
{
    private static readonly CombatEntityId Attacker = new(1);
    private static readonly CombatEntityId Target = new(2);

    private static DamageRequest Attack(
        int baseDamage,
        int hits = 1,
        int weaponBonus = 0,
        DamageFlags flags = DamageFlags.None) =>
        new(DamageKind.AttackCard, null, baseDamage, Attacker, new[] { Target }, hits, flags, WeaponBonus: weaponBonus);

    [Fact]
    public void V1_SlashAtHighInterval_IsTen()
    {
        var hit = DamageRules.ResolveHit(
            Attack(6, weaponBonus: 4), new DamageTarget(Target),
            context: new CardPlayContext("play-1"));

        Assert.Equal(10, hit.AfterWeapon);
        Assert.Equal(10, hit.HpLoss);
    }

    [Fact]
    public void V2_SlashAgainstVulnerable_IsFifteen()
    {
        var hit = DamageRules.ResolveHit(
            Attack(6, weaponBonus: 4), new DamageTarget(Target, Vulnerable: true),
            context: new CardPlayContext("play-1"));

        Assert.Equal(15, hit.HpLoss);
    }

    [Fact]
    public void V3_DarkfallSlashIgnoresGenericBonus()
    {
        // 暗堕词条牌：原始伤害已被替换为 9，不再吃通用 +4。
        var hit = DamageRules.ResolveHit(
            Attack(9), new DamageTarget(Target), strength: 2);

        Assert.Equal(11, hit.AfterStrength);
        Assert.Equal(11, hit.HpLoss);
    }

    [Fact]
    public void V4_DarkfallSlashWithFullWeaponBonus()
    {
        var hit = DamageRules.ResolveHit(
            Attack(9, weaponBonus: 4), new DamageTarget(Target),
            strength: 2, context: new CardPlayContext("play-1"));

        Assert.Equal(15, hit.HpLoss);
    }

    [Fact]
    public void V5_ClawAppliesWeaponOnceAcrossHits()
    {
        var decision = DamageRules.Resolve(
            Attack(4, hits: 2, weaponBonus: 4), new DamageTarget(Target),
            context: new CardPlayContext("play-1"));

        Assert.Equal(2, decision.Hits.Count);
        Assert.Equal(8, decision.Hits[0].FinalDamage);
        Assert.Equal(4, decision.Hits[1].FinalDamage);
        Assert.Equal(12, decision.TotalHpLoss);
    }

    [Fact]
    public void V6_AoeAppliesBonusPerTarget()
    {
        var context = new CardPlayContext("play-1");
        var total = 0;

        for (var i = 2; i <= 4; i++)
        {
            var target = new CombatEntityId(i);
            var hit = DamageRules.ResolveHit(
                Attack(4, weaponBonus: 4),
                new DamageTarget(target),
                context: context);
            total += hit.HpLoss;
        }

        Assert.Equal(24, total);
    }

    [Fact]
    public void RandomMultiHit_AppliesPerTargetFirstHit()
    {
        var context = new CardPlayContext("play-1");
        var a = new CombatEntityId(2);
        var b = new CombatEntityId(3);

        var hitA1 = DamageRules.ResolveHit(Attack(2, weaponBonus: 4), new DamageTarget(a), context: context);
        var hitA2 = DamageRules.ResolveHit(Attack(2, weaponBonus: 4), new DamageTarget(a), context: context);
        var hitB1 = DamageRules.ResolveHit(Attack(2, weaponBonus: 4), new DamageTarget(b), context: context);

        Assert.Equal(6, hitA1.FinalDamage);
        Assert.Equal(2, hitA2.FinalDamage);
        Assert.Equal(6, hitB1.FinalDamage);
    }

    [Fact]
    public void V7_WeaponizedIgnoresStrength()
    {
        var request = new DamageRequest(
            DamageKind.Weaponized, null, 5, Attacker, new[] { Target }, 1);

        var hit = DamageRules.ResolveHit(request, new DamageTarget(Target), strength: 5);

        Assert.Equal(5, hit.HpLoss);
        Assert.Equal(5, hit.AfterStrength);
    }

    [Fact]
    public void V13_ThousandBladesIgnoresStrength()
    {
        var request = new DamageRequest(
            DamageKind.AttackCard, null, 21, Attacker, new[] { Target }, 1,
            DamageFlags.IgnoreStrength);

        var hit = DamageRules.ResolveHit(request, new DamageTarget(Target), strength: 5);

        Assert.Equal(21, hit.HpLoss);
    }

    [Fact]
    public void V14_PowerSurgeGetsGenericBonus()
    {
        var hit = DamageRules.ResolveHit(
            Attack(18, weaponBonus: 4), new DamageTarget(Target),
            context: new CardPlayContext("play-1"));

        Assert.Equal(22, hit.HpLoss);
    }

    [Fact]
    public void WeakAppliesBeforeVulnerable_WithFlooring()
    {
        var hit = DamageRules.ResolveHit(
            Attack(10), new DamageTarget(Target, Vulnerable: true),
            attackerWeak: true);

        Assert.Equal(7, hit.AfterWeak);
        Assert.Equal(10, hit.HpLoss);
    }

    [Fact]
    public void IgnoreBlock_SkipsBlockOnly()
    {
        var hit = DamageRules.ResolveHit(
            Attack(6, flags: DamageFlags.IgnoreBlock),
            new DamageTarget(Target, Block: 10));

        Assert.Equal(6, hit.HpLoss);
        Assert.Equal(0, hit.Blocked);
    }

    [Fact]
    public void DoubleVsBlock_DoublesWhenTargetHasBlock()
    {
        var hit = DamageRules.ResolveHit(
            Attack(12, flags: DamageFlags.DoubleVsBlock),
            new DamageTarget(Target, Block: 15));

        Assert.Equal(24, hit.AfterMultiplier);
        Assert.Equal(15, hit.Blocked);
        Assert.Equal(9, hit.HpLoss);
    }

    [Fact]
    public void DoubleVsBlock_DoesNothingWithoutBlock()
    {
        var hit = DamageRules.ResolveHit(
            Attack(12, flags: DamageFlags.DoubleVsBlock),
            new DamageTarget(Target));

        Assert.Equal(12, hit.HpLoss);
    }
}
