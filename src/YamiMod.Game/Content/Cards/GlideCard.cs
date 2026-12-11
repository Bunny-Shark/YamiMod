using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using YamiMod.Core.Rules;
using YamiMod.Game.Content.Powers;

namespace YamiMod.Game.Content.Cards;

/// <summary>
/// 滑翔：1 费，1 层飞行，抽 1；人形（未暗堕且黑暗 ≤3）再抽 1（角色设计 §3.2）。
/// </summary>
[Pool(typeof(Pools.YamiCardPool))]
public sealed class GlideCard : YamiCardModel
{
    public GlideCard()
        : base(1, CardType.Skill, CardRarity.Common, TargetType.Self)
    {
    }

    public override string CardTitle => "滑翔";

    public override string CardDescription =>
        "获得 {Flight:diff()} 层[gold]飞行[/gold]，抽 1 张牌。人形：若黑暗 ≤3，再抽 1 张。";

    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[]
    {
        new DynamicVar("Flight", 1)
    };

    protected override void OnUpgrade() => DynamicVars["Flight"].UpgradeValueBy(1);

    protected override async Task OnPlay(
        MegaCrit.Sts2.Core.GameActions.Multiplayer.PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        if (await TryWeaponizeAsync(choiceContext, cardPlay))
        {
            return;
        }

        var state = StateOf(cardPlay);
        var flight = DynamicVars["Flight"].IntValue;

        await PowerCmd.Apply(
            choiceContext,
            ModelDb.Power<FlightPower>().ToMutable(),
            Owner.Creature,
            flight,
            Owner.Creature,
            this,
            false);
        state.FlightStacks += flight;

        await DrawAsync(choiceContext, 1);

        if (DarknessRules.IsHumanForm(state))
        {
            await DrawAsync(choiceContext, 1);
        }
    }
}
