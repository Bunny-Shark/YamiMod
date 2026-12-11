using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;
using YamiMod.Core.Identifiers;
using YamiMod.Core.Rules;
using YamiMod.Game.Integration.Combat;
using RuleSource = YamiMod.Core.Models.RuleSource;

namespace YamiMod.Game.Content.Cards;

/// <summary>觉醒：2 费，需黑暗 ≥6；对全体造成 8 伤（强化 10），黑暗值设为 10。</summary>
[Pool(typeof(Pools.YamiCardPool))]
public sealed class AwakeningCard : YamiCardModel
{
    public AwakeningCard()
        : base(2, CardType.Skill, CardRarity.Rare, TargetType.AllEnemies)
    {
    }

    public override string CardTitle => "觉醒";

    public override string CardDescription =>
        "需黑暗 ≥6：对所有敌人造成 {Damage:diff()} 点伤害，黑暗值设为 10。";

    protected override bool IsPlayable
    {
        get
        {
            if (!base.IsPlayable || Owner is null)
            {
                return false;
            }

            return YamiCombatStore.For(Owner).Darkness >= 6;
        }
    }

    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[]
    {
        new DamageVar(8, ValueProp.Unpowered)
    };

    protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(2);

    protected override async Task OnPlay(
        MegaCrit.Sts2.Core.GameActions.Multiplayer.PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        if (await TryWeaponizeAsync(choiceContext, cardPlay))
        {
            return;
        }

        var state = StateOf(cardPlay);
        if (CombatState is null)
        {
            return;
        }

        foreach (var enemy in CombatState.HittableEnemies)
        {
            await CreatureCmd.Damage(
                choiceContext, enemy, DynamicVars.Damage.IntValue, ValueProp.Unpowered,
                Owner.Creature, this, cardPlay);
        }

        DarknessRules.Change(
            state, DarknessRules.Max - state.Darkness, RuleSource.Card(new ContentId(Id.ToString())));
        await YamiCombatBridge.SyncPowers(choiceContext, Owner, state);
    }
}
