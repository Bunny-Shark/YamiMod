using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace YamiMod.Game.Content.Cards;

/// <summary>闪身：1 费，5 格挡，黑暗 -1，抽 1（角色设计 §3.2）。</summary>
[Pool(typeof(Pools.YamiCardPool))]
public sealed class SidestepCard : YamiCardModel
{
    public SidestepCard()
        : base(1, CardType.Skill, CardRarity.Common, TargetType.Self)
    {
    }

    public override string CardTitle => "闪身";

    public override string CardDescription =>
        "获得 {Block:diff()} 点[gold]格挡[/gold]。黑暗 -1。抽 1 张牌。";

    public override int DarknessDelta => -1;

    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[]
    {
        new BlockVar(5, ValueProp.Move)
    };

    protected override void OnUpgrade() => DynamicVars.Block.UpgradeValueBy(2);

    protected override async Task OnPlay(
        MegaCrit.Sts2.Core.GameActions.Multiplayer.PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        if (await TryWeaponizeAsync(choiceContext, cardPlay))
        {
            return;
        }

        await GainBlockAsync(cardPlay, DynamicVars.Block.IntValue);
        await DrawAsync(choiceContext, 1);
    }
}
