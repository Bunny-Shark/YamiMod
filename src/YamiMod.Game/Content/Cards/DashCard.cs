using BaseLib.Abstracts;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace YamiMod.Game.Content.Cards;

/// <summary>
/// 突进：1 费，5 伤，黑暗 +2。
///
/// 存在的意义：奖励生成需要 Common/Uncommon/Rare 各档卡牌。
/// 卡池里只有 Basic 时，战斗结束的卡牌奖励会抛
/// "couldn't generate a valid rarity"，表现为战斗结束卡住（2026-12-10）。
/// </summary>
[Pool(typeof(Pools.YamiCardPool))]
public sealed class DashCard : YamiCardModel
{
    public DashCard()
        : base(1, CardType.Attack, CardRarity.Common, TargetType.AnyEnemy)
    {
    }

    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[]
    {
        new DamageVar(5, ValueProp.Move)
    };

    /// <summary>黑暗 +2（角色设计 §3.2）。</summary>
    public override int DarknessDelta => 2;

    protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(1);

    protected override async Task OnPlay(
        MegaCrit.Sts2.Core.GameActions.Multiplayer.PlayerChoiceContext choiceContext,
        MegaCrit.Sts2.Core.Entities.Cards.CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target);

        await MegaCrit.Sts2.Core.Commands.DamageCmd
            .Attack(DynamicVars.Damage.BaseValue)
            .FromCard(this, cardPlay)
            .Targeting(cardPlay.Target)
            .WithHitFx(MegaCrit.Sts2.Core.Commands.VfxCmd.slashPath)
            .Execute(choiceContext);
    }
}
