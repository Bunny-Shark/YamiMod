using YamiMod.Core.Identifiers;

namespace YamiMod.Core.Models;

/// <summary>
/// 规则变更的来源，用于日志与联机校验。卡牌效果必须携带来源。
/// </summary>
public readonly record struct RuleSource(string Category, ContentId? Content = null)
{
    public static RuleSource Card(ContentId id) => new("card", id);

    public static RuleSource Relic(ContentId id) => new("relic", id);

    public static RuleSource TurnEnd() => new("turn-end");

    public static RuleSource TurnStart() => new("turn-start");

    public static RuleSource DarkfallEntry() => new("darkfall-entry");

    public static RuleSource DarkfallExit() => new("darkfall-exit");

    public static RuleSource CombatStart() => new("combat-start");

    public override string ToString() =>
        Content is { } id ? $"{Category}:{id.Value}" : Category;
}
