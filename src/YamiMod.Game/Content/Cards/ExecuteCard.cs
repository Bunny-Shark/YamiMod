using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace YamiMod.Game.Content.Cards;

/// <summary>处刑：1 费，8 伤；目标低血时改为 16（强化 20）；暗堕阈值 50%。</summary>
[Pool(typeof(Pools.YamiCardPool))]
public sealed class ExecuteCard : YamiCardModel
{
    public ExecuteCard()
        : base(1, CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy)
    {
    }

    public override string CardTitle => "处刑";

    public override string CardDescription =>
        "造成 8 点伤害。目标生命低于 30%（强化 40%）时改为 16（强化 20）。暗堕：阈值 50%。";

    public override bool HasDarkfallEntry => true;

    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[]
    {
        new DamageVar(8, ValueProp.Move)
    };

    protected override void OnUpgrade()
    {
        // 阈值与处决伤害由 OnPlay 按 IsUpgraded 读取。
    }

    protected override async Task OnPlay(
        MegaCrit.Sts2.Core.GameActions.Multiplayer.PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target);

        var state = StateOf(cardPlay);
        var threshold = state.IsDarkfall ? 0.5 : (IsUpgraded ? 0.4 : 0.3);
        var executeDamage = IsUpgraded ? 20 : 16;

        var target = cardPlay.Target;
        var damage = target.CurrentHp < target.MaxHp * threshold
            ? executeDamage
            : DynamicVars.Damage.IntValue;

        await AttackAsync(choiceContext, cardPlay, target, damage);
    }
}
