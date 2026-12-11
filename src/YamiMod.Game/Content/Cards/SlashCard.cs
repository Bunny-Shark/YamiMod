using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace YamiMod.Game.Content.Cards;

/// <summary>斩击：1 费，6 伤，黑暗 +1。</summary>
[Pool(typeof(Pools.YamiCardPool))]
public sealed class SlashCard : YamiCardModel
{
    public SlashCard()
        : base(1, CardType.Attack, CardRarity.Basic, TargetType.AnyEnemy)
    {
    }

    public override string CardTitle => "斩击";

    public override string CardDescription => "造成 {Damage:diff()} 点伤害。黑暗 +1。";

    public override int DarknessDelta => 1;

    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[]
    {
        new DamageVar(6, ValueProp.Move)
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
