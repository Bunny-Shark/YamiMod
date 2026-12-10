namespace YamiMod.Core.State;

/// <summary>
/// 召唤物。回合结束队列第 2 步结算伤害，然后 Tick。
/// </summary>
public readonly record struct SummonState(string Id, int DamagePerTurn, int TurnsRemaining, bool HitsAll)
{
    public bool Expired => TurnsRemaining <= 0;

    public SummonState Tick() => this with { TurnsRemaining = TurnsRemaining - 1 };
}
