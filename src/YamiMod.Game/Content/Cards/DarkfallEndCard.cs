using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using YamiMod.Core.Rules;

namespace YamiMod.Game.Content.Cards;

/// <summary>暗堕·终：2 费，仅暗堕中可打；黑暗值 ×3 伤害，退出暗堕并虚脱。</summary>
[Pool(typeof(Pools.YamiCardPool))]
public sealed class DarkfallEndCard : YamiCardModel
{
    public DarkfallEndCard()
        : base(2, CardType.Attack, CardRarity.Rare, TargetType.AnyEnemy)
    {
    }

    public override string CardTitle => "暗堕·终";

    public override string CardDescription =>
        "仅暗堕中可打：造成黑暗值 ×{Multiplier:diff()} 的伤害，退出暗堕并获得虚脱。";

    protected override bool IsPlayable
    {
        get
        {
            if (!base.IsPlayable || Owner is null)
            {
                return false;
            }

            return Integration.Combat.YamiCombatStore.For(Owner).IsDarkfall;
        }
    }

    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[]
    {
        new DynamicVar("Multiplier", 3)
    };

    protected override void OnUpgrade() => DynamicVars["Multiplier"].UpgradeValueBy(1);

    protected override async Task OnPlay(
        MegaCrit.Sts2.Core.GameActions.Multiplayer.PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target);

        var state = StateOf(cardPlay);
        var damage = state.Darkness * DynamicVars["Multiplier"].IntValue;

        await AttackAsync(choiceContext, cardPlay, cardPlay.Target, damage);

        DarkfallRules.Exit(state);

        var darkfallPower = Owner.Creature.Powers
            .OfType<Content.Powers.DarkfallPower>().FirstOrDefault();
        if (darkfallPower is not null)
        {
            await PowerCmd.Remove(darkfallPower);
        }

        await Integration.Combat.YamiCombatBridge.SyncPowers(choiceContext, Owner, state);
    }
}
