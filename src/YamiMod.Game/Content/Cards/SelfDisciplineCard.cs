using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace YamiMod.Game.Content.Cards;

/// <summary>事件卡·自制心：每回合第一次黑暗下降抽 1；强化触发时额外黑暗 -1。</summary>
[Pool(typeof(Pools.YamiCardPool))]
public sealed class SelfDisciplineCard : YamiCardModel
{
    public SelfDisciplineCard()
        : base(0, CardType.Power, CardRarity.Event, TargetType.Self)
    {
    }

    public override string CardTitle => "自制心";

    public override string CardDescription =>
        "每回合第一次因卡牌效果使黑暗下降时，抽 1 张牌。强化：触发时额外黑暗 -1。";

    protected override async Task OnPlay(
        MegaCrit.Sts2.Core.GameActions.Multiplayer.PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        if (await TryWeaponizeAsync(choiceContext, cardPlay))
        {
            return;
        }

        var state = StateOf(cardPlay);
        state.Combat.SelfDisciplineDeployed = true;
        state.Combat.SelfDisciplineExtraDarkness = IsUpgraded;
    }
}
