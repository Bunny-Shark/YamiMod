using HarmonyLib;
using MegaCrit.Sts2.Core.Models;
using YamiMod.Game.Content.Characters;

namespace YamiMod.Game.Integration.Hooks;

/// <summary>
/// ModelDb.AllCharacters 是硬编码的原版 5 个角色，自定义角色不在其中
/// （反编译 get_AllCharacters 可见 5 次 ModelDb.Character&lt;T&gt; 调用）。
/// 选人界面 NCharacterSelectScreen.InitCharacterButtons 直接读这个属性，
/// 所以必须在它后面追加自己的角色。
///
/// 这是 ADR 0004 允许的兜底手段：原生接口无法覆盖时才用补丁，
/// 并且补丁集中放在 Integration/Hooks，注明原因与目标版本。
/// </summary>
[HarmonyPatch(typeof(ModelDb), nameof(ModelDb.AllCharacters), MethodType.Getter)]
public static class ModelDbAllCharactersPatch
{
    private static IEnumerable<CharacterModel>? _all;

    [HarmonyPostfix]
    public static void Postfix(ref IEnumerable<CharacterModel> __result)
    {
        if (_all is not null)
        {
            __result = _all;
            return;
        }

        var list = __result.ToList();
        var ours = ModelDb.Character<YamiCharacter>();

        // 开发自动化模式：AutoSlayer 从选人按钮里随机挑角色，
        // 只留我们的角色才能稳定测到小暗。发布版本没有 autoslay.txt，不受影响。
        if (Debug.AutoSlayTrigger.Enabled)
        {
            __result = new[] { ours };
            _all = __result;
            return;
        }

        if (!list.Any(c => c.Id == ours.Id))
        {
            list.Add(ours);
        }

        _all = list;
        __result = list;
    }

    /// <summary>测试或热重载时清缓存。</summary>
    public static void Reset() => _all = null;
}
