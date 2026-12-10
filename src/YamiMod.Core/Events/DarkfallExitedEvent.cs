namespace YamiMod.Core.Events;

public sealed record DarkfallExitedEvent(int Turn, int ExitNumber, bool ExhaustionApplied);
