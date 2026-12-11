using System.Reflection;
using MegaCrit.Sts2.Core.Logging;

namespace YamiMod.Game;

/// <summary>
/// 鐗堟湰瀹堝崼锛圓DR 0004 搂3.6锛夈€傜増鏈笉鍖归厤鏃跺彧璁板綍锛屼笉鎶涘嚭鈥斺€?/// EA 鏈熷己鍒跺け璐ヤ細璁╃帺瀹舵棤娉曞惎鍔紝鍏堣娴嬪啀鍐冲畾鏄惁鎷掔粷鍔犺浇銆?/// </summary>
public static class GameVersionGuard
{
    /// <summary>寮€鍙戞椂楠岃瘉杩囩殑娓告垙鐗堟湰銆傛帰閽堥€氳繃鍚庡～瀹炴祴鍊笺€?/summary>
    public const string ExpectedGameVersion = "0.1.0.0";

    public static bool Check()
    {
        var assembly = typeof(ModEntry).Assembly;
        var gameAssembly = AppDomain.CurrentDomain
            .GetAssemblies()
            .FirstOrDefault(a => a.GetName().Name == "sts2");

        if (gameAssembly is null)
        {
            Log.Warn($"[{ModEntry.ModId}] sts2 assembly not found in load context", 1);
            return false;
        }

        var version = gameAssembly.GetName().Version?.ToString() ?? "unknown";
        var matches = version == ExpectedGameVersion;

        if (matches)
        {
            Log.Info($"[{ModEntry.ModId}] game version {version} matches expectation", 1);
        }
        else
        {
            Log.Warn(
                $"[{ModEntry.ModId}] game version mismatch: expected {ExpectedGameVersion}, found {version}. " +
                "Mod may misbehave; please report with the log.", 1);
        }

        return matches;
    }
}

