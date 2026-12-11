using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace YamiMod.Game.Content.Cards;

/// <summary>
/// 虫洞大师：2 费能力。前 2 次受击把伤害转移给另一名敌人（强化 3 次）；
/// 无其他敌人时受到的伤害 -30%。
/// </summary>
[Pool(typeof(Pools.YamiCardPool))]
public sealed class WormholeMasterCard : YamiCardModel
{
    public WormholeMasterCard()
        : base(2, CardType.Power, CardRarity.Rare, TargetType.Self)
    {
    }

    public override string CardTitle => "虫洞大师";

    public override string CardDescription =>
        "前 {Charges:diff()} 次受击时，将伤害转移给另一名敌人；若无其他敌人，受到的伤害 -30%。";

    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[]
    {
        new DynamicVar("Charges", 2)
    };

    protected override void OnUpgrade() => DynamicVars["Charges"].UpgradeValueBy(1);

    protected override async Task OnPlay(
        MegaCrit.Sts2.Core.GameActions.Multiplayer.PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        if (await TryWeaponizeAsync(choiceContext, cardPlay))
        {
            return;
        }

        var state = StateOf(cardPlay);
        state.Combat.WormholeMasterCharges = DynamicVars["Charges"].IntValue;
        state.Combat.WormholeMasterReduce = 30;
    }
}
