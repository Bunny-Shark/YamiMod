using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace YamiMod.Game.Content.Cards;

/// <summary>发槌：2 费，12 伤；目标有格挡则伤害翻倍；暗堕 16 伤。</summary>
[Pool(typeof(Pools.YamiCardPool))]
public sealed class HammerCard : YamiCardModel
{
    public HammerCard()
        : base(2, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy)
    {
    }

    public override string CardTitle => "发槌";

    public override string CardDescription =>
        "造成 {Damage:diff()} 点伤害。若目标有[gold]格挡[/gold]，伤害翻倍。暗堕：伤害提高 4 点。";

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

        var baseDamage = DynamicVars.Damage.IntValue;
        var damage = BaseDamage(baseDamage, baseDamage + 4, cardPlay);
        if (cardPlay.Target.Block > 0)
        {
            damage *= 2;
        }

        await AttackAsync(choiceContext, cardPlay, cardPlay.Target, damage);
    }
}
