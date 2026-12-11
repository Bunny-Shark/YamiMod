using HarmonyLib;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Hooks;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Runs;

namespace YamiMod.Game.Integration.Hooks;

/// <summary>
/// 战斗生命周期接入。
///
/// 重要（2026-12-11 血泪）：**绝对不能在 Harmony 补丁里同步等待异步命令**。
/// PowerCmd.Apply / CreatureCmd.Damage 需要回到 Godot 主线程完成，
/// 在补丁里 .GetAwaiter().GetResult() 会阻塞主线程，直接死锁，
/// 表现为「卡牌停在屏幕中间」「战斗开始卡住」。
///
/// 正确做法：补丁里 fire-and-forget 启动异步流程，异常自行捕获并记日志。
/// 规则状态（黑暗值）在桥接方法内同步更新，不依赖 await 完成，
/// 因此稍后执行 Power 同步不影响判定正确性。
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

                // 鲷鱼烧：战斗开始回复 4 HP。
                if (player.Relics.Any(r =>
                    r.Id.Entry.Contains("TAIYAKI_RELIC", StringComparison.OrdinalIgnoreCase)))
                {
                    FireAndForget.SafeFire(
                        MegaCrit.Sts2.Core.Commands.CreatureCmd.Heal(player.Creature, 4, playAnim: true),
                        nameof(CombatStartHookPatch));
                }
            }
        }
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

        FireAndForget.SafeFire(
            Combat.YamiCombatBridge.OnTurnStart(choiceContext, combatState, player),
            nameof(TurnStartHookPatch));
    }
}

/// <summary>卡牌结算后：应用黑暗变化，检查入场。</summary>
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

        // 能量核对：结算后打印当前能量，确认打出卡牌确实扣费。
        Log.Info(
            $"[{ModEntry.ModId}] played {cardPlay.Card.Id} type={cardPlay.Card.Type} " +
            $"energy={player.PlayerCombatState?.Energy} " +
            $"hand={player.PlayerCombatState?.Hand?.Cards?.Count} " +
            $"exhaust={player.PlayerCombatState?.ExhaustPile?.Cards?.Count}",
            1);

        var delta = Content.YamiCardModel.DarknessDeltaOf(cardPlay.Card);

        FireAndForget.SafeFire(
            Combat.YamiCombatBridge.OnCardPlayed(
                choiceContext, combatState, player, cardPlay.Card, delta),
            nameof(AfterCardPlayedHookPatch));
    }
}

/// <summary>回合结束：暗堕衰减与退出。</summary>
[HarmonyPatch(typeof(Hook), nameof(Hook.BeforeSideTurnEnd))]
public static class TurnEndHookPatch
{
    // Harmony 按参数名匹配，必须与目标方法一致（participants）。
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
            FireAndForget.SafeFire(
                Combat.YamiCombatBridge.OnTurnEnd(context, combatState, player),
                nameof(TurnEndHookPatch));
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

/// <summary>fire-and-forget，但不吞异常。</summary>
internal static class FireAndForget
{
    public static void SafeFire(Task task, string source)
    {
        _ = Observe(task, source);
    }

    private static async Task Observe(Task task, string source)
    {
        try
        {
            await task;
        }
        catch (Exception ex)
        {
            Log.Error($"[{ModEntry.ModId}] {source} async failed: {ex}", 1);
        }
    }
}

