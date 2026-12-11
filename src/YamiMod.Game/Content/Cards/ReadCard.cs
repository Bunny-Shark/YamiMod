using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace YamiMod.Game.Content.Cards;

/// <summary>读书：1 费，抽 2（强化 3），黑暗 -1。</summary>
[Pool(typeof(Pools.YamiCardPool))]
public sealed class ReadCard : YamiCardModel
{
    public ReadCard()
        : base(1, CardType.Skill, CardRarity.Common, TargetType.Self)
    {
    }

    public override string CardTitle => "读书";

    public override string CardDescription => "抽 {Cards:diff()} 张牌。黑暗 -1。";

    public override int DarknessDelta => -1;

    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[]
    {
        new CardsVar(2)
    };

    protected override void OnUpgrade() => DynamicVars.Cards.UpgradeValueBy(1);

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
