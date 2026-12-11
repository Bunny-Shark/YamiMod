using BaseLib.Abstracts;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace YamiMod.Game.Content.Cards;

/// <summary>
/// 斩击：1 费，6 伤，黑暗 +1。
///
/// [Pool] 指定所属卡池；autoAdd 为 true 时 BaseLib 也会自动加入，
/// 但显式标注可避免依赖自动推断。
/// 伤害走原生 DamageCmd.Attack，格挡、易伤、死亡、受击触发都由游戏处理。
/// 黑暗 +1 在 P5 接入 YamiCombatState 后补上。
/// </summary>
[Pool(typeof(Pools.YamiCardPool))]
public sealed class SlashCard : YamiCardModel
{
    public SlashCard()
        : base(1, CardType.Attack, CardRarity.Basic, TargetType.AnyEnemy)
    {
    }

    protected override IEnumerable<DynamicVar> CanonicalVars => new DynamicVar[]
    {
        new DamageVar(6, ValueProp.Move)
    };

    /// <summary>黑暗 +1（角色设计 §3.1）。</summary>
    public override int DarknessDelta => 1;

    protected override void OnUpgrade() => DynamicVars.Damage.UpgradeValueBy(3);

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
