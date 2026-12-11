using HarmonyLib;
using MegaCrit.Sts2.Core.Logging;

namespace YamiMod.Game.Bootstrap;

/// <summary>
/// Harmony 补丁入口。
///
/// 不能用 harmony.PatchAll(assembly)：只要有一个补丁类找不到目标方法，
/// 整批补丁就会中断，前面的补丁也一起失效（2026-12-10 踩过，
/// CharacterTransitionPath 不是 getter 导致角色从选人界面消失）。
///
/// 改为逐个类型应用：单个失败只记录日志，不影响其他补丁。
/// </summary>
public static class PatchLoader
{
    public static void Apply()
    {
        var harmony = new Harmony(ModEntry.ModId);
        var applied = 0;
        var failed = 0;

        foreach (var type in typeof(PatchLoader).Assembly.GetTypes())
        {
            var hasPatch = type.GetCustomAttributes(typeof(HarmonyPatch), inherit: false).Length > 0;
            if (!hasPatch)
            {
                continue;
            }

            try
            {
                harmony.CreateClassProcessor(type).Patch();
                applied++;
            }
            catch (Exception ex)
            {
                failed++;
                Log.Error($"[{ModEntry.ModId}] patch failed for {type.Name}: {ex.Message}", 1);
            }
        }

        Log.Info($"[{ModEntry.ModId}] harmony patches: {applied} applied, {failed} failed", 1);
    }
}
