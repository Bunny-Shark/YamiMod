namespace YamiMod.Core.Rules;

public readonly record struct FlightOutcome(
    int Incoming,
    int AfterFlight,
    int Blocked,
    int HpLoss,
    bool Consumed);

/// <summary>
/// 飞行：先判断格挡能否完全吸收，不足时消耗 1 层并减半（角色设计 §1.6）。
/// </summary>
public static class FlightRules
{
    public static FlightOutcome Resolve(int incomingDamage, int block, int flightStacks)
    {
        if (incomingDamage < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(incomingDamage));
        }

        if (block >= incomingDamage || flightStacks <= 0)
        {
            var blocked = Math.Min(block, incomingDamage);
            return new FlightOutcome(
                incomingDamage,
                incomingDamage,
                blocked,
                incomingDamage - blocked,
                Consumed: false);
        }

        var reduced = incomingDamage / 2;
        var blockedAfter = Math.Min(block, reduced);
        return new FlightOutcome(
            incomingDamage,
            reduced,
            blockedAfter,
            reduced - blockedAfter,
            Consumed: true);
    }
}
