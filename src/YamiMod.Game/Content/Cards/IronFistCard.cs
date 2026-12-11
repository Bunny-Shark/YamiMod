using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace YamiMod.Game.Content.Cards;

/// <summary>铁拳：1 费，7 伤；本回合每打出过 1 张攻击牌 +1（上限 3；暗堕 5）。</summary>
[Pool(typeof(Pools.YamiCardPool))]
public sealed class IronFistCard : YamiCardModel
{
    public IronFistCard()
        : base(1, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy)
    {
    }

    public override string CardTitle => "铁拳";

    public override string CardDescription =>
        "造成 {Damage:diff()} 点伤害。本回合每打出过 1 张攻击牌，伤害 +1（上限 +3；暗堕 +5）。";

    public override bool HasDarkfallEntry => true;

    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[]
    {
        new DamageVar(7, ValueProp.Move)
    };

    protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(1);

    protected override async Task OnPlay(
        MegaCrit.Sts2.Core.GameActions.Multiplayer.PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target);

        var state = StateOf(cardPlay);
        var cap = state.IsDarkfall ? 5 : 3;
        var bonus = Math.Min(state.Turn.AttacksPlayed, cap);

        await AttackAsync(
            choiceContext, cardPlay, cardPlay.Target, DynamicVars.Damage.IntValue + bonus);
    }
}
