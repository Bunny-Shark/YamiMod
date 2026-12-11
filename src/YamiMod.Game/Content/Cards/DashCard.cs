using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace YamiMod.Game.Content.Cards;

/// <summary>突进：1 费，5 伤，黑暗 +2；暗堕 9 伤（角色设计 §3.2）。</summary>
[Pool(typeof(Pools.YamiCardPool))]
public sealed class DashCard : YamiCardModel
{
    public DashCard()
        : base(1, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy)
    {
    }

    public override string CardTitle => "突进";

    public override string CardDescription =>
        "造成 {Damage:diff()} 点伤害。黑暗 +2。暗堕：{DarkfallDamage:diff()} 点伤害。";

    public override int DarknessDelta => 2;

    public override bool HasDarkfallEntry => true;

    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[]
    {
        new DamageVar(5, ValueProp.Move),
        new DamageVar("DarkfallDamage", 9, ValueProp.Move)
    };

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(1);
        DynamicVars["DarkfallDamage"].UpgradeValueBy(1);
    }

    protected override async Task OnPlay(
        MegaCrit.Sts2.Core.GameActions.Multiplayer.PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target);

        await AttackAsync(
            choiceContext,
            cardPlay,
            cardPlay.Target,
            BaseDamage(DynamicVars.Damage.IntValue, DynamicVars["DarkfallDamage"].IntValue, cardPlay));
    }
}
