using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace YamiMod.Game.Content.Cards;

/// <summary>双重人格：2 费能力。暗堕结束时抽 3（强化 4）；仅本场第一次退出回复 5。</summary>
[Pool(typeof(Pools.YamiCardPool))]
public sealed class DualPersonaCard : YamiCardModel
{
    public DualPersonaCard()
        : base(2, CardType.Power, CardRarity.Rare, TargetType.Self)
    {
    }

    public override string CardTitle => "双重人格";

    public override string CardDescription =>
        "暗堕结束时抽 {Cards:diff()} 张牌；仅本场第一次退出时回复 5 点生命。";

    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[]
    {
        new CardsVar(3)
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
        state.Combat.DualPersonaDeployed = true;
        state.Combat.DualPersonaDraw = DynamicVars.Cards.IntValue;
        state.Combat.DualPersonaHeal = 5;
    }
}
