using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace YamiMod.Game.Content.Cards;

/// <summary>髪刃乱舞：2 费，对随机敌人造成 2 伤 × 黑暗值（不受力量）；暗堕 3 伤 ×。</summary>
[Pool(typeof(Pools.YamiCardPool))]
public sealed class HairBladeDanceCard : YamiCardModel
{
    public HairBladeDanceCard()
        : base(2, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy)
    {
    }

    public override string CardTitle => "髪刃乱舞";

    public override string CardDescription =>
        "对随机敌人造成 {Damage:diff()} 点伤害，次数等于黑暗值。不受力量加成。暗堕：伤害提高 1 点。";

    public override bool HasDarkfallEntry => true;

    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[]
    {
        new DamageVar(2, ValueProp.Move)
    };

    protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(1);

    protected override async Task OnPlay(
        MegaCrit.Sts2.Core.GameActions.Multiplayer.PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        var state = StateOf(cardPlay);
        var perHit = BaseDamage(DynamicVars.Damage.IntValue, 3, cardPlay);
        if (IsUpgraded)
        {
            perHit += 1;
        }

        await AttackRandomUnpoweredAsync(choiceContext, cardPlay, perHit, state.Darkness);
    }
}
