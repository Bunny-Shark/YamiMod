using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace YamiMod.Game.Content.Cards;

/// <summary>处决·极：2 费，12 伤；若击杀返还 1 能量；暗堕 16 伤。</summary>
[Pool(typeof(Pools.YamiCardPool))]
public sealed class ExecuteExtremeCard : YamiCardModel
{
    public ExecuteExtremeCard()
        : base(2, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy)
    {
    }

    public override string CardTitle => "处决·极";

    public override string CardDescription =>
        "造成 {Damage:diff()} 点伤害。若击杀目标，返还 1 点能量。暗堕：伤害提高 4 点。";

    public override bool HasDarkfallEntry => true;

    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[]
    {
        new DamageVar(12, ValueProp.Move)
    };

    protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(2);

    protected override async Task OnPlay(
        MegaCrit.Sts2.Core.GameActions.Multiplayer.PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target);

        var target = cardPlay.Target;
        var baseDamage = DynamicVars.Damage.IntValue;
        await AttackAsync(
            choiceContext,
            cardPlay,
            target,
            BaseDamage(baseDamage, baseDamage + 4, cardPlay));

        if (target.CurrentHp <= 0)
        {
            await GainEnergyAsync(1);
        }
    }
}
