using MegaCrit.Sts2.Core.AutoSlay;
using MegaCrit.Sts2.Core.Logging;

namespace YamiMod.Game.Debug;

/// <summary>
/// 触发游戏自带的 AutoSlayer。
///
/// 游戏的 `--autoslay` 命令行入口被 release 条件挡住，但 AutoSlayer 是 public 的，
/// 可以直接调用 `new AutoSlayer().Start(seed, logFile)`。
/// AutoSlayer 会自己完成：新建一局 → 选角色 → 走地图 → 打战斗 → 领奖励，
/// 正好覆盖我们脚本缺的「奖励界面、地图选点」。
///
/// 触发方式：mods/YamiMod/autoslay.txt 存在时启用，内容可写 seed。
/// 发布版本必须保持关闭。
/// </summary>
public static class AutoSlayTrigger
{
    private const int StartupDelayMs = 25000;

    /// <summary>autoslay.txt 存在时为开发自动化模式。发布版本保持关闭。</summary>
    public static bool Enabled => File.Exists(Path.Combine(ModEntry.ModDirectory, "autoslay.txt"));

    public static void TryStart()
    {
        var flag = Path.Combine(ModEntry.ModDirectory, "autoslay.txt");
        if (!File.Exists(flag))
        {
            return;
        }

        var seed = File.ReadAllText(flag).Trim();
        if (string.IsNullOrEmpty(seed))
        {
            seed = "YAMIAUTO";
        }

        var logFile = Path.Combine(ModEntry.ModDirectory, "autoslay.log");
        Log.Info($"[{ModEntry.ModId}] autoslay will start in {StartupDelayMs}ms, seed={seed}", 1);

        // 等主菜单就绪后再启动；Task.Delay 在 Godot 主线程的同步上下文上续体，
        // 因此 Start 仍在主线程执行。
        _ = StartAfterDelay(seed, logFile);
    }

    private static async Task StartAfterDelay(string seed, string logFile)
    {
        try
        {
            await Task.Delay(StartupDelayMs);
            new AutoSlayer().Start(seed, logFile);
            Log.Info($"[{ModEntry.ModId}] autoslay started", 1);
        }
        catch (Exception ex)
        {
            Log.Error($"[{ModEntry.ModId}] autoslay start failed: {ex}", 1);
        }
    }
}
