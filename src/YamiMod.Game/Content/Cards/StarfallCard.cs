using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace YamiMod.Game.Content.Cards;

/// <summary>断星：3 费，20 伤；目标 &lt;50% 血改为 38；暗堕 30 / 44。</summary>
[Pool(typeof(Pools.YamiCardPool))]
public sealed class StarfallCard : YamiCardModel
{
    public StarfallCard()
        : base(3, CardType.Attack, CardRarity.Rare, TargetType.AnyEnemy)
    {
    }

    public override string CardTitle => "断星";

    public override string CardDescription =>
        "造成 {Damage:diff()} 点伤害。目标生命低于 50% 时改为 38（强化 44）。暗堕：伤害提高 10 点，处决 44（强化 48）。";

    public override bool HasDarkfallEntry => true;

    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[]
    {
        new DamageVar(20, ValueProp.Move)
    };

    protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(4);

    protected override async Task OnPlay(
        MegaCrit.Sts2.Core.GameActions.Multiplayer.PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target);

        var state = StateOf(cardPlay);
        var target = cardPlay.Target;
        var lowHp = target.CurrentHp * 2 < target.MaxHp;

        var baseDamage = DynamicVars.Damage.IntValue;
        var normal = BaseDamage(baseDamage, baseDamage + 10, cardPlay);

        if (lowHp)
        {
            normal = state.IsDarkfall
                ? (IsUpgraded ? 48 : 44)
                : (IsUpgraded ? 44 : 38);
        }

        await AttackAsync(choiceContext, cardPlay, target, normal);
    }
}
