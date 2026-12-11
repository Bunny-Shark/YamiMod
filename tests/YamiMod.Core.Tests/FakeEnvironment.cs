using YamiMod.Core.Identifiers;
using YamiMod.Core.Models;
using YamiMod.Core.Rules;
using YamiMod.Core.State;

namespace YamiMod.Core.Tests;

/// <summary>
/// 无游戏的出牌环境：用 DamageRules 结算，记录所有调用，供效果层测试断言。
/// </summary>
internal sealed class FakeEnvironment : ICardPlayEnvironment
{
    public CombatEntityId Enemy { get; } = new(2);

    public int EnemyBlock { get; set; }

    public YamiCombatState State { get; } = new();

    public int Strength { get; set; }

    public bool AttackerWeak { get; set; }

    public int PlayerBlock { get; set; }

    public int FlightStacks { get; set; }

    public int BlockAdded { get; private set; }

    public int DrawAdded { get; private set; }

    public int DiscardAdded { get; private set; }

    public bool Exhausted { get; private set; }

    public int ExhaustCards { get; private set; }

    public int Tokens { get; private set; }

    public int Retrieves { get; private set; }

    public int FlightAdded { get; private set; }

    public int StrengthAdded { get; private set; }

    public int Healed { get; private set; }

    public int EnergyAdded { get; private set; }

    public List<string> Debuffs { get; } = new();

    public List<SummonState> Summons { get; } = new();

    public List<DamageDecision> DamageLog { get; } = new();

    public DamageDecision ApplyDamage(DamageRequest request)
    {
        var decision = DamageRules.Resolve(
            request,
            new DamageTarget(request.Targets[0], EnemyBlock, Vulnerable: false),
            Strength,
            AttackerWeak,
            FlightStacks,
            new CardPlayContext(request.PlayId));

        EnemyBlock = Math.Max(0, EnemyBlock - decision.TotalBlocked);
        DamageLog.Add(decision);
        return decision;
    }

    public int ConsumeBlock(int amount)
    {
        var consumed = Math.Min(PlayerBlock, amount);
        PlayerBlock -= consumed;
        return consumed;
    }

    public void AddBlock(int amount) => BlockAdded += amount;

    public void Heal(int amount) => Healed += amount;

    public void AddEnergy(int amount) => EnergyAdded += amount;

    public void AddDraw(int amount) => DrawAdded += amount;

    public void AddDiscard(int amount) => DiscardAdded += amount;

    public void AddExhaust() => Exhausted = true;

    public void AddExhaustCards(int amount) => ExhaustCards += amount;

    public void AddToken(int amount) => Tokens += amount;

    public void AddRetrieve(int amount) => Retrieves += amount;

    public void AddFlight(int amount) => FlightAdded += amount;

    public void AddStrength(int amount) => StrengthAdded += amount;

    public void AddTargetDebuff(string debuff, int amount) =>
        Debuffs.Add($"{debuff}:{amount}");

    public void AddSummon(SummonState summon) => Summons.Add(summon);
}
