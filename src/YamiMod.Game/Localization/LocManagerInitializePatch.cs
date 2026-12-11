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
                ["YAMIMOD-SLASH_CARD.description"] = "造成 {Damage:diff()} 点伤害。黑暗 +1。暗堕：{DarkfallDamage:diff()} 点伤害。",
                ["YAMIMOD-DEFEND_CARD.title"] = "防御",
                ["YAMIMOD-DEFEND_CARD.description"] = "获得 {Block:diff()} 点[gold]格挡[/gold]。",
                ["YAMIMOD-TRANSFORM_CARD.title"] = "变身",
                ["YAMIMOD-TRANSFORM_CARD.description"] = "黑暗 +{Darkness:diff()}。抽 {Cards:diff()} 张牌。",
                ["YAMIMOD-RESTRAINT_CARD.title"] = "自制",
                ["YAMIMOD-RESTRAINT_CARD.description"] = "黑暗 -2，获得 {Block:diff()} 点[gold]格挡[/gold]。暗堕中只降低黑暗。",
                ["YAMIMOD-DASH_CARD.title"] = "突进",
                ["YAMIMOD-DASH_CARD.description"] = "造成 {Damage:diff()} 点伤害。黑暗 +2。暗堕：{DarkfallDamage:diff()} 点伤害。",
                ["YAMIMOD-DEEP_BREATH_CARD.title"] = "深呼吸",
                ["YAMIMOD-DEEP_BREATH_CARD.description"] = "获得 {Block:diff()} 点[gold]格挡[/gold]。黑暗 -3。",
                ["YAMIMOD-CLAW_CARD.title"] = "爪刃",
                ["YAMIMOD-CLAW_CARD.description"] = "造成 {Damage:diff()} 点伤害 2 次，施加 1 层[gold]易伤[/gold]。暗堕：改为 3 次。",
                ["YAMIMOD-KNEE_STRIKE_CARD.title"] = "膝击",
                ["YAMIMOD-KNEE_STRIKE_CARD.description"] = "造成 {Damage:diff()} 点伤害。黑暗 +1。暗堕：伤害提高 2 点。",
                ["YAMIMOD-CRUSH_STONE_CARD.title"] = "碎石",
                ["YAMIMOD-CRUSH_STONE_CARD.description"] = "造成 {Damage:diff()} 点伤害。若目标有格挡，伤害 +4。暗堕：伤害提高 3 点。",
                ["YAMIMOD-PUNCH_CARD.title"] = "挥拳",
                ["YAMIMOD-PUNCH_CARD.description"] = "造成 {Damage:diff()} 点伤害。暗堕：伤害提高 2 点。",
                ["YAMIMOD-BARRAGE_CARD.title"] = "连斩",
                ["YAMIMOD-BARRAGE_CARD.description"] = "造成 {Damage:diff()} 点伤害 2 次。若本回合已打出至少 2 张攻击牌，改为 3 次。暗堕：改为 4 次。",
                ["YAMIMOD-EARTH_SPEAR_CARD.title"] = "土枪",
                ["YAMIMOD-EARTH_SPEAR_CARD.description"] = "造成 {Damage:diff()} 点伤害。若本回合打出过「水刃」，伤害 +4。暗堕：伤害提高 4 点。",
                ["YAMIMOD-GLIDE_CARD.title"] = "滑翔",
                ["YAMIMOD-GLIDE_CARD.description"] = "获得 {Flight:diff()} 层[gold]飞行[/gold]，抽 1 张牌。人形：若黑暗 ≤3，再抽 1 张。",
                ["YAMIMOD-WATER_BLADE_CARD.title"] = "水刃",
                ["YAMIMOD-WATER_BLADE_CARD.description"] = "生成 {Tokens:diff()} 张「水刃」。消耗。",
                ["YAMIMOD-LIBERATE_CARD.title"] = "解放",
                ["YAMIMOD-LIBERATE_CARD.description"] = "黑暗 +{Darkness:diff()}。",
                ["YAMIMOD-SIDESTEP_CARD.title"] = "闪身",
                ["YAMIMOD-SIDESTEP_CARD.description"] = "获得 {Block:diff()} 点[gold]格挡[/gold]。黑暗 -1。抽 1 张牌。",
                ["YAMIMOD-HOLD_BREATH_CARD.title"] = "屏息",
                ["YAMIMOD-HOLD_BREATH_CARD.description"] = "黑暗 -{Darkness:diff()}。抽 1 张牌。",
                ["YAMIMOD-WATER_SCREEN_CARD.title"] = "水幕",
                ["YAMIMOD-WATER_SCREEN_CARD.description"] = "获得 {Block:diff()} 点[gold]格挡[/gold]，生成 1 张「水刃」。",
                ["YAMIMOD-CREATOR_CARD.title"] = "造物主",
                ["YAMIMOD-CREATOR_CARD.description"] = "回合结束时，若本回合打出过「水刃」，对所有敌人造成 {Damage:diff()} 点伤害。",
                ["YAMIMOD-GOLDEN_DARKNESS_CARD.title"] = "黄金之闇",
                ["YAMIMOD-GOLDEN_DARKNESS_CARD.description"] = "暗堕中，攻击牌获得 {WeaponBonus:diff()} 点武装加成。本场第一次退出暗堕不获得[gold]虚脱[/gold]。",
                ["YAMIMOD-ABYSS_CORE_CARD.title"] = "深渊之核",
                ["YAMIMOD-ABYSS_CORE_CARD.description"] = "暗堕中，每回合结束黑暗 -2（而非 -3）。",
                ["YAMIMOD-SELF_CARD.title"] = "自我",
                ["YAMIMOD-SELF_CARD.description"] = "每回合第一次因卡牌效果使黑暗下降时，抽 1 张牌。",
                ["YAMIMOD-WATER_BLADE_TOKEN_CARD.title"] = "水刃",
                ["YAMIMOD-WATER_BLADE_TOKEN_CARD.description"] = "造成 {Damage:diff()} 点伤害。消耗。"
            });

            Merge("relics", new Dictionary<string, string>(StringComparer.Ordinal)
            {
                ["YAMIMOD-LIMITER_EARRINGS.title"] = "限制器耳饰",
                ["YAMIMOD-LIMITER_EARRINGS.description"] = "战斗开始时，获得 2 点黑暗。",
                ["YAMIMOD-LIMITER_EARRINGS.flavor"] = "收束力量的小小枷锁。",
                ["YAMIMOD-TAIYAKI_RELIC.title"] = "鲷鱼烧",
                ["YAMIMOD-TAIYAKI_RELIC.description"] = "战斗开始时，回复 4 点生命。",
                ["YAMIMOD-BOOKMARK_RELIC.title"] = "书签",
                ["YAMIMOD-BOOKMARK_RELIC.description"] = "战斗开始时，抽 1 张牌。",
                ["YAMIMOD-BLACK_CAT_CHARM_RELIC.title"] = "黑猫挂饰",
                ["YAMIMOD-BLACK_CAT_CHARM_RELIC.description"] = "每场战斗第一次受击时，获得 1 层飞行。",
                ["YAMIMOD-NANO_GAUNTLET_RELIC.title"] = "纳米拳套",
                ["YAMIMOD-NANO_GAUNTLET_RELIC.description"] = "每回合第一张攻击牌获得 2 点武装加成。"
            });

            Merge("powers", new Dictionary<string, string>(StringComparer.Ordinal)
            {
                ["YAMIMOD-DARKNESS_POWER.title"] = "黑暗",
                ["YAMIMOD-DARKNESS_POWER.description"] = "当前黑暗值。达到 10 时进入暗堕。",
                ["YAMIMOD-DARKFALL_POWER.title"] = "暗堕",
                ["YAMIMOD-DARKFALL_POWER.description"] = "攻击强化，技能凶器化。每回合结束黑暗 -3，降至 0 时退出。",
                ["YAMIMOD-FLIGHT_POWER.title"] = "飞行",
                ["YAMIMOD-FLIGHT_POWER.description"] = "敌方攻击未能被格挡完全吸收时，消耗 1 层，将伤害减半。",
                ["YAMIMOD-SELF_POWER.title"] = "自我",
                ["YAMIMOD-SELF_POWER.description"] = "每回合第一次因卡牌效果使黑暗下降时，抽 1 张牌。",
                ["YAMIMOD-ABYSS_CORE_POWER.title"] = "深渊之核",
                ["YAMIMOD-ABYSS_CORE_POWER.description"] = "暗堕中每回合结束黑暗 -2。",
                ["YAMIMOD-GOLDEN_DARKNESS_POWER.title"] = "黄金之闇",
                ["YAMIMOD-GOLDEN_DARKNESS_POWER.description"] = "暗堕中攻击牌获得武装加成。本场第一次退出暗堕不获得虚脱。",
                ["YAMIMOD-CREATOR_POWER.title"] = "造物主",
                ["YAMIMOD-CREATOR_POWER.description"] = "回合结束若本回合打出过「水刃」，对所有敌人造成伤害。"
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
