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

    /// <summary>自我：已部署，黑暗因卡牌效果下降时抽牌。</summary>
    public bool SelfDeployed { get; internal set; }

    /// <summary>造物主：已部署，回合结束若本回合打出过 token 则全体伤害。</summary>
    public bool CreatorDeployed { get; internal set; }

    /// <summary>造物主的回合结束全体伤害数值（6 / 强化 8）。</summary>
    public int CreatorDamage { get; internal set; }

    /// <summary>黄金之闇：已部署时暗堕中攻击牌的额外武装加成（2 / 强化 3）。</summary>
    public int GoldenWeaponBonus { get; internal set; }

    /// <summary>书签：本场第一次基础抽牌额外 +1 是否还没用掉。</summary>
    public bool BookmarkPending { get; internal set; }
}
