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
                ["YAMIMOD-WATER_BLADE_TOKEN_CARD.description"] = "造成 {Damage:diff()} 点伤害。消耗。",
                ["YAMIMOD-ARMAMENT_CARD.title"] = "武装化",
                ["YAMIMOD-ARMAMENT_CARD.description"] = "攻击牌获得 {WeaponBonus:diff()} 点武装加成；暗堕中改为 {WeaponBonusDarkfall:diff()} 点。",
                ["YAMIMOD-AWAKENING_CARD.title"] = "觉醒",
                ["YAMIMOD-AWAKENING_CARD.description"] = "需黑暗 ≥6：对所有敌人造成 {Damage:diff()} 点伤害，黑暗值设为 10。",
                ["YAMIMOD-BACKLASH_CARD.title"] = "反噬",
                ["YAMIMOD-BACKLASH_CARD.description"] = "消耗 1 层[gold]飞行[/gold]，造成 {Damage:diff()} 点伤害。若无飞行，改为 6 点。暗堕：伤害提高 4 点。",
                ["YAMIMOD-BONE_BREAK_CARD.title"] = "断骨",
                ["YAMIMOD-BONE_BREAK_CARD.description"] = "造成 {Damage:diff()} 点伤害，施加 1 层[gold]易伤[/gold]。暗堕：伤害提高 4 点，施加 2 层。",
                ["YAMIMOD-CHARGE_CARD.title"] = "蓄力",
                ["YAMIMOD-CHARGE_CARD.description"] = "黑暗 +{Darkness:diff()}。本回合下一张攻击牌获得 5 点武装加成。",
                ["YAMIMOD-CLAY_DOLL_CARD.title"] = "土偶",
                ["YAMIMOD-CLAY_DOLL_CARD.description"] = "召唤土偶：回合结束时对生命最低的敌人造成 {Damage:diff()} 点伤害，持续 3 回合。",
                ["YAMIMOD-CONTROL_CARD.title"] = "操控",
                ["YAMIMOD-CONTROL_CARD.description"] = "消耗最多 {MaxBlock:diff()} 点[gold]格挡[/gold]，每点造成 3 点伤害。",
                ["YAMIMOD-DARKFALL_END_CARD.title"] = "暗堕·终",
                ["YAMIMOD-DARKFALL_END_CARD.description"] = "仅暗堕中可打：造成黑暗值 ×{Multiplier:diff()} 的伤害，退出暗堕并获得虚脱。",
                ["YAMIMOD-DEVOUR_CARD.title"] = "吞噬",
                ["YAMIMOD-DEVOUR_CARD.description"] = "消耗 1 张手牌。黑暗 +{Darkness:diff()}。抽 2 张牌。",
                ["YAMIMOD-DIMENSIONAL_SLASH_CARD.title"] = "次元斩",
                ["YAMIMOD-DIMENSIONAL_SLASH_CARD.description"] = "造成 {Damage:diff()} 点伤害，无视[gold]格挡[/gold]。暗堕：伤害提高 4 点。",
                ["YAMIMOD-DUAL_PERSONA_CARD.title"] = "双重人格",
                ["YAMIMOD-DUAL_PERSONA_CARD.description"] = "暗堕结束时抽 {Cards:diff()} 张牌；仅本场第一次退出时回复 5 点生命。",
                ["YAMIMOD-ENVIRONMENT_CARD.title"] = "环境利用",
                ["YAMIMOD-ENVIRONMENT_CARD.description"] = "获得等同于黑暗值的[gold]格挡[/gold]（强化 +2）。",
                ["YAMIMOD-EXECUTE_CARD.title"] = "处刑",
                ["YAMIMOD-EXECUTE_CARD.description"] = "造成 8 点伤害。目标生命低于 30%（强化 40%）时改为 16（强化 20）。暗堕：阈值 50%。",
                ["YAMIMOD-EXECUTE_EXTREME_CARD.title"] = "处决·极",
                ["YAMIMOD-EXECUTE_EXTREME_CARD.description"] = "造成 {Damage:diff()} 点伤害。若击杀目标，返还 1 点能量。暗堕：伤害提高 4 点。",
                ["YAMIMOD-FEATHER_FALL_CARD.title"] = "羽落",
                ["YAMIMOD-FEATHER_FALL_CARD.description"] = "获得 {Block:diff()} 点[gold]格挡[/gold]，1 层[gold]飞行[/gold]。",
                ["YAMIMOD-FOLD_JUMP_CARD.title"] = "折跃",
                ["YAMIMOD-FOLD_JUMP_CARD.description"] = "获得 2 层[gold]飞行[/gold]，抽 {Cards:diff()} 张牌。",
                ["YAMIMOD-FULL_WEAPON_CARD.title"] = "全身凶器",
                ["YAMIMOD-FULL_WEAPON_CARD.description"] = "每回合第一张攻击牌获得 {WeaponBonus:diff()} 点武装加成；暗堕中改为 {WeaponBonusDarkfall:diff()} 点。",
                ["YAMIMOD-GAZE_CARD.title"] = "凝视",
                ["YAMIMOD-GAZE_CARD.description"] = "施加 1 层[gold]虚弱[/gold]。人形：若黑暗 ≤3，抽 {HumanDraw:diff()} 张牌。",
                ["YAMIMOD-GIANT_CARD.title"] = "巨人",
                ["YAMIMOD-GIANT_CARD.description"] = "召唤巨人：回合结束时对所有敌人造成 {Damage:diff()} 点伤害，持续 2 回合。",
                ["YAMIMOD-GIANT_KING_CARD.title"] = "巨人王",
                ["YAMIMOD-GIANT_KING_CARD.description"] = "召唤巨人王：回合结束对全体造成 {Damage:diff()} 点伤害；召唤时本回合每打出 1 张「水刃」+2（最多 +6），持续 2 回合。",
                ["YAMIMOD-HAIR_BLADE_DANCE_CARD.title"] = "髪刃乱舞",
                ["YAMIMOD-HAIR_BLADE_DANCE_CARD.description"] = "对随机敌人造成 {Damage:diff()} 点伤害，次数等于黑暗值。不受力量加成。暗堕：伤害提高 1 点。",
                ["YAMIMOD-HAMMER_CARD.title"] = "发槌",
                ["YAMIMOD-HAMMER_CARD.description"] = "造成 {Damage:diff()} 点伤害。若目标有[gold]格挡[/gold]，伤害翻倍。暗堕：伤害提高 4 点。",
                ["YAMIMOD-HOMEWARD_CARD.title"] = "归航",
                ["YAMIMOD-HOMEWARD_CARD.description"] = "从弃牌堆检索 1 张牌，加入手牌。消耗。",
                ["YAMIMOD-HUNT_CARD.title"] = "猎杀",
                ["YAMIMOD-HUNT_CARD.description"] = "造成 {Damage:diff()} 点伤害。若目标生命低于 50%，抽 1 张牌。暗堕：伤害提高 4 点。",
                ["YAMIMOD-IRON_FIST_CARD.title"] = "铁拳",
                ["YAMIMOD-IRON_FIST_CARD.description"] = "造成 {Damage:diff()} 点伤害。本回合每打出过 1 张攻击牌，伤害 +1（上限 +3；暗堕 +5）。",
                ["YAMIMOD-LEVERAGE_CARD.title"] = "借力",
                ["YAMIMOD-LEVERAGE_CARD.description"] = "造成 {Damage:diff()} 点伤害。获得格挡 = 本回合已打出攻击牌数 ×{BlockPerAttack:diff()}。",
                ["YAMIMOD-OMEN_CARD.title"] = "觉醒预兆",
                ["YAMIMOD-OMEN_CARD.description"] = "每回合第一次黑暗 ≥8 时，抽 {Cards:diff()} 张牌。",
                ["YAMIMOD-PARRY_CARD.title"] = "见切",
                ["YAMIMOD-PARRY_CARD.description"] = "获得 {Block:diff()} 点[gold]格挡[/gold]。黑暗 -1。",
                ["YAMIMOD-PLANETARY_DEFENSE_CARD.title"] = "星球级防御",
                ["YAMIMOD-PLANETARY_DEFENSE_CARD.description"] = "获得 {Block:diff()} 点[gold]格挡[/gold]，1 层[gold]飞行[/gold]。",
                ["YAMIMOD-POWER_SURGE_CARD.title"] = "战力质变",
                ["YAMIMOD-POWER_SURGE_CARD.description"] = "造成等同于黑暗值 ×{Multiplier:diff()} 的伤害，黑暗清零。",
                ["YAMIMOD-READ_CARD.title"] = "读书",
                ["YAMIMOD-READ_CARD.description"] = "抽 {Cards:diff()} 张牌。黑暗 -1。",
                ["YAMIMOD-RIFT_CARD.title"] = "裂隙",
                ["YAMIMOD-RIFT_CARD.description"] = "造成 {Damage:diff()} 点伤害，无视[gold]格挡[/gold]。若目标有格挡，抽 1 张牌。暗堕：伤害提高 3 点。",
                ["YAMIMOD-SHRAPNEL_CARD.title"] = "碎石弹",
                ["YAMIMOD-SHRAPNEL_CARD.description"] = "造成 {Damage:diff()} 点伤害。目标每有 1 层[gold]易伤[/gold]，伤害 +2。暗堕：伤害提高 3 点。",
                ["YAMIMOD-SINK_CARD.title"] = "沉沦",
                ["YAMIMOD-SINK_CARD.description"] = "回合结束时黑暗 +1。强化：若黑暗 ≥8，抽 1 张牌。",
                ["YAMIMOD-SLIDE_CARD.title"] = "滑铲",
                ["YAMIMOD-SLIDE_CARD.description"] = "获得 {Block:diff()} 点[gold]格挡[/gold]。若黑暗 ≤3，再 +3。",
                ["YAMIMOD-SPACE_ANCHOR_CARD.title"] = "空间锚",
                ["YAMIMOD-SPACE_ANCHOR_CARD.description"] = "获得 {Block:diff()} 点[gold]格挡[/gold]，转移 1 种可转移的负面状态给目标。",
                ["YAMIMOD-SPACE_DOMINION_CARD.title"] = "空间主宰",
                ["YAMIMOD-SPACE_DOMINION_CARD.description"] = "每回合第一次攻击命中所有敌人。强化：打出时抽 1 张牌。",
                ["YAMIMOD-SPACE_FOLD_CARD.title"] = "空间折叠",
                ["YAMIMOD-SPACE_FOLD_CARD.description"] = "本回合你的攻击命中所有敌人。强化：抽 1 张牌。",
                ["YAMIMOD-SPACE_JUMP_CARD.title"] = "空间跳跃",
                ["YAMIMOD-SPACE_JUMP_CARD.description"] = "抽 {Cards:diff()} 张牌，弃 1 张牌。",
                ["YAMIMOD-STARFALL_CARD.title"] = "断星",
                ["YAMIMOD-STARFALL_CARD.description"] = "造成 {Damage:diff()} 点伤害。目标生命低于 50% 时改为 38（强化 44）。暗堕：伤害提高 10 点，处决 44（强化 48）。",
                ["YAMIMOD-SUPPRESS_CARD.title"] = "抑制",
                ["YAMIMOD-SUPPRESS_CARD.description"] = "黑暗 -{Darkness:diff()}，获得 {Block:diff()} 点[gold]格挡[/gold]。若黑暗 ≤3，抽 1 张牌。",
                ["YAMIMOD-TAIYAKI_CARD.title"] = "鲷鱼烧",
                ["YAMIMOD-TAIYAKI_CARD.description"] = "回复 {Heal:diff()} 点生命。黑暗 -{Darkness:diff()}。消耗。",
                ["YAMIMOD-THOUSAND_BLADES_CARD.title"] = "千刃",
                ["YAMIMOD-THOUSAND_BLADES_CARD.description"] = "对随机敌人造成 {Damage:diff()} 点伤害，次数等于黑暗值。不受力量加成。暗堕：伤害提高 1 点。",
                ["YAMIMOD-THROW_CARD.title"] = "投掷",
                ["YAMIMOD-THROW_CARD.description"] = "造成 {Damage:diff()} 点伤害。弃 1 张牌，抽 1 张牌。暗堕：伤害 +3。",
                ["YAMIMOD-TRANSFORM_CHOICE_CARD.title"] = "变形",
                ["YAMIMOD-TRANSFORM_CHOICE_CARD.description"] = "选择：获得 {Strength:diff()} 点[gold]力量[/gold]，或 {Block:diff()} 点[gold]格挡[/gold]。",
                ["YAMIMOD-TRANSMUTE_CARD.title"] = "物质转化",
                ["YAMIMOD-TRANSMUTE_CARD.description"] = "消耗 1 张手牌，将 {Tokens:diff()} 张「水刃」加入手牌。",
                ["YAMIMOD-TWIN_BLADE_CARD.title"] = "双刃",
                ["YAMIMOD-TWIN_BLADE_CARD.description"] = "造成 {Damage:diff()} 点伤害 2 次。黑暗 +1。暗堕：伤害 +1。",
                ["YAMIMOD-TWIN_WINGS_CARD.title"] = "双翼",
                ["YAMIMOD-TWIN_WINGS_CARD.description"] = "造成 {Damage:diff()} 点伤害 2 次。若你有[gold]飞行[/gold]，改为 3 次。暗堕：伤害提高 1 点。",
                ["YAMIMOD-VOID_STEP_CARD.title"] = "虚空步",
                ["YAMIMOD-VOID_STEP_CARD.description"] = "获得 2 层[gold]飞行[/gold]，抽 {Cards:diff()} 张牌。消耗（强化后移除）。",
                ["YAMIMOD-WEAVE_CARD.title"] = "编织",
                ["YAMIMOD-WEAVE_CARD.description"] = "抽 {Cards:diff()} 张牌，获得 {Block:diff()} 点[gold]格挡[/gold]。人形：若黑暗 ≤3，再抽 1 张。",
                ["YAMIMOD-WING_SLASH_CARD.title"] = "翼斩",
                ["YAMIMOD-WING_SLASH_CARD.description"] = "造成 {Damage:diff()} 点伤害。若你有[gold]飞行[/gold]，伤害 +4。暗堕：伤害提高 4 点。",
                ["YAMIMOD-WORMHOLE_CARD.title"] = "虫洞",
                ["YAMIMOD-WORMHOLE_CARD.description"] = "将至多 2 种可转移的负面状态（全部层数）转移给目标敌人。强化：再抽 1 张牌。",
                ["YAMIMOD-WORMHOLE_MASTER_CARD.title"] = "虫洞大师",
                ["YAMIMOD-WORMHOLE_MASTER_CARD.description"] = "前 {Charges:diff()} 次受击时，将伤害转移给另一名敌人；若无其他敌人，受到的伤害 -30%。",
                ["YAMIMOD-FRESH_TAIYAKI_CARD.title"] = "刚出炉的鲷鱼烧",
                ["YAMIMOD-FRESH_TAIYAKI_CARD.description"] = "回复 {Heal:diff()} 点生命。黑暗 -{Darkness:diff()}。消耗。",
                ["YAMIMOD-ABYSS_CONTRACT_CARD.title"] = "深渊契约",
                ["YAMIMOD-ABYSS_CONTRACT_CARD.description"] = "暗堕中攻击牌获得 {WeaponBonus:diff()} 点武装加成。进入暗堕时失去 1 点能量。",
                ["YAMIMOD-SELF_DISCIPLINE_CARD.title"] = "自制心",
                ["YAMIMOD-SELF_DISCIPLINE_CARD.description"] = "每回合第一次因卡牌效果使黑暗下降时，抽 1 张牌。强化：触发时额外黑暗 -1。",
                ["YAMIMOD-WORMHOLE_GENERATOR_CARD.title"] = "虫洞发生器",
                ["YAMIMOD-WORMHOLE_GENERATOR_CARD.description"] = "本回合你的攻击无视[gold]格挡[/gold]。",
                ["YAMIMOD-CURVATURE_WRECK_CARD.title"] = "曲率残骸",
                ["YAMIMOD-CURVATURE_WRECK_CARD.description"] = "抽 {Cards:diff()} 张牌，弃 2 张牌。",
                ["YAMIMOD-STAR_CHART_CARD.title"] = "星图",
                ["YAMIMOD-STAR_CHART_CARD.description"] = "从抽牌堆检索 1 张牌，加入手牌。",
                ["YAMIMOD-FRIEND_LUNCH_CARD.title"] = "朋友的便当",
                ["YAMIMOD-FRIEND_LUNCH_CARD.description"] = "回复 {Heal:diff()} 点生命。黑暗 -{Darkness:diff()}。消耗。",
                ["YAMIMOD-FESTIVAL_PHOTO_CARD.title"] = "学园祭照片",
                ["YAMIMOD-FESTIVAL_PHOTO_CARD.description"] = "抽 {Cards:diff()} 张牌。人形：若黑暗 ≤3，再抽 1 张。",
                ["YAMIMOD-NANO_PROLIFERATION_CARD.title"] = "纳米增殖",
                ["YAMIMOD-NANO_PROLIFERATION_CARD.description"] = "回合结束时黑暗 +1。强化：回合开始时再获得 1 点黑暗。",
                ["YAMIMOD-SELF_COPY_CARD.title"] = "自我复制",
                ["YAMIMOD-SELF_COPY_CARD.description"] = "复制手牌中 {Cards:diff()} 张攻击牌，加入手牌。",
                ["YAMIMOD-BERSERK_MARK_CARD.title"] = "暴走印记",
                ["YAMIMOD-BERSERK_MARK_CARD.description"] = "不可打出。回合结束时若仍在手牌中，黑暗 +1。",
                ["YAMIMOD-VOID_CARD.title"] = "虚空",
                ["YAMIMOD-VOID_CARD.description"] = "不可打出。回合开始时若仍在手牌中，本回合抽牌 -1。",
                ["YAMIMOD-CHOICE_STRENGTH_CARD.title"] = "力量",
                ["YAMIMOD-CHOICE_STRENGTH_CARD.description"] = "获得 2 点力量（强化 3）。",
                ["YAMIMOD-CHOICE_BLOCK_CARD.title"] = "格挡",
                ["YAMIMOD-CHOICE_BLOCK_CARD.description"] = "获得 8 点格挡（强化 10）。",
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
                ["YAMIMOD-NANO_GAUNTLET_RELIC.description"] = "每回合第一张攻击牌获得 2 点武装加成。",
                ["YAMIMOD-NANO_REPAIR_RELIC.title"] = "纳米修复",
                ["YAMIMOD-NANO_REPAIR_RELIC.description"] = "每场战斗前 3 次因卡牌效果使黑暗下降时，回复 2 点生命。",
                ["YAMIMOD-SPACESHIP_KEY_RELIC.title"] = "宇宙船钥匙",
                ["YAMIMOD-SPACESHIP_KEY_RELIC.description"] = "每回合第一次打出技能牌时，抽 1 张牌。",
                ["YAMIMOD-WEAPONIZATION_AMPLIFIER_RELIC.title"] = "凶器化增幅器",
                ["YAMIMOD-WEAPONIZATION_AMPLIFIER_RELIC.description"] = "凶器化伤害 +3。",
                ["YAMIMOD-SECOND_PERSONA_RELIC.title"] = "第二人格",
                ["YAMIMOD-SECOND_PERSONA_RELIC.description"] = "每场战斗第一次进入暗堕时，抽 3 张牌。",
                ["YAMIMOD-GOLDEN_DARKNESS_RELIC.title"] = "金色之闇",
                ["YAMIMOD-GOLDEN_DARKNESS_RELIC.description"] = "暗堕中攻击牌 +2 武装加成；每场第一次退出暗堕不获得虚脱。",
                ["YAMIMOD-LIMITER_RELEASE_RELIC.title"] = "限制器解除",
                ["YAMIMOD-LIMITER_RELEASE_RELIC.description"] = "战斗开始时获得 2 点黑暗；进入暗堕时对所有敌人造成 8 点伤害。",
                ["YAMIMOD-PLANETARY_ARMOR_RELIC.title"] = "星球级装甲",
                ["YAMIMOD-PLANETARY_ARMOR_RELIC.description"] = "暗堕中每回合结束时获得 6 点格挡。",
                ["YAMIMOD-LUNATIQUE_RELIC.title"] = "露娜提克号",
                ["YAMIMOD-LUNATIQUE_RELIC.description"] = "回合开始时若黑暗 ≥8，获得 1 点能量。",
                ["YAMIMOD-DARKNESS_CORE_RELIC.title"] = "Darkness 核心",
                ["YAMIMOD-DARKNESS_CORE_RELIC.description"] = "暗堕中每回合结束时，自动攻击生命最低的敌人，造成 10 点伤害。"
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
