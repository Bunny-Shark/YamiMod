using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace YamiMod.Game.Content.Cards;

/// <summary>全身凶器：2 费能力。每回合第一张攻击牌 +4 武装；暗堕 +6。</summary>
[Pool(typeof(Pools.YamiCardPool))]
public sealed class FullWeaponCard : YamiCardModel
{
    public FullWeaponCard()
        : base(2, CardType.Power, CardRarity.Uncommon, TargetType.Self)
    {
    }

    public override string CardTitle => "全身凶器";

    public override string CardDescription =>
        "每回合第一张攻击牌获得 {WeaponBonus:diff()} 点武装加成；暗堕中改为 {WeaponBonusDarkfall:diff()} 点。";

    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[]
    {
        new DynamicVar("WeaponBonus", 4),
        new DynamicVar("WeaponBonusDarkfall", 6)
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
        state.Combat.FullWeaponNormal = DynamicVars["WeaponBonus"].IntValue;
        state.Combat.FullWeaponDarkfall = DynamicVars["WeaponBonusDarkfall"].IntValue;
    }
}
