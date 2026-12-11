using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace YamiMod.Game.Content.Cards;

/// <summary>深呼吸：1 费，5 格挡。</summary>
[Pool(typeof(Pools.YamiCardPool))]
public sealed class DeepBreathCard : YamiCardModel
{
    public DeepBreathCard()
        : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
    {
    }

    public override string CardTitle => "深呼吸";

    public override string CardDescription => "获得 {Block:diff()} 点[gold]格挡[/gold]。黑暗 -3。";

    public override int DarknessDelta => -3;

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

        await MegaCrit.Sts2.Core.Commands.CreatureCmd.GainBlock(
            Owner.Creature, BlockAmount(DynamicVars.Block.IntValue, cardPlay), ValueProp.Move, cardPlay);
    }
}
