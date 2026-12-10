namespace YamiMod.Core.State;

/// <summary>
/// 每回合重置的触发标记。不要用它存跨回合数据。
/// </summary>
public sealed class TurnTriggerState
{
    public int AttacksPlayed { get; internal set; }

    public int SkillsPlayed { get; internal set; }

    public bool TokenPlayed { get; internal set; }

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
        FirstAttackBonusUsed = false;
        FirstSkillDrawUsed = false;
        DarknessDownTriggered = false;
        HighDarknessTriggered = false;
    }
}
