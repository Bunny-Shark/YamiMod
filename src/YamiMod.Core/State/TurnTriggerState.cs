namespace YamiMod.Core.State;

/// <summary>
/// 每回合重置的触发标记。不要用它存跨回合数据。
/// </summary>
public sealed class TurnTriggerState
{
    public int AttacksPlayed { get; internal set; }

    public int SkillsPlayed { get; internal set; }

    public bool TokenPlayed { get; internal set; }

    /// <summary>本回合打出的 token 数量（巨人王结算用）。</summary>
    public int TokensPlayed { get; internal set; }

    /// <summary>空间折叠：本回合所有攻击命中所有敌人。</summary>
    public bool AttacksHitAll { get; internal set; }

    /// <summary>虫洞发生器：本回合所有攻击无视格挡。</summary>
    public bool AttacksIgnoreBlock { get; internal set; }

    /// <summary>蓄力：本回合下一张攻击牌的额外武装加成。</summary>
    public int NextAttackBonus { get; internal set; }

    /// <summary>本回合第一张攻击牌是否已吃过「每回合首次攻击」类加成。</summary>
    public bool FirstAttackBonusUsed { get; internal set; }

    /// <summary>本回合第一张技能牌是否已触发宇宙船钥匙。</summary>
    public bool FirstSkillDrawUsed { get; internal set; }

    /// <summary>本回合是否已触发「因卡牌效果降低黑暗」类效果（自我 / 自制心）。</summary>
    public bool DarknessDownTriggered { get; internal set; }

    /// <summary>本回合是否已触发「黑暗 ≥8」类效果（觉醒预兆）。</summary>
    public bool HighDarknessTriggered { get; internal set; }

    internal void Reset()
    {
        AttacksPlayed = 0;
        SkillsPlayed = 0;
        TokenPlayed = false;
        TokensPlayed = 0;
        AttacksHitAll = false;
        AttacksIgnoreBlock = false;
        NextAttackBonus = 0;
        FirstAttackBonusUsed = false;
        FirstSkillDrawUsed = false;
        DarknessDownTriggered = false;
        HighDarknessTriggered = false;
    }
}
