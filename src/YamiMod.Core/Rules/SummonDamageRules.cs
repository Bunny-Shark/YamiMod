using YamiMod.Core.Identifiers;
using YamiMod.Core.Models;
using YamiMod.Core.State;

namespace YamiMod.Core.Rules;

/// <summary>
/// 鍙敜鐗╀激瀹宠姹傦細鍥炲悎缁撴潫闃熷垪绗?2 姝ヤ娇鐢紝鏉ユ簮 Summon锛屼笉鍚冨姏閲忋€佷笉瑙﹀彂鏀诲嚮閬楃墿銆?/// 闅忔満鐩爣鐢遍€傞厤灞傚喅瀹氾紝Core 鍙寜 <see cref="SummonState.HitsAll"/> 灞曞紑鐩爣銆?/// </summary>
public static class SummonDamageRules
{
    public static IReadOnlyList<DamageRequest> BuildRequests(
        YamiCombatState state,
        IReadOnlyList<EnemyState> enemies,
        string? playId = null)
    {
        var requests = new List<DamageRequest>();

        foreach (var summon in state.Summons.Where(s => !s.Expired))
        {
            var targets = summon.HitsAll
                ? TargetSelection.SelectAll(enemies)
                : new List<CombatEntityId> { TargetSelection.SelectLowestHp(enemies) };

            requests.Add(new DamageRequest(
                DamageKind.Summon,
                SourceId: null,
                BaseDamage: summon.DamagePerTurn,
                Attacker: CombatEntityId.Player,
                Targets: targets,
                Hits: 1,
                PlayId: playId));
        }

        return requests;
    }
}

