namespace YamiMod.Core.State;

/// <summary>
/// 一场战斗的权威状态。卡牌与界面不得直接写这些字段，
/// 只能通过 Rules 与 Commands（技术设计 §5.1）。
/// </summary>
public sealed class YamiCombatState
{
    private readonly List<SummonState> _summons = new();

    /// <summary>黑暗值，固定 0–10。</summary>
    public int Darkness { get; internal set; }

    /// <summary>是否处于暗堕。不能用 <c>Darkness == 10</c> 推导。</summary>
    public bool IsDarkfall { get; internal set; }

    public int EntryCount { get; internal set; }

    public int ExitCount { get; internal set; }

    /// <summary>虚脱：下一次基础抽牌 -1，结算后移除。</summary>
    public bool ExhaustionPending { get; internal set; }

    public int FlightStacks { get; internal set; }

    /// <summary>深渊之核已部署：暗堕衰减改为 -2。</summary>
    public bool AbyssCoreDeployed { get; internal set; }

    public int TurnNumber { get; internal set; }

    public TurnTriggerState Turn { get; } = new();

    public CombatTriggerState Combat { get; } = new();

    public IReadOnlyList<SummonState> Summons => _summons;

    public void AddSummon(SummonState summon) => _summons.Add(summon);

    internal void TickSummons()
    {
        for (var i = _summons.Count - 1; i >= 0; i--)
        {
            var ticked = _summons[i].Tick();
            if (ticked.Expired)
            {
                _summons.RemoveAt(i);
            }
            else
            {
                _summons[i] = ticked;
            }
        }
    }
}
