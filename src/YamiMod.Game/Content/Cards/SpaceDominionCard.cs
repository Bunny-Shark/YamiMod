using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;

namespace YamiMod.Game.Content.Cards;

/// <summary>空间主宰：3 费能力。每回合第一次攻击命中所有敌人；强化抽 1。</summary>
[Pool(typeof(Pools.YamiCardPool))]
public sealed class SpaceDominionCard : YamiCardModel
{
    public SpaceDominionCard()
        : base(3, CardType.Power, CardRarity.Rare, TargetType.Self)
    {
    }

    public override string CardTitle => "空间主宰";

    public override string CardDescription =>
        "每回合第一次攻击命中所有敌人。强化：打出时抽 1 张牌。";

    protected override async Task OnPlay(
        MegaCrit.Sts2.Core.GameActions.Multiplayer.PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        if (await TryWeaponizeAsync(choiceContext, cardPlay))
        {
            return;
        }

        StateOf(cardPlay).Combat.SpaceDominionDeployed = true;

        if (IsUpgraded)
        {
            await DrawAsync(choiceContext, 1);
        }
    }
}
