using HarmonyLib;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Hooks;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Runs;

namespace YamiMod.Game.Integration.Hooks;

/// <summary>
/// 战斗生命周期接入。
///
/// 用 Hook 的静态方法做补丁点，而不是补丁 Player 内部实现：
/// Hook 是游戏对外暴露的扩展点（BaseLib 与官方模板都这么做），
/// 版本变化时相对稳定。
///
/// 只处理本 mod 的角色，原版角色不受影响。
/// </summary>
[HarmonyPatch(typeof(Hook), nameof(Hook.BeforeCombatStart))]
public static class CombatStartHookPatch
{
    [HarmonyPostfix]
    public static void Postfix(IRunState runState, ICombatState combatState)
    {
        foreach (var player in combatState.Players)
        {
            if (player.Character is Content.Characters.YamiCharacter)
            {
                Combat.YamiCombatBridge.OnCombatStart(player);
            }
        }
    }
}

/// <summary>
/// 卡牌结算后。黑暗变化由卡牌自己声明（见 YamiCardModel.DarknessDelta），
/// 这里统一读取并交给 Core，避免每张卡各写一套。
/// </summary>
[HarmonyPatch(typeof(Hook), nameof(Hook.AfterCardPlayed))]
public static class AfterCardPlayedHookPatch
{
    [HarmonyPostfix]
    public static void Postfix(
        ICombatState combatState,
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        var player = cardPlay.Player;
        if (player.Character is not Content.Characters.YamiCharacter)
        {
            return;
        }

        var delta = Content.YamiCardModel.DarknessDeltaOf(cardPlay.Card);
        if (delta == 0)
        {
            return;
        }

        // Hook 是同步方法，异步桥接走 fire-and-forget 会破坏结算顺序。
        // 改为同步等待：用 GetAwaiter().GetResult() 在 Godot 主线程上是安全的，
        // 因为桥接内部只做已完成的命令调用。
        Combat.YamiCombatBridge
            .OnCardPlayed(choiceContext, combatState, player, delta, cardPlay.Card)
            .GetAwaiter()
            .GetResult();
    }
}

/// <summary>回合开始：同步黑暗 Power，让起始遗物加成可见。</summary>
[HarmonyPatch(typeof(Hook), nameof(Hook.AfterPlayerTurnStart))]
public static class TurnStartHookPatch
{
    [HarmonyPostfix]
    public static void Postfix(
        ICombatState combatState,
        PlayerChoiceContext choiceContext,
        Player player)
    {
        if (player.Character is not Content.Characters.YamiCharacter)
        {
            return;
        }

        Combat.YamiCombatBridge
            .OnTurnStart(choiceContext, combatState, player)
            .GetAwaiter()
            .GetResult();
    }
}

/// <summary>回合结束：暗堕衰减与退出。</summary>
[HarmonyPatch(typeof(Hook), nameof(Hook.BeforeSideTurnEnd))]
public static class TurnEndHookPatch
{
    // 注意：Harmony 按参数名匹配，必须与目标方法一致（participants）。
    [HarmonyPostfix]
    public static void Postfix(
        ICombatState combatState,
        CombatSide side,
        IEnumerable<Creature> participants)
    {
        if (side != CombatSide.Player)
        {
            return;
        }

        foreach (var player in combatState.Players)
        {
            if (player.Character is not Content.Characters.YamiCharacter)
            {
                continue;
            }

            var context = new BlockingPlayerChoiceContext();
            Combat.YamiCombatBridge
                .OnTurnEnd(context, combatState, player)
                .GetAwaiter()
                .GetResult();
        }
    }
}

/// <summary>战斗结束清理，避免状态跨战斗残留。</summary>
[HarmonyPatch(typeof(Hook), nameof(Hook.AfterCombatEnd))]
public static class CombatEndHookPatch
{
    [HarmonyPostfix]
    public static void Postfix()
    {
        Combat.YamiCombatStore.Clear();
    }
}
