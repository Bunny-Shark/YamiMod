using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace YamiMod.Game.Content.Cards;

/// <summary>羽落：1 费，4 格挡，1 飞行（强化 7 格挡）。</summary>
[Pool(typeof(Pools.YamiCardPool))]
public sealed class FeatherFallCard : YamiCardModel
{
    public FeatherFallCard()
        : base(1, CardType.Skill, CardRarity.Common, TargetType.Self)
    {
    }

    public override string CardTitle => "羽落";

    public override string CardDescription =>
        "获得 {Block:diff()} 点[gold]格挡[/gold]，1 层[gold]飞行[/gold]。";

    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[]
    {
        new BlockVar(4, ValueProp.Move)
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

        await GainBlockAsync(cardPlay, DynamicVars.Block.IntValue);
        await GainFlightAsync(choiceContext, cardPlay, 1);
    }
}
