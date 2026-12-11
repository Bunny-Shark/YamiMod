using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace YamiMod.Game.Content.Cards;

/// <summary>事件卡·曲率残骸：抽 2 弃 2（强化抽 3）。</summary>
[Pool(typeof(Pools.YamiCardPool))]
public sealed class CurvatureWreckCard : YamiCardModel
{
    public CurvatureWreckCard()
        : base(0, CardType.Skill, CardRarity.Event, TargetType.Self)
    {
    }

    public override string CardTitle => "曲率残骸";

    public override string CardDescription => "抽 {Cards:diff()} 张牌，弃 2 张牌。";

    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[]
    {
        new CardsVar(2)
    };

    protected override void OnUpgrade() => DynamicVars.Cards.UpgradeValueBy(1);

    protected override async Task OnPlay(
        MegaCrit.Sts2.Core.GameActions.Multiplayer.PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        if (await TryWeaponizeAsync(choiceContext, cardPlay))
        {
            return;
        }

        await DrawAsync(choiceContext, DynamicVars.Cards.IntValue);
        await DiscardHandAsync(choiceContext, 2);
    }
}
