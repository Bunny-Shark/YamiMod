using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace YamiMod.Game.Content.Cards;

/// <summary>土偶：2 费能力。召唤土偶：回合结束对生命最低的敌人造成 4 伤，持续 3 回合。</summary>
[Pool(typeof(Pools.YamiCardPool))]
public sealed class ClayDollCard : YamiCardModel
{
    public ClayDollCard()
        : base(2, CardType.Power, CardRarity.Uncommon, TargetType.Self)
    {
    }

    public override string CardTitle => "土偶";

    public override string CardDescription =>
        "召唤土偶：回合结束时对生命最低的敌人造成 {Damage:diff()} 点伤害，持续 3 回合。";

    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[]
    {
        new DynamicVar("Damage", 4)
    };

    protected override void OnUpgrade() => DynamicVars["Damage"].UpgradeValueBy(1);

    protected override async Task OnPlay(
        MegaCrit.Sts2.Core.GameActions.Multiplayer.PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        if (await TryWeaponizeAsync(choiceContext, cardPlay))
        {
            return;
        }

        AddSummon(cardPlay, "clay_doll", DynamicVars["Damage"].IntValue, 3, hitsAll: false);
    }
}
