using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;

namespace YamiMod.Game.Content.Cards;

/// <summary>诅咒·虚空：不可打出；回合开始时仍在手牌中则本回合抽牌 -1。</summary>
[Pool(typeof(Pools.YamiCardPool))]
public sealed class VoidCard : YamiCardModel
{
    public VoidCard()
        : base(0, CardType.Curse, CardRarity.Curse, TargetType.None)
    {
    }

    public override string CardTitle => "虚空";

    public override string CardDescription => "不可打出。回合开始时若仍在手牌中，本回合抽牌 -1。";

    public override IEnumerable<CardKeyword> CanonicalKeywords => new[] { CardKeyword.Unplayable };

    protected override async Task OnPlay(
        MegaCrit.Sts2.Core.GameActions.Multiplayer.PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        // 诅咒不可打出。
    }
}
