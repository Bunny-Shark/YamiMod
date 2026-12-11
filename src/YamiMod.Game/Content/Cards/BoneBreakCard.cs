using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace YamiMod.Game.Content.Cards;

/// <summary>断骨：2 费，14 伤，施加 1 易伤；暗堕 18 伤并 2 易伤。</summary>
[Pool(typeof(Pools.YamiCardPool))]
public sealed class BoneBreakCard : YamiCardModel
{
    public BoneBreakCard()
        : base(2, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy)
    {
    }

    public override string CardTitle => "断骨";

    public override string CardDescription =>
        "造成 {Damage:diff()} 点伤害，施加 1 层[gold]易伤[/gold]。暗堕：伤害提高 4 点，施加 2 层。";

    public override bool HasDarkfallEntry => true;

    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[]
    {
        new DamageVar(14, ValueProp.Move)
    };

    protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(2);

    protected override async Task OnPlay(
        MegaCrit.Sts2.Core.GameActions.Multiplayer.PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target);

        var state = StateOf(cardPlay);
        var baseDamage = DynamicVars.Damage.IntValue;
        await AttackAsync(
            choiceContext,
            cardPlay,
            cardPlay.Target,
            BaseDamage(baseDamage, baseDamage + 4, cardPlay));

        await ApplyVulnerableAsync(choiceContext, cardPlay.Target, state.IsDarkfall ? 2 : 1);
    }
}
