using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Logging;

namespace YamiMod.Game.Localization;

/// <summary>
/// 本地化注入。
///
/// 为什么必须用补丁：LocManager.Initialize() 在 mod 初始化之后才运行
/// （见 sts2.xml 对 Initialize 的说明），在 ModInitializer 里写表会被覆盖。
///
/// 键格式来自 BaseLib 的 ModelId 约定：
///   {MOD_ID}-{类名的大写形式}，例如 YAMIMOD-SLASH_CARD。
/// 注意是 mod id 而不是 namespace，且用连字符。
/// 之前写成 SLASH_CARD 导致所有文本显示不出来（日志会提示 key not found）。
/// </summary>
[HarmonyLib.HarmonyPatch(typeof(LocManager), nameof(LocManager.Initialize))]
public static class LocManagerInitializePatch
{
    [HarmonyLib.HarmonyPostfix]
    public static void Postfix() => Inject();

    public static void Inject()
    {
        try
        {
            Merge("characters", new Dictionary<string, string>(StringComparer.Ordinal)
            {
                ["YAMI_CHARACTER.title"] = "小暗（伊芙）",
                ["YAMI_CHARACTER.titleObject"] = "小暗",
                ["YAMI_CHARACTER.description"] =
                    "金色之闇的化身。以「黑暗值」为刃——人形时用飞行与虫洞控场，" +
                    "攒满十点后化为暗堕，用凶器与暗袭撕开战场。变强要付出防御的代价，而何时退出，是她的选择。",
                ["YAMI_CHARACTER.pronounSubject"] = "她",
                ["YAMI_CHARACTER.pronounObject"] = "她",
                ["YAMI_CHARACTER.pronounPossessive"] = "她的",
                ["YAMI_CHARACTER.possessiveAdjective"] = "她的"
            });

            Merge("cards", new Dictionary<string, string>(StringComparer.Ordinal)
            {
                ["YAMIMOD-SLASH_CARD.title"] = "斩击",
                ["YAMIMOD-SLASH_CARD.description"] = "造成 {Damage:diff()} 点伤害。",
                ["YAMIMOD-DEFEND_CARD.title"] = "防御",
                ["YAMIMOD-DEFEND_CARD.description"] = "获得 {Block:diff()} 点[gold]格挡[/gold]。",
                ["YAMIMOD-DASH_CARD.title"] = "突进",
                ["YAMIMOD-DASH_CARD.description"] = "造成 {Damage:diff()} 点伤害。黑暗 +2。",
                ["YAMIMOD-DEEP_BREATH_CARD.title"] = "深呼吸",
                ["YAMIMOD-DEEP_BREATH_CARD.description"] = "获得 {Block:diff()} 点[gold]格挡[/gold]。黑暗 -3。",
                ["YAMIMOD-GOLDEN_DARKNESS_CARD.title"] = "黄金之闇",
                ["YAMIMOD-GOLDEN_DARKNESS_CARD.description"] = "造成 {Damage:diff()} 点伤害。",
                ["YAMIMOD-RESTRAINT_CARD.title"] = "自制",
                ["YAMIMOD-RESTRAINT_CARD.description"] = "黑暗 -2，获得 {Block:diff()} 点[gold]格挡[/gold]。暗堕中只降低黑暗。",
                ["YAMIMOD-TRANSFORM_CARD.title"] = "变身",
                ["YAMIMOD-TRANSFORM_CARD.description"] = "黑暗 +2。抽 {Cards:diff()} 张牌。"
            });

            Merge("relics", new Dictionary<string, string>(StringComparer.Ordinal)
            {
                ["YAMIMOD-LIMITER_EARRINGS.title"] = "限制器耳饰",
                ["YAMIMOD-LIMITER_EARRINGS.description"] = "战斗开始时，获得 2 点黑暗。",
                ["YAMIMOD-LIMITER_EARRINGS.flavor"] = "收束力量的小小枷锁。"
            });

            Merge("powers", new Dictionary<string, string>(StringComparer.Ordinal)
            {
                ["YAMIMOD-DARKNESS_POWER.title"] = "黑暗",
                ["YAMIMOD-DARKNESS_POWER.description"] = "当前黑暗值。达到 10 时进入暗堕。",
                ["YAMIMOD-DARKFALL_POWER.title"] = "暗堕",
                ["YAMIMOD-DARKFALL_POWER.description"] = "攻击强化，技能凶器化。每回合结束黑暗 -3，降至 0 时退出。"
            });

            Log.Info($"[{ModEntry.ModId}] localization injected after LocManager.Initialize", 1);
        }
        catch (Exception ex)
        {
            Log.Warn($"[{ModEntry.ModId}] localization injection failed: {ex.Message}", 1);
        }
    }

    private static void Merge(string tableName, Dictionary<string, string> entries)
    {
        var table = LocManager.Instance.GetTable(tableName);
        table.MergeWith(entries);
    }
}
