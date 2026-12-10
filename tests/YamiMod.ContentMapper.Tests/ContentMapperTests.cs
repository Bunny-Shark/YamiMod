using System.Text.Json;
using YamiMod.ContentMapper;
using YamiMod.Core.Models;
using Xunit;

namespace YamiMod.ContentMapper.Tests;

public class ContentMapperTests
{
    private static readonly Lazy<IReadOnlyList<CardDefinition>> Cards = new(Load);

    private static IReadOnlyList<CardDefinition> Load()
    {
        var path = FindContentFile();
        Assert.NotNull(path);

        using var document = JsonDocument.Parse(File.ReadAllText(path!));
        return new CardMapper().MapAll(document.RootElement.GetProperty("cards"));
    }

    private static CardDefinition Card(string id) =>
        Cards.Value.First(c => c.Id.Value == id);

    private static EffectAction? Find(CardEffect effect, EffectKind kind) =>
        effect.Actions.FirstOrDefault(a => a.Kind == kind);

    private static int Damage(CardEffect effect) =>
        effect.Actions.First(a => a.Kind is EffectKind.Damage or EffectKind.DamagePerDarkness).Amount;

    [Fact]
    public void Mapping_PassesStaticValidation()
    {
        var report = ContentValidator.Validate(Cards.Value);

        Assert.True(report.IsOk, string.Join("\n", report.Errors));
        Assert.Equal(88, report.Cards.Count);
    }

    [Fact]
    public void HasDarkfallEntry_IsTrueForTwentySixCards()
    {
        var trueCards = Cards.Value.Where(c => c.HasDarkfallEntry).ToList();

        Assert.Equal(26, trueCards.Count);
    }

    [Fact]
    public void Slash_MapsDamageAndDarknessForAllFourColumns()
    {
        var card = Card("yami.card.slash");

        Assert.True(card.HasDarkfallEntry);
        Assert.Equal(6, Damage(card.Normal));
        Assert.Equal(9, Damage(card.Upgraded));
        Assert.Equal(9, Damage(card.Darkfall!));
        Assert.Equal(12, Damage(card.DarkfallUpgraded!));
        Assert.Equal(EffectKind.Darkness, Find(card.Normal, EffectKind.Darkness)!.Kind);
        Assert.Equal(1, Find(card.Normal, EffectKind.Darkness)!.Amount);
    }

    [Fact]
    public void Claw_MapsHitsAndVulnerable()
    {
        var card = Card("yami.card.claw");

        Assert.Equal(2, Find(card.Normal, EffectKind.Hits)!.Amount);
        Assert.Equal(3, Find(card.Darkfall!, EffectKind.Hits)!.Amount);
        Assert.Equal("vulnerable", Find(card.Normal, EffectKind.Debuff)!.Detail);
        Assert.Equal(1, Find(card.Normal, EffectKind.Debuff)!.Amount);
    }

    [Fact]
    public void Execute_MapsThresholdAndExecuteDamage()
    {
        var card = Card("yami.card.execute");

        var action = Find(card.Normal, EffectKind.ExecuteDamage)!;
        Assert.Equal(16, action.Amount);
        Assert.Equal("0.3", action.Detail);
    }

    [Fact]
    public void IronFist_MapsAttackScalingWithCap()
    {
        var card = Card("yami.card.iron_fist");

        var normal = Find(card.Normal, EffectKind.AttackScaling)!;
        Assert.Equal(3, normal.Amount);
        Assert.Equal("perAttack:1", normal.Detail);

        var darkfall = Find(card.Darkfall!, EffectKind.AttackScaling)!;
        Assert.Equal(5, darkfall.Amount);
    }

    [Fact]
    public void ThousandBlades_MapsDamagePerDarkness()
    {
        var card = Card("yami.card.thousand_blades");

        Assert.Equal(3, Damage(card.Normal));
        Assert.Equal(4, Damage(card.Upgraded));
        Assert.Equal(4, Damage(card.Darkfall!));
        Assert.Equal(5, Damage(card.DarkfallUpgraded!));
        Assert.NotNull(Find(card.Normal, EffectKind.HitsPerDarkness));
    }

    [Fact]
    public void PowerSurge_HasNoDarkfallEffectAndKeepsGenericBonus()
    {
        var card = Card("yami.card.power_surge");

        Assert.False(card.HasDarkfallEntry);
        Assert.Null(card.Darkfall);
        Assert.Equal(3, Damage(card.Normal));
        Assert.Equal(4, Damage(card.Upgraded));
    }

    [Fact]
    public void DarkfallEnd_IsFlaggedAsDarkfallOnly()
    {
        var card = Card("yami.card.darkfall_end");

        Assert.Contains("needsDarkfall", card.Mechanics);
        Assert.True(card.HasDarkfallEntry);
    }

    [Fact]
    public void Creator_MapsTurnEndAoe()
    {
        var card = Card("yami.card.creator");

        Assert.Equal(6, Find(card.Normal, EffectKind.TurnEndAoe)!.Amount);
        Assert.NotNull(Find(card.Normal, EffectKind.RequiresToken));
    }

    [Fact]
    public void AbyssCore_MapsDecay()
    {
        var card = Card("yami.card.abyss_core");

        Assert.Equal(2, Find(card.Normal, EffectKind.SetDecay)!.Amount);
    }

    [Fact]
    public void Self_MapsDrawOnDarknessDown()
    {
        var card = Card("yami.card.self");

        Assert.Equal(1, Find(card.Normal, EffectKind.DrawOnDarknessDown)!.Amount);
    }

    [Fact]
    public void Glide_MapsHumanDraw()
    {
        var card = Card("yami.card.glide");

        Assert.Equal(1, Find(card.Normal, EffectKind.HumanDraw)!.Amount);
    }

    [Fact]
    public void WaterBlade_MapsTokenAndExhaust()
    {
        var card = Card("yami.card.water_blade");

        Assert.Equal(2, Find(card.Normal, EffectKind.Token)!.Amount);
        Assert.NotNull(Find(card.Normal, EffectKind.Exhaust));
    }

    [Fact]
    public void EarthSpear_MapsBonusIfToken()
    {
        var card = Card("yami.card.earth_spear");

        Assert.Equal(4, Find(card.Normal, EffectKind.BonusIfToken)!.Amount);
    }

    [Fact]
    public void EveryCardHasNoUnmappedFields()
    {
        var offenders = new List<string>();

        foreach (var card in Cards.Value)
        {
            foreach (var effect in new[] { card.Normal, card.Upgraded, card.Darkfall, card.DarkfallUpgraded })
            {
                if (effect is null)
                {
                    continue;
                }

                foreach (var action in effect.Actions.Where(a => a.Kind == EffectKind.Unsupported))
                {
                    offenders.Add($"{card.Id.Value}:{action.Detail}");
                }
            }
        }

        Assert.Empty(offenders);
    }

    [Fact]
    public void Leverage_MapsBlockPerAttack()
    {
        var card = Card("yami.card.leverage");

        Assert.Equal(2, Find(card.Normal, EffectKind.BlockPerAttack)!.Amount);
        Assert.Equal(3, Find(card.Upgraded, EffectKind.BlockPerAttack)!.Amount);
    }

    [Fact]
    public void Environment_MapsBlockPerDarknessWithFlatBonus()
    {
        var card = Card("yami.card.environment");

        var normal = Find(card.Normal, EffectKind.BlockPerDarkness)!;
        Assert.Equal(1, normal.Amount);
        Assert.Equal("0", normal.Detail);

        var upgraded = Find(card.Upgraded, EffectKind.BlockPerDarkness)!;
        Assert.Equal("2", upgraded.Detail);
    }

    [Fact]
    public void Slide_MapsBonusLowDarkness()
    {
        var card = Card("yami.card.slide");

        Assert.Equal(3, Find(card.Normal, EffectKind.BonusLowDarkness)!.Amount);
    }

    [Fact]
    public void CrushStone_MapsBonusVsBlock()
    {
        var card = Card("yami.card.crush_stone");

        Assert.Equal(4, Find(card.Normal, EffectKind.BonusVsBlock)!.Amount);
    }

    [Fact]
    public void Control_MapsBlockTrade()
    {
        var card = Card("yami.card.control");

        var trade = Find(card.Normal, EffectKind.BlockTrade)!;
        Assert.Equal(3, trade.Amount);
        Assert.Equal("3", trade.Detail);
    }

    [Fact]
    public void Backlash_MapsFlightCostAndNoFlightDamage()
    {
        var card = Card("yami.card.backlash");

        Assert.Equal(1, Find(card.Normal, EffectKind.FlightCost)!.Amount);
        Assert.Equal(6, Find(card.Normal, EffectKind.DamageNoFlight)!.Amount);
    }

    [Fact]
    public void TwinWings_MapsHitsIfFlight()
    {
        var card = Card("yami.card.twin_wings");

        Assert.Equal(3, Find(card.Normal, EffectKind.HitsIfFlight)!.Amount);
    }

    [Fact]
    public void Charge_MapsNextAttackBonus()
    {
        var card = Card("yami.card.charge");

        Assert.Equal(5, Find(card.Normal, EffectKind.NextAttackBonus)!.Amount);
    }

    [Fact]
    public void Wormhole_MapsTransferDebuffs()
    {
        var card = Card("yami.card.wormhole");

        Assert.Equal(2, Find(card.Normal, EffectKind.TransferDebuffs)!.Amount);
    }

    [Fact]
    public void WormholeMaster_MapsTransferHitsAndReduce()
    {
        var card = Card("yami.card.wormhole_master");

        Assert.Equal(2, Find(card.Normal, EffectKind.TransferHits)!.Amount);
        Assert.Equal(3, Find(card.Upgraded, EffectKind.TransferHits)!.Amount);
        Assert.Equal(30, Find(card.Normal, EffectKind.ReducePercent)!.Amount);
    }

    [Fact]
    public void Sink_MapsTurnEndDarkness()
    {
        var card = Card("yami.card.sink");

        Assert.Equal(1, Find(card.Normal, EffectKind.TurnEndDarkness)!.Amount);
        Assert.Equal(1, Find(card.Upgraded, EffectKind.DrawIfHighDarkness)!.Amount);
    }

    [Fact]
    public void DualPersona_MapsExitEffects()
    {
        var card = Card("yami.card.dual_persona");

        Assert.Equal(3, Find(card.Normal, EffectKind.DrawOnExit)!.Amount);
        Assert.Equal(5, Find(card.Normal, EffectKind.HealOnFirstExit)!.Amount);
    }

    [Fact]
    public void GiantKing_MapsTokenScaling()
    {
        var card = Card("yami.card.giant_king");

        Assert.Equal(2, Find(card.Normal, EffectKind.BonusPerToken)!.Amount);
        Assert.Equal(6, Find(card.Normal, EffectKind.MaxBonus)!.Amount);
    }

    [Fact]
    public void AbyssContract_MapsEnergyPenaltyOnEntry()
    {
        var card = Card("yami.card.abyss_contract");

        Assert.Equal(1, Find(card.Normal, EffectKind.LoseEnergyOnEntry)!.Amount);
        Assert.Equal(3, Find(card.Normal, EffectKind.SetWeaponBonusInDarkfall)!.Amount);
    }

    [Fact]
    public void CurseBerserk_MapsTurnEndDarknessInHand()
    {
        var card = Card("yami.curse.berserk_mark");

        Assert.Equal(1, Find(card.Normal, EffectKind.TurnEndDarknessIfInHand)!.Amount);
    }

    [Fact]
    public void CurseVoid_MapsDrawPenaltyInHand()
    {
        var card = Card("yami.curse.void");

        Assert.Equal(-1, Find(card.Normal, EffectKind.TurnStartDrawIfInHand)!.Amount);
    }

    [Fact]
    public void SelfCopy_MapsCopyAttack()
    {
        var card = Card("yami.card.self_copy");

        Assert.Equal(1, Find(card.Normal, EffectKind.CopyAttack)!.Amount);
        Assert.Equal(2, Find(card.Upgraded, EffectKind.CopyAttack)!.Amount);
    }

    private static string? FindContentFile()
    {
        var directory = new DirectoryInfo(AppContext.BaseDirectory);

        while (directory is not null)
        {
            var candidate = Path.Combine(directory.FullName, "content", "cards.json");
            if (File.Exists(candidate))
            {
                return candidate;
            }

            directory = directory.Parent;
        }

        return null;
    }
}
