using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace YamiMod.Game.Content.Cards;

/// <summary>觉醒预兆：1 费能力。每回合第一次黑暗 ≥8 时抽 1（强化 2）。</summary>
[Pool(typeof(Pools.YamiCardPool))]
public sealed class OmenCard : YamiCardModel
{
    public OmenCard()
        : base(1, CardType.Power, CardRarity.Uncommon, TargetType.Self)
    {
    }

    public override string CardTitle => "觉醒预兆";

    public override string CardDescription =>
        "每回合第一次黑暗 ≥8 时，抽 {Cards:diff()} 张牌。";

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

        var state = StateOf(cardPlay);
        state.Combat.OmenDeployed = true;
        state.Combat.OmenDraw = DynamicVars.Cards.IntValue;
    }
}
