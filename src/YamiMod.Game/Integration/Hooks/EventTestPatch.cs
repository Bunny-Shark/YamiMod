using HarmonyLib;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Models;

namespace YamiMod.Game.Integration.Hooks;

/// <summary>
/// 开发用：event-test 开启时，事件房轮流使用本 mod 的 5 个事件。
/// 发布版本没有 autopilot.txt，不会生效。
/// </summary>
[HarmonyPatch(typeof(ActModel), nameof(ActModel.PullNextEvent))]
public static class EventTestPatch
{
    private static int _index;

    [HarmonyPostfix]
    public static void Postfix(ref EventModel __result)
    {
        if (!Debug.AutoPilot.EventTest)
        {
            return;
        }

        var events = ModelDb.AllEvents
            .Where(model => model.GetType().Namespace == "YamiMod.Game.Content.Events")
            .ToList();

        if (events.Count == 0)
        {
            return;
        }

        __result = events[_index % events.Count];
        _index++;

        Log.Info($"[{ModEntry.ModId}] event-test forced {__result.Id}", 1);
    }
}
