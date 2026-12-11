using MegaCrit.Sts2.Core.Logging;

namespace YamiMod.Game.Bootstrap;

/// <summary>
/// 内容注册。
///
/// 不要调用 ModelDb.Inject。游戏会扫描 mod 程序集里所有 AbstractModel 子类型，
/// 由 ModelDb.Init 统一构造。再 Inject 一次会让同一类型进两次构造流程，
/// 触发 DuplicateModelException（见 2026-12-10 启动日志的 Init_Patch6 堆栈）。
///
/// 同样不要对自有卡池调用 ModHelper.AddModelToPool：那是给「往别人的池里塞内容」用的。
/// </summary>
public static class ContentRegistration
{
    public static void Register()
    {
        // 类型由程序集扫描自动发现，这里只做记录，便于日志排查。
        var types = new[]
        {
            typeof(Content.Cards.SlashCard),
            typeof(Content.Cards.DefendCard),
            typeof(Content.Pools.YamiCardPool),
            typeof(Content.Pools.YamiRelicPool),
            typeof(Content.Pools.YamiPotionPool),
            typeof(Content.Characters.YamiCharacter)
        };

        foreach (var type in types)
        {
            Log.Info($"[{ModEntry.ModId}] discovered model type {type.Name}", 1);
        }
    }
}
