using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace YamiMod.Game.Content.Cards;

/// <summary>
/// 自制：0 费，黑暗 -2，4 格挡。
///
/// 唯一基础例外：暗堕中仍正常结算，不触发凶器化，
/// 但**不获得格挡**（角色设计 §1.2 / §8.3）。
/// </summary>
[Pool(typeof(Pools.YamiCardPool))]
public sealed class RestraintCard : YamiCardModel
{
    public RestraintCard()
        : base(0, CardType.Skill, CardRarity.Basic, TargetType.Self)
    {
    }

    public override string CardTitle => "自制";

    public override string CardDescription => "黑暗 -2，获得 {Block:diff()} 点[gold]格挡[/gold]。暗堕中只降低黑暗。";

    public override int DarknessDelta => -2;

    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[]
    {
        new BlockVar(4, ValueProp.Move)
    };

    protected override void OnUpgrade() => DynamicVars.Block.UpgradeValueBy(2);

    protected override async Task OnPlay(
        MegaCrit.Sts2.Core.GameActions.Multiplayer.PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        // 自制是凶器化的唯一例外：暗堕中仍正常减黑暗，但**不获得格挡**（角色设计 §1.2）。
        var owner = cardPlay.Player;
        if (Integration.Combat.YamiCombatStore.For(owner).IsDarkfall)
        {
            return;
        }

        await MegaCrit.Sts2.Core.Commands.CreatureCmd.GainBlock(
            Owner.Creature, BlockAmount(DynamicVars.Block.IntValue, cardPlay), ValueProp.Move, cardPlay);
    }
}
