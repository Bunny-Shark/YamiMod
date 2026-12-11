using HarmonyLib;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Models;

namespace YamiMod.Game.Debug;

/// <summary>
/// AutoPlay 是免费打出，不会扣能量。测试脚本（AutoSlayer 与本 mod AutoPilot）
/// 都走 AutoPlay，所以「能量没有减少」并不是游戏 bug，而是 AutoPlay 的语义。
///
/// 这里在开发开关（autoslay.txt / autopilot.txt 任一存在）下，按卡面当前费用
/// 扣一次能量，让自动测试接近真实对局。发布版本没有开关，补丁不生效。
/// </summary>
[HarmonyPatch(typeof(CardCmd), nameof(CardCmd.AutoPlay))]
public static class AutoPlayEnergyPatch
{
    [HarmonyPrefix]
    public static void Prefix(CardModel card)
    {
        if (!AutoPilot.Enabled && !AutoSlayTrigger.Enabled)
        {
            return;
        }

        var owner = card?.Owner;
        var state = owner?.PlayerCombatState;
        if (state is null)
        {
            return;
        }

        if (owner!.Character is not Content.Characters.YamiCharacter)
        {
            return;
        }

        var cost = card!.EnergyCost.Canonical;
        if (cost <= 0)
        {
            return;
        }

        state.LoseEnergy(cost);
        Log.Info(
            $"[{ModEntry.ModId}] autoplay cost {cost} {card.Id}, energy {state.Energy}",
            1);
    }
}
