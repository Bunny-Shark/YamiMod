using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace YamiMod.Game.Content.Cards;

/// <summary>事件卡·纳米增殖：回合结束黑暗 +1；强化回合开始额外 +1。</summary>
[Pool(typeof(Pools.YamiCardPool))]
public sealed class NanoProliferationCard : YamiCardModel
{
    public NanoProliferationCard()
        : base(1, CardType.Power, CardRarity.Event, TargetType.Self)
    {
    }

    public override string CardTitle => "纳米增殖";

    public override string CardDescription =>
        "回合结束时黑暗 +1。强化：回合开始时再获得 1 点黑暗。";

    protected override async Task OnPlay(
        MegaCrit.Sts2.Core.GameActions.Multiplayer.PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        if (await TryWeaponizeAsync(choiceContext, cardPlay))
        {
            return;
        }

        var state = StateOf(cardPlay);
        state.Combat.NanoProliferationDeployed = true;
        state.Combat.NanoProliferationStartBonus = IsUpgraded;
    }
}
