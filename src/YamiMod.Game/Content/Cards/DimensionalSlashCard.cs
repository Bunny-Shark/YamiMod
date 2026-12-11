using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace YamiMod.Game.Content.Cards;

/// <summary>次元斩：2 费，10 伤，无视格挡；暗堕 14 伤。</summary>
[Pool(typeof(Pools.YamiCardPool))]
public sealed class DimensionalSlashCard : YamiCardModel
{
    public DimensionalSlashCard()
        : base(2, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy)
    {
    }

    public override string CardTitle => "次元斩";

    public override string CardDescription =>
        "造成 {Damage:diff()} 点伤害，无视[gold]格挡[/gold]。暗堕：伤害提高 4 点。";

    public override bool HasDarkfallEntry => true;

    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[]
    {
        new DamageVar(10, ValueProp.Move)
    };

    protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(1);

    protected override async Task OnPlay(
        MegaCrit.Sts2.Core.GameActions.Multiplayer.PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target);

        var baseDamage = DynamicVars.Damage.IntValue;
        await DamageUnblockedAsync(
            choiceContext,
            cardPlay,
            cardPlay.Target,
            BaseDamage(baseDamage, baseDamage + 4, cardPlay));
    }
}
