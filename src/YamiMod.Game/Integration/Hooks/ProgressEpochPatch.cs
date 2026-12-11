using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Saves.Managers;

namespace YamiMod.Game.Integration.Hooks;

/// <summary>
/// 进度存档兼容：原版的「15 精英 / 15 Boss / 角色解锁」Epoch 检查
/// 只认识原版角色，遇到自定义角色会抛
/// ArgumentOutOfRangeException(Parameter 'character')，
/// 直接中断 EndCombatInternal，表现为胜利后奖励界面不出现。
///
/// 对自定义角色跳过这些原版 Epoch 检查；自定义角色自己的 Epoch
/// 仍由 YamiEpoch 体系处理。
/// </summary>
[HarmonyPatch(typeof(ProgressSaveManager), "CheckFifteenElitesDefeatedEpoch")]
public static class CheckFifteenElitesEpochPatch
{
    [HarmonyPrefix]
    public static bool Prefix(Player localPlayer)
    {
        if (localPlayer.Character is Content.Characters.YamiCharacter)
        {
            Log.Info($"[{ModEntry.ModId}] skip vanilla elite epoch check for custom character", 1);
            return false;
        }

        return true;
    }
}

[HarmonyPatch(typeof(ProgressSaveManager), "CheckFifteenBossesDefeatedEpoch")]
public static class CheckFifteenBossesEpochPatch
{
    [HarmonyPrefix]
    public static bool Prefix(Player localPlayer)
    {
        if (localPlayer.Character is Content.Characters.YamiCharacter)
        {
            Log.Info($"[{ModEntry.ModId}] skip vanilla boss epoch check for custom character", 1);
            return false;
        }

        return true;
    }
}

[HarmonyPatch(typeof(ProgressSaveManager), "ObtainCharUnlockEpoch")]
public static class ObtainCharUnlockEpochPatch
{
    [HarmonyPrefix]
    public static bool Prefix(Player localPlayer, int act)
    {
        if (localPlayer.Character is Content.Characters.YamiCharacter)
        {
            Log.Info($"[{ModEntry.ModId}] skip vanilla character unlock epoch for custom character", 1);
            return false;
        }

        return true;
    }
}
