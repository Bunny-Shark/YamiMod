using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace YamiMod.Game.Content.Cards;

/// <summary>双刃：1 费，3 伤 ×2，黑暗 +1；暗堕 4 伤 ×2。</summary>
[Pool(typeof(Pools.YamiCardPool))]
public sealed class TwinBladeCard : YamiCardModel
{
    public TwinBladeCard()
        : base(1, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy)
    {
    }

    public override string CardTitle => "双刃";

    public override string CardDescription =>
        "造成 {Damage:diff()} 点伤害 2 次。黑暗 +1。暗堕：伤害 +1。";

    public override int DarknessDelta => 1;

    public override bool HasDarkfallEntry => true;

    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[]
    {
        new DamageVar(3, ValueProp.Move)
    };

    protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(1);

    protected override async Task OnPlay(
        MegaCrit.Sts2.Core.GameActions.Multiplayer.PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target);

        var baseDamage = DynamicVars.Damage.IntValue;
        await AttackAsync(
            choiceContext,
            cardPlay,
            cardPlay.Target,
            BaseDamage(baseDamage, baseDamage + 1, cardPlay),
            hits: 2);
    }
}
