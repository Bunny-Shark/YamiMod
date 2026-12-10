namespace YamiMod.Core.Rules;

/// <summary>
/// 虫洞工具白名单：只转移常规可叠加负面状态（角色设计 §4.1）。
/// </summary>
public static class DebuffTransferRules
{
    private static readonly HashSet<string> Transferable = new(StringComparer.Ordinal)
    {
        "weak",
        "vulnerable",
        "negative_strength",
        "negative_dexterity",
        "poison"
    };

    public static bool IsTransferable(string debuff) => Transferable.Contains(debuff);
}
