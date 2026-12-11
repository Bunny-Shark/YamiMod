using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using YamiMod.Game.Content.Powers;

namespace YamiMod.Game.Content.Cards;

/// <summary>
/// 造物主：3 费能力。回合结束若本回合打出过「水刃」，对所有敌人造成 6 伤（强化 8）
/// （角色设计 §3.4）。
/// </summary>
[Pool(typeof(Pools.YamiCardPool))]
public sealed class CreatorCard : YamiCardModel
{
    public CreatorCard()
        : base(3, CardType.Power, CardRarity.Rare, TargetType.Self)
    {
    }

    public override string CardTitle => "造物主";

    public override string CardDescription =>
        "回合结束时，若本回合打出过「水刃」，对所有敌人造成 {Damage:diff()} 点伤害。";

    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[]
    {
        new DamageVar(6, ValueProp.Unpowered)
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
        await PowerCmd.Apply(
            choiceContext,
            ModelDb.Power<CreatorPower>().ToMutable(),
            Owner.Creature,
            1,
            Owner.Creature,
            this,
            false);

        state.Combat.CreatorDeployed = true;
        state.Combat.CreatorDamage = DynamicVars.Damage.IntValue;
    }
}
