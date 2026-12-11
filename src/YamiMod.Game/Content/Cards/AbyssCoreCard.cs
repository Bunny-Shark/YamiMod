using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models;
using YamiMod.Game.Content.Powers;

namespace YamiMod.Game.Content.Cards;

/// <summary>深渊之核：2 费（强化 1 费），暗堕每回合结束黑暗 -2（角色设计 §3.4）。</summary>
[Pool(typeof(Pools.YamiCardPool))]
public sealed class AbyssCoreCard : YamiCardModel
{
    public AbyssCoreCard()
        : base(2, CardType.Power, CardRarity.Rare, TargetType.Self)
    {
    }

    public override string CardTitle => "深渊之核";

    public override string CardDescription => "暗堕中，每回合结束黑暗 -2（而非 -3）。";

    protected override void OnUpgrade() => EnergyCost.UpgradeBy(-1);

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
            ModelDb.Power<AbyssCorePower>().ToMutable(),
            Owner.Creature,
            1,
            Owner.Creature,
            this,
            false);

        state.AbyssCoreDeployed = true;
    }
}
