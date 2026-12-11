using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace YamiMod.Game.Content.Cards;

/// <summary>爪刃：1 费，4 伤 ×2，1 易伤；暗堕 4 伤 ×3（角色设计 §3.2）。</summary>
[Pool(typeof(Pools.YamiCardPool))]
public sealed class ClawCard : YamiCardModel
{
    public ClawCard()
        : base(1, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy)
    {
    }

    public override string CardTitle => "爪刃";

    public override string CardDescription =>
        "造成 {Damage:diff()} 点伤害 2 次，施加 1 层[gold]易伤[/gold]。暗堕：改为 3 次。";

    public override bool HasDarkfallEntry => true;

    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[]
    {
        new DamageVar(4, ValueProp.Move)
    };

    protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(1);

    protected override async Task OnPlay(
        MegaCrit.Sts2.Core.GameActions.Multiplayer.PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target);

        var hits = IsDarkfall(cardPlay) ? 3 : 2;
        await AttackAsync(choiceContext, cardPlay, cardPlay.Target, DynamicVars.Damage.IntValue, hits);
        await ApplyVulnerableAsync(choiceContext, cardPlay.Target, 1);
    }
}
