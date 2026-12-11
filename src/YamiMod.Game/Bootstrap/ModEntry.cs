using MegaCrit.Sts2.Core.Logging;
using MegaCrit.Sts2.Core.Modding;

namespace YamiMod.Game;

/// <summary>
/// Mod 入口。P3 阶段：注册占位角色与两张测试牌，并追加角色到选人列表。
/// </summary>
[ModInitializer(nameof(Initialize))]
public static class ModEntry
{
    public const string ModId = "YamiMod";
    public const string ModVersion = "0.1.0";
    public const string RulesVersion = "v0.4";

    /// <summary>mod 所在目录（程序集所在目录）。</summary>
    public static string ModDirectory =>
        Path.GetDirectoryName(typeof(ModEntry).Assembly.Location) ?? ".";

    public static void Initialize()
    {
        Log.Info($"[{ModId}] initializer called", 1);
        Log.Info($"[{ModId}] mod version {ModVersion}, rules {RulesVersion}", 1);

        GameVersionGuard.Check();

        try
        {
            Bootstrap.ContentRegistration.Register();
            Bootstrap.PatchLoader.Apply();

            // 调试：如果存在 autoslay.txt，交给游戏自带的 AutoSlayer 跑完整局。
            Debug.AutoSlayTrigger.TryStart();
            Log.Info($"[{ModId}] content registration finished", 1);
        }
        catch (Exception ex)
        {
            Log.Error($"[{ModId}] initialization failed: {ex}", 1);
        }
    }
}
