using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace YamiMod.Game.Content.Cards;

/// <summary>土枪：1 费，8 伤；本回合打出过 token 则 +4；暗堕 12 伤（角色设计 §3.3）。</summary>
[Pool(typeof(Pools.YamiCardPool))]
public sealed class EarthSpearCard : YamiCardModel
{
    public EarthSpearCard()
        : base(1, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy)
    {
    }

    public override string CardTitle => "土枪";

    public override string CardDescription =>
        "造成 {Damage:diff()} 点伤害。若本回合打出过「水刃」，伤害 +4。暗堕：伤害提高 4 点。";

    public override bool HasDarkfallEntry => true;

    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[]
    {
        new DamageVar(8, ValueProp.Move)
    };

    protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(2);

    protected override async Task OnPlay(
        MegaCrit.Sts2.Core.GameActions.Multiplayer.PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target);

        var state = StateOf(cardPlay);
        var baseDamage = DynamicVars.Damage.IntValue;
        var damage = BaseDamage(baseDamage, baseDamage + 4, cardPlay);

        if (state.Turn.TokenPlayed)
        {
            damage += 4;
        }

        await AttackAsync(choiceContext, cardPlay, cardPlay.Target, damage);
    }
}
