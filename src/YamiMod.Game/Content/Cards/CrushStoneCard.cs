using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace YamiMod.Game.Content.Cards;

/// <summary>碎石：1 费，6 伤；目标有格挡则 +4；暗堕 9 伤（角色设计 §3.2）。</summary>
[Pool(typeof(Pools.YamiCardPool))]
public sealed class CrushStoneCard : YamiCardModel
{
    public CrushStoneCard()
        : base(1, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy)
    {
    }

    public override string CardTitle => "碎石";

    public override string CardDescription =>
        "造成 {Damage:diff()} 点伤害。若目标有格挡，伤害 +4。暗堕：伤害提高 3 点。";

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
        var damage = BaseDamage(baseDamage, baseDamage + 3, cardPlay);
        if (cardPlay.Target.Block > 0)
        {
            damage += 4;
        }

        await AttackAsync(choiceContext, cardPlay, cardPlay.Target, damage);
    }
}
