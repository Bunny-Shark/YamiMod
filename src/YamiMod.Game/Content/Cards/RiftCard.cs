using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace YamiMod.Game.Content.Cards;

/// <summary>裂隙：1 费，6 伤，无视格挡；目标有格挡则抽 1；暗堕 9 伤。</summary>
[Pool(typeof(Pools.YamiCardPool))]
public sealed class RiftCard : YamiCardModel
{
    public RiftCard()
        : base(1, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy)
    {
    }

    public override string CardTitle => "裂隙";

    public override string CardDescription =>
        "造成 {Damage:diff()} 点伤害，无视[gold]格挡[/gold]。若目标有格挡，抽 1 张牌。暗堕：伤害提高 3 点。";

    public override bool HasDarkfallEntry => true;

    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[]
    {
        new DamageVar(6, ValueProp.Move)
    };

    protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(2);

    protected override async Task OnPlay(
        MegaCrit.Sts2.Core.GameActions.Multiplayer.PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target);

        var target = cardPlay.Target;
        var hadBlock = target.Block > 0;

        var baseDamage = DynamicVars.Damage.IntValue;
        await DamageUnblockedAsync(
            choiceContext,
            cardPlay,
            target,
            BaseDamage(baseDamage, baseDamage + 3, cardPlay));

        if (hadBlock)
        {
            await DrawAsync(choiceContext, 1);
        }
    }
}
