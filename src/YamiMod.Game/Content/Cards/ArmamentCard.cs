using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace YamiMod.Game.Content.Cards;

/// <summary>武装化：1 费能力。攻击牌 +1 武装；暗堕 +2。</summary>
[Pool(typeof(Pools.YamiCardPool))]
public sealed class ArmamentCard : YamiCardModel
{
    public ArmamentCard()
        : base(1, CardType.Power, CardRarity.Uncommon, TargetType.Self)
    {
    }

    public override string CardTitle => "武装化";

    public override string CardDescription =>
        "攻击牌获得 {WeaponBonus:diff()} 点武装加成；暗堕中改为 {WeaponBonusDarkfall:diff()} 点。";

    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[]
    {
        new DynamicVar("WeaponBonus", 1),
        new DynamicVar("WeaponBonusDarkfall", 2)
    };

    protected override void OnUpgrade()
    {
        DynamicVars["WeaponBonus"].UpgradeValueBy(1);
        DynamicVars["WeaponBonusDarkfall"].UpgradeValueBy(1);
    }

    protected override async Task OnPlay(
        MegaCrit.Sts2.Core.GameActions.Multiplayer.PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        if (await TryWeaponizeAsync(choiceContext, cardPlay))
        {
            return;
        }

        var state = StateOf(cardPlay);
        state.Combat.ArmamentNormal = DynamicVars["WeaponBonus"].IntValue;
        state.Combat.ArmamentDarkfall = DynamicVars["WeaponBonusDarkfall"].IntValue;
    }
}
