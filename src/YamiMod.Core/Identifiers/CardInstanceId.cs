namespace YamiMod.Core.Identifiers;

/// <summary>
/// 牌库中一张具体卡牌的实例 ID。由适配层分配并进入存档，不跨局复用。
/// </summary>
public readonly record struct CardInstanceId(int Value)
{
    public override string ToString() => $"card-{Value}";
}
