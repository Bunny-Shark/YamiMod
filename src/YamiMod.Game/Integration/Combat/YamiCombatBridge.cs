using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using YamiMod.Core.Commands;
using YamiMod.Core.Identifiers;
using YamiMod.Core.Models;
using YamiMod.Core.Rules;
using YamiMod.Core.State;
using YamiMod.Game.Content;
using YamiMod.Game.Content.Powers;

namespace YamiMod.Game.Integration.Combat;

/// <summary>
/// Core 与游戏的桥。所有规则判定走 Core，结果同步到 Power 层。
///
/// 同步方向永远是 Core → Power，不能反过来读 Power 层数做规则计算，
/// 否则会出现「Power 被其他 mod 改动，规则跟着漂移」的问题。
/// </summary>
public static class YamiCombatBridge
{
    /// <summary>战斗开始：黑暗归零，应用起始遗物加成。</summary>
    public static void OnCombatStart(Player player)
    {
        var state = YamiCombatStore.For(player);
        ResetCombatCommand.Execute(state);

        // 限制器耳饰：战斗开始黑暗 +2（角色设计 §5）。
        if (HasRelic(player, "LIMITER_EARRINGS"))
        {
            DarknessRules.Change(state, 2, RuleSource.CombatStart());
        }

        // 限制器解除：战斗开始黑暗 +2。
        if (HasRelic(player, "LIMITER_RELEASE_RELIC"))
        {
            DarknessRules.Change(state, 2, RuleSource.CombatStart());
        }

        // 书签：本场第一次基础抽牌 +1。
        if (HasRelic(player, "BOOKMARK_RELIC"))
        {
            state.Combat.BookmarkPending = true;
        }
    }

    private static bool HasRelic(Player player, string entry) =>
        player.Relics.Any(r => r.Id.Entry.Contains(entry, StringComparison.OrdinalIgnoreCase));

    /// <summary>调试：直接把状态推到暗堕（仅 autopilot 使用）。</summary>
    public static async Task ForceDarkfall(PlayerChoiceContext choiceContext, Player player)
    {
        var state = YamiCombatStore.For(player);
        if (state.IsDarkfall)
        {
            return;
        }

        DarknessRules.Change(state, DarknessRules.Max, RuleSource.DarkfallEntry());
        DarkfallRules.Enter(state);

        await PowerCmd.Apply(
            choiceContext, ModelDb.Power<DarkfallPower>().ToMutable(),
            player.Creature, 1, player.Creature, null, false);

        await SyncPowers(choiceContext, player, state);

        MegaCrit.Sts2.Core.Logging.Log.Info(
            $"[{ModEntry.ModId}] debug forced darkfall, darkness {state.Darkness}", 1);
    }

    /// <summary>凶器化：消耗该牌，对生命最低的敌人造成 3 + 费用×2 伤害。</summary>
    public static async Task WeaponizeAsync(
        PlayerChoiceContext choiceContext,
        Player player,
        YamiCardModel card)
    {
        try
        {
            var damage = WeaponizationRules.DamageFor(card.EnergyCost.Canonical);
            if (HasRelic(player, "WEAPONIZATION_AMPLIFIER_RELIC"))
            {
                damage += 3;
            }

            var combat = CombatManager.Instance?.DebugOnlyGetState();

            var target = combat?.HittableEnemies
                .OrderBy(e => e.CurrentHp)
                .ThenBy(e => e.CombatId)
                .FirstOrDefault();

            MegaCrit.Sts2.Core.Logging.Log.Info(
                $"[{ModEntry.ModId}] weaponized {card.Id} cost={card.EnergyCost.Canonical} damage={damage}", 1);

            if (target is not null)
            {
                await CreatureCmd.Damage(
                    choiceContext, target, damage, ValueProp.Unpowered,
                    player.Creature, card, null);
            }

            // 消耗由 YamiCardModel.TryWeaponizeAsync 设置 ExhaustOnNextPlay，
            // 交给游戏正常的出牌后处理。这里不要再 CardCmd.Exhaust。
        }
        catch (Exception ex)
        {
            MegaCrit.Sts2.Core.Logging.Log.Error($"[{ModEntry.ModId}] weaponization failed: {ex}", 1);
        }
    }

    /// <summary>回合开始：重置每回合触发标记并同步 Power。</summary>
    public static async Task OnTurnStart(
        PlayerChoiceContext choiceContext,
        ICombatState combatState,
        Player player)
    {
        var state = YamiCombatStore.For(player);
        state.Turn.Reset();

        if (state.Combat.NanoProliferationDeployed && state.Combat.NanoProliferationStartBonus)
        {
            DarknessRules.Change(state, 1, RuleSource.TurnStart());
            await SyncPowers(choiceContext, player, state);
            await TryEnterDarkfall(choiceContext, combatState, player, state);
            MegaCrit.Sts2.Core.Logging.Log.Info(
                $"[YamiMod] nano proliferation start darkness {state.Darkness}", 1);
        }

        // 露娜提克号：回合开始若黑暗 ≥8，获得 1 能量。
        if (state.Darkness >= 8 && HasRelic(player, "LUNATIQUE_RELIC"))
        {
            await PlayerCmd.GainEnergy(1, player);
            MegaCrit.Sts2.Core.Logging.Log.Info(
                $"[YamiMod] lunatique +1 energy, darkness {state.Darkness}", 1);
        }

        await SyncPowers(choiceContext, player, state);
    }

    /// <summary>卡牌结算后：记录本回合计数、应用黑暗变化、检查入场。</summary>
    public static async Task OnCardPlayed(
        PlayerChoiceContext choiceContext,
        ICombatState combatState,
        Player player,
        CardModel card,
        int darknessDelta)
    {
        var state = YamiCombatStore.For(player);

        // 本回合计数先于黑暗变化，供连斩 / 土枪 / 造物主 / 巨人王读取。
        if (card is Content.Cards.Tokens.WaterBladeTokenCard)
        {
            state.Turn.TokenPlayed = true;
            state.Turn.TokensPlayed++;
        }

        if (card.Type == MegaCrit.Sts2.Core.Entities.Cards.CardType.Attack)
        {
            state.Turn.AttacksPlayed++;
        }
        else if (card.Type == MegaCrit.Sts2.Core.Entities.Cards.CardType.Skill)
        {
            state.Turn.SkillsPlayed++;

            // 宇宙船钥匙：每回合第一次技能牌抽 1。
            if (!state.Turn.FirstSkillDrawUsed && HasRelic(player, "SPACESHIP_KEY_RELIC"))
            {
                state.Turn.FirstSkillDrawUsed = true;
                await CardPileCmd.Draw(choiceContext, 1, player);
            }
        }

        // 凶器化替换了原效果，原牌的黑暗变化不应再结算。
        if (card is YamiCardModel { WeaponizedThisPlay: true })
        {
            darknessDelta = 0;
        }

        if (darknessDelta != 0)
        {
            var change = DarknessRules.Change(
                state, darknessDelta, RuleSource.Card(new ContentId(card.Id.ToString())));

            MegaCrit.Sts2.Core.Logging.Log.Info(
                $"[YamiMod] darkness {state.Darkness} (delta {darknessDelta}) after {card.Id}", 1);

            // 自我 / 自制心：每回合第一次因卡牌效果降低黑暗时抽 1（角色设计 §3.4）。
            if (change.Applied < 0
                && (state.Combat.SelfDeployed || state.Combat.SelfDisciplineDeployed)
                && !state.Turn.DarknessDownTriggered)
            {
                state.Turn.DarknessDownTriggered = true;
                await CardPileCmd.Draw(choiceContext, 1, player);

                if (state.Combat.SelfDisciplineDeployed && state.Combat.SelfDisciplineExtraDarkness)
                {
                    DarknessRules.Change(
                        state, -1, RuleSource.Card(new ContentId(card.Id.ToString())));
                    await SyncPowers(choiceContext, player, state);
                }
            }

            // 纳米修复：每场前 3 次黑暗下降回复 2。
            if (change.Applied < 0
                && state.Combat.NanoRepairRemaining > 0
                && HasRelic(player, "NANO_REPAIR_RELIC"))
            {
                state.Combat.NanoRepairRemaining--;
                await CreatureCmd.Heal(player.Creature, 2, playAnim: true);
            }

            await SyncPowers(choiceContext, player, state);
        }

        // 觉醒预兆：每回合第一次黑暗 ≥8 时抽牌。
        if (state.Darkness >= 8
            && state.Combat.OmenDeployed
            && !state.Turn.HighDarknessTriggered)
        {
            state.Turn.HighDarknessTriggered = true;
            await CardPileCmd.Draw(choiceContext, state.Combat.OmenDraw, player);
            MegaCrit.Sts2.Core.Logging.Log.Info(
                $"[YamiMod] omen draw {state.Combat.OmenDraw}", 1);
        }

        // 即使本牌不改变黑暗，也可能被觉醒等效果设为 10，需要检查入场。
        await TryEnterDarkfall(choiceContext, combatState, player, state);
    }

    /// <summary>回合结束：造物主伤害 → 暗堕衰减 → 退出（角色设计 §1.7）。</summary>
    public static async Task OnTurnEnd(
        PlayerChoiceContext choiceContext,
        ICombatState combatState,
        Player player)
    {
        var state = YamiCombatStore.For(player);

        // 第 2 步：召唤物伤害（不吃力量、不触发攻击遗物）。
        foreach (var summon in SummonRules.Active(state).ToList())
        {
            if (summon.HitsAll)
            {
                foreach (var enemy in combatState.HittableEnemies)
                {
                    await CreatureCmd.Damage(
                        choiceContext, enemy, summon.DamagePerTurn, ValueProp.Unpowered,
                        player.Creature, null, null);
                }
            }
            else
            {
                var target = combatState.HittableEnemies
                    .OrderBy(e => e.CurrentHp)
                    .ThenBy(e => e.CombatId)
                    .FirstOrDefault();

                if (target is not null)
                {
                    await CreatureCmd.Damage(
                        choiceContext, target, summon.DamagePerTurn, ValueProp.Unpowered,
                        player.Creature, null, null);
                }
            }

            MegaCrit.Sts2.Core.Logging.Log.Info(
                $"[YamiMod] summon {summon.Id} damage {summon.DamagePerTurn} all={summon.HitsAll}", 1);
        }

        SummonRules.Tick(state);

        // 造物主。
        if (state.Combat.CreatorDeployed && state.Turn.TokenPlayed)
        {
            var damage = state.Combat.CreatorDamage;
            foreach (var enemy in combatState.HittableEnemies)
            {
                await CreatureCmd.Damage(
                    choiceContext, enemy, damage, ValueProp.Unpowered,
                    player.Creature, null, null);
            }

            MegaCrit.Sts2.Core.Logging.Log.Info(
                $"[YamiMod] creator aoe {damage}", 1);
        }

        // 第 3 步：回合结束允许获得的黑暗（暴走印记 / 纳米增殖 / 沉沦），并检查入场。
        var pendingDarkness = 0;
        if (player.PlayerCombatState?.Hand?.Cards?.Any(card => card is Content.Cards.BerserkMarkCard) == true)
        {
            pendingDarkness++;
        }

        if (state.Combat.NanoProliferationDeployed)
        {
            pendingDarkness++;
        }

        if (state.Combat.SinkDeployed)
        {
            pendingDarkness++;
        }

        if (pendingDarkness > 0)
        {
            DarknessRules.Change(state, pendingDarkness, RuleSource.TurnEnd());

            if (state.Combat.SinkDeployed && state.Combat.SinkDrawIfHigh && state.Darkness >= 8)
            {
                await CardPileCmd.Draw(choiceContext, 1, player);
            }

            await SyncPowers(choiceContext, player, state);
            await TryEnterDarkfall(choiceContext, combatState, player, state);

            MegaCrit.Sts2.Core.Logging.Log.Info(
                $"[YamiMod] turn end darkness +{pendingDarkness} -> {state.Darkness}", 1);
        }

        if (!state.IsDarkfall)
        {
            return;
        }

        // 暗堕中的回合结束遗物。
        if (HasRelic(player, "DARKNESS_CORE_RELIC"))
        {
            var lowest = combatState.HittableEnemies
                .OrderBy(e => e.CurrentHp)
                .ThenBy(e => e.CombatId)
                .FirstOrDefault();

            if (lowest is not null)
            {
                await CreatureCmd.Damage(
                    choiceContext, lowest, 10, ValueProp.Unpowered,
                    player.Creature, null, null);
            }

            MegaCrit.Sts2.Core.Logging.Log.Info(
                $"[YamiMod] darkness core auto attack 10", 1);
        }

        if (HasRelic(player, "PLANETARY_ARMOR_RELIC"))
        {
            await CreatureCmd.GainBlock(
                player.Creature, 6, ValueProp.Move, null!, fast: false);
            MegaCrit.Sts2.Core.Logging.Log.Info(
                $"[YamiMod] planetary armor +6 block", 1);
        }

        var decay = DarkfallRules.DecayPerTurn(state);
        DarknessRules.Change(state, -decay, RuleSource.TurnEnd());

        MegaCrit.Sts2.Core.Logging.Log.Info($"[YamiMod] turn end decay {decay}, darkness {state.Darkness}", 1);

        if (state.Darkness <= 0)
        {
            // 黄金之闇 / 金色之闇：本场第一次退出暗堕免疫虚脱。
            var ignoreExhaustion = false;
            if ((state.Combat.GoldenWeaponBonus > 0 || HasRelic(player, "GOLDEN_DARKNESS_RELIC"))
                && !state.Combat.FirstExitNoExhaustionUsed)
            {
                ignoreExhaustion = true;
                state.Combat.FirstExitNoExhaustionUsed = true;
            }

            DarkfallRules.Exit(state, ignoreExhaustion);
            await RemoveDarkfallPower(choiceContext, player);

            // 双重人格：暗堕结束时抽牌；仅本场第一次退出回复。
            if (state.Combat.DualPersonaDeployed)
            {
                if (state.Combat.DualPersonaDraw > 0)
                {
                    await CardPileCmd.Draw(choiceContext, state.Combat.DualPersonaDraw, player);
                }

                if (!state.Combat.DualPersonaHealUsed && state.Combat.DualPersonaHeal > 0)
                {
                    state.Combat.DualPersonaHealUsed = true;
                    await CreatureCmd.Heal(player.Creature, state.Combat.DualPersonaHeal, playAnim: true);
                }

                MegaCrit.Sts2.Core.Logging.Log.Info(
                    $"[YamiMod] dual persona draw {state.Combat.DualPersonaDraw}", 1);
            }
        }

        await SyncPowers(choiceContext, player, state);
    }

    private static async Task TryEnterDarkfall(
        PlayerChoiceContext choiceContext,
        ICombatState combatState,
        Player player,
        YamiCombatState state)
    {
        if (!DarkfallRules.ShouldEnter(state))
        {
            return;
        }

        DarkfallRules.Enter(state);

        if (state.Combat.AbyssContractDeployed)
        {
            await PlayerCmd.LoseEnergy(1, player);
            MegaCrit.Sts2.Core.Logging.Log.Info(
                $"[YamiMod] abyss contract lost 1 energy on entry", 1);
        }

        // 第二人格：每场第一次进入暗堕时抽 3。
        if (!state.Combat.FirstDarkfallDrawUsed && HasRelic(player, "SECOND_PERSONA_RELIC"))
        {
            state.Combat.FirstDarkfallDrawUsed = true;
            await CardPileCmd.Draw(choiceContext, 3, player);
            MegaCrit.Sts2.Core.Logging.Log.Info(
                $"[YamiMod] second persona draw 3 on entry", 1);
        }

        // 限制器解除：进入暗堕时全体 8 伤。
        if (HasRelic(player, "LIMITER_RELEASE_RELIC"))
        {
            foreach (var enemy in combatState.HittableEnemies)
            {
                await CreatureCmd.Damage(
                    choiceContext, enemy, 8, ValueProp.Unpowered,
                    player.Creature, null, null);
            }

            MegaCrit.Sts2.Core.Logging.Log.Info(
                $"[YamiMod] limiter release aoe 8", 1);
        }

        MegaCrit.Sts2.Core.Logging.Log.Info(
            $"[YamiMod] entered darkfall (entry #{state.EntryCount}), ambush {DarkfallRules.EntryAmbushDamage}", 1);

        var target = combatState.HittableEnemies
            .OrderBy(e => e.CurrentHp)
            .ThenBy(e => e.CombatId)
            .FirstOrDefault();

        if (target is not null)
        {
            await CreatureCmd.Damage(
                choiceContext,
                target,
                DarkfallRules.EntryAmbushDamage,
                ValueProp.Unpowered,
                player.Creature,
                null,
                null);
        }

        await PowerCmd.Apply(
            choiceContext, ModelDb.Power<DarkfallPower>().ToMutable(),
            player.Creature, 1, player.Creature, null, false);
        await SyncPowers(choiceContext, player, state);
    }

    private static async Task RemoveDarkfallPower(PlayerChoiceContext choiceContext, Player player)
    {
        var existing = player.Creature.Powers.FirstOrDefault(p => p is DarkfallPower);
        if (existing is not null)
        {
            await PowerCmd.Remove(existing);
        }
    }

    /// <summary>把 Core 的黑暗值同步到可见 Power（只做镜像，不参与规则）。</summary>
    public static async Task SyncPowers(
        PlayerChoiceContext choiceContext,
        Player player,
        YamiCombatState state)
    {
        var creature = player.Creature;
        var current = creature.Powers.OfType<DarknessPower>().FirstOrDefault();
        var amount = state.Darkness;

        if (amount <= 0)
        {
            if (current is not null)
            {
                await PowerCmd.Remove(current);
            }

            return;
        }

        if (current is null)
        {
            // ModelDb 里的是 canonical 实例，战斗中使用必须 ToMutable()。
            await PowerCmd.Apply(
                choiceContext, ModelDb.Power<DarknessPower>().ToMutable(),
                creature, amount, creature, null, false);
        }
        else
        {
            current.SetAmount(amount, true);
        }
    }
}
