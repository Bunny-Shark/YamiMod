using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace YamiMod.Game.Content.Cards;

/// <summary>
/// 变形：1 费，选择 +2 力量 或 8 格挡（强化 +3 / 10）。
/// 用两张临时选择卡走原版的「二选一」卡牌选择界面。
/// </summary>
[Pool(typeof(Pools.YamiCardPool))]
public sealed class TransformChoiceCard : YamiCardModel
{
    public TransformChoiceCard()
        : base(1, CardType.Skill, CardRarity.Uncommon, TargetType.Self)
    {
    }

    public override string CardTitle => "变形";

    public override string CardDescription =>
        "选择：获得 {Strength:diff()} 点[gold]力量[/gold]，或 {Block:diff()} 点[gold]格挡[/gold]。";

    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[]
    {
        new DynamicVar("Strength", 2),
        new BlockVar(8, ValueProp.Move)
    };

    protected override void OnUpgrade()
    {
        DynamicVars["Strength"].UpgradeValueBy(1);
        DynamicVars.Block.UpgradeValueBy(2);
    }

    protected override async Task OnPlay(
        MegaCrit.Sts2.Core.GameActions.Multiplayer.PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        if (await TryWeaponizeAsync(choiceContext, cardPlay))
        {
            return;
        }

        var combatState = CombatState;
        if (combatState is null)
        {
            return;
        }

        var strengthOption = combatState.CreateCard(
            ModelDb.Card<Tokens.ChoiceStrengthCard>(), Owner);
        var blockOption = combatState.CreateCard(
            ModelDb.Card<Tokens.ChoiceBlockCard>(), Owner);

        var selected = await CardSelectCmd.FromChooseACardScreen(
            choiceContext,
            new List<CardModel> { strengthOption, blockOption },
            Owner,
            canSkip: false);

        if (selected is Tokens.ChoiceStrengthCard)
        {
            await ApplyStrengthAsync(choiceContext, DynamicVars["Strength"].IntValue);
        }
        else
        {
            await GainBlockAsync(cardPlay, DynamicVars.Block.IntValue);
        }
    }
}
