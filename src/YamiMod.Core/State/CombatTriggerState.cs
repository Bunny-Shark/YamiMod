namespace YamiMod.Core.State;

/// <summary>
/// 整场战斗只触发一次的标记。跨回合保留，战斗结束清除。
/// </summary>
public sealed class CombatTriggerState
{
    /// <summary>第二人格：本场第一次进入暗堕时抽 3。</summary>
    public bool FirstDarkfallDrawUsed { get; internal set; }

    /// <summary>黑猫挂饰：本场第一次受击时获得飞行。</summary>
    public bool FirstHitFlightUsed { get; internal set; }

    /// <summary>纳米修复：本场剩余触发次数。</summary>
    public int NanoRepairRemaining { get; internal set; } = 3;

    /// <summary>黄金之闇 / 金色之闇：本场第一次退出暗堕免虚脱是否已用掉。</summary>
    public bool FirstExitNoExhaustionUsed { get; internal set; }
}
