using HarmonyLib;
using Godot;
using MegaCrit.Sts2.Core.Models;

namespace YamiMod.Game.Integration.Hooks;

/// <summary>
/// 从 mod 目录直接加载生成的 PNG，绕过 Godot 的 res:// 资源包。
/// 卡图走 CustomPortrait；Power / 遗物 / 角色 / 事件图标在这里补。
/// </summary>
internal static class CustomArtLoader
{
    private static readonly Dictionary<string, Texture2D> Cache = new();

    public static Texture2D? Load(string relativePath)
    {
        var path = Path.Combine(ModEntry.ModDirectory, "art", relativePath);
        if (!File.Exists(path))
        {
            return null;
        }

        if (Cache.TryGetValue(path, out var cached))
        {
            return cached;
        }

        var image = Image.LoadFromFile(path);
        if (image is null)
        {
            return null;
        }

        var texture = ImageTexture.CreateFromImage(image);
        Cache[path] = texture;
        return texture;
    }
}

[HarmonyPatch(typeof(PowerModel), nameof(PowerModel.Icon), MethodType.Getter)]
public static class PowerIconArtPatch
{
    [HarmonyPostfix]
    public static void Postfix(PowerModel __instance, ref Texture2D __result)
    {
        if (__instance is not BaseLib.Abstracts.CustomPowerModel)
        {
            return;
        }

        var texture = CustomArtLoader.Load(
            $"powers/{__instance.Id.Entry.ToLowerInvariant()}.png");
        if (texture is not null)
        {
            __result = texture;
        }
    }
}

[HarmonyPatch(typeof(PowerModel), nameof(PowerModel.BigIcon), MethodType.Getter)]
public static class PowerBigIconArtPatch
{
    [HarmonyPostfix]
    public static void Postfix(PowerModel __instance, ref Texture2D __result)
    {
        if (__instance is not BaseLib.Abstracts.CustomPowerModel)
        {
            return;
        }

        var texture = CustomArtLoader.Load(
            $"powers/{__instance.Id.Entry.ToLowerInvariant()}.png");
        if (texture is not null)
        {
            __result = texture;
        }
    }
}

[HarmonyPatch(typeof(RelicModel), nameof(RelicModel.Icon), MethodType.Getter)]
public static class RelicIconArtPatch
{
    [HarmonyPostfix]
    public static void Postfix(RelicModel __instance, ref Texture2D __result)
    {
        if (__instance is not Content.Relics.YamiRelicModel)
        {
            return;
        }

        var texture = CustomArtLoader.Load(
            $"relics/{__instance.Id.Entry.ToLowerInvariant()}.png");
        if (texture is not null)
        {
            __result = texture;
        }
    }
}

[HarmonyPatch(typeof(RelicModel), nameof(RelicModel.BigIcon), MethodType.Getter)]
public static class RelicBigIconArtPatch
{
    [HarmonyPostfix]
    public static void Postfix(RelicModel __instance, ref Texture2D __result)
    {
        if (__instance is not Content.Relics.YamiRelicModel)
        {
            return;
        }

        var texture = CustomArtLoader.Load(
            $"relics/{__instance.Id.Entry.ToLowerInvariant()}.png");
        if (texture is not null)
        {
            __result = texture;
        }
    }
}

[HarmonyPatch(typeof(RelicModel), "IconOutline", MethodType.Getter)]
public static class RelicIconOutlineArtPatch
{
    [HarmonyPostfix]
    public static void Postfix(RelicModel __instance, ref Texture2D __result)
    {
        if (__instance is not Content.Relics.YamiRelicModel)
        {
            return;
        }

        var texture = CustomArtLoader.Load(
            $"relics/{__instance.Id.Entry.ToLowerInvariant()}_outline.png");
        if (texture is not null)
        {
            __result = texture;
        }
    }
}

[HarmonyPatch(typeof(CharacterModel), nameof(CharacterModel.IconTexture), MethodType.Getter)]
public static class CharacterIconArtPatch
{
    [HarmonyPostfix]
    public static void Postfix(CharacterModel __instance, ref Texture2D __result)
    {
        if (__instance is not Content.Characters.YamiCharacter)
        {
            return;
        }

        var texture = CustomArtLoader.Load("character/yamimod-character_icon.png")
            ?? CustomArtLoader.Load("character/yamimod-character_select_icon.png");

        if (texture is not null)
        {
            __result = texture;
        }
    }
}

[HarmonyPatch(typeof(CharacterModel), nameof(CharacterModel.IconOutlineTexture), MethodType.Getter)]
public static class CharacterIconOutlineArtPatch
{
    [HarmonyPostfix]
    public static void Postfix(CharacterModel __instance, ref Texture2D __result)
    {
        if (__instance is not Content.Characters.YamiCharacter)
        {
            return;
        }

        var texture = CustomArtLoader.Load("character/yamimod-character_icon_outline.png");
        if (texture is not null)
        {
            __result = texture;
        }
    }
}

[HarmonyPatch(typeof(CharacterModel), nameof(CharacterModel.ArmPointingTexture), MethodType.Getter)]
public static class CharacterArmPointingArtPatch
{
    [HarmonyPostfix]
    public static void Postfix(CharacterModel __instance, ref Texture2D __result)
    {
        if (__instance is not Content.Characters.YamiCharacter)
        {
            return;
        }

        var texture = CustomArtLoader.Load("character/yamimod-arm_pointing.png");
        if (texture is not null)
        {
            __result = texture;
        }
    }
}

[HarmonyPatch(typeof(CharacterModel), nameof(CharacterModel.ArmRockTexture), MethodType.Getter)]
public static class CharacterArmRockArtPatch
{
    [HarmonyPostfix]
    public static void Postfix(CharacterModel __instance, ref Texture2D __result)
    {
        if (__instance is not Content.Characters.YamiCharacter)
        {
            return;
        }

        var texture = CustomArtLoader.Load("character/yamimod-arm_rock.png");
        if (texture is not null)
        {
            __result = texture;
        }
    }
}

[HarmonyPatch(typeof(CharacterModel), nameof(CharacterModel.ArmPaperTexture), MethodType.Getter)]
public static class CharacterArmPaperArtPatch
{
    [HarmonyPostfix]
    public static void Postfix(CharacterModel __instance, ref Texture2D __result)
    {
        if (__instance is not Content.Characters.YamiCharacter)
        {
            return;
        }

        var texture = CustomArtLoader.Load("character/yamimod-arm_paper.png");
        if (texture is not null)
        {
            __result = texture;
        }
    }
}

[HarmonyPatch(typeof(CharacterModel), nameof(CharacterModel.ArmScissorsTexture), MethodType.Getter)]
public static class CharacterArmScissorsArtPatch
{
    [HarmonyPostfix]
    public static void Postfix(CharacterModel __instance, ref Texture2D __result)
    {
        if (__instance is not Content.Characters.YamiCharacter)
        {
            return;
        }

        var texture = CustomArtLoader.Load("character/yamimod-arm_scissors.png");
        if (texture is not null)
        {
            __result = texture;
        }
    }
}

[HarmonyPatch(typeof(CardModel), nameof(CardModel.EnergyIcon), MethodType.Getter)]
public static class CardEnergyIconArtPatch
{
    [HarmonyPostfix]
    public static void Postfix(CardModel __instance, ref Texture2D __result)
    {
        if (__instance is not Content.YamiCardModel)
        {
            return;
        }

        var texture = CustomArtLoader.Load("character/yamimod-card_energy_icon.png");
        if (texture is not null)
        {
            __result = texture;
        }
    }
}

[HarmonyPatch(typeof(EventModel), nameof(EventModel.CreateInitialPortrait))]
public static class EventPortraitArtPatch
{
    [HarmonyPostfix]
    public static void Postfix(EventModel __instance, ref Texture2D __result)
    {
        if (__instance is not Content.Events.YamiEventModel)
        {
            return;
        }

        var texture = CustomArtLoader.Load(
            $"events/{__instance.Id.Entry.ToLowerInvariant()}.png");
        if (texture is not null)
        {
            __result = texture;
        }
    }
}
