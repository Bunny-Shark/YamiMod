using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;

namespace YamiMod.Game.Content.Cards;

/// <summary>诅咒·暴走印记：不可打出；回合结束时仍在手牌中则黑暗 +1。</summary>
[Pool(typeof(Pools.YamiCardPool))]
public sealed class BerserkMarkCard : YamiCardModel
{
    public BerserkMarkCard()
        : base(0, CardType.Curse, CardRarity.Curse, TargetType.None)
    {
    }

    public override string CardTitle => "暴走印记";

    public override string CardDescription => "不可打出。回合结束时若仍在手牌中，黑暗 +1。";

    public override IEnumerable<CardKeyword> CanonicalKeywords => new[] { CardKeyword.Unplayable };

    protected override async Task OnPlay(
        MegaCrit.Sts2.Core.GameActions.Multiplayer.PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        // 诅咒不可打出。
    }
}
