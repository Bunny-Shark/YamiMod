using YamiMod.Core.Models;

namespace YamiMod.Core.Rules;

/// <summary>
/// 单段伤害管线。顺序固定为：基础 → 力量 → 武装 → 虚弱 → 易伤 →
/// 破甲翻倍 → 飞行 → 格挡 → 生命（伤害管线 §4）。
/// 每一步乘算后立即向下取整。
/// </summary>
public static class DamageRules
{
    public static DamageHit ResolveHit(
        DamageRequest request,
        DamageTarget target,
        int hitIndex = 1,
        int strength = 0,
        bool attackerWeak = false,
        int flightStacks = 0,
        CardPlayContext? context = null)
    {
        var damage = request.BaseDamage;
        var afterStrength = damage;

        if (request.UsesStrength)
        {
            damage += strength;
            afterStrength = damage;
        }

        var weaponApplied = false;
        if (request.Kind == DamageKind.AttackCard
            && context is not null
            && request.WeaponBonus != 0
            && context.TryApplyWeaponBonus(target.Id))
        {
            weaponApplied = true;
            damage += request.WeaponBonus;
        }

        var afterWeapon = damage;

        if (attackerWeak)
        {
            damage = damage * 3 / 4;
        }

        var afterWeak = damage;

        if (target.Vulnerable)
        {
            damage = damage * 3 / 2;
        }

        var afterVulnerable = damage;

        if (request.Flags.HasFlag(DamageFlags.DoubleVsBlock) && target.Block > 0)
        {
            damage *= 2;
        }

        var afterMultiplier = damage;

        var flightConsumed = false;
        if (flightStacks > 0 && target.Block < damage)
        {
            flightConsumed = true;
            damage /= 2;
        }

        var afterFlight = damage;

        var blocked = request.Flags.HasFlag(DamageFlags.IgnoreBlock)
            ? 0
            : Math.Min(target.Block, damage);

        return new DamageHit(
            hitIndex,
            target.Id,
            request.Kind,
            request.BaseDamage,
            afterStrength,
            afterWeapon,
            afterWeak,
            afterVulnerable,
            afterMultiplier,
            afterFlight,
            blocked,
            afterFlight - blocked,
            weaponApplied,
            flightConsumed);
    }

    /// <summary>
    /// 同一目标的多段结算。飞行层被消耗后，后续段不再享受减半。
    /// </summary>
    public static DamageDecision Resolve(
        DamageRequest request,
        DamageTarget target,
        int strength = 0,
        bool attackerWeak = false,
        int flightStacks = 0,
        CardPlayContext? context = null)
    {
        if (request.Hits < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(request), "Hits must be >= 1.");
        }

        var hits = new List<DamageHit>(request.Hits);
        var remainingFlight = flightStacks;

        for (var i = 1; i <= request.Hits; i++)
        {
            var hit = ResolveHit(request, target, i, strength, attackerWeak, remainingFlight, context);
            if (hit.FlightConsumed)
            {
                remainingFlight--;
            }

            hits.Add(hit);
        }

        return new DamageDecision(hits);
    }
}
