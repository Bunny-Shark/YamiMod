using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace YamiMod.Game.Content.Cards;

/// <summary>空间折叠：2 费，本回合你的攻击命中所有敌人；强化抽 1。</summary>
[Pool(typeof(Pools.YamiCardPool))]
public sealed class SpaceFoldCard : YamiCardModel
{
    public SpaceFoldCard()
        : base(2, CardType.Skill, CardRarity.Rare, TargetType.Self)
    {
    }

    public override string CardTitle => "空间折叠";

    public override string CardDescription =>
        "本回合你的攻击命中所有敌人。强化：抽 1 张牌。";

    protected override async Task OnPlay(
        MegaCrit.Sts2.Core.GameActions.Multiplayer.PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        if (await TryWeaponizeAsync(choiceContext, cardPlay))
        {
            return;
        }

        StateOf(cardPlay).Turn.AttacksHitAll = true;

        if (IsUpgraded)
        {
            await DrawAsync(choiceContext, 1);
        }
    }
}
