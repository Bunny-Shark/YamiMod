using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace YamiMod.Game.Content.Cards;

/// <summary>事件卡·自我复制：复制手牌中 1 张攻击牌（强化 2 张）。</summary>
[Pool(typeof(Pools.YamiCardPool))]
public sealed class SelfCopyCard : YamiCardModel
{
    public SelfCopyCard()
        : base(2, CardType.Skill, CardRarity.Event, TargetType.Self)
    {
    }

    public override string CardTitle => "自我复制";

    public override string CardDescription =>
        "复制手牌中 {Cards:diff()} 张攻击牌，加入手牌。";

    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[]
    {
        new CardsVar(1)
    };

    protected override void OnUpgrade() => DynamicVars.Cards.UpgradeValueBy(1);

    protected override async Task OnPlay(
        MegaCrit.Sts2.Core.GameActions.Multiplayer.PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        if (await TryWeaponizeAsync(choiceContext, cardPlay))
        {
            return;
        }

        await CopyAttackCardsAsync(choiceContext, DynamicVars.Cards.IntValue);
    }
}
