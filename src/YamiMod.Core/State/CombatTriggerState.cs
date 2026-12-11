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

    /// <summary>全身凶器：已部署时的第一张攻击牌武装加成（普通 / 暗堕）。</summary>
    public int FullWeaponNormal { get; internal set; }

    public int FullWeaponDarkfall { get; internal set; }

    /// <summary>武装化：已部署时所有攻击牌的武装加成（普通 / 暗堕）。</summary>
    public int ArmamentNormal { get; internal set; }

    public int ArmamentDarkfall { get; internal set; }

    /// <summary>空间主宰：已部署时每回合第一张攻击命中所有敌人。</summary>
    public bool SpaceDominionDeployed { get; internal set; }

    /// <summary>沉沦：已部署时回合结束黑暗 +1。</summary>
    public bool SinkDeployed { get; internal set; }

    /// <summary>沉沦强化：黑暗 ≥8 时抽 1。</summary>
    public bool SinkDrawIfHigh { get; internal set; }

    /// <summary>觉醒预兆：已部署时每回合第一次黑暗 ≥8 抽牌。</summary>
    public bool OmenDeployed { get; internal set; }

    public int OmenDraw { get; internal set; }

    /// <summary>双重人格：已部署时退出暗堕抽牌，并首次退出回复。</summary>
    public bool DualPersonaDeployed { get; internal set; }

    public int DualPersonaDraw { get; internal set; }

    public int DualPersonaHeal { get; internal set; }

    public bool DualPersonaHealUsed { get; internal set; }

    /// <summary>虫洞大师：剩余转移次数与无其他敌人时的减伤百分比。</summary>
    public int WormholeMasterCharges { get; internal set; }

    public int WormholeMasterReduce { get; internal set; }

    /// <summary>深渊契约：已部署时暗堕攻击的额外武装加成（3 / 强化 4）。</summary>
    public bool AbyssContractDeployed { get; internal set; }

    public int AbyssContractBonus { get; internal set; }

    /// <summary>自制心：已部署时黑暗因卡牌效果下降抽 1；强化触发时额外 -1。</summary>
    public bool SelfDisciplineDeployed { get; internal set; }

    public bool SelfDisciplineExtraDarkness { get; internal set; }

    /// <summary>纳米增殖：回合结束黑暗 +1；强化回合开始额外 +1。</summary>
    public bool NanoProliferationDeployed { get; internal set; }

    public bool NanoProliferationStartBonus { get; internal set; }
}
