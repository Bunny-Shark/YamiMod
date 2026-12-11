using HarmonyLib;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using YamiMod.Core.Rules;
using YamiMod.Game.Content;
using YamiMod.Game.Content.Cards;
using YamiMod.Game.Integration.Combat;

namespace YamiMod.Game.Integration.Hooks;

/// <summary>
/// 凶器化（角色设计 §1.3）。
///
/// 暗堕中打出技能 / 能力时，不结算原效果，改为：
///   消耗该牌，对生命最低的敌人造成 3 + 当前费用×2 伤害。
///
/// 拦截点选 OnPlayWrapper（plain，非 virtual）：所有卡牌的出牌都会经过它，
/// 而 OnPlay 是 virtual，补丁基类方法无法拦截子类重写。
///
/// 自制是唯一例外；攻击牌正常结算。
/// </summary>
[HarmonyPatch(typeof(CardModel), nameof(CardModel.OnPlayWrapper))]
public static class WeaponizationPatch
{
    [HarmonyPrefix]
    public static bool Prefix(
        CardModel __instance,
        PlayerChoiceContext choiceContext,
        Creature target,
        bool isAutoPlay,
        ResourceInfo resources,
        bool skipCardPileVisuals,
        ref Task __result)
    {
        var owner = __instance.Owner;

        Log.Info(
            $"[{ModEntry.ModId}] OnPlayWrapper {__instance.Id} owner={(owner is null ? "null" : owner.Character?.GetType().Name)}",
            1);

        if (owner?.Character is not Content.Characters.YamiCharacter)
        {
            return true;
        }

        var state = YamiCombatStore.For(owner);
        if (!state.IsDarkfall)
        {
            return true;
        }

        if (__instance is not YamiCardModel card)
        {
            return true;
        }

        // 攻击牌正常结算；自制是唯一例外。
        if (card.Type == CardType.Attack || card is RestraintCard)
        {
            return true;
        }

        __result = WeaponizeAsync(choiceContext, owner, card);
        return false;
    }

    private static async Task WeaponizeAsync(
        PlayerChoiceContext choiceContext,
        Player player,
        YamiCardModel card)
    {
        try
        {
            var damage = WeaponizationRules.DamageFor(card.EnergyCost.Canonical);
            var combat = CombatManager.Instance?.DebugOnlyGetState();

            var target = combat?.HittableEnemies
                .OrderBy(e => e.CurrentHp)
                .ThenBy(e => e.CombatId)
                .FirstOrDefault();

            Log.Info(
                $"[{ModEntry.ModId}] weaponized {card.Id} cost={card.EnergyCost.Canonical} damage={damage}",
                1);

            if (target is not null)
            {
                await CreatureCmd.Damage(
                    choiceContext, target, damage, ValueProp.Unpowered,
                    player.Creature, card, null);
            }

            await CardCmd.Exhaust(choiceContext, card, causedByEthereal: false, skipVisuals: false);
        }
        catch (Exception ex)
        {
            Log.Error($"[{ModEntry.ModId}] weaponization failed: {ex}", 1);
        }
    }
}
