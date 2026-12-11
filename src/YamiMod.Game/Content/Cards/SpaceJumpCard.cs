using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace YamiMod.Game.Content.Cards;

/// <summary>空间跳跃：0 费，抽 1 弃 1（强化抽 2）。</summary>
[Pool(typeof(Pools.YamiCardPool))]
public sealed class SpaceJumpCard : YamiCardModel
{
    public SpaceJumpCard()
        : base(0, CardType.Skill, CardRarity.Common, TargetType.Self)
    {
    }

    public override string CardTitle => "空间跳跃";

    public override string CardDescription => "抽 {Cards:diff()} 张牌，弃 1 张牌。";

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

        await DrawAsync(choiceContext, DynamicVars.Cards.IntValue);
        await DiscardHandAsync(choiceContext, 1);
    }
}
