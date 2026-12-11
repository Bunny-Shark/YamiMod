using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models;
using YamiMod.Game.Content.Powers;

namespace YamiMod.Game.Content.Cards;

/// <summary>自我：1 费（强化 0 费），每回合第一次黑暗下降时抽 1（角色设计 §3.4）。</summary>
[Pool(typeof(Pools.YamiCardPool))]
public sealed class SelfCard : YamiCardModel
{
    public SelfCard()
        : base(1, CardType.Power, CardRarity.Rare, TargetType.Self)
    {
    }

    public override string CardTitle => "自我";

    public override string CardDescription =>
        "每回合第一次因卡牌效果使黑暗下降时，抽 1 张牌。";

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
            ModelDb.Power<SelfPower>().ToMutable(),
            Owner.Creature,
            1,
            Owner.Creature,
            this,
            false);

        state.Combat.SelfDeployed = true;
    }
}
