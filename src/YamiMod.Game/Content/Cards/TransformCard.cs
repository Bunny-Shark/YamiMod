using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace YamiMod.Game.Content.Cards;

/// <summary>变身：1 费，黑暗 +2，抽 1。</summary>
[Pool(typeof(Pools.YamiCardPool))]
public sealed class TransformCard : YamiCardModel
{
    public TransformCard()
        : base(1, CardType.Skill, CardRarity.Basic, TargetType.Self)
    {
    }

    public override string CardTitle => "变身";

    public override string CardDescription => "黑暗 +2。抽 {Cards:diff()} 张牌。";

    public override int DarknessDelta => 2;

    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[]
    {
        new CardsVar(1)
    };

    protected override void OnUpgrade()
    {
        // 升级只加黑暗，由 DarknessDelta 的升级版表达；这里保留抽牌不变。
    }

    protected override async Task OnPlay(
        MegaCrit.Sts2.Core.GameActions.Multiplayer.PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        if (await TryWeaponizeAsync(choiceContext, cardPlay))
        {
            return;
        }

        await MegaCrit.Sts2.Core.Commands.CardPileCmd.Draw(
            choiceContext, DynamicVars.Cards.BaseValue, Owner);
    }
}
