using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace YamiMod.Game.Content.Cards;

/// <summary>滑铲：1 费，7 格挡；黑暗 ≤3 再 +3（强化 10 格挡）。</summary>
[Pool(typeof(Pools.YamiCardPool))]
public sealed class SlideCard : YamiCardModel
{
    public SlideCard()
        : base(1, CardType.Skill, CardRarity.Common, TargetType.Self)
    {
    }

    public override string CardTitle => "滑铲";

    public override string CardDescription =>
        "获得 {Block:diff()} 点[gold]格挡[/gold]。若黑暗 ≤3，再 +3。";

    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[]
    {
        new BlockVar(7, ValueProp.Move)
    };

    protected override void OnUpgrade() => DynamicVars.Block.UpgradeValueBy(3);

    protected override async Task OnPlay(
        MegaCrit.Sts2.Core.GameActions.Multiplayer.PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        if (await TryWeaponizeAsync(choiceContext, cardPlay))
        {
            return;
        }

        var block = DynamicVars.Block.IntValue;
        if (Core.Rules.DarknessRules.IsHumanForm(StateOf(cardPlay)))
        {
            block += 3;
        }

        await GainBlockAsync(cardPlay, block);
    }
}
