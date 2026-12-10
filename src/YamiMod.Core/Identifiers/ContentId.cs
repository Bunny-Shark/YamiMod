namespace YamiMod.Core.Identifiers;

/// <summary>
/// 稳定内容标识。语法见 docs/content-ids.md：
/// <c>yami.&lt;category&gt;.&lt;snake_case&gt;</c>。
/// </summary>
public readonly record struct ContentId(string Value)
{
    public bool IsEmpty => string.IsNullOrEmpty(Value);

    public override string ToString() => Value;
}
