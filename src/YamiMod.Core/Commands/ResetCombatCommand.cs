using YamiMod.Core.Models;
using YamiMod.Core.Rules;
using YamiMod.Core.State;

namespace YamiMod.Core.Commands;

/// <summary>
/// 战斗开始重置。Game 层无法直接写 Darkness / IsDarkfall（setter 为 internal），
/// 只能通过这里，保证状态变更仍走规则入口。
/// </summary>
public static class ResetCombatCommand
{
    public static void Execute(YamiCombatState state)
    {
        state.Darkness = 0;
        state.IsDarkfall = false;
        state.EntryCount = 0;
        state.ExitCount = 0;
        state.ExhaustionPending = false;
        state.FlightStacks = 0;
        state.AbyssCoreDeployed = false;
        state.TurnNumber = 0;

        state.Turn.Reset();
        state.Combat.FirstDarkfallDrawUsed = false;
        state.Combat.FirstHitFlightUsed = false;
        state.Combat.NanoRepairRemaining = 3;
        state.Combat.FirstExitNoExhaustionUsed = false;
        state.Combat.SelfDeployed = false;
        state.Combat.CreatorDeployed = false;
        state.Combat.CreatorDamage = 0;
        state.Combat.GoldenWeaponBonus = 0;
        state.Combat.BookmarkPending = false;
        state.Combat.FullWeaponNormal = 0;
        state.Combat.FullWeaponDarkfall = 0;
        state.Combat.ArmamentNormal = 0;
        state.Combat.ArmamentDarkfall = 0;
        state.Combat.SpaceDominionDeployed = false;
        state.Combat.SinkDeployed = false;
        state.Combat.SinkDrawIfHigh = false;
        state.Combat.OmenDeployed = false;
        state.Combat.OmenDraw = 0;
        state.Combat.DualPersonaDeployed = false;
        state.Combat.DualPersonaDraw = 0;
        state.Combat.DualPersonaHeal = 0;
        state.Combat.DualPersonaHealUsed = false;
        state.Combat.WormholeMasterCharges = 0;
        state.Combat.WormholeMasterReduce = 0;
        state.Combat.AbyssContractDeployed = false;
        state.Combat.AbyssContractBonus = 0;
        state.Combat.SelfDisciplineDeployed = false;
        state.Combat.SelfDisciplineExtraDarkness = false;
        state.Combat.NanoProliferationDeployed = false;
        state.Combat.NanoProliferationStartBonus = false;
    }
}
