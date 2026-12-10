using YamiMod.Core.Models;

namespace YamiMod.ContentMapper;

public sealed class MappingReport
{
    public required IReadOnlyList<CardDefinition> Cards { get; init; }

    public IReadOnlyList<string> Errors { get; init; } = Array.Empty<string>();

    public IReadOnlyList<string> Warnings { get; init; } = Array.Empty<string>();

    public bool IsOk => Errors.Count == 0;
}

/// <summary>
/// 映射结果的静态校验：数量、8.6 数值向量、目标卡集的字段覆盖。
/// </summary>
public static class ContentValidator
{
    private static readonly string[] TargetSet =
    {
        "yami.card.slash", "yami.card.defend", "yami.card.transform", "yami.card.restraint",
        "yami.card.dash", "yami.card.liberate", "yami.card.claw", "yami.card.barrage",
        "yami.card.sidestep", "yami.card.glide", "yami.card.hold_breath", "yami.card.self",
        "yami.card.abyss_core", "yami.card.golden_darkness", "yami.card.water_blade",
        "yami.card.water_screen", "yami.card.earth_spear", "yami.card.creator",
        "yami.card.hammer", "yami.card.execute", "yami.card.iron_fist", "yami.card.starfall",
        "yami.card.thousand_blades", "yami.card.power_surge", "yami.card.darkfall_end"
    };

    private static readonly Dictionary<string, (int Normal, int Upgraded, int? Darkfall, int? DarkfallUp)>
        ExpectedDamage = new()
        {
            ["yami.card.slash"] = (6, 9, 9, 12),
            ["yami.card.claw"] = (4, 5, 4, 5),
            ["yami.card.knee_strike"] = (3, 4, 5, 6),
            ["yami.card.crush_stone"] = (6, 7, 9, 10),
            ["yami.card.dash"] = (5, 6, 9, 10),
            ["yami.card.hammer"] = (12, 14, 16, 18),
            ["yami.card.earth_spear"] = (8, 10, 12, 14),
            ["yami.card.iron_fist"] = (7, 8, 7, 8),
            ["yami.card.execute"] = (8, 8, 8, 8),
            ["yami.card.starfall"] = (20, 24, 30, 34),
            ["yami.card.thousand_blades"] = (3, 4, 4, 5),
            ["yami.card.power_surge"] = (3, 4, null, null),
            ["yami.card.darkfall_end"] = (3, 4, null, null)
        };

    public static MappingReport Validate(IReadOnlyList<CardDefinition> cards)
    {
        var errors = new List<string>();
        var warnings = new List<string>();

        foreach (var card in cards)
        {
            if (ExpectedDamage.TryGetValue(card.Id.Value, out var expected))
            {
                CheckDamage(card, expected, errors);
            }
        }

        foreach (var id in TargetSet)
        {
            var card = cards.FirstOrDefault(c => c.Id.Value == id);
            if (card is null)
            {
                errors.Add($"Target set card missing: {id}");
                continue;
            }
        }

        // 严格覆盖：任何一张卡都不允许存在未映射字段。
        foreach (var card in cards)
        {
            var unsupported = FindUnsupported(card);
            if (unsupported.Count > 0)
            {
                errors.Add($"{card.Id} has unmapped fields: {string.Join(", ", unsupported)}");
            }
        }

        CheckCounts(cards, errors);
        CheckDuplicateIds(cards, errors);

        return new MappingReport { Cards = cards, Errors = errors, Warnings = warnings };
    }

    private static void CheckDamage(
        CardDefinition card,
        (int Normal, int Upgraded, int? Darkfall, int? DarkfallUp) expected,
        List<string> errors)
    {
        var normal = GetDamages(card.Normal);
        var upgraded = GetDamages(card.Upgraded);
        var darkfall = card.Darkfall is { } d ? GetDamages(d) : new List<int>();
        var darkfallUp = card.DarkfallUpgraded is { } du ? GetDamages(du) : new List<int>();

        if (normal.Count == 0 || normal[0] != expected.Normal)
        {
            errors.Add($"{card.Id} normal damage expected {expected.Normal}, got [{string.Join(",", normal)}]");
        }

        if (upgraded.Count == 0 || upgraded[0] != expected.Upgraded)
        {
            errors.Add($"{card.Id} upgraded damage expected {expected.Upgraded}, got [{string.Join(",", upgraded)}]");
        }

        if (expected.Darkfall is { } dv)
        {
            if (darkfall.Count == 0 || darkfall[0] != dv)
            {
                errors.Add($"{card.Id} darkfall damage expected {dv}, got [{string.Join(",", darkfall)}]");
            }
        }

        if (expected.DarkfallUp is { } dvu)
        {
            if (darkfallUp.Count == 0 || darkfallUp[0] != dvu)
            {
                errors.Add($"{card.Id} darkfall+ damage expected {dvu}, got [{string.Join(",", darkfallUp)}]");
            }
        }
    }

    private static List<int> GetDamages(CardEffect effect) =>
        effect.Actions
            .Where(a => a.Kind is EffectKind.Damage or EffectKind.DamagePerDarkness)
            .Select(a => a.Amount)
            .ToList();

    private static List<string> FindUnsupported(CardDefinition card)
    {
        var result = new List<string>();

        foreach (var effect in new[] { card.Normal, card.Upgraded, card.Darkfall, card.DarkfallUpgraded })
        {
            if (effect is null)
            {
                continue;
            }

            foreach (var action in effect.Actions)
            {
                if (action.Kind == EffectKind.Unsupported)
                {
                    result.Add(action.Detail ?? "?");
                }
            }
        }

        return result.Distinct().ToList();
    }

    private static void CheckCounts(IReadOnlyList<CardDefinition> cards, List<string> errors)
    {
        var counts = cards.GroupBy(c => c.Rarity).ToDictionary(g => g.Key, g => g.Count());

        var expected = new Dictionary<string, int>
        {
            ["basic"] = 4, ["common"] = 26, ["uncommon"] = 28, ["rare"] = 17,
            ["token"] = 1, ["event"] = 10, ["curse"] = 2
        };

        foreach (var (rarity, count) in expected)
        {
            if (counts.TryGetValue(rarity, out var actual) && actual != count)
            {
                errors.Add($"Count for '{rarity}': expected {count}, got {actual}");
            }
        }
    }

    private static void CheckDuplicateIds(IReadOnlyList<CardDefinition> cards, List<string> errors)
    {
        foreach (var group in cards.GroupBy(c => c.Id.Value).Where(g => g.Count() > 1))
        {
            errors.Add($"Duplicate id: {group.Key}");
        }
    }
}
