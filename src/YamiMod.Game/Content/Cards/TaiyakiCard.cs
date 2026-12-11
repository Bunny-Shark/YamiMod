using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace YamiMod.Game.Content.Cards;

/// <summary>鲷鱼烧：1 费，回复 5 HP，黑暗 -2，消耗。</summary>
[Pool(typeof(Pools.YamiCardPool))]
public sealed class TaiyakiCard : YamiCardModel
{
    public TaiyakiCard()
        : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
    {
    }

    public override string CardTitle => "鲷鱼烧";

    public override string CardDescription =>
        "回复 {Heal:diff()} 点生命。黑暗 -{Darkness:diff()}。消耗。";

    public override int DarknessDelta => -DynamicVars["Darkness"].IntValue;

    public override IEnumerable<CardKeyword> CanonicalKeywords => new[] { CardKeyword.Exhaust };

    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[]
    {
        new HealVar(5),
        new DynamicVar("Darkness", 2)
    };

    protected override void OnUpgrade()
    {
        DynamicVars.Heal.UpgradeValueBy(3);
        DynamicVars["Darkness"].UpgradeValueBy(1);
    }

    protected override async Task OnPlay(
        MegaCrit.Sts2.Core.GameActions.Multiplayer.PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        if (await TryWeaponizeAsync(choiceContext, cardPlay))
        {
            return;
        }

        await CreatureCmd.Heal(Owner.Creature, DynamicVars.Heal.IntValue, playAnim: true);
    }
}
