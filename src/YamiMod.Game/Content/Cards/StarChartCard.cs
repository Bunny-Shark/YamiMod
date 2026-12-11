using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;

namespace YamiMod.Game.Content.Cards;

/// <summary>事件卡·星图：从抽牌堆检索 1 张牌（强化 0 费）。</summary>
[Pool(typeof(Pools.YamiCardPool))]
public sealed class StarChartCard : YamiCardModel
{
    public StarChartCard()
        : base(1, CardType.Skill, CardRarity.Event, TargetType.Self)
    {
    }

    public override string CardTitle => "星图";

    public override string CardDescription => "从抽牌堆检索 1 张牌，加入手牌。";

    protected override void OnUpgrade() => EnergyCost.UpgradeBy(-1);

    protected override async Task OnPlay(
        MegaCrit.Sts2.Core.GameActions.Multiplayer.PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        if (await TryWeaponizeAsync(choiceContext, cardPlay))
        {
            return;
        }

        await RetrieveFromDrawAsync(choiceContext, 1);
    }
}
