using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;

namespace YamiMod.Game.Content.Cards;

/// <summary>事件卡·虫洞发生器：本回合你的攻击无视格挡。</summary>
[Pool(typeof(Pools.YamiCardPool))]
public sealed class WormholeGeneratorCard : YamiCardModel
{
    public WormholeGeneratorCard()
        : base(1, CardType.Skill, CardRarity.Event, TargetType.Self)
    {
    }

    public override string CardTitle => "虫洞发生器";

    public override string CardDescription => "本回合你的攻击无视[gold]格挡[/gold]。";

    protected override async Task OnPlay(
        MegaCrit.Sts2.Core.GameActions.Multiplayer.PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        if (await TryWeaponizeAsync(choiceContext, cardPlay))
        {
            return;
        }

        StateOf(cardPlay).Turn.AttacksIgnoreBlock = true;
    }
}
