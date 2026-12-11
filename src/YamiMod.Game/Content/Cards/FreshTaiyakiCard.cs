using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace YamiMod.Game.Content.Cards;

/// <summary>事件卡·刚出炉的鲷鱼烧：回复 8 HP，黑暗 -3，消耗。</summary>
[Pool(typeof(Pools.YamiCardPool))]
public sealed class FreshTaiyakiCard : YamiCardModel
{
    public FreshTaiyakiCard()
        : base(1, CardType.Skill, CardRarity.Event, TargetType.Self)
    {
    }

    public override string CardTitle => "刚出炉的鲷鱼烧";

    public override string CardDescription =>
        "回复 {Heal:diff()} 点生命。黑暗 -{Darkness:diff()}。消耗。";

    public override int DarknessDelta => -DynamicVars["Darkness"].IntValue;

    public override IEnumerable<CardKeyword> CanonicalKeywords => new[] { CardKeyword.Exhaust };

    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[]
    {
        new HealVar(8),
        new DynamicVar("Darkness", 3)
    };

    protected override void OnUpgrade()
    {
        DynamicVars.Heal.UpgradeValueBy(4);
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
