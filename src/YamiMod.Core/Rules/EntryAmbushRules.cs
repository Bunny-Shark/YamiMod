using YamiMod.Core.Identifiers;
using YamiMod.Core.Models;
using YamiMod.Core.State;

namespace YamiMod.Core.Rules;

/// <summary>
/// 鍏ュ満鏆楄锛氫竴娆″叆鍦恒€?0 鐐广€佸崟浣撱€佷笉鍚冨姏閲忎笌姝﹁锛堣鑹茶璁?搂1.2锛夈€?/// 鍏蜂綋浼ゅ鐢遍€傞厤灞傛寜 DamageKind.EntryAmbush 鍏ラ槦锛孋ore 鍙瀯閫犺姹傘€?/// </summary>
public static class EntryAmbushRules
{
    public static DamageRequest BuildRequest(CombatEntityId target, string? playId = null) =>
        new(
            DamageKind.EntryAmbush,
            SourceId: null,
            BaseDamage: DarkfallRules.EntryAmbushDamage,
            Attacker: CombatEntityId.Player,
            Targets: new[] { target },
            Hits: 1,
            PlayId: playId);
}

