using YamiMod.Core.Identifiers;
using YamiMod.Core.Models;
using YamiMod.Core.Rules;
using YamiMod.Core.State;

namespace YamiMod.Core.Models;

/// <summary>
/// 鍑虹墝鐜锛欳ore 鍙弿杩拌鍋氫粈涔堬紝鍏蜂綋钀藉埌娓告垙瀵硅薄锛堟牸鎸°€佺墝鍫嗐€佹娊鐗屻€侀仐鐗╃瓑锛夌敱閫傞厤灞傚疄鐜般€?/// 娓告垙閫傞厤灞備笌妯℃嫙鐜閮藉疄鐜拌繖涓€鎺ュ彛銆?/// </summary>
public interface ICardPlayEnvironment
{
    CombatEntityId Enemy { get; }

    /// <summary>目标当前的格挡值，条件加成（bonusVsBlock 等）需要它。</summary>
    int EnemyBlock { get; }

    YamiCombatState State { get; }

    DamageDecision ApplyDamage(DamageRequest request);

    /// <summary>消耗自身的格挡，返回实际消耗量（操控等卡使用）。</summary>
    int ConsumeBlock(int amount);

    void AddBlock(int amount);

    void Heal(int amount);

    void AddEnergy(int amount);

    void AddDraw(int amount);

    void AddDiscard(int amount);

    void AddExhaust();

    void AddExhaustCards(int amount);

    void AddToken(int amount);

    void AddRetrieve(int amount);

    void AddFlight(int amount);

    void AddStrength(int amount);

    void AddTargetDebuff(string debuff, int amount);

    void AddSummon(SummonState summon);
}

/// <summary>
/// 鍑虹墝缁撴灉锛岀敤浜庢棩蹇椼€佽仈鏈烘牎楠屼笌娴嬭瘯鏂█銆?/// </summary>
public sealed record CardPlayOutcome(
    CardExecutionMode Mode,
    int DamageTotal,
    int BlockAdded,
    int DrawAdded,
    int DiscardAdded,
    bool Exhausted,
    int DarknessBefore,
    int DarknessAfter,
    bool DarkfallPendingEntry,
    IReadOnlyList<string> Trace)
{
    /// <summary>鍏ュ満鏆楄闇€瑕佺殑鏀诲嚮鐩爣锛氬綋鍓嶇敓鍛藉€兼渶浣庣殑鏁屼汉锛堜激瀹崇绾?搂8.1锛夈€?/summary>
    public CombatEntityId PendingAmbushTarget(IReadOnlyList<EnemyState> enemies) =>
        TargetSelection.SelectLowestHp(enemies);
}

/// <summary>鎴樺満涓婄殑鏁屼汉蹇収锛屽彧鐢ㄤ簬鐩爣閫夋嫨銆?/summary>
public sealed record EnemyState(CombatEntityId Id, int CurrentHp);

