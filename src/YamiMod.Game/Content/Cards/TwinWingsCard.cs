using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;

namespace YamiMod.Game.Content.Cards;

/// <summary>双翼：1 费，5 伤 ×2；有飞行则 ×3；暗堕 6 伤 ×2。</summary>
[Pool(typeof(Pools.YamiCardPool))]
public sealed class TwinWingsCard : YamiCardModel
{
    public TwinWingsCard()
        : base(1, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy)
    {
    }

    public override string CardTitle => "双翼";

    public override string CardDescription =>
        "造成 {Damage:diff()} 点伤害 2 次。若你有[gold]飞行[/gold]，改为 3 次。暗堕：伤害提高 1 点。";

    public override bool HasDarkfallEntry => true;

    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[]
    {
        new DamageVar(5, ValueProp.Move)
    };

    protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(1);

    protected override async Task OnPlay(
        MegaCrit.Sts2.Core.GameActions.Multiplayer.PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target);

        var state = StateOf(cardPlay);
        var baseDamage = DynamicVars.Damage.IntValue;
        var damage = BaseDamage(baseDamage, baseDamage + 1, cardPlay);

        var hits = 2;
        if (!state.IsDarkfall)
        {
            var flight = Owner.Creature.Powers
                .OfType<Content.Powers.FlightPower>().FirstOrDefault()?.Amount ?? 0;
            if (flight > 0)
            {
                hits = 3;
            }
        }

        await AttackAsync(choiceContext, cardPlay, cardPlay.Target, damage, hits);
    }
}
