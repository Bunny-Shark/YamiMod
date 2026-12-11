using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace YamiMod.Game.Content.Cards.Tokens;

/// <summary>水刃 token：0 费，5 伤，消耗（角色设计 §3.5）。</summary>
[Pool(typeof(Pools.YamiCardPool))]
public sealed class WaterBladeTokenCard : YamiCardModel
{
    public WaterBladeTokenCard()
        : base(0, CardType.Attack, CardRarity.Token, TargetType.AnyEnemy)
    {
    }

    public override string CardTitle => "水刃";

    public override string CardDescription => "造成 {Damage:diff()} 点伤害。消耗。";

    public override IEnumerable<CardKeyword> CanonicalKeywords => new[] { CardKeyword.Exhaust };

    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[]
    {
        new DamageVar(5, ValueProp.Move)
    };

    protected override void OnUpgrade()
    {
        // token 不升级（角色设计 §3.5）。
    }

    protected override async Task OnPlay(
        MegaCrit.Sts2.Core.GameActions.Multiplayer.PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target);

        await AttackAsync(choiceContext, cardPlay, cardPlay.Target, DynamicVars.Damage.IntValue);
    }
}
