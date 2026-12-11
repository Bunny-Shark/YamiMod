using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace YamiMod.Game.Content.Cards;

/// <summary>折跃：2 费，2 飞行，抽 1（强化抽 2）。</summary>
[Pool(typeof(Pools.YamiCardPool))]
public sealed class FoldJumpCard : YamiCardModel
{
    public FoldJumpCard()
        : base(2, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
    {
    }

    public override string CardTitle => "折跃";

    public override string CardDescription =>
        "获得 2 层[gold]飞行[/gold]，抽 {Cards:diff()} 张牌。";

    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[]
    {
        new CardsVar(1)
    };

    protected override void OnUpgrade() => DynamicVars.Cards.UpgradeValueBy(1);

    protected override async Task OnPlay(
        MegaCrit.Sts2.Core.GameActions.Multiplayer.PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        if (await TryWeaponizeAsync(choiceContext, cardPlay))
        {
            return;
        }

        await GainFlightAsync(choiceContext, cardPlay, 2);
        await DrawAsync(choiceContext, DynamicVars.Cards.IntValue);
    }
}
