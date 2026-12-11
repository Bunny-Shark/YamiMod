using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace YamiMod.Game.Content.Cards;

/// <summary>空间锚：1 费，6 格挡，转移 1 种可转移负面状态（强化 9 格挡）。</summary>
[Pool(typeof(Pools.YamiCardPool))]
public sealed class SpaceAnchorCard : YamiCardModel
{
    public SpaceAnchorCard()
        : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.AnyEnemy)
    {
    }

    public override string CardTitle => "空间锚";

    public override string CardDescription =>
        "获得 {Block:diff()} 点[gold]格挡[/gold]，转移 1 种可转移的负面状态给目标。";

    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[]
    {
        new BlockVar(6, ValueProp.Move)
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

        ArgumentNullException.ThrowIfNull(cardPlay.Target);
        await GainBlockAsync(cardPlay, DynamicVars.Block.IntValue);
        await TransferDebuffsAsync(choiceContext, cardPlay.Target, 1);
    }
}
