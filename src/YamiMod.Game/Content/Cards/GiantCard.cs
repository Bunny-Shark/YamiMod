using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace YamiMod.Game.Content.Cards;

/// <summary>巨人：3 费能力。召唤巨人：回合结束对全体造成 8 伤，持续 2 回合。</summary>
[Pool(typeof(Pools.YamiCardPool))]
public sealed class GiantCard : YamiCardModel
{
    public GiantCard()
        : base(3, CardType.Power, CardRarity.Rare, TargetType.Self)
    {
    }

    public override string CardTitle => "巨人";

    public override string CardDescription =>
        "召唤巨人：回合结束时对所有敌人造成 {Damage:diff()} 点伤害，持续 2 回合。";

    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[]
    {
        new DynamicVar("Damage", 8)
    };

    protected override void OnUpgrade() => DynamicVars["Damage"].UpgradeValueBy(2);

    protected override async Task OnPlay(
        MegaCrit.Sts2.Core.GameActions.Multiplayer.PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        if (await TryWeaponizeAsync(choiceContext, cardPlay))
        {
            return;
        }

        AddSummon(cardPlay, "giant", DynamicVars["Damage"].IntValue, 2, hitsAll: true);
    }
}
