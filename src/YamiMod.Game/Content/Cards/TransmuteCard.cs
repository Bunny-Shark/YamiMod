using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace YamiMod.Game.Content.Cards;

/// <summary>物质转化：1 费，消耗 1 张手牌，将 2 张「水刃」加入手牌（强化 3）。</summary>
[Pool(typeof(Pools.YamiCardPool))]
public sealed class TransmuteCard : YamiCardModel
{
    public TransmuteCard()
        : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
    {
    }

    public override string CardTitle => "物质转化";

    public override string CardDescription =>
        "消耗 1 张手牌，将 {Tokens:diff()} 张「水刃」加入手牌。";

    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[]
    {
        new DynamicVar("Tokens", 2)
    };

    protected override void OnUpgrade() => DynamicVars["Tokens"].UpgradeValueBy(1);

    protected override async Task OnPlay(
        MegaCrit.Sts2.Core.GameActions.Multiplayer.PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        if (await TryWeaponizeAsync(choiceContext, cardPlay))
        {
            return;
        }

        await ExhaustHandAsync(choiceContext, 1);
        await AddWaterBladeAsync(choiceContext, DynamicVars["Tokens"].IntValue);
    }
}
