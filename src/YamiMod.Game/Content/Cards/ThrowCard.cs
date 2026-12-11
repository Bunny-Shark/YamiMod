using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace YamiMod.Game.Content.Cards;

/// <summary>投掷：1 费，7 伤；弃 1 抽 1；暗堕 10 伤。</summary>
[Pool(typeof(Pools.YamiCardPool))]
public sealed class ThrowCard : YamiCardModel
{
    public ThrowCard()
        : base(1, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy)
    {
    }

    public override string CardTitle => "投掷";

    public override string CardDescription =>
        "造成 {Damage:diff()} 点伤害。弃 1 张牌，抽 1 张牌。暗堕：伤害 +3。";

    public override bool HasDarkfallEntry => true;

    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[]
    {
        new DamageVar(7, ValueProp.Move)
    };

    protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(2);

    protected override async Task OnPlay(
        MegaCrit.Sts2.Core.GameActions.Multiplayer.PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target);

        var baseDamage = DynamicVars.Damage.IntValue;
        await AttackAsync(
            choiceContext,
            cardPlay,
            cardPlay.Target,
            BaseDamage(baseDamage, baseDamage + 3, cardPlay));

        await DiscardHandAsync(choiceContext, 1);
        await DrawAsync(choiceContext, 1);
    }
}
