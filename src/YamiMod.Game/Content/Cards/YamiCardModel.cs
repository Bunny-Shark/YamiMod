using System.Text;
using BaseLib.Abstracts;
using Godot;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.Random;
using MegaCrit.Sts2.Core.ValueProps;
using YamiMod.Core.Rules;
using YamiMod.Core.State;

namespace YamiMod.Game.Content;

/// <summary>
/// 卡牌基类，继承 BaseLib 的 CustomCardModel。
///
/// 文本走 BaseLib 的 <see cref="Localization"/> 列表，而不是注入 LocManager：
/// BaseLib 会在初始化时把这些键值对合并进本地化表，
/// 手动注入会因时机问题被覆盖（2026-12-11 实测：卡牌无说明文字）。
///
/// 键格式为 {MOD_ID}-{类名大写}，例如 YAMIMOD-SLASH_CARD.title。
/// </summary>
public abstract class YamiCardModel : CustomCardModel
{
    protected YamiCardModel(
        int baseCost,
        CardType type,
        CardRarity rarity,
        TargetType target)
        : base(baseCost, type, rarity, target, showInCardLibrary: true, autoAdd: true)
    {
    }

    private static readonly Dictionary<string, Texture2D> PortraitCache = new();

    /// <summary>
    /// 卡图：优先从 mod 目录 art/cards 读取生成的 PNG；
    /// 没有对应文件时返回 null，交给 BaseLib/游戏走原来的图集兜底。
    /// </summary>
    public override Texture2D? CustomPortrait
    {
        get
        {
            var entry = Id.Entry.ToLowerInvariant();
            var path = Path.Combine(ModEntry.ModDirectory, "art", "cards", $"{entry}.png");
            if (!File.Exists(path))
            {
                return null;
            }

            if (PortraitCache.TryGetValue(path, out var cached))
            {
                return cached;
            }

            var image = Image.LoadFromFile(path);
            if (image is null)
            {
                return null;
            }

            var texture = ImageTexture.CreateFromImage(image);
            PortraitCache[path] = texture;
            return texture;
        }
    }

    /// <summary>卡名。</summary>
    public abstract string CardTitle { get; }

    /// <summary>卡牌说明，可用 {Damage:diff()} / {Block:diff()} 等占位符。</summary>
    public abstract string CardDescription { get; }

    /// <summary>
    /// 这张牌结算后对黑暗值的改变量（角色设计 §3）。
    /// 由 CombatLifecyclePatches 统一读取并交给 Core。
    /// </summary>
    public virtual int DarknessDelta => 0;

    /// <summary>是否带「暗堕：」词条（角色设计 §1.5）。带词条的牌暗堕中替换数值，不再吃通用 +4。</summary>
    public virtual bool HasDarkfallEntry => false;

    /// <summary>本牌是否已被凶器化。凶器化后不再结算原效果，也不应再应用黑暗变化。</summary>
    public bool WeaponizedThisPlay { get; private set; }

    protected static YamiCombatState StateOf(CardPlay cardPlay) =>
        Integration.Combat.YamiCombatStore.For(cardPlay.Player);

    protected bool IsDarkfall(CardPlay cardPlay) => StateOf(cardPlay).IsDarkfall;

    /// <summary>
    /// 计算并消耗本牌本次出牌的武装池加成（每敌人每牌一次，伤害管线 §6）。
    /// 顺带消耗「蓄力」的下一张攻击加成。
    /// </summary>
    protected int TakeAttackBonus(CardPlay cardPlay)
    {
        var state = StateOf(cardPlay);

        var bonus = WeaponBonusRules.IntervalBonus(state.Darkness, state.IsDarkfall, HasDarkfallEntry);
        if (state.IsDarkfall)
        {
            bonus += state.Combat.GoldenWeaponBonus;
            bonus += state.Combat.AbyssContractBonus;

            // 稀有遗物·金色之闇：暗堕中攻击 +2。
            if (HasRelic(cardPlay.Player, "GOLDEN_DARKNESS_RELIC"))
            {
                bonus += 2;
            }
        }

        if (state.Turn.AttacksPlayed == 0)
        {
            bonus += state.IsDarkfall
                ? state.Combat.FullWeaponDarkfall
                : state.Combat.FullWeaponNormal;

            // 纳米拳套：每回合第一张攻击牌 +2 武装加成。
            if (HasRelic(cardPlay.Player, "NANO_GAUNTLET_RELIC"))
            {
                bonus += 2;
            }
        }

        bonus += state.IsDarkfall
            ? state.Combat.ArmamentDarkfall
            : state.Combat.ArmamentNormal;

        bonus += state.Turn.NextAttackBonus;
        state.Turn.NextAttackBonus = 0;

        return bonus;
    }

    protected static bool HasRelic(Player player, string entry) =>
        player.Relics.Any(r => r.Id.Entry.Contains(entry, StringComparison.OrdinalIgnoreCase));

    /// <summary>按暗堕状态取基础伤害（暗堕词条替换数值）。</summary>
    protected int BaseDamage(int normal, int darkfall, CardPlay cardPlay) =>
        StateOf(cardPlay).IsDarkfall ? darkfall : normal;

    /// <summary>
    /// 结算一次攻击。武装加成只作用于每个敌人的第一段，符合「每个敌人每张牌至多一次」。
    /// 多段拆成多次 Attack；空间折叠/空间主宰会把整张牌扩展到所有敌人。
    /// </summary>
    protected async Task AttackAsync(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay,
        Creature target,
        int baseDamage,
        int hits = 1)
    {
        var state = StateOf(cardPlay);
        var bonus = TakeAttackBonus(cardPlay);

        var hitAll = state.Turn.AttacksHitAll
            || (state.Combat.SpaceDominionDeployed && state.Turn.AttacksPlayed == 0);

        MegaCrit.Sts2.Core.Logging.Log.Info(
            $"[{ModEntry.ModId}] attack {Id} base={baseDamage} bonus={bonus} hits={hits} " +
            $"darkfall={state.IsDarkfall} hitAll={hitAll} ignoreBlock={state.Turn.AttacksIgnoreBlock}",
            1);

        var targets = hitAll
            ? (CombatState?.HittableEnemies?.ToList() ?? new List<Creature>())
            : new List<Creature> { target };

        foreach (var enemy in targets)
        {
            if (state.Turn.AttacksIgnoreBlock)
            {
                for (var hit = 0; hit < hits; hit++)
                {
                    var damage = baseDamage + (hit == 0 ? bonus : 0);
                    await CreatureCmd.Damage(
                        choiceContext,
                        enemy,
                        damage,
                        ValueProp.Move | ValueProp.Unblockable,
                        Owner.Creature,
                        this,
                        cardPlay);
                }
            }
            else
            {
                await AttackSingleAsync(choiceContext, cardPlay, enemy, baseDamage, hits, bonus);
            }
        }
    }

    private async Task AttackSingleAsync(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay,
        Creature target,
        int baseDamage,
        int hits,
        int bonus)
    {
        for (var hit = 0; hit < hits; hit++)
        {
            var damage = baseDamage + (hit == 0 ? bonus : 0);

            await DamageCmd
                .Attack(damage)
                .FromCard(this, cardPlay)
                .Targeting(target)
                .WithHitFx(VfxCmd.slashPath)
                .Execute(choiceContext);
        }
    }

    /// <summary>格挡；黑暗 0–3 且未暗堕时，每张牌第一次获得格挡额外 +2（角色设计 §1.1）。</summary>
    protected int BlockAmount(int baseBlock, CardPlay cardPlay)
    {
        var state = StateOf(cardPlay);
        return baseBlock + (DarknessRules.IsHumanForm(state) ? 2 : 0);
    }

    protected Task GainBlockAsync(CardPlay cardPlay, int baseBlock) =>
        CreatureCmd.GainBlock(Owner.Creature, BlockAmount(baseBlock, cardPlay), ValueProp.Move, cardPlay);

    protected Task DrawAsync(PlayerChoiceContext choiceContext, int count) =>
        CardPileCmd.Draw(choiceContext, count, Owner);

    protected Task ApplyVulnerableAsync(PlayerChoiceContext choiceContext, Creature target, int amount) =>
        PowerCmd.Apply<VulnerablePower>(choiceContext, target, amount, Owner.Creature, this, false);

    /// <summary>生成「水刃」token 加入手牌（手牌满时由游戏放入弃牌堆）。</summary>
    protected async Task AddWaterBladeAsync(PlayerChoiceContext choiceContext, int count)
    {
        // 用 CombatState.CreateCard 而不是 ModelDb...ToMutable()：
        // 生成卡必须绑定 owner / 战斗状态，否则 AddGeneratedCardToCombat 会 NRE。
        var canonical = ModelDb.Card<YamiMod.Game.Content.Cards.Tokens.WaterBladeTokenCard>();
        var combatState = CombatState;
        if (combatState is null)
        {
            return;
        }

        for (var i = 0; i < count; i++)
        {
            var card = combatState.CreateCard(canonical, Owner);
            await CardPileCmd.AddGeneratedCardToCombat(
                card, PileType.Hand, Owner, CardPilePosition.Bottom);
        }
    }

    protected Task ApplyWeakAsync(PlayerChoiceContext choiceContext, Creature target, int amount) =>
        PowerCmd.Apply<WeakPower>(choiceContext, target, amount, Owner.Creature, this, false);

    protected Task ApplyStrengthAsync(PlayerChoiceContext choiceContext, int amount) =>
        PowerCmd.Apply<StrengthPower>(choiceContext, Owner.Creature, amount, Owner.Creature, this, false);

    protected Task GainEnergyAsync(int amount) => PlayerCmd.GainEnergy(amount, Owner);

    protected async Task GainFlightAsync(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay,
        int amount)
    {
        await PowerCmd.Apply(
            choiceContext,
            ModelDb.Power<Content.Powers.FlightPower>().ToMutable(),
            Owner.Creature,
            amount,
            Owner.Creature,
            this,
            false);

        StateOf(cardPlay).FlightStacks += amount;
    }

    /// <summary>无视格挡的伤害，仍吃力量与武装。</summary>
    protected async Task DamageUnblockedAsync(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay,
        Creature target,
        int baseDamage)
    {
        var bonus = TakeAttackBonus(cardPlay);
        await CreatureCmd.Damage(
            choiceContext,
            target,
            baseDamage + bonus,
            ValueProp.Move | ValueProp.Unblockable,
            Owner.Creature,
            this,
            cardPlay);
    }

    /// <summary>随机目标的多段伤害，不吃力量与武装。</summary>
    protected async Task AttackRandomUnpoweredAsync(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay,
        int damagePerHit,
        int hits)
    {
        var enemies = CombatState?.HittableEnemies;
        if (enemies is null || enemies.Count == 0)
        {
            return;
        }

        for (var hit = 0; hit < hits; hit++)
        {
            var target = Rng.Chaotic.NextItem(enemies);
            if (target is null)
            {
                continue;
            }

            await DamageCmd
                .Attack(damagePerHit)
                .Unpowered()
                .FromCard(this, cardPlay)
                .Targeting(target)
                .WithHitFx(VfxCmd.slashPath)
                .Execute(choiceContext);
        }
    }

    protected async Task DiscardHandAsync(PlayerChoiceContext choiceContext, int count)
    {
        var prefs = new CardSelectorPrefs(CardSelectorPrefs.DiscardSelectionPrompt, count);
        var selected = await CardSelectCmd.FromHandForDiscard(
            choiceContext, Owner, prefs, _ => true, this);

        if (selected is not null && selected.Any())
        {
            await CardCmd.Discard(choiceContext, selected);
        }
    }

    protected async Task ExhaustHandAsync(PlayerChoiceContext choiceContext, int count)
    {
        var prefs = new CardSelectorPrefs(CardSelectorPrefs.ExhaustSelectionPrompt, count);
        var selected = await CardSelectCmd.FromHand(
            choiceContext, Owner, prefs, card => card != this, this);

        foreach (var card in selected)
        {
            await CardCmd.Exhaust(choiceContext, card, causedByEthereal: false, skipVisuals: false);
        }
    }

    protected async Task RetrieveFromDiscardAsync(PlayerChoiceContext choiceContext, int count)
    {
        var pile = Owner.PlayerCombatState?.DiscardPile;
        if (pile is null || pile.IsEmpty)
        {
            return;
        }

        var prefs = new CardSelectorPrefs(CardSelectorPrefs.DiscardSelectionPrompt, count);
        var selected = await CardSelectCmd.FromCombatPile(choiceContext, pile, Owner, prefs);

        foreach (var card in selected)
        {
            await CardPileCmd.Add(
                card, PileType.Hand, CardPilePosition.Top, clonedBy: null, skipVisuals: false);
        }
    }

    protected async Task RetrieveFromDrawAsync(PlayerChoiceContext choiceContext, int count)
    {
        var pile = Owner.PlayerCombatState?.DrawPile;
        if (pile is null || pile.IsEmpty)
        {
            return;
        }

        var prefs = new CardSelectorPrefs(CardSelectorPrefs.DiscardSelectionPrompt, count);
        var selected = await CardSelectCmd.FromCombatPile(choiceContext, pile, Owner, prefs);

        foreach (var card in selected)
        {
            await CardPileCmd.Add(
                card, PileType.Hand, CardPilePosition.Top, clonedBy: null, skipVisuals: false);
        }
    }

    /// <summary>复制手牌中的攻击牌，加入手牌。</summary>
    protected async Task CopyAttackCardsAsync(PlayerChoiceContext choiceContext, int count)
    {
        var prefs = new CardSelectorPrefs(CardSelectorPrefs.DiscardSelectionPrompt, count);
        var selected = await CardSelectCmd.FromHand(
            choiceContext,
            Owner,
            prefs,
            card => card.Type == CardType.Attack && card != this,
            this);

        foreach (var card in selected)
        {
            var clone = card.CreateCloneForPlayer(Owner);
            await CardPileCmd.AddGeneratedCardToCombat(
                clone, PileType.Hand, Owner, CardPilePosition.Bottom);
        }
    }

    /// <summary>把玩家身上的可转移负面状态（全部层数）转移给目标。</summary>
    protected async Task TransferDebuffsAsync(
        PlayerChoiceContext choiceContext,
        Creature target,
        int count)
    {
        var transferable = Owner.Creature.Powers
            .Where(power => power switch
            {
                VulnerablePower => true,
                WeakPower => true,
                PoisonPower => true,
                StrengthPower strength => strength.Amount < 0,
                DexterityPower dexterity => dexterity.Amount < 0,
                _ => false
            })
            .Take(count)
            .ToList();

        foreach (var power in transferable)
        {
            var amount = power.Amount;
            await PowerCmd.Remove(power);

            switch (power)
            {
                case VulnerablePower:
                    await PowerCmd.Apply<VulnerablePower>(
                        choiceContext, target, amount, Owner.Creature, this, false);
                    break;
                case WeakPower:
                    await PowerCmd.Apply<WeakPower>(
                        choiceContext, target, amount, Owner.Creature, this, false);
                    break;
                case PoisonPower:
                    await PowerCmd.Apply<PoisonPower>(
                        choiceContext, target, amount, Owner.Creature, this, false);
                    break;
                case StrengthPower:
                    await PowerCmd.Apply<StrengthPower>(
                        choiceContext, target, amount, Owner.Creature, this, false);
                    break;
                case DexterityPower:
                    await PowerCmd.Apply<DexterityPower>(
                        choiceContext, target, amount, Owner.Creature, this, false);
                    break;
            }
        }
    }

    protected void AddSummon(CardPlay cardPlay, string id, int damage, int turns, bool hitsAll) =>
        StateOf(cardPlay).AddSummon(new SummonState(id, damage, turns, hitsAll));

    public override List<(string, string)> Localization
    {
        get
        {
            var id = $"{ModEntry.ModId.ToUpperInvariant()}-{ToUpperSnake(GetType().Name)}";
            return new List<(string, string)>
            {
                ($"{id}.title", CardTitle),
                ($"{id}.description", CardDescription)
            };
        }
    }

    /// <summary>从卡牌实例取黑暗变化量；非本 mod 的卡返回 0。</summary>
    public static int DarknessDeltaOf(CardModel card) =>
        card is YamiCardModel yami ? yami.DarknessDelta : 0;

    /// <summary>
    /// 凶器化拦截（角色设计 §1.3）。
    ///
    /// 为什么不在 OnPlay 上打 Harmony 补丁：
    /// OnPlay 是 virtual，补丁基类方法拦不住子类重写；
    /// 且 CardCmd.AutoPlay 也不一定走 OnPlayWrapper（2026-12-11 实测两者都拦不到）。
    /// 因此在每个技能 / 能力的 OnPlay 开头显式调用本方法。
    /// </summary>
    /// <returns>true 表示已被凶器化替换，调用方应立即 return。</returns>
    protected async Task<bool> TryWeaponizeAsync(
        MegaCrit.Sts2.Core.GameActions.Multiplayer.PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        var owner = cardPlay.Player;
        var isDarkfall = owner is not null && Integration.Combat.YamiCombatStore.For(owner).IsDarkfall;
        MegaCrit.Sts2.Core.Logging.Log.Info(
            $"[{ModEntry.ModId}] weaponize check {Id}: type={Type} player={(owner is null ? "null" : owner.Character?.GetType().Name)} darkfall={isDarkfall}",
            1);

        if (Type == CardType.Attack || this is Cards.RestraintCard)
        {
            return false;
        }

        if (owner?.Character is not Content.Characters.YamiCharacter)
        {
            return false;
        }

        if (!isDarkfall)
        {
            return false;
        }

        await Integration.Combat.YamiCombatBridge.WeaponizeAsync(choiceContext, owner, this);
        WeaponizedThisPlay = true;

        // 去向由 WeaponizeResultPilePatch 在出牌前改写为消耗堆。
        // 不要在这里 CardCmd.Exhaust，也不要依赖 ExhaustOnNextPlay：
        // 前者会和出牌后移动冲突，后者要到下一张牌才生效。
        return true;
    }

    /// <summary>SlashCard → SLASH_CARD。</summary>
    private static string ToUpperSnake(string name)
    {
        var sb = new StringBuilder(name.Length + 8);
        for (var i = 0; i < name.Length; i++)
        {
            var c = name[i];
            if (char.IsUpper(c) && i > 0 && !char.IsUpper(name[i - 1]))
            {
                sb.Append('_');
            }

            sb.Append(char.ToUpperInvariant(c));
        }

        return sb.ToString();
    }
}
