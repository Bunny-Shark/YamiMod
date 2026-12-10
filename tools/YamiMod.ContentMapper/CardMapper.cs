using System.Text.Json;
using YamiMod.Core.Identifiers;
using YamiMod.Core.Models;

namespace YamiMod.ContentMapper;

/// <summary>
/// 把 content/cards.json 映射成 Core 的 <see cref="CardDefinition"/>。
/// Core 不读文件，读文件与字段解释都在这一层。
/// </summary>
public sealed class CardMapper
{
    public CardDefinition Map(JsonElement card)
    {
        var id = new ContentId(card.GetProperty("id").GetString()!);
        var name = GetString(card, "name");
        var rarity = GetString(card, "rarity");
        var type = ParseType(GetString(card, "type"));
        var school = GetString(card, "school");
        var target = ParseTarget(GetString(card, "target"));
        var mechanics = ReadStrings(card, "mechanics");
        var hasEntry = card.TryGetProperty("hasDarkfallEntry", out var flag) && flag.GetBoolean();

        var costArray = card.GetProperty("cost");
        var cost = costArray.GetArrayLength() > 0 ? costArray[0].GetInt32() : 0;

        var values = card.GetProperty("values");
        var columns = ColumnCount(values);

        var normal = new CardEffect(MapColumn(values, 0, mechanics));
        var upgraded = new CardEffect(MapColumn(values, Math.Min(1, columns - 1), mechanics));
        var darkfall = columns >= 4 ? new CardEffect(MapColumn(values, 2, mechanics)) : null;
        var darkfallUpgraded = columns >= 4 ? new CardEffect(MapColumn(values, 3, mechanics)) : null;

        return new CardDefinition(
            id, name, rarity, type, school, cost, target, mechanics, hasEntry,
            normal, upgraded, darkfall, darkfallUpgraded);
    }

    public IReadOnlyList<CardDefinition> MapAll(JsonElement cardsArray)
    {
        var result = new List<CardDefinition>(cardsArray.GetArrayLength());
        foreach (var card in cardsArray.EnumerateArray())
        {
            result.Add(Map(card));
        }

        return result;
    }

    private static int ColumnCount(JsonElement values)
    {
        foreach (var prop in values.EnumerateObject())
        {
            if (prop.Value.ValueKind == JsonValueKind.Array)
            {
                return prop.Value.GetArrayLength();
            }
        }

        return 1;
    }

    private static List<EffectAction> MapColumn(JsonElement values, int index, IReadOnlyList<string> mechanics)
    {
        var actions = new List<EffectAction>();

        foreach (var prop in values.EnumerateObject())
        {
            if (prop.Value.ValueKind != JsonValueKind.Array)
            {
                actions.Add(Unsupported(prop.Name));
                continue;
            }

            if (index >= prop.Value.GetArrayLength())
            {
                continue;
            }

            var element = prop.Value[index];

            switch (prop.Name)
            {
                case "damage":
                    actions.Add(MapDamage(element));
                    break;
                case "damagePerDarkness":
                    actions.Add(MapDamage(element));
                    break;
                case "hits":
                    actions.Add(EffectAction.Hits(element.GetInt32()));
                    break;
                case "hitsPerDarkness":
                    actions.Add(new EffectAction(EffectKind.HitsPerDarkness));
                    break;
                case "block":
                    actions.Add(EffectAction.Block(element.GetInt32()));
                    break;
                case "darkness":
                    actions.Add(EffectAction.Darkness(element.GetInt32()));
                    break;
                case "draw":
                    actions.Add(EffectAction.Draw(element.GetInt32()));
                    break;
                case "discard":
                    actions.Add(EffectAction.Discard(element.GetInt32()));
                    break;
                case "flight":
                    actions.Add(EffectAction.Flight(element.GetInt32()));
                    break;
                case "vulnerable":
                    actions.Add(EffectAction.Debuff("vulnerable", element.GetInt32()));
                    break;
                case "weak":
                    actions.Add(EffectAction.Debuff("weak", element.GetInt32()));
                    break;
                case "strength":
                    actions.Add(EffectAction.Strength(element.GetInt32()));
                    break;
                case "heal":
                    actions.Add(EffectAction.Heal(element.GetInt32()));
                    break;
                case "energy":
                    actions.Add(EffectAction.Energy(element.GetInt32()));
                    break;
                case "token":
                    actions.Add(EffectAction.Token(element.GetInt32()));
                    break;
                case "retrieve":
                    actions.Add(EffectAction.Retrieve(element.GetInt32()));
                    break;
                case "exhaustCards":
                    actions.Add(EffectAction.ExhaustCards(element.GetInt32()));
                    break;
                case "bonusPerAttack":
                    var cap = GetInt(values, "bonusCap", index) ?? 0;
                    actions.Add(new EffectAction(EffectKind.AttackScaling, cap, $"perAttack:{element.GetInt32()}"));
                    break;
                case "bonusCap":
                    break;
                case "bonusIfToken":
                    actions.Add(new EffectAction(EffectKind.BonusIfToken, element.GetInt32()));
                    break;
                case "bonusHits":
                    actions.Add(new EffectAction(EffectKind.BonusHits, element.GetInt32()));
                    break;
                case "threshold":
                    var execute = GetInt(values, "executeDamage", index) ?? 0;
                    actions.Add(new EffectAction(EffectKind.ExecuteDamage, execute, element.GetRawText()));
                    break;
                case "executeDamage":
                    break;
                case "summonDamage":
                    var turns = GetInt(values, "summonTurns", index) ?? 1;
                    actions.Add(new EffectAction(EffectKind.Summon, element.GetInt32(), turns.ToString()));
                    break;
                case "summonTurns":
                    break;
                case "turnEndAoe":
                    actions.Add(new EffectAction(EffectKind.TurnEndAoe, element.GetInt32()));
                    break;
                case "requiresTokenThisTurn":
                    actions.Add(new EffectAction(EffectKind.RequiresToken, element.GetInt32()));
                    break;
                case "weaponBonusInDarkfall":
                    actions.Add(new EffectAction(EffectKind.SetWeaponBonusInDarkfall, element.GetInt32()));
                    break;
                case "decay":
                    actions.Add(new EffectAction(EffectKind.SetDecay, element.GetInt32()));
                    break;
                case "drawOnDarknessDown":
                    actions.Add(new EffectAction(EffectKind.DrawOnDarknessDown, element.GetInt32()));
                    break;
                case "humanDraw":
                    actions.Add(new EffectAction(EffectKind.HumanDraw, element.GetInt32()));
                    break;
                case "blockPerAttack":
                    actions.Add(new EffectAction(EffectKind.BlockPerAttack, element.GetInt32()));
                    break;
                case "blockPerDarkness":
                    var blockBonus = GetInt(values, "blockBonus", index) ?? 0;
                    actions.Add(new EffectAction(EffectKind.BlockPerDarkness, element.GetInt32(), blockBonus.ToString()));
                    break;
                case "blockBonus":
                    break;
                case "bonusLowDarkness":
                    actions.Add(new EffectAction(EffectKind.BonusLowDarkness, element.GetInt32()));
                    break;
                case "bonusVsBlock":
                    actions.Add(new EffectAction(EffectKind.BonusVsBlock, element.GetInt32()));
                    break;
                case "bonusPerVulnerable":
                    actions.Add(new EffectAction(EffectKind.BonusPerVulnerable, element.GetInt32()));
                    break;
                case "bonusIfFlight":
                    actions.Add(new EffectAction(EffectKind.BonusIfFlight, element.GetInt32()));
                    break;
                case "maxBlock":
                    var damagePerBlock = GetInt(values, "damagePerBlock", index) ?? 0;
                    actions.Add(new EffectAction(EffectKind.BlockTrade, element.GetInt32(), damagePerBlock.ToString()));
                    break;
                case "damagePerBlock":
                    break;
                case "nextAttackBonus":
                    actions.Add(new EffectAction(EffectKind.NextAttackBonus, element.GetInt32()));
                    break;
                case "hitsIfFlight":
                    actions.Add(new EffectAction(EffectKind.HitsIfFlight, element.GetInt32()));
                    break;
                case "damageNoFlight":
                    actions.Add(new EffectAction(EffectKind.DamageNoFlight, element.GetInt32()));
                    break;
                case "flightCost":
                    actions.Add(new EffectAction(EffectKind.FlightCost, element.GetInt32()));
                    break;
                case "drawOnLowHp":
                    actions.Add(new EffectAction(EffectKind.DrawOnLowHp, element.GetInt32()));
                    break;
                case "drawIfBlock":
                    actions.Add(new EffectAction(EffectKind.DrawIfBlock, element.GetInt32()));
                    break;
                case "drawIfHighDarkness":
                    actions.Add(new EffectAction(EffectKind.DrawIfHighDarkness, element.GetInt32()));
                    break;
                case "drawIfLowDarkness":
                    actions.Add(new EffectAction(EffectKind.DrawIfLowDarkness, element.GetInt32()));
                    break;
                case "drawOnHighDarkness":
                    actions.Add(new EffectAction(EffectKind.DrawOnHighDarkness, element.GetInt32()));
                    break;
                case "drawOnExit":
                    actions.Add(new EffectAction(EffectKind.DrawOnExit, element.GetInt32()));
                    break;
                case "healOnFirstExit":
                    actions.Add(new EffectAction(EffectKind.HealOnFirstExit, element.GetInt32()));
                    break;
                case "energyOnKill":
                    actions.Add(new EffectAction(EffectKind.EnergyOnKill, element.GetInt32()));
                    break;
                case "extraDarknessDown":
                    actions.Add(new EffectAction(EffectKind.ExtraDarknessDown, element.GetInt32()));
                    break;
                case "loseEnergyOnEntry":
                    actions.Add(new EffectAction(EffectKind.LoseEnergyOnEntry, element.GetInt32()));
                    break;
                case "copyAttack":
                    actions.Add(new EffectAction(EffectKind.CopyAttack, element.GetInt32()));
                    break;
                case "duration":
                    actions.Add(new EffectAction(EffectKind.Duration, element.GetInt32()));
                    break;
                case "turnEndDarkness":
                    actions.Add(new EffectAction(EffectKind.TurnEndDarkness, element.GetInt32()));
                    break;
                case "turnStartDarkness":
                    actions.Add(new EffectAction(EffectKind.TurnStartDarkness, element.GetInt32()));
                    break;
                case "turnEndDarknessIfInHand":
                    actions.Add(new EffectAction(EffectKind.TurnEndDarknessIfInHand, element.GetInt32()));
                    break;
                case "turnStartDrawIfInHand":
                    actions.Add(new EffectAction(EffectKind.TurnStartDrawIfInHand, element.GetInt32()));
                    break;
                case "transferDebuffs":
                    actions.Add(new EffectAction(EffectKind.TransferDebuffs, element.GetInt32()));
                    break;
                case "transferHits":
                    actions.Add(new EffectAction(EffectKind.TransferHits, element.GetInt32()));
                    break;
                case "reducePercent":
                    actions.Add(new EffectAction(EffectKind.ReducePercent, element.GetInt32()));
                    break;
                case "weaponBonus":
                    actions.Add(new EffectAction(EffectKind.WeaponBonus, element.GetInt32()));
                    break;
                case "bonusPerToken":
                    actions.Add(new EffectAction(EffectKind.BonusPerToken, element.GetInt32()));
                    break;
                case "maxBonus":
                    actions.Add(new EffectAction(EffectKind.MaxBonus, element.GetInt32()));
                    break;
                default:
                    actions.Add(Unsupported(prop.Name));
                    break;
            }
        }

        if (mechanics.Contains("exhaust"))
        {
            actions.Add(EffectAction.Exhaust());
        }

        return actions;
    }

    private static EffectAction MapDamage(JsonElement element)
    {
        if (element.ValueKind == JsonValueKind.Number)
        {
            return EffectAction.Damage(element.GetInt32());
        }

        var raw = element.GetString() ?? string.Empty;
        var digits = 0;
        foreach (var ch in raw)
        {
            if (!char.IsDigit(ch))
            {
                break;
            }

            digits = digits * 10 + (ch - '0');
        }

        return new EffectAction(EffectKind.DamagePerDarkness, digits, raw);
    }

    private static EffectAction Unsupported(string field) =>
        new(EffectKind.Unsupported, 0, field);

    private static int? GetInt(JsonElement values, string key, int index)
    {
        if (!values.TryGetProperty(key, out var prop) || prop.ValueKind != JsonValueKind.Array)
        {
            return null;
        }

        if (index >= prop.GetArrayLength())
        {
            return null;
        }

        return prop[index].GetInt32();
    }

    private static string GetString(JsonElement element, string property) =>
        element.TryGetProperty(property, out var value) ? value.GetString() ?? string.Empty : string.Empty;

    private static IReadOnlyList<string> ReadStrings(JsonElement element, string property)
    {
        if (!element.TryGetProperty(property, out var value) || value.ValueKind != JsonValueKind.Array)
        {
            return Array.Empty<string>();
        }

        return value.EnumerateArray().Select(v => v.GetString() ?? string.Empty).ToList();
    }

    private static CardType ParseType(string raw) => raw switch
    {
        "attack" => CardType.Attack,
        "skill" => CardType.Skill,
        "power" => CardType.Power,
        "curse" => CardType.Curse,
        _ => CardType.Skill
    };

    private static CardTargetPolicy ParseTarget(string raw) => raw switch
    {
        "enemy" => CardTargetPolicy.Enemy,
        "all" => CardTargetPolicy.All,
        "self" => CardTargetPolicy.Self,
        "random" => CardTargetPolicy.Random,
        _ => CardTargetPolicy.None
    };
}
