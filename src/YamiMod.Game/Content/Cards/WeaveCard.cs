using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace YamiMod.Game.Content.Cards;

/// <summary>编织：1 费，抽 1，3 格挡；人形再抽 1（强化抽 2）。</summary>
[Pool(typeof(Pools.YamiCardPool))]
public sealed class WeaveCard : YamiCardModel
{
    public WeaveCard()
        : base(1, CardType.Skill, CardRarity.Common, TargetType.Self)
    {
    }

    public override string CardTitle => "编织";

    public override string CardDescription =>
        "抽 {Cards:diff()} 张牌，获得 {Block:diff()} 点[gold]格挡[/gold]。人形：若黑暗 ≤3，再抽 1 张。";

    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[]
    {
        new CardsVar(1),
        new BlockVar(3, ValueProp.Move)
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
        await GainBlockAsync(cardPlay, DynamicVars.Block.IntValue);

        if (Core.Rules.DarknessRules.IsHumanForm(StateOf(cardPlay)))
        {
            await DrawAsync(choiceContext, 1);
        }
    }
}
