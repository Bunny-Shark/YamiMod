using YamiMod.Core.Identifiers;

namespace YamiMod.Core.Models;

/// <summary>
/// 一段伤害的完整结算轨迹，用于日志、预览与联机校验。
/// </summary>
public sealed record DamageHit(
    int HitIndex,
    CombatEntityId Target,
    DamageKind Kind,
    int BaseDamage,
    int AfterStrength,
    int AfterWeapon,
    int AfterWeak,
    int AfterVulnerable,
    int AfterMultiplier,
    int AfterFlight,
    int Blocked,
    int HpLoss,
    bool WeaponApplied,
    bool FlightConsumed)
{
    public int FinalDamage => AfterFlight;
}

public sealed record DamageDecision(IReadOnlyList<DamageHit> Hits)
{
    public int TotalHpLoss => Hits.Sum(h => h.HpLoss);

    public int TotalBlocked => Hits.Sum(h => h.Blocked);

    public int TotalDamage => Hits.Sum(h => h.FinalDamage);
}
