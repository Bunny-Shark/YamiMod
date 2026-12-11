using HarmonyLib;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Hooks;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.ValueProps;

namespace YamiMod.Game.Integration.Hooks;

/// <summary>
/// 虫洞大师：把受击的未格挡伤害转移给另一名敌人；
/// 没有其他敌人时改为减 30%。
///
/// ModifyUnblockedDamageTarget 正好在格挡之后决定最终承伤者，
/// 是转移伤害的正确落点。减少 30% 走 ModifyDamage 的后置修正。
/// </summary>
[HarmonyPatch(typeof(Hook), nameof(Hook.ModifyUnblockedDamageTarget))]
public static class WormholeMasterTransferPatch
{
    [HarmonyPostfix]
    public static void Postfix(
        ICombatState combatState,
        Creature originalTarget,
        Creature dealer,
        ref Creature __result)
    {
        if (combatState is null || originalTarget is null)
        {
            return;
        }

        var player = originalTarget.Player;
        if (player?.Character is not Content.Characters.YamiCharacter)
        {
            return;
        }

        var state = Combat.YamiCombatStore.For(player);
        if (state.Combat.WormholeMasterCharges <= 0)
        {
            return;
        }

        var other = combatState.HittableEnemies?
            .FirstOrDefault(enemy => enemy != originalTarget && enemy.Side != originalTarget.Side);

        if (other is null)
        {
            return;
        }

        state.Combat.WormholeMasterCharges--;
        __result = other;

        Log.Info(
            $"[{ModEntry.ModId}] wormhole master transfer -> {other.Name}, charges {state.Combat.WormholeMasterCharges}",
            1);
    }
}

[HarmonyPatch(typeof(Hook), nameof(Hook.ModifyDamage))]
public static class WormholeMasterReducePatch
{
    [HarmonyPostfix]
    public static void Postfix(
        ICombatState combatState,
        Creature target,
        Creature dealer,
        MegaCrit.Sts2.Core.Entities.Cards.CardPreviewMode previewMode,
        ref decimal __result)
    {
        // 卡牌预览也会调用 ModifyDamage；预览不能消耗转移次数。
        if (previewMode != MegaCrit.Sts2.Core.Entities.Cards.CardPreviewMode.None)
        {
            return;
        }

        if (combatState is null || target is null)
        {
            return;
        }

        var player = target.Player;
        if (player?.Character is not Content.Characters.YamiCharacter)
        {
            return;
        }

        var state = Combat.YamiCombatStore.For(player);
        if (state.Combat.WormholeMasterCharges <= 0 || state.Combat.WormholeMasterReduce <= 0)
        {
            return;
        }

        var hasOtherEnemy = combatState.HittableEnemies?
            .Any(enemy => enemy != dealer && enemy.Side != target.Side) ?? false;

        if (hasOtherEnemy)
        {
            return;
        }

        state.Combat.WormholeMasterCharges--;
        __result = Math.Floor(__result * (100 - state.Combat.WormholeMasterReduce) / 100m);

        Log.Info(
            $"[{ModEntry.ModId}] wormhole master reduce 30%, damage {__result}",
            1);
    }
}
