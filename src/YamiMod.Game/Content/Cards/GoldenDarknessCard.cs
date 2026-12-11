using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using YamiMod.Game.Content.Powers;

namespace YamiMod.Game.Content.Cards;

/// <summary>
/// 黄金之闇：2 费能力。暗堕中攻击牌 +2 武装加成（强化 +3）；
/// 本场第一次退出暗堕不获得虚脱（角色设计 §3.4）。
/// </summary>
[Pool(typeof(Pools.YamiCardPool))]
public sealed class GoldenDarknessCard : YamiCardModel
{
    public GoldenDarknessCard()
        : base(2, CardType.Power, CardRarity.Rare, TargetType.Self)
    {
    }

    public override string CardTitle => "黄金之闇";

    public override string CardDescription =>
        "暗堕中，攻击牌获得 {WeaponBonus:diff()} 点武装加成。本场第一次退出暗堕不获得[gold]虚脱[/gold]。";

    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[]
    {
        new DynamicVar("WeaponBonus", 2)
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
        await PowerCmd.Apply(
            choiceContext,
            ModelDb.Power<GoldenDarknessPower>().ToMutable(),
            Owner.Creature,
            1,
            Owner.Creature,
            this,
            false);

        state.Combat.GoldenWeaponBonus = DynamicVars["WeaponBonus"].IntValue;
    }
}
