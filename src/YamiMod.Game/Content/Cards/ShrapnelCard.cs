using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;

namespace YamiMod.Game.Content.Cards;

/// <summary>碎石弹：1 费，6 伤；目标每有 1 层易伤，伤害 +2；暗堕 9 伤。</summary>
[Pool(typeof(Pools.YamiCardPool))]
public sealed class ShrapnelCard : YamiCardModel
{
    public ShrapnelCard()
        : base(1, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy)
    {
    }

    public override string CardTitle => "碎石弹";

    public override string CardDescription =>
        "造成 {Damage:diff()} 点伤害。目标每有 1 层[gold]易伤[/gold]，伤害 +2。暗堕：伤害提高 3 点。";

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

        var vulnerable = cardPlay.Target.Powers
            .OfType<VulnerablePower>()
            .FirstOrDefault()?.Amount ?? 0;

        damage += vulnerable * 2;
        await AttackAsync(choiceContext, cardPlay, cardPlay.Target, damage);
    }
}
