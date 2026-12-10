using YamiMod.Core.Identifiers;

namespace YamiMod.Core.Models;

public enum CardTargetPolicy
{
    Enemy,
    All,
    Self,
    Random,
    None
}

/// <summary>卡牌版本：决定读取哪一套效果。</summary>
public enum CardVersion
{
    Normal,
    Upgraded,
    Darkfall,
    DarkfallUpgraded
}

/// <summary>
/// 一张卡的完整定义。内容数据（数值与动作）从 content/cards.json 映射而来，
/// 映射逻辑在 YamiMod.Game / 工具层，Core 只持有纯模型。
/// </summary>
public sealed record CardDefinition(
    ContentId Id,
    string Name,
    string Rarity,
    CardType Type,
    string School,
    int Cost,
    CardTargetPolicy Target,
    IReadOnlyList<string> Mechanics,
    bool HasDarkfallEntry,
    CardEffect Normal,
    CardEffect Upgraded,
    CardEffect? Darkfall = null,
    CardEffect? DarkfallUpgraded = null)
{
    public bool IsAttack => Type == CardType.Attack;

    public CardEffect Resolve(CardVersion version) => version switch
    {
        CardVersion.Normal => Normal,
        CardVersion.Upgraded => Upgraded,
        CardVersion.Darkfall => Darkfall ?? Normal,
        CardVersion.DarkfallUpgraded => DarkfallUpgraded ?? Upgraded,
        _ => Normal
    };
}
