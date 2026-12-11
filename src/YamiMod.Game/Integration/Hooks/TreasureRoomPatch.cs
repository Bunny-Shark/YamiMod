using System.Collections;
using System.Reflection.Emit;
using HarmonyLib;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Multiplayer.Game.PeerInput;
using MegaCrit.Sts2.Core.Nodes;
using MegaCrit.Sts2.Core.Nodes.Screens.TreasureRoomRelic;
using MegaCrit.Sts2.Core.Runs;

namespace YamiMod.Game.Integration.Hooks;

/// <summary>
/// 宝箱房兼容修复（2026-12-11）。
///
/// 现象：自定义角色进入宝箱房，打开箱子时原版
/// NTreasureRoomRelicCollection.AnimIn() 抛 NullReferenceException，
/// 随后「继续」按钮不可用，AutoSlayer 卡住。
///
/// 实测原因：单人运行时 NRun.Instance.ScreenStateTracker 为 null，而 AnimIn
/// 无条件调用它的 SetIsInSharedRelicPickingScreen。用 transpiler 把这次调用
/// 换成空安全版本；finalizer 只作为兜底，不再依赖它让流程继续。
/// </summary>
[HarmonyPatch(typeof(NTreasureRoomRelicCollection), nameof(NTreasureRoomRelicCollection.AnimIn))]
public static class TreasureRoomAnimInPatch
{
    [HarmonyPrefix]
    public static void Prefix(NTreasureRoomRelicCollection __instance)
    {
        try
        {
            var type = __instance.GetType();
            object? Get(string name) => AccessTools.Field(type, name)?.GetValue(__instance);

            var holders = Get("_holdersInUse") as IEnumerable;
            var holderCount = 0;
            var nullHolders = 0;
            if (holders is not null)
            {
                foreach (var h in holders)
                {
                    holderCount++;
                    if (h is null)
                    {
                        nullHolders++;
                    }
                }
            }

            var runManager = RunManager.Instance;
            var relics = runManager?.TreasureRoomRelicSynchronizer?.CurrentRelics;
            var nrun = NRun.Instance;
            var tracker = nrun?.ScreenStateTracker;

            Log.Info(
                $"[{ModEntry.ModId}] treasure AnimIn: empty={Get("_isEmptyChest")} " +
                $"runState={(Get("_runState") is null ? "null" : "ok")} " +
                $"hands={(Get("_hands") is null ? "null" : "ok")} " +
                $"holders={holderCount} nullHolders={nullHolders} " +
                $"relics={relics?.Count.ToString() ?? "null"} " +
                $"nrun={(nrun is null ? "null" : "ok")} " +
                $"tracker={(tracker is null ? "null" : "ok")}",
                1);
        }
        catch (Exception ex)
        {
            Log.Warn($"[{ModEntry.ModId}] treasure AnimIn probe failed: {ex.Message}", 1);
        }
    }

    /// <summary>把 ScreenStateTracker.SetIsInSharedRelicPickingScreen(bool) 换成空安全调用。</summary>
    [HarmonyTranspiler]
    public static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
    {
        var target = AccessTools.Method(
            typeof(ScreenStateTracker), nameof(ScreenStateTracker.SetIsInSharedRelicPickingScreen));
        var replacement = AccessTools.Method(
            typeof(TreasureRoomAnimInPatch), nameof(SafeSetIsInSharedRelicPicking));

        foreach (var instruction in instructions)
        {
            if (instruction.opcode == OpCodes.Callvirt
                && instruction.operand is System.Reflection.MethodInfo method
                && method == target)
            {
                instruction.opcode = OpCodes.Call;
                instruction.operand = replacement;
            }

            yield return instruction;
        }
    }

    /// <summary>栈上是 (tracker, bool)，所以静态方法保持同样的参数顺序。</summary>
    public static void SafeSetIsInSharedRelicPicking(ScreenStateTracker? tracker, bool value)
    {
        tracker?.SetIsInSharedRelicPickingScreen(value);
    }

    [HarmonyFinalizer]
    public static Exception? Finalizer(Exception? __exception)
    {
        if (__exception is not null)
        {
            Log.Error($"[{ModEntry.ModId}] treasure AnimIn threw, continuing: {__exception}", 1);
        }

        return null;
    }
}

/// <summary>AnimOut 与 AnimIn 有同样的 ScreenStateTracker 空引用，同样兜底。</summary>
[HarmonyPatch(typeof(NTreasureRoomRelicCollection), nameof(NTreasureRoomRelicCollection.AnimOut))]
public static class TreasureRoomAnimOutPatch
{
    [HarmonyTranspiler]
    public static IEnumerable<CodeInstruction> Transpiler(IEnumerable<CodeInstruction> instructions)
    {
        var target = AccessTools.Method(
            typeof(ScreenStateTracker), nameof(ScreenStateTracker.SetIsInSharedRelicPickingScreen));
        var replacement = AccessTools.Method(
            typeof(TreasureRoomAnimInPatch), nameof(TreasureRoomAnimInPatch.SafeSetIsInSharedRelicPicking));

        foreach (var instruction in instructions)
        {
            if (instruction.opcode == OpCodes.Callvirt
                && instruction.operand is System.Reflection.MethodInfo method
                && method == target)
            {
                instruction.opcode = OpCodes.Call;
                instruction.operand = replacement;
            }

            yield return instruction;
        }
    }

    [HarmonyFinalizer]
    public static Exception? Finalizer(Exception? __exception)
    {
        if (__exception is not null)
        {
            Log.Error($"[{ModEntry.ModId}] treasure AnimOut threw, continuing: {__exception}", 1);
        }

        return null;
    }
}
