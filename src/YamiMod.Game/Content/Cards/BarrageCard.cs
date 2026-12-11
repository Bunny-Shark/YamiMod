using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace YamiMod.Game.Content.Cards;

/// <summary>
/// 连斩：1 费，3 伤 ×2；本回合已打出 ≥2 张攻击牌则 ×3；暗堕 4 伤 ×4
/// （角色设计 §3.3）。
/// </summary>
[Pool(typeof(Pools.YamiCardPool))]
public sealed class BarrageCard : YamiCardModel
{
    public BarrageCard()
        : base(1, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy)
    {
    }

    public override string CardTitle => "连斩";

    public override string CardDescription =>
        "造成 {Damage:diff()} 点伤害 2 次。若本回合已打出至少 2 张攻击牌，改为 3 次。暗堕：改为 4 次。";

    public override bool HasDarkfallEntry => true;

    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[]
    {
        new DamageVar(3, ValueProp.Move)
    };

    protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(1);

    protected override async Task OnPlay(
        MegaCrit.Sts2.Core.GameActions.Multiplayer.PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target);

        var state = StateOf(cardPlay);
        var baseDamage = DynamicVars.Damage.IntValue;

        int hits;
        int damage;
        if (state.IsDarkfall)
        {
            hits = 4;
            damage = baseDamage + 1;
        }
        else
        {
            hits = state.Turn.AttacksPlayed >= 2 ? 3 : 2;
            damage = baseDamage;
        }

        await AttackAsync(choiceContext, cardPlay, cardPlay.Target, damage, hits);
    }
}
