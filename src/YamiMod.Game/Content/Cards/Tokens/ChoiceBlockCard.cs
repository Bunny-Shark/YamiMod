using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;

namespace YamiMod.Game.Content.Cards.Tokens;

/// <summary>变形选项：格挡。仅用于战斗内二选一展示，不可正常打出。</summary>
[Pool(typeof(Pools.YamiCardPool))]
public sealed class ChoiceBlockCard : YamiCardModel
{
    public ChoiceBlockCard()
        : base(0, CardType.Skill, CardRarity.Token, TargetType.Self)
    {
    }

    public override string CardTitle => "格挡";

    public override string CardDescription => "获得 8 点格挡（强化 10）。";

    protected override async Task OnPlay(
        MegaCrit.Sts2.Core.GameActions.Multiplayer.PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        // 仅作为选择项，不直接打出。
    }
}
