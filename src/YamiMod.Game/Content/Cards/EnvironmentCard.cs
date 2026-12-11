using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace YamiMod.Game.Content.Cards;

/// <summary>环境利用：1 费，获得等同于黑暗值的格挡（强化 +2）。</summary>
[Pool(typeof(Pools.YamiCardPool))]
public sealed class EnvironmentCard : YamiCardModel
{
    public EnvironmentCard()
        : base(1, CardType.Skill, CardRarity.Common, TargetType.Self)
    {
    }

    public override string CardTitle => "环境利用";

    public override string CardDescription =>
        "获得等同于黑暗值的[gold]格挡[/gold]（强化 +2）。";

    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[]
    {
        new DynamicVar("BlockBonus", 0)
    };

    protected override void OnUpgrade() => DynamicVars["BlockBonus"].UpgradeValueBy(2);

    protected override async Task OnPlay(
        MegaCrit.Sts2.Core.GameActions.Multiplayer.PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        if (await TryWeaponizeAsync(choiceContext, cardPlay))
        {
            return;
        }

        var state = StateOf(cardPlay);
        await GainBlockAsync(cardPlay, state.Darkness + DynamicVars["BlockBonus"].IntValue);
    }
}
