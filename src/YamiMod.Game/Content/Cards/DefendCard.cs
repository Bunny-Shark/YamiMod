using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace YamiMod.Game.Content.Cards;

/// <summary>防御：1 费，5 格挡。</summary>
[Pool(typeof(Pools.YamiCardPool))]
public sealed class DefendCard : YamiCardModel
{
    public DefendCard()
        : base(1, CardType.Skill, CardRarity.Basic, TargetType.Self)
    {
    }

    public override string CardTitle => "防御";

    public override string CardDescription => "获得 {Block:diff()} 点[gold]格挡[/gold]。";

    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[]
    {
        new BlockVar(5, ValueProp.Move)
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

        await MegaCrit.Sts2.Core.Commands.CreatureCmd.GainBlock(
            Owner.Creature, BlockAmount(DynamicVars.Block.IntValue, cardPlay), ValueProp.Move, cardPlay);
    }
}
