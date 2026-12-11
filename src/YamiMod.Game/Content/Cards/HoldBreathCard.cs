using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace YamiMod.Game.Content.Cards;

/// <summary>屏息：0 费，黑暗 -1（强化 -2），抽 1（角色设计 §3.2）。</summary>
[Pool(typeof(Pools.YamiCardPool))]
public sealed class HoldBreathCard : YamiCardModel
{
    public HoldBreathCard()
        : base(0, CardType.Skill, CardRarity.Common, TargetType.Self)
    {
    }

    public override string CardTitle => "屏息";

    public override string CardDescription => "黑暗 -{Darkness:diff()}。抽 1 张牌。";

    public override int DarknessDelta => -DynamicVars["Darkness"].IntValue;

    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[]
    {
        new DynamicVar("Darkness", 1)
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

        await DrawAsync(choiceContext, 1);
    }
}
