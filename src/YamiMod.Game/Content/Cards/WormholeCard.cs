using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace YamiMod.Game.Content.Cards;

/// <summary>虫洞：1 费，转移至多 2 种可转移负面状态；强化再抽 1。</summary>
[Pool(typeof(Pools.YamiCardPool))]
public sealed class WormholeCard : YamiCardModel
{
    public WormholeCard()
        : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.AnyEnemy)
    {
    }

    public override string CardTitle => "虫洞";

    public override string CardDescription =>
        "将至多 2 种可转移的负面状态（全部层数）转移给目标敌人。强化：再抽 1 张牌。";

    protected override async Task OnPlay(
        MegaCrit.Sts2.Core.GameActions.Multiplayer.PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        if (await TryWeaponizeAsync(choiceContext, cardPlay))
        {
            return;
        }

        ArgumentNullException.ThrowIfNull(cardPlay.Target);
        await TransferDebuffsAsync(choiceContext, cardPlay.Target, 2);

        if (IsUpgraded)
        {
            await DrawAsync(choiceContext, 1);
        }
    }
}
