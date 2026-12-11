using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace YamiMod.Game.Content.Cards;

/// <summary>事件卡·深渊契约：暗堕中攻击 +3 武装；进入暗堕时失去 1 能量。</summary>
[Pool(typeof(Pools.YamiCardPool))]
public sealed class AbyssContractCard : YamiCardModel
{
    public AbyssContractCard()
        : base(1, CardType.Power, CardRarity.Event, TargetType.Self)
    {
    }

    public override string CardTitle => "深渊契约";

    public override string CardDescription =>
        "暗堕中攻击牌获得 {WeaponBonus:diff()} 点武装加成。进入暗堕时失去 1 点能量。";

    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[]
    {
        new DynamicVar("WeaponBonus", 3)
    };

    protected override void OnUpgrade() => DynamicVars["WeaponBonus"].UpgradeValueBy(1);

    protected override async Task OnPlay(
        MegaCrit.Sts2.Core.GameActions.Multiplayer.PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        if (await TryWeaponizeAsync(choiceContext, cardPlay))
        {
            return;
        }

        var state = StateOf(cardPlay);
        state.Combat.AbyssContractDeployed = true;
        state.Combat.AbyssContractBonus = DynamicVars["WeaponBonus"].IntValue;
    }
}
