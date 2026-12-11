using BaseLib.Abstracts;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace YamiMod.Game.Content.Cards;

/// <summary>
/// 防御：1 费，5 格挡。
/// 走原生 CreatureCmd.GainBlock，让格挡、敏捷、格挡相关遗物正常生效。
/// </summary>
[Pool(typeof(Pools.YamiCardPool))]
public sealed class DefendCard : YamiCardModel
{
    public DefendCard()
        : base(1, CardType.Skill, CardRarity.Basic, TargetType.Self)
    {
    }

    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[]
    {
        new BlockVar(5, ValueProp.Move)
    };

    protected override void OnUpgrade() => DynamicVars.Block.UpgradeValueBy(3);

    protected override async Task OnPlay(
        MegaCrit.Sts2.Core.GameActions.Multiplayer.PlayerChoiceContext choiceContext,
        MegaCrit.Sts2.Core.Entities.Cards.CardPlay cardPlay)
    {
        await MegaCrit.Sts2.Core.Commands.CreatureCmd.GainBlock(
            Owner.Creature, DynamicVars.Block, cardPlay);
    }
}
