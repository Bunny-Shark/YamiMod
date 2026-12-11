using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace YamiMod.Game.Content.Cards;

/// <summary>虚空步：1 费，2 飞行，抽 1，消耗；强化移除消耗。</summary>
[Pool(typeof(Pools.YamiCardPool))]
public sealed class VoidStepCard : YamiCardModel
{
    public VoidStepCard()
        : base(1, CardType.Skill, CardRarity.Rare, TargetType.Self)
    {
    }

    public override string CardTitle => "虚空步";

    public override string CardDescription =>
        "获得 2 层[gold]飞行[/gold]，抽 {Cards:diff()} 张牌。消耗（强化后移除）。";

    public override IEnumerable<CardKeyword> CanonicalKeywords =>
        IsUpgraded ? Array.Empty<CardKeyword>() : new[] { CardKeyword.Exhaust };

    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[]
    {
        new CardsVar(1)
    };

    protected override void OnUpgrade()
    {
        // 升级只移除消耗。
    }

    protected override async Task OnPlay(
        MegaCrit.Sts2.Core.GameActions.Multiplayer.PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        if (await TryWeaponizeAsync(choiceContext, cardPlay))
        {
            return;
        }

        await GainFlightAsync(choiceContext, cardPlay, 2);
        await DrawAsync(choiceContext, DynamicVars.Cards.IntValue);
    }
}
