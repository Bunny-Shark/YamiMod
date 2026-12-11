using HarmonyLib;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Unlocks;

namespace YamiMod.Game.Integration.Hooks;

/// <summary>
/// 让自定义角色被视为已解锁。
///
/// 背景：NCharacterSelectButton.Init 用
/// <c>SaveManager.GenerateUnlockStateFromProgress().Characters.Contains(character)</c>
/// 判断按钮是否锁定。而 UnlockState.Characters 会按 EpochModel.IsEpochRevealed 过滤
/// （反编译 UnlockState.get_Characters 可见它逐个 Remove 未揭示 epoch 的角色）。
/// 自定义角色没有 epoch，永远不在集合里，于是按钮一直是锁定态——
/// 表现就是「点小暗，选中的却是旁边那个角色」。
///
/// 这里在该属性结果里追加本 mod 的角色，让按钮进入可用状态。
/// 不修改存档，不伪装 epoch。
/// </summary>
[HarmonyPatch(typeof(UnlockState), nameof(UnlockState.Characters), MethodType.Getter)]
public static class UnlockStateCharactersPatch
{
    [HarmonyPostfix]
    public static void Postfix(UnlockState __instance, ref IEnumerable<CharacterModel> __result)
    {
        var list = __result as IList<CharacterModel> ?? __result.ToList();
        var ours = ModelDb.Character<Content.Characters.YamiCharacter>();

        if (!list.Any(c => c.Id == ours.Id))
        {
            list.Add(ours);
        }

        __result = list;
    }
}
