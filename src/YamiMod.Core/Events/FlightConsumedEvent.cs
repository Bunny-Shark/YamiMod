using YamiMod.Core.Identifiers;

namespace YamiMod.Core.Events;

public sealed record FlightConsumedEvent(int Turn, CombatEntityId Target, int Before, int After);
