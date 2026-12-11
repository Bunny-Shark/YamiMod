using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using YamiMod.Core.Identifiers;
using YamiMod.Core.Rules;
using RuleSource = YamiMod.Core.Models.RuleSource;

namespace YamiMod.Game.Content.Cards;

/// <summary>战力质变：3 费，造成黑暗值 ×3 伤害，黑暗清零（强化 ×4）。</summary>
[Pool(typeof(Pools.YamiCardPool))]
public sealed class PowerSurgeCard : YamiCardModel
{
    public PowerSurgeCard()
        : base(3, CardType.Attack, CardRarity.Rare, TargetType.AnyEnemy)
    {
    }

    public override string CardTitle => "战力质变";

    public override string CardDescription =>
        "造成等同于黑暗值 ×{Multiplier:diff()} 的伤害，黑暗清零。";

    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[]
    {
        new DynamicVar("Multiplier", 3)
    };

    protected override void OnUpgrade() => DynamicVars["Multiplier"].UpgradeValueBy(1);

    protected override async Task OnPlay(
        MegaCrit.Sts2.Core.GameActions.Multiplayer.PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target);

        var state = StateOf(cardPlay);
        var damage = state.Darkness * DynamicVars["Multiplier"].IntValue;

        await AttackAsync(choiceContext, cardPlay, cardPlay.Target, damage);

        DarknessRules.Change(
            state, -state.Darkness, RuleSource.Card(new ContentId(Id.ToString())));
        await Integration.Combat.YamiCombatBridge.SyncPowers(choiceContext, Owner, state);
    }
}
