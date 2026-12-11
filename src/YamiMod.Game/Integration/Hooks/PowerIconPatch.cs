using HarmonyLib;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Models;

namespace YamiMod.Game.Integration.Hooks;

/// <summary>
/// Power 图标兜底。
///
/// 背景：PowerModel.PackedIconPath 是 **plain 属性**，由 ModelId.Entry 拼
/// atlases/power_atlas.sprites/{entry}.tres，BaseLib 的 CustomPackedIconPath 覆盖不到它。
/// 阶段一没有美术资源，图标缺失会让 Power 在界面上完全不可见
/// （2026-12-11 实测：黑暗值已生效但看不到）。
///
/// 这里把本 mod 的 Power 指向原版图标，拿到美术资源后删除本补丁。
/// </summary>
[HarmonyPatch(typeof(PowerModel), nameof(PowerModel.PackedIconPath), MethodType.Getter)]
public static class PowerIconFallbackPatch
{
    [HarmonyPostfix]
    public static void Postfix(PowerModel __instance, ref string __result)
    {
        if (__instance is Content.Powers.DarknessPower)
        {
            __result = ImageHelper.GetImagePath("atlases/power_atlas.sprites/strength_power.tres");
        }
        else if (__instance is Content.Powers.DarkfallPower)
        {
            __result = ImageHelper.GetImagePath("atlases/power_atlas.sprites/demon_form_power.tres");
        }
    }
}

/// <summary>大图标同样兜底（悬停提示用）。</summary>
[HarmonyPatch(typeof(PowerModel), "BigIconPath", MethodType.Getter)]
public static class PowerBigIconFallbackPatch
{
    [HarmonyPostfix]
    public static void Postfix(PowerModel __instance, ref string __result)
    {
        if (__instance is Content.Powers.DarknessPower)
        {
            __result = ImageHelper.GetImagePath("powers/strength_power.png");
        }
        else if (__instance is Content.Powers.DarkfallPower)
        {
            __result = ImageHelper.GetImagePath("powers/demon_form_power.png");
        }
    }
}
