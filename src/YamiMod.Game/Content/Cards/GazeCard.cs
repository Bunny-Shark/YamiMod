using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace YamiMod.Game.Content.Cards;

/// <summary>凝视：0 费，施加 1 虚弱；人形（黑暗 ≤3）抽 1（强化 2）。</summary>
[Pool(typeof(Pools.YamiCardPool))]
public sealed class GazeCard : YamiCardModel
{
    public GazeCard()
        : base(0, CardType.Skill, CardRarity.Common, TargetType.AnyEnemy)
    {
    }

    public override string CardTitle => "凝视";

    public override string CardDescription =>
        "施加 1 层[gold]虚弱[/gold]。人形：若黑暗 ≤3，抽 {HumanDraw:diff()} 张牌。";

    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[]
    {
        new DynamicVar("HumanDraw", 1)
    };

    protected override void OnUpgrade() => DynamicVars["HumanDraw"].UpgradeValueBy(1);

    protected override async Task OnPlay(
        MegaCrit.Sts2.Core.GameActions.Multiplayer.PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        if (await TryWeaponizeAsync(choiceContext, cardPlay))
        {
            return;
        }

        ArgumentNullException.ThrowIfNull(cardPlay.Target);
        await ApplyWeakAsync(choiceContext, cardPlay.Target, 1);

        if (Core.Rules.DarknessRules.IsHumanForm(StateOf(cardPlay)))
        {
            await DrawAsync(choiceContext, DynamicVars["HumanDraw"].IntValue);
        }
    }
}
