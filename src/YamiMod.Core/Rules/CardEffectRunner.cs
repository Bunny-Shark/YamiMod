using YamiMod.Core.Identifiers;
using YamiMod.Core.Models;
using YamiMod.Core.State;

namespace YamiMod.Core.Rules;

/// <summary>
/// 鍗＄墝鏁堟灉鎵ц鍣細鎸夊嚭鐗岃鍒掓妸鏁堟灉鍔ㄤ綔缈昏瘧涓虹幆澧冭皟鐢ㄣ€?/// 鍑跺櫒鍖栧彧浜у嚭涓€涓浛鎹激瀹筹紝涓嶆墽琛屽師鏁堟灉锛堣鑹茶璁?搂1.3锛夈€?/// </summary>
public sealed class CardEffectRunner
{
    private readonly List<string> _trace = new();

    public CardPlayOutcome Run(
        CardDefinition card,
        CardVersion version,
        CardPlayPlan plan,
        ICardPlayEnvironment environment,
        string? playId = null)
    {
        _trace.Clear();

        var state = environment.State;
        var darknessBefore = state.Darkness;
        var totalDamage = 0;
        var blockAdded = 0;
        var drawAdded = 0;
        var discardAdded = 0;
        var exhausted = false;

        if (plan.Mode == CardExecutionMode.Weaponized)
        {
            var replacement = plan.ReplacementDamage
                ?? WeaponizationRules.DamageFor(plan.CurrentCostSnapshot);

            var decision = environment.ApplyDamage(new DamageRequest(
                DamageKind.Weaponized,
                card.Id,
                replacement,
                environment.Enemy,
                new[] { environment.Enemy },
                Hits: 1,
                PlayId: playId));

            totalDamage = decision.TotalHpLoss;
            _trace.Add($"weaponized {replacement} -> {totalDamage}");

            if (plan.ExhaustAfterResolution)
            {
                environment.AddExhaust();
                exhausted = true;
                _trace.Add("exhaust");
            }

            return BuildOutcome(
                plan, totalDamage, blockAdded, drawAdded, discardAdded,
                exhausted, darknessBefore, state, _trace.ToList());
        }

        var effect = card.Resolve(version);

        foreach (var action in effect.Actions)
        {
            switch (action.Kind)
            {
                case EffectKind.Damage:
                    var damageRequest = new DamageRequest(
                        DamageKind.AttackCard,
                        card.Id,
                        action.Amount,
                        environment.Enemy,
                        new[] { environment.Enemy },
                        Hits: 1,
                        PlayId: playId,
                        WeaponBonus: WeaponBonusRules.IntervalBonus(
                            state.Darkness, state.IsDarkfall, card.HasDarkfallEntry));

                    var damage = environment.ApplyDamage(damageRequest);
                    totalDamage += damage.TotalHpLoss;
                    _trace.Add($"damage {action.Amount} -> {damage.TotalHpLoss}");
                    break;

                case EffectKind.Block when plan.Mode == CardExecutionMode.DarkfallRestraint:
                    // 暗堕中「自制」只减黑暗，不给格挡（角色设计 §1.2）。
                    _trace.Add("block suppressed in darkfall");
                    break;

                case EffectKind.Block:
                    environment.AddBlock(action.Amount);
                    blockAdded += action.Amount;
                    _trace.Add($"block +{action.Amount}");
                    break;

                case EffectKind.Darkness:
                    var change = DarknessRules.Change(
                        state, action.Amount, RuleSource.Card(card.Id));
                    _trace.Add($"darkness {change.Before}->{change.After} (applied {change.Applied})");
                    break;

                case EffectKind.Draw:
                    environment.AddDraw(action.Amount);
                    drawAdded += action.Amount;
                    _trace.Add($"draw +{action.Amount}");
                    break;

                case EffectKind.Discard:
                    environment.AddDiscard(action.Amount);
                    discardAdded += action.Amount;
                    _trace.Add($"discard {action.Amount}");
                    break;

                case EffectKind.Exhaust:
                    environment.AddExhaust();
                    exhausted = true;
                    _trace.Add("exhaust");
                    break;

                case EffectKind.ExhaustCards:
                    environment.AddExhaustCards(action.Amount);
                    _trace.Add($"exhaust {action.Amount} card(s)");
                    break;

                case EffectKind.Token:
                    environment.AddToken(action.Amount);
                    _trace.Add($"token +{action.Amount}");
                    break;

                case EffectKind.Retrieve:
                    environment.AddRetrieve(action.Amount);
                    _trace.Add($"retrieve {action.Amount}");
                    break;

                case EffectKind.Flight:
                    environment.AddFlight(action.Amount);
                    _trace.Add($"flight +{action.Amount}");
                    break;

                case EffectKind.Strength:
                    environment.AddStrength(action.Amount);
                    _trace.Add($"strength +{action.Amount}");
                    break;

                case EffectKind.Heal:
                    environment.Heal(action.Amount);
                    _trace.Add($"heal {action.Amount}");
                    break;

                case EffectKind.Energy:
                    environment.AddEnergy(action.Amount);
                    _trace.Add($"energy +{action.Amount}");
                    break;

                case EffectKind.Debuff:
                    environment.AddTargetDebuff(action.Detail ?? string.Empty, action.Amount);
                    _trace.Add($"debuff {action.Detail} {action.Amount}");
                    break;

                case EffectKind.DamagePerDarkness:
                    var scaledBase = action.Amount * state.Darkness;
                    var scaled = environment.ApplyDamage(new DamageRequest(
                        DamageKind.AttackCard,
                        card.Id,
                        scaledBase,
                        environment.Enemy,
                        new[] { environment.Enemy },
                        Hits: 1,
                        PlayId: playId));
                    totalDamage += scaled.TotalHpLoss;
                    _trace.Add($"damage x darkness {action.Amount} -> {scaledBase} -> {scaled.TotalHpLoss}");
                    break;

                case EffectKind.Hits:
                    _trace.Add($"hits {action.Amount} (applied by integration)");
                    break;

                case EffectKind.HitsPerDarkness:
                    _trace.Add("hits = darkness (applied by integration)");
                    break;

                case EffectKind.HumanDraw:
                    if (DarknessRules.IsHumanForm(state))
                    {
                        environment.AddDraw(action.Amount);
                        _trace.Add($"human draw +{action.Amount}");
                    }
                    else
                    {
                        _trace.Add("human draw skipped");
                    }

                    break;

                case EffectKind.DrawOnDarknessDown:
                    if (!state.Turn.DarknessDownTriggered)
                    {
                        state.Turn.DarknessDownTriggered = true;
                        environment.AddDraw(action.Amount);
                        _trace.Add($"draw on darkness down +{action.Amount}");
                    }
                    else
                    {
                        _trace.Add("draw on darkness down already used");
                    }

                    break;

                case EffectKind.SetDecay:
                    if (action.Amount > 0)
                    {
                        state.AbyssCoreDeployed = true;
                    }

                    _trace.Add($"set decay {action.Amount}");
                    break;

                case EffectKind.SetWeaponBonusInDarkfall:
                    _trace.Add($"weapon bonus in darkfall +{action.Amount} (integration)");
                    break;

                case EffectKind.BonusIfToken:
                    _trace.Add($"bonus if token +{action.Amount} (integration)");
                    break;

                case EffectKind.Summon:
                    var turns = int.TryParse(action.Detail, out var parsedTurns) ? parsedTurns : 1;
                    environment.AddSummon(new SummonState(
                        $"{card.Id.Value}.summon", action.Amount, turns, HitsAll: false));
                    _trace.Add($"summon {action.Amount} x{turns}");
                    break;

                case EffectKind.BonusHits:
                    _trace.Add($"bonus hits {action.Amount} (integration)");
                    break;

                case EffectKind.TurnEndAoe:
                    environment.AddSummon(new SummonState(card.Id.Value, action.Amount, 1, HitsAll: true));
                    _trace.Add($"turn end aoe {action.Amount}");
                    break;

                case EffectKind.ExecuteDamage:
                    _trace.Add($"execute damage {action.Detail} -> {action.Amount} (integration)");
                    break;

                case EffectKind.AttackScaling:
                    _trace.Add($"attack scaling {action.Detail} cap {action.Amount} (integration)");
                    break;

                case EffectKind.RequiresToken:
                    _trace.Add("requires token this turn");
                    break;

                case EffectKind.BlockPerAttack:
                    var blockFromAttacks = state.Turn.AttacksPlayed * action.Amount;
                    environment.AddBlock(blockFromAttacks);
                    _trace.Add($"block per attack {action.Amount} -> +{blockFromAttacks}");
                    break;

                case EffectKind.BlockPerDarkness:
                    var flatBonus = int.TryParse(action.Detail, out var parsedBonus) ? parsedBonus : 0;
                    var blockFromDarkness = state.Darkness * action.Amount + flatBonus;
                    environment.AddBlock(blockFromDarkness);
                    _trace.Add($"block per darkness {action.Amount} +{flatBonus} -> +{blockFromDarkness}");
                    break;

                case EffectKind.BonusLowDarkness:
                    if (DarknessRules.IsHumanForm(state))
                    {
                        environment.AddBlock(action.Amount);
                        _trace.Add($"low darkness block +{action.Amount}");
                    }
                    else
                    {
                        _trace.Add("low darkness block skipped");
                    }

                    break;

                case EffectKind.DrawIfHighDarkness:
                    if (state.Darkness >= 8)
                    {
                        environment.AddDraw(action.Amount);
                        _trace.Add($"draw if high darkness +{action.Amount}");
                    }
                    else
                    {
                        _trace.Add("draw if high darkness skipped");
                    }

                    break;

                case EffectKind.DrawIfLowDarkness:
                    if (DarknessRules.IsHumanForm(state))
                    {
                        environment.AddDraw(action.Amount);
                        _trace.Add($"draw if low darkness +{action.Amount}");
                    }
                    else
                    {
                        _trace.Add("draw if low darkness skipped");
                    }

                    break;

                case EffectKind.BlockTrade:
                    var perBlock = int.TryParse(action.Detail, out var tradePer) ? tradePer : 0;
                    var consumedBlock = environment.ConsumeBlock(action.Amount);
                    if (consumedBlock > 0 && perBlock > 0)
                    {
                        var tradeResult = environment.ApplyDamage(new DamageRequest(
                            DamageKind.AttackCard,
                            card.Id,
                            consumedBlock * perBlock,
                            environment.Enemy,
                            new[] { environment.Enemy },
                            Hits: 1,
                            PlayId: playId));
                        totalDamage += tradeResult.TotalHpLoss;
                        _trace.Add($"block trade {consumedBlock} x {perBlock} -> {tradeResult.TotalHpLoss}");
                    }
                    else
                    {
                        _trace.Add("block trade: no block available");
                    }

                    break;

                case EffectKind.Unsupported:
                    _trace.Add($"unsupported field: {action.Detail}");
                    break;

                default:
                    _trace.Add($"integration action: {action.Kind} {action.Amount} {action.Detail}");
                    break;
            }
        }

        foreach (var spec in effect.Summons ?? Array.Empty<SummonSpec>())
        {
            environment.AddSummon(new SummonState(
                spec.Id, spec.DamagePerTurn, spec.TurnsRemaining, spec.HitsAll));
            _trace.Add($"summon {spec.Id}");
        }

        return BuildOutcome(
            plan, totalDamage, blockAdded, drawAdded, discardAdded,
            exhausted, darknessBefore, state, _trace.ToList());
    }

    private static CardPlayOutcome BuildOutcome(
        CardPlayPlan plan,
        int totalDamage,
        int blockAdded,
        int drawAdded,
        int discardAdded,
        bool exhausted,
        int darknessBefore,
        YamiCombatState state,
        IReadOnlyList<string> trace) =>
        new(
            plan.Mode,
            totalDamage,
            blockAdded,
            drawAdded,
            discardAdded,
            exhausted,
            darknessBefore,
            state.Darkness,
            DarkfallRules.ShouldEnter(state),
            trace);
}


