using YamiMod.Core.Identifiers;

namespace YamiMod.Core.Models;

public enum DamageKind
{
    AttackCard,
    Weaponized,
    EntryAmbush,
    Summon,
    Relic,
    Transferred
}

[Flags]
public enum DamageFlags
{
    None = 0,
    IgnoreBlock = 1 << 0,
    DoubleVsBlock = 1 << 1,
    IgnoreStrength = 1 << 2,
    RandomTargets = 1 << 3,
    NoTransfer = 1 << 4
}

/// <summary>
/// 一次伤害请求。段数与目标在进入管线前已确定，管线内不再新增结算。
/// </summary>
public sealed record DamageRequest(
    DamageKind Kind,
    ContentId? SourceId,
    int BaseDamage,
    CombatEntityId Attacker,
    IReadOnlyList<CombatEntityId> Targets,
    int Hits,
    DamageFlags Flags = DamageFlags.None,
    string? PlayId = null,
    int WeaponBonus = 0)
{
    /// <summary>该来源是否吃力量（伤害管线 §5）。</summary>
    public bool UsesStrength => Kind == DamageKind.AttackCard && !Flags.HasFlag(DamageFlags.IgnoreStrength);
}

/// <summary>结算时读取的目标快照。</summary>
public sealed record DamageTarget(CombatEntityId Id, int Block = 0, bool Vulnerable = false);
