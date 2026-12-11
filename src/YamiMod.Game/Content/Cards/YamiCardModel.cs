using System.Text;
using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models;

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
