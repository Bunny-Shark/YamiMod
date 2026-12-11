using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace YamiMod.Game.Content.Cards;

/// <summary>吞噬：1 费，消耗 1 张手牌，黑暗 +2（强化 +3），抽 2。</summary>
[Pool(typeof(Pools.YamiCardPool))]
public sealed class DevourCard : YamiCardModel
{
    public DevourCard()
        : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
    {
    }

    public override string CardTitle => "吞噬";

    public override string CardDescription =>
        "消耗 1 张手牌。黑暗 +{Darkness:diff()}。抽 2 张牌。";

    public override int DarknessDelta => DynamicVars["Darkness"].IntValue;

    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[]
    {
        new DynamicVar("Darkness", 2)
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

        await ExhaustHandAsync(choiceContext, 1);
        await DrawAsync(choiceContext, 2);
    }
}
