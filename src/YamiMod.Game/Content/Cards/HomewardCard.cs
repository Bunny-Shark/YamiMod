using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;

namespace YamiMod.Game.Content.Cards;

/// <summary>归航：1 费，从弃牌堆检索 1 张牌，消耗；强化 0 费。</summary>
[Pool(typeof(Pools.YamiCardPool))]
public sealed class HomewardCard : YamiCardModel
{
    public HomewardCard()
        : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
    {
    }

    public override string CardTitle => "归航";

    public override string CardDescription => "从弃牌堆检索 1 张牌，加入手牌。消耗。";

    public override IEnumerable<CardKeyword> CanonicalKeywords => new[] { CardKeyword.Exhaust };

    protected override void OnUpgrade() => EnergyCost.UpgradeBy(-1);

    protected override async Task OnPlay(
        MegaCrit.Sts2.Core.GameActions.Multiplayer.PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        if (await TryWeaponizeAsync(choiceContext, cardPlay))
        {
            return;
        }

        await RetrieveFromDiscardAsync(choiceContext, 1);
    }
}
