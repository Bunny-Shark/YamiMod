using System.Text.Json;
using System.Text.Json.Serialization;

namespace YamiMod.Core.Diagnostics;

/// <summary>
/// 每行一条事件的战斗记录。格式见技术设计 §16.1。
/// </summary>
public sealed record CombatTraceEntry(
    string Event,
    int Turn,
    string? PlayId = null,
    string? Source = null,
    int? Before = null,
    int? After = null,
    string? Detail = null)
{
    private static readonly JsonSerializerOptions Options = new()
    {
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    };

    public string ToJsonLine() => JsonSerializer.Serialize(this, Options);
}
