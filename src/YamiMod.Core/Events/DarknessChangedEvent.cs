using YamiMod.Core.Models;

namespace YamiMod.Core.Events;

public sealed record DarknessChangedEvent(
    int Turn,
    int Before,
    int After,
    int Requested,
    int Applied,
    bool BlockedByDarkfall,
    RuleSource Source);
