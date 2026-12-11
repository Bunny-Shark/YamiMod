using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace YamiMod.Game.Content.Cards;

/// <summary>水幕：1 费，7 格挡，生成 1 张「水刃」（角色设计 §3.3）。</summary>
[Pool(typeof(Pools.YamiCardPool))]
public sealed class WaterScreenCard : YamiCardModel
{
    public WaterScreenCard()
        : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
    {
    }

    public override string CardTitle => "水幕";

    public override string CardDescription =>
        "获得 {Block:diff()} 点[gold]格挡[/gold]，生成 1 张「水刃」。";

    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[]
    {
        new BlockVar(7, ValueProp.Move)
    };

    protected override void OnUpgrade() => DynamicVars.Block.UpgradeValueBy(3);

    protected override async Task OnPlay(
        MegaCrit.Sts2.Core.GameActions.Multiplayer.PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        if (await TryWeaponizeAsync(choiceContext, cardPlay))
        {
            return;
        }

        await GainBlockAsync(cardPlay, DynamicVars.Block.IntValue);
        await AddWaterBladeAsync(choiceContext, 1);
    }
}
