using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace YamiMod.Game.Content.Cards;

/// <summary>千刃：3 费，对随机敌人造成 3 伤 × 黑暗值（不受力量）；暗堕 4 伤 ×。</summary>
[Pool(typeof(Pools.YamiCardPool))]
public sealed class ThousandBladesCard : YamiCardModel
{
    public ThousandBladesCard()
        : base(3, CardType.Attack, CardRarity.Rare, TargetType.AnyEnemy)
    {
    }

    public override string CardTitle => "千刃";

    public override string CardDescription =>
        "对随机敌人造成 {Damage:diff()} 点伤害，次数等于黑暗值。不受力量加成。暗堕：伤害提高 1 点。";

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
        var state = StateOf(cardPlay);
        var perHit = BaseDamage(DynamicVars.Damage.IntValue, 4, cardPlay);
        if (IsUpgraded)
        {
            perHit += 1;
        }

        await AttackRandomUnpoweredAsync(choiceContext, cardPlay, perHit, state.Darkness);
    }
}
