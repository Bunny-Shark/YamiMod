using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Hooks;
using MegaCrit.Sts2.Core.Logging;

namespace YamiMod.Game.Debug;

/// <summary>
/// 自动战斗（仅开发用）。
///
/// 触发方式：mods/YamiMod/autopilot.txt 存在时启用。
/// 行为：玩家回合开始时把手牌按顺序自动打出，直到没牌或没能量。
/// 目的：让测试脚本端到端验证「出牌 → 黑暗增长 → 入场 → 衰减」，
/// 不依赖鼠标点击，也不依赖 UI。
///
/// 发布版本必须删除此文件或保持开关默认关闭。
/// </summary>
public static class AutoPilot
{
    private static bool? _enabled;

    public static bool Enabled
    {
        get
        {
            if (_enabled is null)
            {
                var path = Path.Combine(ModEntry.ModDirectory, "autopilot.txt");
                _enabled = File.Exists(path);
                if (_enabled.Value)
                {
                    Log.Info($"[{ModEntry.ModId}] autopilot enabled via {path}", 1);
                }
            }

            return _enabled.Value;
        }
    }

    /// <summary>调试开关：autopilot.txt 含 force-darkfall 时，战斗开始即进入暗堕。</summary>
    private static bool _forceChecked;
    private static bool _forceDarkfall;
    private static bool _testDeck;
    private static bool _allCards;
    private static bool _allRelics;
    private static bool _eventTest;

    public static bool ForceDarkfall
    {
        get
        {
            EnsureFlags();
            return _forceDarkfall;
        }
    }

    /// <summary>调试开关：autopilot.txt 含 test-deck 时使用四闭环测试牌组并提高能量。</summary>
    public static bool TestDeck
    {
        get
        {
            EnsureFlags();
            return _testDeck;
        }
    }

    /// <summary>调试开关：autopilot.txt 含 all-cards 时使用全部已实现卡牌并提高能量。</summary>
    public static bool AllCards
    {
        get
        {
            EnsureFlags();
            return _allCards;
        }
    }

    /// <summary>调试开关：autopilot.txt 含 all-relics 时开局携带全部遗物。</summary>
    public static bool AllRelics
    {
        get
        {
            EnsureFlags();
            return _allRelics;
        }
    }

    /// <summary>调试开关：autopilot.txt 含 event-test 时事件房强制使用本 mod 的事件。</summary>
    public static bool EventTest
    {
        get
        {
            EnsureFlags();
            return _eventTest;
        }
    }

    private static void EnsureFlags()
    {
        if (_forceChecked)
        {
            return;
        }

        _forceChecked = true;
        var path = Path.Combine(ModEntry.ModDirectory, "autopilot.txt");
        if (!File.Exists(path))
        {
            return;
        }

        var text = File.ReadAllText(path);
        _forceDarkfall = text.Contains("force-darkfall", StringComparison.OrdinalIgnoreCase);
        _testDeck = text.Contains("test-deck", StringComparison.OrdinalIgnoreCase);
        _allCards = text.Contains("all-cards", StringComparison.OrdinalIgnoreCase);
        _allRelics = text.Contains("all-relics", StringComparison.OrdinalIgnoreCase);
        _eventTest = text.Contains("event-test", StringComparison.OrdinalIgnoreCase);

        if (_forceDarkfall)
        {
            Log.Info($"[{ModEntry.ModId}] autopilot force-darkfall enabled", 1);
        }

        if (_testDeck)
        {
            Log.Info($"[{ModEntry.ModId}] autopilot test-deck enabled", 1);
        }

        if (_allCards)
        {
            Log.Info($"[{ModEntry.ModId}] autopilot all-cards enabled", 1);
        }

        if (_allRelics)
        {
            Log.Info($"[{ModEntry.ModId}] autopilot all-relics enabled", 1);
        }

        if (_eventTest)
        {
            Log.Info($"[{ModEntry.ModId}] autopilot event-test enabled", 1);
        }
    }

    /// <summary>玩家回合开始后自动出牌。fire-and-forget，出错只记日志。</summary>
    public static async void RunTurn(ICombatState combatState, Player player)
    {
        Log.Info(
            $"[{ModEntry.ModId}] autopilot hook: character={player.Character?.GetType().Name} enabled={Enabled}",
            1);

        if (!Enabled || player.Character is not Content.Characters.YamiCharacter)
        {
            return;
        }

        // 联机保护：自动战斗只在单人运行。
        // 联机是确定性同步，任何一侧额外出牌都会直接不同步。
        if (combatState.Players.Count > 1)
        {
            Log.Info($"[{ModEntry.ModId}] autopilot skipped: multiplayer combat", 1);
            return;
        }

        try
        {
            var context = new BlockingPlayerChoiceContext();

            // 调试：测试牌组时给足能量，确保高费能力牌也能被自动打出。
            if ((TestDeck || AllCards) && player.PlayerCombatState is not null)
            {
                await PlayerCmd.GainEnergy(10, player);
                Log.Info($"[{ModEntry.ModId}] autopilot test energy {player.PlayerCombatState.Energy}", 1);
            }

            // 调试：强制进入暗堕，用来验证凶器化。
            // 必须在出牌前执行，否则 AutoSlayer 可能先打出能力牌。
            if (ForceDarkfall)
            {
                await Integration.Combat.YamiCombatBridge.ForceDarkfall(context, player);
            }

            // AutoSlayer 自带战斗 AI，会自己出牌并结束回合。
            // 两边同时出牌会双倍打牌、能量不同步，所以这里只做上面的调试注入。
            if (AutoSlayTrigger.Enabled)
            {
                return;
            }

            // 等 UI 把牌发到手上。
            await Task.Delay(800);

            var isDarkfall = Integration.Combat.YamiCombatStore.For(player).IsDarkfall;

            for (var guard = 0; guard < 20; guard++)
            {
                var hand = player.PlayerCombatState?.Hand?.Cards;
                if (hand is null || hand.Count == 0)
                {
                    break;
                }

                var energy = player.PlayerCombatState!.Energy;

                // 暗堕中优先出技能，验证凶器化；否则优先攻击，验证黑暗增长。
                var card = isDarkfall
                    ? hand.Where(c => c.Type == CardType.Skill && c.EnergyCost.Canonical <= energy).FirstOrDefault()
                    : null;

                card ??= hand
                    .Where(c => c.EnergyCost.Canonical <= energy)
                    .OrderByDescending(c => c.Type == CardType.Attack)
                    .FirstOrDefault();

                if (card is null)
                {
                    break;
                }

                var target = card.TargetType is TargetType.AnyEnemy
                    ? combatState.HittableEnemies.FirstOrDefault()
                    : null;

                // CardCmd.AutoPlay 是免费打出，不会扣能量。
                // 扣费由 AutoPlayEnergyPatch 统一处理（开发开关存在时生效）。
                var cost = card.EnergyCost.Canonical;

                Log.Info(
                    $"[{ModEntry.ModId}] autopilot playing {card.Id} cost={cost} energyBefore={player.PlayerCombatState.Energy}",
                    1);

                await CardCmd.AutoPlay(
                    context, card, target,
                    AutoPlayType.None, skipXCapture: false, skipCardPileVisuals: false);

                await Task.Delay(500);
            }

            Log.Info($"[{ModEntry.ModId}] autopilot turn finished", 1);

            // 结束回合，让下一回合继续，才能跑到暗堕。
            MegaCrit.Sts2.Core.Combat.CombatManager.Instance
                ?.SetReadyToEndTurn(player, canBackOut: false, () => Task.CompletedTask);
        }
        catch (Exception ex)
        {
            Log.Error($"[{ModEntry.ModId}] autopilot failed: {ex}", 1);
        }
    }
}

/// <summary>玩家回合开始时触发自动战斗。</summary>
[HarmonyLib.HarmonyPatch(typeof(Hook), nameof(Hook.AfterPlayerTurnStart))]
public static class AutoPilotTurnStartPatch
{
    [HarmonyLib.HarmonyPostfix]
    public static void Postfix(
        ICombatState combatState,
        PlayerChoiceContext choiceContext,
        Player player)
    {
        AutoPilot.RunTurn(combatState, player);
    }
}
