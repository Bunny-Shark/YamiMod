using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Hooks;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Logging;
using YamiMod.Game.Integration.Combat;

namespace YamiMod.Game.Integration.Hooks;

/// <summary>
/// 凶器化后的去向：暗堕中打出的技能 / 能力应进入消耗堆。
///
/// 为什么不用 CardCmd.Exhaust / ExhaustOnNextPlay：
/// - 在 OnPlay 中 CardCmd.Exhaust 会与出牌后的自动移动冲突，出现
///   “NCard already freed”，战斗卡死。
/// - ExhaustOnNextPlay 在 GetResultLocationForCardPlay 中**先读后清**，
///   而该步骤发生在 OnPlay 之前，所以 OnPlay 中设置只会影响下一张牌。
///
/// 正确的位置是 Hook.ModifyCardPlayResultLocation：它在 OnPlay 之前决定
/// 这张牌结算后去哪个牌堆。这里直接把凶器化目标的去向改成消耗堆。
/// </summary>
[HarmonyPatch(typeof(Hook), nameof(Hook.ModifyCardPlayResultLocation))]
public static class WeaponizeResultPilePatch
{
    [HarmonyPostfix]
    public static void Postfix(
        CardModel card,
        ref CardLocation __result)
    {
        var player = card.Owner;
        if (player?.Character is not Content.Characters.YamiCharacter)
        {
            return;
        }

        if (card.Type is not (CardType.Skill or CardType.Power))
        {
            return;
        }

        if (card is Content.Cards.RestraintCard)
        {
            return;
        }

        if (!YamiCombatStore.For(player).IsDarkfall)
        {
            return;
        }

        __result = new CardLocation(player, PileType.Exhaust, CardPilePosition.Top);

        Log.Info($"[{ModEntry.ModId}] weaponized result pile -> exhaust: {card.Id}", 1);
    }
}
