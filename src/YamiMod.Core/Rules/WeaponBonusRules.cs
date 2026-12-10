namespace YamiMod.Core.Rules;

/// <summary>
/// 武装加成：所有来源汇入同一个池，对每个敌人每张牌至多应用一次
/// （角色设计 §1.5；伤害管线 §6）。
/// </summary>
public static class WeaponBonusRules
{
    public const int LowIntervalBonus = 0;
    public const int MidIntervalBonus = 2;
    public const int HighIntervalBonus = 4;
    public const int DarkfallGenericBonus = 4;

    /// <summary>
    /// 黑暗区间 / 暗堕通用的武装加成。
    /// 有「暗堕：」词条的牌用词条替换数值，不再吃通用 +4。
    /// </summary>
    public static int IntervalBonus(int darkness, bool isDarkfall, bool cardHasDarkfallEntry)
    {
        if (isDarkfall)
        {
            return cardHasDarkfallEntry ? 0 : DarkfallGenericBonus;
        }

        return darkness switch
        {
            >= 8 => HighIntervalBonus,
            >= 4 => MidIntervalBonus,
            _ => LowIntervalBonus
        };
    }
}
