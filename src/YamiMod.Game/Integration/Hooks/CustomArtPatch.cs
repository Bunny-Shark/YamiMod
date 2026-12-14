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

    /// <summary>从 mod 的 pck 里加载 CompressedTexture2D（选人图/地图标记）。</summary>
    public static CompressedTexture2D? LoadCompressed(string name)
    {
        var path = $"res://mods/YamiMod/character/{name}.ctex";
        var texture = ResourceLoader.Load<CompressedTexture2D>(path);
        if (texture is null)
        {
            MegaCrit.Sts2.Core.Logging.Log.Warn(
                $"[YamiMod] compressed texture missing: {path}", 1);
        }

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

[HarmonyPatch(typeof(CharacterModel), nameof(CharacterModel.CharacterSelectIcon), MethodType.Getter)]
public static class CharacterSelectIconPckArtPatch
{
    [HarmonyPostfix]
    public static void Postfix(CharacterModel __instance, ref CompressedTexture2D __result)
    {
        if (__instance is not Content.Characters.YamiCharacter)
        {
            return;
        }

        var texture = CustomArtLoader.LoadCompressed("yamimod-character_select_icon");
        if (texture is not null)
        {
            __result = texture;
        }
    }
}

[HarmonyPatch(typeof(CharacterModel), nameof(CharacterModel.CharacterSelectLockedIcon), MethodType.Getter)]
public static class CharacterSelectLockedIconPckArtPatch
{
    [HarmonyPostfix]
    public static void Postfix(CharacterModel __instance, ref CompressedTexture2D __result)
    {
        if (__instance is not Content.Characters.YamiCharacter)
        {
            return;
        }

        var texture = CustomArtLoader.LoadCompressed("yamimod-character_select_icon_locked");
        if (texture is not null)
        {
            __result = texture;
        }
    }
}

[HarmonyPatch(typeof(CharacterModel), nameof(CharacterModel.MapMarker), MethodType.Getter)]
public static class CharacterMapMarkerPckArtPatch
{
    [HarmonyPostfix]
    public static void Postfix(CharacterModel __instance, ref CompressedTexture2D __result)
    {
        if (__instance is not Content.Characters.YamiCharacter)
        {
            return;
        }

        var texture = CustomArtLoader.LoadCompressed("yamimod-character_map_marker");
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

/// <summary>
/// CharacterSelectIcon 是 CompressedTexture2D，不能在 getter 里换成 ImageTexture。
/// 这里在选人按钮 Init 之后直接改它内部的 TextureRect，绕开资源类型限制。
/// </summary>
[HarmonyPatch(typeof(MegaCrit.Sts2.Core.Nodes.Screens.CharacterSelect.NCharacterSelectButton),
    nameof(MegaCrit.Sts2.Core.Nodes.Screens.CharacterSelect.NCharacterSelectButton.Init))]
public static class CharacterSelectButtonArtPatch
{
    [HarmonyPostfix]
    public static void Postfix(
        MegaCrit.Sts2.Core.Nodes.Screens.CharacterSelect.NCharacterSelectButton __instance,
        CharacterModel character)
    {
        if (character is not Content.Characters.YamiCharacter)
        {
            return;
        }

        Apply(__instance);
    }

    internal static void Apply(
        MegaCrit.Sts2.Core.Nodes.Screens.CharacterSelect.NCharacterSelectButton button)
    {
        var field = AccessTools.Field(
            typeof(MegaCrit.Sts2.Core.Nodes.Screens.CharacterSelect.NCharacterSelectButton),
            "_icon");
        if (field?.GetValue(button) is not TextureRect icon)
        {
            return;
        }

        var lockedField = AccessTools.Field(
            typeof(MegaCrit.Sts2.Core.Nodes.Screens.CharacterSelect.NCharacterSelectButton),
            "_isLocked");
        var locked = lockedField?.GetValue(button) is true;

        var texture = CustomArtLoader.Load(
            locked
                ? "character/yamimod-character_select_icon_locked.png"
                : "character/yamimod-character_select_icon.png");
        if (texture is not null)
        {
            icon.Texture = texture;
            MegaCrit.Sts2.Core.Logging.Log.Info(
                $"[YamiMod] character select icon applied (locked={locked})", 1);
        }
        else
        {
            MegaCrit.Sts2.Core.Logging.Log.Warn(
                "[YamiMod] character select icon texture missing", 1);
        }
    }
}

[HarmonyPatch(typeof(MegaCrit.Sts2.Core.Nodes.Screens.CharacterSelect.NCharacterSelectButton),
    "RefreshState")]
public static class CharacterSelectButtonRefreshArtPatch
{
    [HarmonyPostfix]
    public static void Postfix(
        MegaCrit.Sts2.Core.Nodes.Screens.CharacterSelect.NCharacterSelectButton __instance)
    {
        if (__instance.Character is Content.Characters.YamiCharacter)
        {
            CharacterSelectButtonArtPatch.Apply(__instance);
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

/// <summary>
/// 选人背景是场景，没有单张纹理可换；在小暗按钮被选中时，
/// 往选人界面的 _bgContainer 里叠一张全屏 TextureRect，取消选中时隐藏。
/// </summary>
[HarmonyPatch(typeof(MegaCrit.Sts2.Core.Nodes.Screens.CharacterSelect.NCharacterSelectButton),
    nameof(MegaCrit.Sts2.Core.Nodes.Screens.CharacterSelect.NCharacterSelectButton.Select))]
public static class CharacterSelectButtonBgShowPatch
{
    [HarmonyPostfix]
    public static void Postfix(
        MegaCrit.Sts2.Core.Nodes.Screens.CharacterSelect.NCharacterSelectButton __instance)
    {
        SetBg(__instance, __instance.Character is Content.Characters.YamiCharacter);
    }

    internal static void SetBg(
        MegaCrit.Sts2.Core.Nodes.Screens.CharacterSelect.NCharacterSelectButton button,
        bool visible)
    {
        var container = FindBgContainer(button);
        if (container is null)
        {
            return;
        }

        var existing = container.GetNodeOrNull<TextureRect>("YamiSelectBg");
        var portrait = container.GetNodeOrNull<TextureRect>("YamiSelectPortrait");
        if (!visible)
        {
            if (existing is not null)
            {
                existing.Visible = false;
            }

            if (portrait is not null)
            {
                portrait.Visible = false;
            }

            return;
        }

        if (existing is null)
        {
            var texture = CustomArtLoader.Load("character/yamimod-character_select_bg.png");
            if (texture is null)
            {
                return;
            }

            existing = new TextureRect
            {
                Name = "YamiSelectBg",
                Texture = texture,
                ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
                StretchMode = TextureRect.StretchModeEnum.KeepAspectCovered,
                MouseFilter = Control.MouseFilterEnum.Ignore,
            };
            existing.SetAnchorsPreset(Control.LayoutPreset.FullRect);
            container.AddChild(existing);
        }

        if (portrait is null)
        {
            var texture = CustomArtLoader.Load("character/yamimod-battle_normal.png");
            if (texture is not null)
            {
                portrait = new TextureRect
                {
                    Name = "YamiSelectPortrait",
                    Texture = texture,
                    ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
                    StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered,
                    MouseFilter = Control.MouseFilterEnum.Ignore,
                };
                portrait.AnchorLeft = 0.55f;
                portrait.AnchorRight = 1.0f;
                portrait.AnchorTop = 0.0f;
                portrait.AnchorBottom = 1.0f;
                portrait.OffsetLeft = 0;
                portrait.OffsetTop = 20;
                portrait.OffsetRight = -30;
                portrait.OffsetBottom = -40;
                container.AddChild(portrait);
            }
        }

        existing.Visible = true;
        if (portrait is not null)
        {
            portrait.Visible = true;
        }

        MegaCrit.Sts2.Core.Logging.Log.Info("[YamiMod] select bg applied", 1);
    }

    private static Control? FindBgContainer(Node node)
    {
        Node? current = node;
        while (current is not null)
        {
            if (current is MegaCrit.Sts2.Core.Nodes.Screens.CharacterSelect.NCharacterSelectScreen screen)
            {
                return AccessTools.Field(
                    typeof(MegaCrit.Sts2.Core.Nodes.Screens.CharacterSelect.NCharacterSelectScreen),
                    "_bgContainer")?.GetValue(screen) as Control;
            }

            current = current.GetParent();
        }

        return null;
    }
}

[HarmonyPatch(typeof(MegaCrit.Sts2.Core.Nodes.Screens.CharacterSelect.NCharacterSelectButton),
    nameof(MegaCrit.Sts2.Core.Nodes.Screens.CharacterSelect.NCharacterSelectButton.Deselect))]
public static class CharacterSelectButtonBgHidePatch
{
    [HarmonyPostfix]
    public static void Postfix(
        MegaCrit.Sts2.Core.Nodes.Screens.CharacterSelect.NCharacterSelectButton __instance)
    {
        if (__instance.Character is Content.Characters.YamiCharacter)
        {
            CharacterSelectButtonBgShowPatch.SetBg(__instance, false);
        }
    }
}

/// <summary>
/// 战斗角色仍然用铁甲战士的 spine；这里隐藏 spine，换成静态立绘 + 呼吸浮动。
/// </summary>
[HarmonyPatch(typeof(MegaCrit.Sts2.Core.Nodes.Combat.NCreature),
    nameof(MegaCrit.Sts2.Core.Nodes.Combat.NCreature._Ready))]
public static class YamiBattleVisualPatch
{
    [HarmonyPostfix]
    public static void Postfix(MegaCrit.Sts2.Core.Nodes.Combat.NCreature __instance)
    {
        var creature = __instance.Entity;
        if (creature?.Player?.Character is not Content.Characters.YamiCharacter)
        {
            return;
        }

        var visuals = __instance.Visuals;
        if (visuals is null)
        {
            MegaCrit.Sts2.Core.Logging.Log.Warn("[YamiMod] battle visuals null", 1);
            return;
        }

        if (visuals.Body.HasNode("YamiBattleSprite"))
        {
            return;
        }

        foreach (var child in visuals.Body.GetChildren())
        {
            if (child is Node2D node)
            {
                node.Visible = false;
            }
            else if (child is Control control)
            {
                control.Visible = false;
            }
        }

        var texture = CustomArtLoader.Load("character/yamimod-battle_normal.png");
        if (texture is null)
        {
            return;
        }

        var sprite = new Sprite2D
        {
            Name = "YamiBattleSprite",
            Texture = texture,
            Centered = true,
            Scale = new Vector2(1.1f, 1.1f),
            Position = new Vector2(0, -563),
        };
        visuals.Body.AddChild(sprite);

        var tween = sprite.CreateTween();
        tween.SetLoops();
        tween.TweenProperty(sprite, "position:y", -571.0f, 1.2f)
            .SetTrans(Tween.TransitionType.Sine)
            .SetEase(Tween.EaseType.InOut);
        tween.TweenProperty(sprite, "position:y", -563.0f, 1.2f)
            .SetTrans(Tween.TransitionType.Sine)
            .SetEase(Tween.EaseType.InOut);

        MegaCrit.Sts2.Core.Logging.Log.Info("[YamiMod] battle sprite applied", 1);
    }
}
