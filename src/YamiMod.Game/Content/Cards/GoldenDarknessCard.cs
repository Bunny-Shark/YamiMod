using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace YamiMod.Game.Content.Cards;

/// <summary>黄金之闇：2 费，稀有攻击，12 伤。</summary>
[Pool(typeof(Pools.YamiCardPool))]
public sealed class GoldenDarknessCard : YamiCardModel
{
    public GoldenDarknessCard()
        : base(2, CardType.Attack, CardRarity.Rare, TargetType.AnyEnemy)
    {
    }

    public override string CardTitle => "黄金之闇";

    public override string CardDescription => "造成 {Damage:diff()} 点伤害。";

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

        await MegaCrit.Sts2.Core.Commands.DamageCmd
            .Attack(DynamicVars.Damage.BaseValue)
            .FromCard(this, cardPlay)
            .Targeting(cardPlay.Target)
            .WithHitFx(MegaCrit.Sts2.Core.Commands.VfxCmd.slashPath)
            .Execute(choiceContext);
    }
}
