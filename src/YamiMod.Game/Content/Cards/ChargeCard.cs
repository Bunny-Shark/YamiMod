using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace YamiMod.Game.Content.Cards;

/// <summary>蓄力：1 费，黑暗 +3（强化 +4）；本回合下一张攻击牌 +5 武装加成。</summary>
[Pool(typeof(Pools.YamiCardPool))]
public sealed class ChargeCard : YamiCardModel
{
    public ChargeCard()
        : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
    {
    }

    public override string CardTitle => "蓄力";

    public override string CardDescription =>
        "黑暗 +{Darkness:diff()}。本回合下一张攻击牌获得 5 点武装加成。";

    public override int DarknessDelta => DynamicVars["Darkness"].IntValue;

    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[]
    {
        new DynamicVar("Darkness", 3)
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

        StateOf(cardPlay).Turn.NextAttackBonus += 5;
    }
}
