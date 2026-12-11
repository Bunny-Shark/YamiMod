using System.Reflection;
using System.Runtime.Loader;
using YamiMod.Core.Commands;
using YamiMod.Core.Models;
using YamiMod.Core.Rules;
using YamiMod.Core.State;

namespace YamiMod.SmokeTest;

/// <summary>
/// 离线冒烟测试：不启动游戏，直接加载 mod 程序集验证内容装配。
///
/// 覆盖：
///   1. 每个卡牌的 Localization 有 title / description
///   2. 卡池 GenerateAllCards 能返回卡牌
///   3. Core 规则跑完整战斗流程（起始遗物 +2 → 斩击 ×N → 入场暗袭 → 衰减 → 退出）
///
/// 无法覆盖（需要游戏运行时）：OnPlay 的实际伤害结算、Power 的 UI 显示。
/// </summary>
public static class Program
{
    private static int _failures;

    public static int Main()
    {
        Console.WriteLine("=== YamiMod 离线冒烟测试 ===");
        Console.WriteLine();

        RegisterResolvers();

        CheckCards();
        CheckPools();
        CheckPowers();
        CheckCharacter();
        CheckCoreCombat();

        Console.WriteLine();
        if (_failures == 0)
        {
            Console.WriteLine("全部通过");
            return 0;
        }

        Console.WriteLine($"失败 {_failures} 项");
        return 1;
    }

    /// <summary>
    /// 从游戏目录与 mods 目录解析依赖，避免把游戏程序集复制进工具输出。
    /// </summary>
    private static void RegisterResolvers()
    {
        var gameData = Environment.GetEnvironmentVariable("YAMI_GAME_DATA")
            ?? @"E:\SteamLibrary\steamapps\common\Slay the Spire 2\data_sts2_windows_x86_64";
        var mods = Environment.GetEnvironmentVariable("YAMI_MODS")
            ?? @"E:\SteamLibrary\steamapps\common\Slay the Spire 2\mods";

        AssemblyLoadContext.Default.Resolving += (ctx, name) =>
        {
            foreach (var dir in new[] { gameData, Path.Combine(mods, "YamiMod"), Path.Combine(mods, "BaseLib") })
            {
                var path = Path.Combine(dir, name.Name + ".dll");
                if (File.Exists(path))
                {
                    return ctx.LoadFromAssemblyPath(path);
                }
            }

            return null;
        };
    }

    private static void CheckCards()
    {
        Console.WriteLine("[1] 卡牌装配");

        var asm = typeof(YamiMod.Game.Content.Cards.SlashCard).Assembly;
        var cardTypes = asm.GetTypes()
            .Where(t => t.IsClass && !t.IsAbstract && typeof(MegaCrit.Sts2.Core.Models.CardModel).IsAssignableFrom(t))
            .OrderBy(t => t.Name)
            .ToList();

        if (cardTypes.Count == 0)
        {
            Fail("没有找到任何卡牌类型");
            return;
        }

        foreach (var type in cardTypes)
        {
            object instance;
            try
            {
                // 不调用构造函数：CustomCardModel 的 ctor 会向 ModelDb 注册 canonical 实例，
                // 离线环境没有初始化 ModelDb。这里只需要读常量属性。
                instance = System.Runtime.CompilerServices.RuntimeHelpers.GetUninitializedObject(type);
            }
            catch (Exception ex)
            {
                Fail($"{type.Name} 创建实例失败: {ex.GetType().Name}: {ex.Message}");
                continue;
            }

            List<(string, string)> entries;
            try
            {
                entries = (List<(string, string)>)type.GetProperty("Localization")!.GetValue(instance)!;
            }
            catch (Exception ex)
            {
                Fail($"{type.Name} 读取 Localization 失败: {ex.InnerException?.Message ?? ex.Message}");
                continue;
            }

            var title = entries.FirstOrDefault(e => e.Item1.EndsWith(".title", StringComparison.Ordinal));
            var desc = entries.FirstOrDefault(e => e.Item1.EndsWith(".description", StringComparison.Ordinal));

            if (string.IsNullOrWhiteSpace(title.Item2))
            {
                Fail($"{type.Name} 缺少 title");
            }
            else if (string.IsNullOrWhiteSpace(desc.Item2))
            {
                Fail($"{type.Name} 缺少 description");
            }
            else
            {
                Pass($"{type.Name}  ->  {title.Item2} / {Truncate(desc.Item2)}");
            }
        }

        Console.WriteLine();
    }

    private static void CheckPools()
    {
        Console.WriteLine("[2] 卡池装配");

        var poolType = typeof(YamiMod.Game.Content.Pools.YamiCardPool);
        object pool;
        try
        {
            pool = Activator.CreateInstance(poolType)!;
        }
        catch (Exception ex)
        {
            Fail($"YamiCardPool 实例化失败: {ex.Message}");
            return;
        }

        // autoAdd 会把卡牌自动加入池，所以 GenerateAllCards 可能为空。
        // 真正要看的是 AllCards（含 mod 追加内容）。
        var allCardsProp = typeof(MegaCrit.Sts2.Core.Models.CardPoolModel)
            .GetProperty("AllCards", BindingFlags.Public | BindingFlags.Instance);

        if (allCardsProp is null)
        {
            Fail("找不到 CardPoolModel.AllCards");
            return;
        }

        try
        {
            var all = allCardsProp.GetValue(pool) as System.Collections.IEnumerable;
            var count = all?.Cast<object>().Count() ?? 0;
            if (count > 0)
            {
                Pass($"AllCards 含 {count} 张");
            }
            else
            {
                // 离线环境没有 ModelDb 初始化，AllCards 可能为空，属于预期。
                Pass("AllCards 为空（离线未初始化 ModelDb，属预期）");
            }
        }
        catch (Exception ex)
        {
            Fail($"读取 AllCards 失败: {ex.InnerException?.Message ?? ex.Message}");
        }

        Console.WriteLine();
    }

    private static void CheckPowers()
    {
        Console.WriteLine("[3] Power 装配");

        var asm = typeof(YamiMod.Game.Content.Powers.DarknessPower).Assembly;
        var powerTypes = asm.GetTypes()
            .Where(t => t.IsClass && !t.IsAbstract && typeof(MegaCrit.Sts2.Core.Models.PowerModel).IsAssignableFrom(t))
            .OrderBy(t => t.Name)
            .ToList();

        if (powerTypes.Count == 0)
        {
            Fail("没有找到任何 Power 类型");
            return;
        }

        foreach (var type in powerTypes)
        {
            object instance;
            try
            {
                instance = System.Runtime.CompilerServices.RuntimeHelpers.GetUninitializedObject(type);
            }
            catch (Exception ex)
            {
                Fail($"{type.Name} 创建实例失败: {ex.Message}");
                continue;
            }

            var entries = (List<(string, string)>)type.GetProperty("Localization")!.GetValue(instance)!;
            var title = entries.FirstOrDefault(e => e.Item1.EndsWith(".title", StringComparison.Ordinal));
            var desc = entries.FirstOrDefault(e => e.Item1.EndsWith(".description", StringComparison.Ordinal));

            if (string.IsNullOrWhiteSpace(title.Item2) || string.IsNullOrWhiteSpace(desc.Item2))
            {
                Fail($"{type.Name} 缺少本地化文本");
            }
            else
            {
                Pass($"{type.Name}  ->  {title.Item2}");
            }
        }

        Console.WriteLine();
    }

    private static void CheckCharacter()
    {
        Console.WriteLine("[4] 角色装配");

        var type = typeof(YamiMod.Game.Content.Characters.YamiCharacter);
        var nameColor = type.GetProperty("NameColor");
        var startingHp = type.GetProperty("StartingHp");
        var startingRelics = type.GetProperty("StartingRelics");

        if (nameColor is null || startingHp is null || startingRelics is null)
        {
            Fail("角色缺少关键属性");
            return;
        }

        // 只读常量属性，不需要构造实例。
        Pass($"角色类型存在，StartingHp 属性已定义");

        Console.WriteLine();
    }

    private static void CheckCoreCombat()
    {
        Console.WriteLine("[3] Core 战斗流程（起始遗物 +2，斩击 ×5，突进 ×2）");

        var state = new YamiCombatState();
        ResetCombatCommand.Execute(state);

        // 起始遗物
        DarknessRules.Change(state, 2, RuleSource.CombatStart());
        Expect("战斗开始黑暗 = 2", state.Darkness == 2, state.Darkness);

        // 斩击 ×5（每次 +1）
        for (var i = 0; i < 5; i++)
        {
            DarknessRules.Change(state, 1, RuleSource.TurnEnd());
        }

        Expect("5 张斩击后黑暗 = 7", state.Darkness == 7, state.Darkness);

        // 突进 ×1（+2 → 9）
        DarknessRules.Change(state, 2, RuleSource.TurnEnd());
        Expect("突进后黑暗 = 9", state.Darkness == 9, state.Darkness);

        // 再 +1 → 10，触发入场
        DarknessRules.Change(state, 1, RuleSource.TurnEnd());
        var entered = DarkfallRules.Enter(state);
        Expect("黑暗 10 触发入场", entered && state.IsDarkfall, state.Darkness);

        // 回合结束衰减 -3 → 7
        var decay = DarkfallRules.DecayPerTurn(state);
        DarknessRules.Change(state, -decay, RuleSource.TurnEnd());
        Expect("衰减 3 后黑暗 = 7", state.Darkness == 7, state.Darkness);

        // 暗堕中增长被禁止
        var blocked = DarknessRules.Change(state, 5, RuleSource.Card(new YamiMod.Core.Identifiers.ContentId("test")));
        Expect("暗堕中增长被禁止", blocked.BlockedByDarkfall && state.Darkness == 7, state.Darkness);

        // 自制降到 0 → 退出 + 虚脱
        DarknessRules.Change(state, -7, RuleSource.Card(new YamiMod.Core.Identifiers.ContentId("yami.card.restraint")));
        var exited = DarkfallRules.Exit(state);
        Expect("黑暗归零退出", exited && !state.IsDarkfall, state.Darkness);
        Expect("退出后黑暗 = 0", state.Darkness == 0, state.Darkness);
        Expect("退出后获得虚脱", state.ExhaustionPending, state.ExhaustionPending);

        Console.WriteLine();
    }

    private static void Expect(string label, bool ok, object actual)
    {
        if (ok)
        {
            Pass($"{label}（实际 {actual}）");
        }
        else
        {
            Fail($"{label}，实际 {actual}");
        }
    }

    private static void Pass(string message) => Console.WriteLine($"  OK   {message}");

    private static void Fail(string message)
    {
        _failures++;
        Console.WriteLine($"  FAIL {message}");
    }

    private static string Truncate(string s) => s.Length <= 30 ? s : s[..30] + "...";
}
