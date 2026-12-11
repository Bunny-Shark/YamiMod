using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace YamiMod.Game.Content.Cards;

/// <summary>斩击：1 费，6 伤，黑暗 +1；暗堕 9 伤（角色设计 §3.1）。</summary>
[Pool(typeof(Pools.YamiCardPool))]
public sealed class SlashCard : YamiCardModel
{
    public SlashCard()
        : base(1, CardType.Attack, CardRarity.Basic, TargetType.AnyEnemy)
    {
    }

    public override string CardTitle => "斩击";

    public override string CardDescription =>
        "造成 {Damage:diff()} 点伤害。黑暗 +1。暗堕：{DarkfallDamage:diff()} 点伤害。";

    public override int DarknessDelta => 1;

    public override bool HasDarkfallEntry => true;

    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[]
    {
        new DamageVar(6, ValueProp.Move),
        new DamageVar("DarkfallDamage", 9, ValueProp.Move)
    };

    protected override void OnUpgrade()
    {
        DynamicVars.Damage.UpgradeValueBy(3);
        DynamicVars["DarkfallDamage"].UpgradeValueBy(3);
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
