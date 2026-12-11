using HarmonyLib;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Models;

namespace YamiMod.Game.Integration.Hooks;

/// <summary>
/// 角色资源路径兜底。
///
/// 背景：CharacterModel 的资源路径属性由 ModelId.Entry 拼 res:// 路径，
/// 多数是 plain（不可覆盖）。阶段一没有 pck 资源，路径必然加载失败。
///
/// 踩过的坑（2026-12-10）：
/// 1. 属性返回**完整 res:// 路径**，必须用 SceneHelper / ImageHelper 生成。
/// 2. protected 属性只能用字符串名 patch。
/// 3. 只要有一个补丁类找不到目标方法，Harmony 的 PatchAll 会整体中断，
///    所以 PatchLoader 改为逐个应用。
/// 4. EnergyCounterPath 缺失会让战斗无法开始（NEnergyCounter.Create 抛异常），
///    这是「战斗进不去」的根因。
///
/// 拿到美术资源后改成自己的路径并删除本补丁。
/// </summary>
[HarmonyPatch(typeof(CharacterModel), nameof(CharacterModel.CharacterSelectBg), MethodType.Getter)]
public static class CharacterSelectBgPatch
{
    [HarmonyPostfix]
    public static void Postfix(CharacterModel __instance, ref string __result)
    {
        if (__instance is Content.Characters.YamiCharacter)
        {
            __result = SceneHelper.GetScenePath("screens/char_select/char_select_bg_ironclad");
        }
    }
}

[HarmonyPatch(typeof(CharacterModel), "CharacterSelectIconPath", MethodType.Getter)]
public static class CharacterSelectIconPatch
{
    [HarmonyPostfix]
    public static void Postfix(CharacterModel __instance, ref string __result)
    {
        if (__instance is Content.Characters.YamiCharacter)
        {
            __result = ImageHelper.GetImagePath("packed/character_select/char_select_ironclad.png");
        }
    }
}

[HarmonyPatch(typeof(CharacterModel), "CharacterSelectLockedIconPath", MethodType.Getter)]
public static class CharacterSelectLockedIconPatch
{
    [HarmonyPostfix]
    public static void Postfix(CharacterModel __instance, ref string __result)
    {
        if (__instance is Content.Characters.YamiCharacter)
        {
            __result = ImageHelper.GetImagePath("packed/character_select/char_select_ironclad_locked.png");
        }
    }
}

[HarmonyPatch(typeof(CharacterModel), "VisualsPath", MethodType.Getter)]
public static class CharacterVisualsPathPatch
{
    [HarmonyPostfix]
    public static void Postfix(CharacterModel __instance, ref string __result)
    {
        if (__instance is Content.Characters.YamiCharacter)
        {
            __result = SceneHelper.GetScenePath("creature_visuals/ironclad");
        }
    }
}

[HarmonyPatch(typeof(CharacterModel), "IconPath", MethodType.Getter)]
public static class CharacterIconPathPatch
{
    [HarmonyPostfix]
    public static void Postfix(CharacterModel __instance, ref string __result)
    {
        if (__instance is Content.Characters.YamiCharacter)
        {
            __result = SceneHelper.GetScenePath("ui/character_icons/ironclad_icon");
        }
    }
}

/// <summary>
/// 转场材质。属性名是 CharacterSelectTransitionPath。
/// 缺失会导致开局时 AssetLoadException，战斗无法开始。
/// </summary>
[HarmonyPatch(typeof(CharacterModel), "CharacterSelectTransitionPath", MethodType.Getter)]
public static class CharacterSelectTransitionPathPatch
{
    [HarmonyPostfix]
    public static void Postfix(CharacterModel __instance, ref string __result)
    {
        if (__instance is Content.Characters.YamiCharacter)
        {
            __result = "res://materials/transitions/ironclad_transition_mat.tres";
        }
    }
}

/// <summary>
/// 战斗中的能量计数器场景。缺失时 NEnergyCounter.Create 抛
/// AssetLoadException，战斗直接进不去（2026-12-10 的根因）。
/// </summary>
[HarmonyPatch(typeof(CharacterModel), nameof(CharacterModel.EnergyCounterPath), MethodType.Getter)]
public static class CharacterEnergyCounterPathPatch
{
    [HarmonyPostfix]
    public static void Postfix(CharacterModel __instance, ref string __result)
    {
        if (__instance is Content.Characters.YamiCharacter)
        {
            __result = SceneHelper.GetScenePath("combat/energy_counters/ironclad_energy_counter");
        }
    }
}

/// <summary>
/// 休息点 / 商店的角色动画场景。缺失会在进入房间时抛 AssetLoadException，
/// AutoSlayer 会因此停在「Map screen not visible」。借原版铁甲战士场景。
/// </summary>
[HarmonyPatch(typeof(CharacterModel), "RestSiteAnimPath", MethodType.Getter)]
public static class CharacterRestSiteAnimPathPatch
{
    [HarmonyPostfix]
    public static void Postfix(CharacterModel __instance, ref string __result)
    {
        if (__instance is Content.Characters.YamiCharacter)
        {
            __result = SceneHelper.GetScenePath("rest_site/characters/ironclad_rest_site");
        }
    }
}

[HarmonyPatch(typeof(CharacterModel), "MerchantAnimPath", MethodType.Getter)]
public static class CharacterMerchantAnimPathPatch
{
    [HarmonyPostfix]
    public static void Postfix(CharacterModel __instance, ref string __result)
    {
        if (__instance is Content.Characters.YamiCharacter)
        {
            __result = SceneHelper.GetScenePath("merchant/characters/ironclad_merchant");
        }
    }
}

/// <summary>地图标记与顶栏头像等表现资源，缺失只刷错误日志。</summary>
[HarmonyPatch(typeof(CharacterModel), "MapMarkerPath", MethodType.Getter)]
public static class CharacterMapMarkerPathPatch
{
    [HarmonyPostfix]
    public static void Postfix(CharacterModel __instance, ref string __result)
    {
        if (__instance is Content.Characters.YamiCharacter)
        {
            __result = ImageHelper.GetImagePath("packed/map/icons/map_marker_ironclad.png");
        }
    }
}

/// <summary>
/// 卡牌拖尾特效。缺失时 NCardTrailVfx.Create 抛 NullReferenceException，
/// 表现为「出牌后牌留在手里不动」（2026-12-10 的根因）。
/// </summary>
[HarmonyPatch(typeof(CharacterModel), nameof(CharacterModel.TrailPath), MethodType.Getter)]
public static class CharacterTrailPathPatch
{
    [HarmonyPostfix]
    public static void Postfix(CharacterModel __instance, ref string __result)
    {
        if (__instance is Content.Characters.YamiCharacter)
        {
            __result = SceneHelper.GetScenePath("vfx/card_trail_ironclad");
        }
    }
}
