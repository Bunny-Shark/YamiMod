using HarmonyLib;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Hooks;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Models;
using YamiMod.Game.Content.Powers;

namespace YamiMod.Game.Integration.Hooks;

/// <summary>
/// 飞行减伤（角色设计 §1.6）。
///
/// 为什么用 BeforeAttack/AfterAttack 做闸门：
/// Hook.ModifyDamage 也会被「敌方意图预览」调用，若不加范围限制，
/// 预览就会消耗飞行甚至改变显示数值。只在真实的敌方攻击期间启用。
///
/// 为什么用 ModifyDamage 的 postfix：
/// 它发生在格挡吸收之前、所有伤害修正之后，正好是飞行规则要求的位置。
/// </summary>
internal static class FlightAttackGate
{
    public static bool Armed;
}

[HarmonyPatch(typeof(Hook), nameof(Hook.BeforeAttack))]
public static class FlightArmPatch
{
    [HarmonyPostfix]
    public static void Postfix(AttackCommand command)
    {
        FlightAttackGate.Armed =
            command.Attacker is { Monster: not null } &&
            command.TargetSide == CombatSide.Player;
    }
}

[HarmonyPatch(typeof(Hook), nameof(Hook.AfterAttack))]
public static class FlightDisarmPatch
{
    [HarmonyPostfix]
    public static void Postfix()
    {
        FlightAttackGate.Armed = false;
    }
}

[HarmonyPatch(typeof(Hook), nameof(Hook.ModifyDamage))]
public static class FlightDamagePatch
{
    [HarmonyPostfix]
    public static void Postfix(
        ICombatState combatState,
        Creature target,
        Creature dealer,
        ref decimal __result)
    {
        if (!FlightAttackGate.Armed || dealer is null)
        {
            return;
        }

        if (target.Player is null ||
            target.Player.Character is not Content.Characters.YamiCharacter)
        {
            return;
        }

        if (dealer.Side == target.Side)
        {
            return;
        }

        // 格挡足以完全吸收时，不触发飞行（角色设计 §1.6）。
        if (__result <= 0 || target.Block >= __result)
        {
            return;
        }

        var flight = target.Powers.OfType<FlightPower>().FirstOrDefault();
        if (flight is null || flight.Amount <= 0)
        {
            return;
        }

        __result = Math.Floor(__result / 2);

        var state = Combat.YamiCombatStore.For(target.Player);
        state.FlightStacks = Math.Max(0, state.FlightStacks - 1);

        Log.Info($"[{ModEntry.ModId}] flight consumed, damage now {__result}", 1);

        _ = ConsumeAsync(flight);
    }

    private static async Task ConsumeAsync(FlightPower power)
    {
        try
        {
            await PowerCmd.Decrement(power);
        }
        catch (Exception ex)
        {
            Log.Error($"[{ModEntry.ModId}] flight decrement failed: {ex}", 1);
        }
    }
}

/// <summary>
/// 黑猫挂饰：每场第一次受击获得 1 层飞行（角色设计 §5）。
/// </summary>
[HarmonyPatch(typeof(Hook), nameof(Hook.AfterDamageReceived))]
public static class BlackCatCharmPatch
{
    [HarmonyPostfix]
    public static void Postfix(
        ICombatState combatState,
        Creature target,
        DamageResult result)
    {
        if (target.Player is null ||
            target.Player.Character is not Content.Characters.YamiCharacter)
        {
            return;
        }

        if (result.UnblockedDamage <= 0)
        {
            return;
        }

        var state = Combat.YamiCombatStore.For(target.Player);
        if (state.Combat.FirstHitFlightUsed)
        {
            return;
        }

        if (!target.Player.Relics.Any(r =>
            r.Id.Entry.Contains("BLACK_CAT_CHARM_RELIC", StringComparison.OrdinalIgnoreCase)))
        {
            return;
        }

        state.Combat.FirstHitFlightUsed = true;
        state.FlightStacks += 1;
        Log.Info($"[{ModEntry.ModId}] black cat charm grants flight", 1);

        _ = ApplyFlightAsync(target);
    }

    private static async Task ApplyFlightAsync(Creature target)
    {
        try
        {
            await PowerCmd.Apply(
                new MegaCrit.Sts2.Core.GameActions.Multiplayer.BlockingPlayerChoiceContext(),
                ModelDb.Power<FlightPower>().ToMutable(),
                target,
                1,
                target,
                null,
                false);
        }
        catch (Exception ex)
        {
            Log.Error($"[{ModEntry.ModId}] black cat charm failed: {ex}", 1);
        }
    }
}

/// <summary>
/// 虚脱：下一次基础抽牌 -1，结算后移除（角色设计 §1.4）。
/// ModifyHandDraw 每回合只被 SetupPlayerTurn 调用一次，不会误伤预览。
/// </summary>
[HarmonyPatch(typeof(Hook), nameof(Hook.ModifyHandDraw))]
public static class ExhaustionDrawPatch
{
    [HarmonyPostfix]
    public static void Postfix(Player player, ref decimal __result)
    {
        if (player.Character is not Content.Characters.YamiCharacter)
        {
            return;
        }

        var state = Combat.YamiCombatStore.For(player);

        // 书签：本场第一次基础抽牌 +1。
        if (state.Combat.BookmarkPending)
        {
            state.Combat.BookmarkPending = false;
            __result += 1;
            Log.Info($"[{ModEntry.ModId}] bookmark draw +1", 1);
        }

        // 虚空诅咒：回合开始时仍在手牌中，本回合抽牌 -1（每张）。
        var voidCurses = player.PlayerCombatState?.Hand?.Cards?
            .Count(card => card is Content.Cards.VoidCard) ?? 0;
        if (voidCurses > 0)
        {
            __result = Math.Max(0, __result - voidCurses);
            Log.Info($"[{ModEntry.ModId}] void curse draw -{voidCurses}", 1);
        }

        if (!state.ExhaustionPending)
        {
            return;
        }

        state.ExhaustionPending = false;
        __result = Math.Max(0, __result - 1);

        Log.Info($"[{ModEntry.ModId}] exhaustion applied, draw {__result}", 1);
    }
}
