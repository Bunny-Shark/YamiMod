using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace YamiMod.Game.Content.Cards;

/// <summary>抑制：1 费，黑暗 -4（强化 -5），8 格挡；若黑暗 ≤3 抽 1。</summary>
[Pool(typeof(Pools.YamiCardPool))]
public sealed class SuppressCard : YamiCardModel
{
    public SuppressCard()
        : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
    {
    }

    public override string CardTitle => "抑制";

    public override string CardDescription =>
        "黑暗 -{Darkness:diff()}，获得 {Block:diff()} 点[gold]格挡[/gold]。若黑暗 ≤3，抽 1 张牌。";

    public override int DarknessDelta => -DynamicVars["Darkness"].IntValue;

    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[]
    {
        new DynamicVar("Darkness", 4),
        new BlockVar(8, ValueProp.Move)
    };

    protected override void OnUpgrade() => DynamicVars["Darkness"].UpgradeValueBy(1);

    protected override async Task OnPlay(
        MegaCrit.Sts2.Core.GameActions.Multiplayer.PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        if (await TryWeaponizeAsync(choiceContext, cardPlay))
        {
            return;
        }

        var state = StateOf(cardPlay);
        await GainBlockAsync(cardPlay, DynamicVars.Block.IntValue);

        // 本牌黑暗变化在结算后应用，这里先估算结算后的值。
        var after = Math.Max(0, state.Darkness + DarknessDelta);
        if (after <= 3)
        {
            await DrawAsync(choiceContext, 1);
        }
    }
}
