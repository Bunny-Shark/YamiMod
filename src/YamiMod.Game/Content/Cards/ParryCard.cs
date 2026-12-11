using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace YamiMod.Game.Content.Cards;

/// <summary>见切：1 费，8 格挡（强化 11），黑暗 -1。</summary>
[Pool(typeof(Pools.YamiCardPool))]
public sealed class ParryCard : YamiCardModel
{
    public ParryCard()
        : base(1, CardType.Skill, CardRarity.Common, TargetType.Self)
    {
    }

    public override string CardTitle => "见切";

    public override string CardDescription =>
        "获得 {Block:diff()} 点[gold]格挡[/gold]。黑暗 -1。";

    public override int DarknessDelta => -1;

    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[]
    {
        new BlockVar(8, ValueProp.Move)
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
    }
}
