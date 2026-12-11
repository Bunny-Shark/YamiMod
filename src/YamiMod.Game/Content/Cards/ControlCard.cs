using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace YamiMod.Game.Content.Cards;

/// <summary>操控：1 费，消耗最多 3 格挡，每点造成 3 伤（强化最多 5）。</summary>
[Pool(typeof(Pools.YamiCardPool))]
public sealed class ControlCard : YamiCardModel
{
    public ControlCard()
        : base(1, CardType.Skill, CardRarity.Common, TargetType.AnyEnemy)
    {
    }

    public override string CardTitle => "操控";

    public override string CardDescription =>
        "消耗最多 {MaxBlock:diff()} 点[gold]格挡[/gold]，每点造成 3 点伤害。";

    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[]
    {
        new DynamicVar("MaxBlock", 3)
    };

    protected override void OnUpgrade() => DynamicVars["MaxBlock"].UpgradeValueBy(2);

    protected override async Task OnPlay(
        MegaCrit.Sts2.Core.GameActions.Multiplayer.PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        if (await TryWeaponizeAsync(choiceContext, cardPlay))
        {
            return;
        }

        ArgumentNullException.ThrowIfNull(cardPlay.Target);

        var consume = Math.Min(Owner.Creature.Block, DynamicVars["MaxBlock"].IntValue);
        if (consume <= 0)
        {
            return;
        }

        await CreatureCmd.LoseBlock(choiceContext, Owner.Creature, consume, Owner.Creature);
        await CreatureCmd.Damage(
            choiceContext,
            cardPlay.Target,
            consume * 3,
            ValueProp.Unpowered,
            Owner.Creature,
            this,
            cardPlay);
    }
}
