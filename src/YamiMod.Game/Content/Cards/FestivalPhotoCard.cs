using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace YamiMod.Game.Content.Cards;

/// <summary>事件卡·学园祭照片：抽 1；人形再抽 1（强化抽 2）。</summary>
[Pool(typeof(Pools.YamiCardPool))]
public sealed class FestivalPhotoCard : YamiCardModel
{
    public FestivalPhotoCard()
        : base(0, CardType.Skill, CardRarity.Event, TargetType.Self)
    {
    }

    public override string CardTitle => "学园祭照片";

    public override string CardDescription =>
        "抽 {Cards:diff()} 张牌。人形：若黑暗 ≤3，再抽 1 张。";

    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[]
    {
        new CardsVar(1)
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
        if (Core.Rules.DarknessRules.IsHumanForm(StateOf(cardPlay)))
        {
            await DrawAsync(choiceContext, 1);
        }
    }
}
