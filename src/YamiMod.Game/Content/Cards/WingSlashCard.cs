using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;

namespace YamiMod.Game.Content.Cards;

/// <summary>翼斩：1 费，6 伤；有飞行则 +4；暗堕 10 伤。</summary>
[Pool(typeof(Pools.YamiCardPool))]
public sealed class WingSlashCard : YamiCardModel
{
    public WingSlashCard()
        : base(1, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy)
    {
    }

    public override string CardTitle => "翼斩";

    public override string CardDescription =>
        "造成 {Damage:diff()} 点伤害。若你有[gold]飞行[/gold]，伤害 +4。暗堕：伤害提高 4 点。";

    public override bool HasDarkfallEntry => true;

    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[]
    {
        new DamageVar(6, ValueProp.Move)
    };

    protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(1);

    protected override async Task OnPlay(
        MegaCrit.Sts2.Core.GameActions.Multiplayer.PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target);

        var baseDamage = DynamicVars.Damage.IntValue;
        var damage = BaseDamage(baseDamage, baseDamage + 4, cardPlay);

        var flight = Owner.Creature.Powers.OfType<Content.Powers.FlightPower>().FirstOrDefault()?.Amount ?? 0;
        if (flight > 0)
        {
            damage += 4;
        }

        await AttackAsync(choiceContext, cardPlay, cardPlay.Target, damage);
    }
}
