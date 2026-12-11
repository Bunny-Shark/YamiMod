using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace YamiMod.Game.Content.Cards;

/// <summary>反噬：1 费，消耗 1 飞行造成 12 伤；无飞行则 6 伤；暗堕 16 伤。</summary>
[Pool(typeof(Pools.YamiCardPool))]
public sealed class BacklashCard : YamiCardModel
{
    public BacklashCard()
        : base(1, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy)
    {
    }

    public override string CardTitle => "反噬";

    public override string CardDescription =>
        "消耗 1 层[gold]飞行[/gold]，造成 {Damage:diff()} 点伤害。若无飞行，改为 6 点。暗堕：伤害提高 4 点。";

    public override bool HasDarkfallEntry => true;

    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[]
    {
        new DamageVar(12, ValueProp.Move)
    };

    protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(3);

    protected override async Task OnPlay(
        MegaCrit.Sts2.Core.GameActions.Multiplayer.PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target);

        var state = StateOf(cardPlay);
        var flight = Owner.Creature.Powers
            .OfType<Content.Powers.FlightPower>().FirstOrDefault();

        int damage;
        if (flight is not null && flight.Amount > 0)
        {
            await PowerCmd.Decrement(flight);
            state.FlightStacks = Math.Max(0, state.FlightStacks - 1);

            var baseDamage = DynamicVars.Damage.IntValue;
            damage = BaseDamage(baseDamage, baseDamage + 4, cardPlay);
        }
        else
        {
            damage = 6;
        }

        await AttackAsync(choiceContext, cardPlay, cardPlay.Target, damage);
    }
}
