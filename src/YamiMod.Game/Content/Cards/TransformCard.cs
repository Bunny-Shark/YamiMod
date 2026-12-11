using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace YamiMod.Game.Content.Cards;

/// <summary>变身：1 费，黑暗 +2（强化 +3），抽 1（角色设计 §3.1）。</summary>
[Pool(typeof(Pools.YamiCardPool))]
public sealed class TransformCard : YamiCardModel
{
    public TransformCard()
        : base(1, CardType.Skill, CardRarity.Basic, TargetType.Self)
    {
    }

    public override string CardTitle => "变身";

    public override string CardDescription => "黑暗 +{Darkness:diff()}。抽 {Cards:diff()} 张牌。";

    public override int DarknessDelta => DynamicVars["Darkness"].IntValue;

    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[]
    {
        new DynamicVar("Darkness", 2),
        new CardsVar(1)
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

        await DrawAsync(choiceContext, DynamicVars.Cards.IntValue);
    }
}
