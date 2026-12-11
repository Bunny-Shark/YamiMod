using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace YamiMod.Game.Content.Cards;

/// <summary>猎杀：1 费，9 伤；目标 &lt;50% 血则抽 1；暗堕 13 伤。</summary>
[Pool(typeof(Pools.YamiCardPool))]
public sealed class HuntCard : YamiCardModel
{
    public HuntCard()
        : base(1, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy)
    {
    }

    public override string CardTitle => "猎杀";

    public override string CardDescription =>
        "造成 {Damage:diff()} 点伤害。若目标生命低于 50%，抽 1 张牌。暗堕：伤害提高 4 点。";

    public override bool HasDarkfallEntry => true;

    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[]
    {
        new DamageVar(9, ValueProp.Move)
    };

    protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(2);

    protected override async Task OnPlay(
        MegaCrit.Sts2.Core.GameActions.Multiplayer.PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target);

        var target = cardPlay.Target;
        var lowHp = target.CurrentHp * 2 < target.MaxHp;

        var baseDamage = DynamicVars.Damage.IntValue;
        await AttackAsync(
            choiceContext,
            cardPlay,
            target,
            BaseDamage(baseDamage, baseDamage + 4, cardPlay));

        if (lowHp)
        {
            await DrawAsync(choiceContext, 1);
        }
    }
}
