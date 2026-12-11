using System.Text;
using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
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

    /// <summary>本牌本次出牌的武装池加成（每敌人每牌一次，伤害管线 §6）。</summary>
    protected int AttackBonus(CardPlay cardPlay)
    {
        var state = StateOf(cardPlay);
        var bonus = WeaponBonusRules.IntervalBonus(state.Darkness, state.IsDarkfall, HasDarkfallEntry);
        if (state.IsDarkfall)
        {
            bonus += state.Combat.GoldenWeaponBonus;
        }

        // 纳米拳套：每回合第一张攻击牌 +2 武装加成。
        if (state.Turn.AttacksPlayed == 0 && HasRelic(cardPlay.Player, "NANO_GAUNTLET_RELIC"))
        {
            bonus += 2;
        }

        return bonus;
    }

    protected static bool HasRelic(Player player, string entry) =>
        player.Relics.Any(r => r.Id.Entry.Contains(entry, StringComparison.OrdinalIgnoreCase));

    /// <summary>按暗堕状态取基础伤害（暗堕词条替换数值）。</summary>
    protected int BaseDamage(int normal, int darkfall, CardPlay cardPlay) =>
        StateOf(cardPlay).IsDarkfall ? darkfall : normal;

    /// <summary>
    /// 结算一次攻击。武装加成只作用于第一段，符合「每个敌人每张牌至多一次」。
    /// 多段拆成多次 Attack，避免重复加算武装。
    /// </summary>
    protected async Task AttackAsync(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay,
        Creature target,
        int baseDamage,
        int hits = 1)
    {
        var bonus = AttackBonus(cardPlay);

        MegaCrit.Sts2.Core.Logging.Log.Info(
            $"[{ModEntry.ModId}] attack {Id} base={baseDamage} bonus={bonus} hits={hits} darkfall={IsDarkfall(cardPlay)}",
            1);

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

    public override List<(string, string)> Localization
    {
        get
        {
            var id = $"{ModEntry.ModId}-{ToUpperSnake(GetType().Name)}";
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
