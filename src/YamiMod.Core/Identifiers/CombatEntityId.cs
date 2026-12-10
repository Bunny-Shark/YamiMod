namespace YamiMod.Core.Identifiers;

/// <summary>
/// 战斗中的实体 ID。单场战斗内稳定；联机只同步它，不同步对象引用或列表下标。
/// </summary>
public readonly record struct CombatEntityId(int Value) : IComparable<CombatEntityId>
{
    /// <summary>玩家自身的固定实体 ID。</summary>
    public static readonly CombatEntityId Player = new(0);

    public int CompareTo(CombatEntityId other) => Value.CompareTo(other.Value);

    public override string ToString() => $"entity-{Value}";
}
