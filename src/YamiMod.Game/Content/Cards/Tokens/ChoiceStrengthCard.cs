using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;

namespace YamiMod.Game.Content.Cards.Tokens;

/// <summary>变形选项：力量。仅用于战斗内二选一展示，不可正常打出。</summary>
[Pool(typeof(Pools.YamiCardPool))]
public sealed class ChoiceStrengthCard : YamiCardModel
{
    public ChoiceStrengthCard()
        : base(0, CardType.Skill, CardRarity.Token, TargetType.Self)
    {
    }

    public override string CardTitle => "力量";

    public override string CardDescription => "获得 2 点力量（强化 3）。";

    protected override async Task OnPlay(
        MegaCrit.Sts2.Core.GameActions.Multiplayer.PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        // 仅作为选择项，不直接打出。
    }
}
