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

    public static bool ForceDarkfall
    {
        get
        {
            if (!_forceChecked)
            {
                _forceChecked = true;
                var path = Path.Combine(ModEntry.ModDirectory, "autopilot.txt");
                if (File.Exists(path))
                {
                    var text = File.ReadAllText(path);
                    _forceDarkfall = text.Contains("force-darkfall", StringComparison.OrdinalIgnoreCase);
                    if (_forceDarkfall)
                    {
                        Log.Info($"[{ModEntry.ModId}] autopilot force-darkfall enabled", 1);
                    }
                }
            }

            return _forceDarkfall;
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
            // 等 UI 把牌发到手上。
            await Task.Delay(800);

            var context = new BlockingPlayerChoiceContext();

            // 调试：强制进入暗堕，用来验证凶器化。
            if (ForceDarkfall)
            {
                await Integration.Combat.YamiCombatBridge.ForceDarkfall(context, player);
            }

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
                // 手动扣费，否则测试会变成「无限费用」，失去意义。
                var cost = card.EnergyCost.Canonical;
                if (cost > 0)
                {
                    player.PlayerCombatState.LoseEnergy(cost);
                }

                Log.Info(
                    $"[{ModEntry.ModId}] autopilot playing {card.Id} cost={cost} energyAfter={player.PlayerCombatState.Energy}",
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
