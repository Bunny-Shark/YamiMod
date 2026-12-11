using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;

namespace YamiMod.Game.Content.Cards;

/// <summary>沉沦：1 费能力。回合结束黑暗 +1；强化后黑暗 ≥8 抽 1。</summary>
[Pool(typeof(Pools.YamiCardPool))]
public sealed class SinkCard : YamiCardModel
{
    public SinkCard()
        : base(1, CardType.Power, CardRarity.Uncommon, TargetType.Self)
    {
    }

    public override string CardTitle => "沉沦";

    public override string CardDescription =>
        "回合结束时黑暗 +1。强化：若黑暗 ≥8，抽 1 张牌。";

    protected override async Task OnPlay(
        MegaCrit.Sts2.Core.GameActions.Multiplayer.PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        if (await TryWeaponizeAsync(choiceContext, cardPlay))
        {
            return;
        }

        var state = StateOf(cardPlay);
        state.Combat.SinkDeployed = true;
        state.Combat.SinkDrawIfHigh = IsUpgraded;
    }
}
