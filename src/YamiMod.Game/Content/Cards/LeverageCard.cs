using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace YamiMod.Game.Content.Cards;

/// <summary>借力：1 费，5 伤；获得格挡 = 本回合已打出攻击牌数 ×2（强化 ×3）。</summary>
[Pool(typeof(Pools.YamiCardPool))]
public sealed class LeverageCard : YamiCardModel
{
    public LeverageCard()
        : base(1, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy)
    {
    }

    public override string CardTitle => "借力";

    public override string CardDescription =>
        "造成 {Damage:diff()} 点伤害。获得格挡 = 本回合已打出攻击牌数 ×{BlockPerAttack:diff()}。";

    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[]
    {
        new DamageVar(5, ValueProp.Move),
        new DynamicVar("BlockPerAttack", 2)
    };

    protected override void OnUpgrade() => DynamicVars["BlockPerAttack"].UpgradeValueBy(1);

    protected override async Task OnPlay(
        MegaCrit.Sts2.Core.GameActions.Multiplayer.PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target);

        var state = StateOf(cardPlay);
        var attacks = state.Turn.AttacksPlayed;

        await AttackAsync(choiceContext, cardPlay, cardPlay.Target, DynamicVars.Damage.IntValue);
        await GainBlockAsync(cardPlay, attacks * DynamicVars["BlockPerAttack"].IntValue);
    }
}
