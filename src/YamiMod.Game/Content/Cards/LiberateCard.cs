using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace YamiMod.Game.Content.Cards;

/// <summary>解放：1 费，黑暗 +3（强化 +4）（角色设计 §3.2）。</summary>
[Pool(typeof(Pools.YamiCardPool))]
public sealed class LiberateCard : YamiCardModel
{
    public LiberateCard()
        : base(1, CardType.Skill, CardRarity.Common, TargetType.Self)
    {
    }

    public override string CardTitle => "解放";

    public override string CardDescription => "黑暗 +{Darkness:diff()}。";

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
        // 黑暗增长由 CombatLifecyclePatches 在结算后统一应用。
        if (await TryWeaponizeAsync(choiceContext, cardPlay))
        {
            return;
        }
    }
}
