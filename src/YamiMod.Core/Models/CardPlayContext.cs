using YamiMod.Core.Identifiers;

namespace YamiMod.Core.Models;

/// <summary>
/// 一次实际出牌的上下文。武装加成按「每个敌人每张牌至多一次」记录在这里，
/// 不能用全局布尔值（伤害管线 §6.2）。
/// </summary>
public sealed class CardPlayContext
{
    private readonly HashSet<CombatEntityId> _weaponApplied = new();

    public CardPlayContext(string? playId = null)
    {
        PlayId = playId;
    }

    public string? PlayId { get; }

    public IReadOnlyCollection<CombatEntityId> WeaponAppliedTargets => _weaponApplied;

    /// <summary>首次命中该敌人时返回 true，之后返回 false。</summary>
    public bool TryApplyWeaponBonus(CombatEntityId target) => _weaponApplied.Add(target);

    public bool WasWeaponApplied(CombatEntityId target) => _weaponApplied.Contains(target);
}
