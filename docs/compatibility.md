# 兼容信息

> 本文件**只记录实测结果**。没有实测过的条目写「待探针」，不写推测值，也不写"应该可以"。
>
> 加载方式已由 [ADR 0004](./decisions/0004-loader-and-entry.md) 定为**游戏内置加载器 + 原生 `sts2.dll`**。本文件负责记录该决策在本机的实际落地情况。
>
> **未验证前，不要把这里的值写死进架构。**

---

## 1. 环境基线

| 项 | 值 | 验证方式 | 状态 |
|---|---|---|---|
| 游戏版本 | `0.1.0.0`（构建 `cc1f9462ca6c602e88f83f3bd7e2d084d4d4f8d7`） | `sts2.dll` 文件版本 | 已记录 |
| 分支（正式 / beta） | 待探针 | Steam 属性 | 待填写 |
| 平台 | Windows x86_64（`data_sts2_windows_x86_64`） | 实际目录 | 已记录 |
| Mod 加载方式 | **游戏内置加载器**（ADR 0004） | 本机已存在 `mods` 目录 | 已验证 |
| Mods 目录 | `<游戏目录>\mods` | 实际路径 | 已记录 |
| 游戏运行时 | Godot 4.5.1 Mono | `GodotSharp.dll` 版本 | 已记录 |
| 目标框架 | 待探针 | 探针 P1 实测 | 待探针 |
| Godot 版本 | `4.5.1` | `GodotSharp.dll` 版本 | 已记录 |
| 官方打包工具 | 待探针 | `sts2-mod-uploader` / `workshop.json` | 待探针 |
| 最后验证日期 | 2026-12-10 | 目录与程序集实测 | 已记录 |

---

## 2. 程序集与引用

| 项 | 值 | 备注 |
|---|---|---|
| `sts2.dll` 版本 / 哈希 | `0.1.0.0` / `cc1f9462ca6c602e88f83f3bd7e2d084d4d4f8d7`（9,757,184 字节） | 只记录，不入库 |
| `GodotSharp.dll` 版本 | `4.5.1` | Godot 4.5.1 |
| `0Harmony.dll` 版本 | `2.4.2.0` | HarmonyX |
| 引用路径来源 | `config/development.json` | 见技术设计 §17.1，文件不入库 |
| 必需依赖 | 待探针 | 探针 P1 实测 |
| 禁止引用 | 游戏程序集入库、硬编码绝对路径 | |

> 游戏随包已包含 `0Harmony.dll`（2.4.2.0）与 `MonoMod.Backports.dll` / `MonoMod.ILHelpers.dll`，补丁模型与依赖已就位，探针 P1 可直接引用。

---

## 3. 接入点

机制类型取值：**SDK 接口** / **可继承模型** / **加载器事件** / **Harmony 补丁** / **待定**。
按 ADR 0004，优先落在前两类；补丁只用于兜底。

| 接入点 | 机制类型 | 位置 / 方法 | 状态 | 备注 |
|---|---|---|---|---|
| Mod 入口 | 待定 | `[ModInitializer]` | 待验证 | 特性名待实测 |
| 角色注册 | 待定 | | 待探针 | |
| 卡池 / 卡牌注册 | 待定 | | 待探针 | 75 张卡 + token 走同一接口 |
| 遗物注册 | 待定 | | 待探针 | 14 件 |
| 事件 / 事件卡注册 | 待定 | | 待探针 | 5 事件 / 10 卡 |
| 诅咒注册 | 待定 | | 待探针 | 2 张 |
| 打牌合法性 | 待定 | | 待探针 | 凶器化需在检查前判定 |
| 费用计算 / 费用快照 | 待定 | | 待探针 | 凶器化按当前费用计算 |
| 伤害修改 | 待定 | | 待探针 | 需能取到来源、段数、目标 |
| 抽牌 / 弃牌 / 消耗 | 待定 | | 待探针 | |
| 回合结束队列 | 待定 | | 待探针 | 见角色设计 §1.7 |
| 选择界面 | 待定 | | 待探针 | 虫洞、虫洞大师、检索、复制 |
| 存档 | 待定 | | 待探针 | 自定义战斗字段 |
| 联机同步 | 待定 | | 待探针 | 选择与随机源 |
| 本地化 | 待定 | | 待探针 | 文件格式与键规则 |
| 打包清单 | 待定 | | 待探针 | 字段以工具要求为准 |

---

## 4. 阶段一探针验收（P1–P6）

| 编号 | 验收内容 | 需要记录 | 结果 |
|---|---|---|---|
| P1 | 空工程引用三程序集可编译 | 实际目标框架、工程类型 | **通过**：net9.0 类库，0 警告 |
| P2 | `[ModInitializer]` 日志可见 | 模组目录、清单要求、加载顺序 | **通过** |
| P3 | 占位角色可进入战斗 | 角色注册接口、必需字段 | **通过**：角色出现在选人界面，可选中并进入战斗 |
| P4 | 1 张攻击 + 1 张技能正确结算 | 打牌、伤害、抽牌、费用四个落点 | **通过**：斩击/防御可正常打出，战斗与奖励流程完整 |
| P5 | 黑暗值 / 暗堕标记可存取 | 自定义字段与原生 Power 的边界 | **通过**：黑暗增减、满 10 入场 + 暗袭、回合结束衰减、凶器化全部实测（见下） |
| P6 | 双人房间自定义状态一致 | 同步模型（确定性 / 权威端） | **静态审计通过**：无本地随机、目标按稳定 ID 排序、规则只读权威状态；实测待双账号 |

> P6 的审计细节见 [联机设计](./multiplayer.md)。

### P5 实测证据（2026-12-11）

```text
darkness 9 (delta 1) -> darkness 10
entered darkfall (entry #1), ambush 10      # 入场 + 10 点暗袭
turn end decay 3, darkness 7                # 回合结束衰减
autopilot playing SLASH cost=1 energyAfter=2 # 能量正常扣减
weaponize check DEFEND_CARD: type=Skill player=YamiCharacter darkfall=True
weaponized DEFEND_CARD cost=1 damage=5       # 凶器化：3 + 1x2
weaponized TRANSFORM_CARD cost=1 damage=5
weaponized DEEP_BREATH_CARD cost=1 damage=5
```

自制（RESTRAINT_CARD）在暗堕中不触发凶器化，也不获得格挡，符合 §1.2。

### 四闭环内容实测证据（2026-12-11）

四闭环 14 张卡 + 起始牌组 + 水刃 token 已实现。用 `autopilot.txt` 的
`test-deck` 开关加载测试牌组，`force-darkfall` 验证暗堕分支：

```text
attack SLASH_CARD base=9 bonus=0 hits=1 darkfall=True      # 暗堕词条替换
attack BARRAGE_CARD base=4 bonus=0 hits=4 darkfall=True    # 连斩 4 段
attack CRUSH_STONE_CARD base=9 bonus=0 hits=1 darkfall=True
weaponized GLIDE_CARD cost=1 damage=5
weaponized GOLDEN_DARKNESS_CARD cost=2 damage=7            # 3 + 2x2
weaponized HOLD_BREATH_CARD cost=0 damage=3                # 3 + 0
creator aoe 6                                              # 造物主回合结束
turn end decay 2 (深渊之核已部署)
```

非暗堕分支也实测了：水刃生成 token、token 可被打出并消耗、土枪吃
token 加成、滑翔给飞行、解放/闪身/屏息改变黑暗、黄金之闇/深渊之核/
自我正常部署。

### 全卡池冒烟（2026-12-11）

75 张主卡池 + 水刃 token 已全部实现。用 `autopilot.txt` 的 `all-cards`
开关加载全卡池牌组：

```text
autoslay.txt: YAMIALL5
autopilot.txt: 1 / all-cards
```

实测一局打出 **78 个不同卡牌 ID**，无 YamiMod 异常、无 `turn loop died`，
推进到 Act 3。事件卡与诅咒也加入同一冒烟牌组：

```text
summon 38
creator aoe 2
wormhole master 6
turn end darkness +1 -> 8     # 暴走印记 / 纳米增殖 / 沉沦
void curse draw -1            # 虚空
missing localization keys: 0
```

已实现：75 张主卡池 + 水刃 token + 10 张事件卡 + 2 张诅咒 + 14 个遗物。

已知近似：

- 虫洞大师的伤害转移与「无其他敌人 -30%」均已接入；
- 变形已使用原版二选一卡牌界面（临时选择卡），实测 AutoSlayer 自动选择格挡。

### 事件房（开发中）

5 个事件房已实现，并通过 `event-test` 强制进入验证：

```text
event-test forced EVENT.YAMIMOD-GOLDEN_DARKNESS_MIRROR_EVENT
Selecting event option: ... (option: 签下契约)
Event room completed
```

事件文本、选项、获得卡牌均可运行。修复记录：

- 最初用 `CardPileCmd.Add` 在事件界面内发卡，它会等待 UI 而挂起；
- 改为 `Owner.Deck.AddInternal(card, ...)` + `InvokeCardAddFinished()` 同步入牌组；
- 实测事件结束正常回地图，事件卡在后续战斗被打出（例如 `ABYSS_CONTRACT_CARD`）。

`event-test` 仍保留为开发期强制事件入口；事件已进入普通事件池。

### 遗物冒烟（2026-12-11）

`autopilot.txt` 增加 `all-relics`：开局携带全部 14 个遗物，
配合 `all-cards` / `force-darkfall` 验证暗堕内遗物：

```text
darkness core auto attack 10
planetary armor +6 block
missing localization keys: 0
YamiMod errors: 0
```

### 宝箱房与进度存档兼容修复（2026-12-11）

| 问题 | 根因 | 处理 |
|---|---|---|
| 宝箱房 NRE | 单人运行时 `NRun.Instance.ScreenStateTracker` 为 null，而原版 `NTreasureRoomRelicCollection.AnimIn` 无条件调用 `SetIsInSharedRelicPickingScreen` | transpiler 把该调用换成空安全版本；finalizer 仅兜底 |
| 胜利后奖励界面不出现 | `ProgressSaveManager.CheckFifteenElitesDefeatedEpoch` / `CheckFifteenBossesDefeatedEpoch` / `ObtainCharUnlockEpoch` 只认识原版角色，遇到 `CHARACTER.YAMI_CHARACTER` 抛 `ArgumentOutOfRangeException` | 对自定义角色跳过这些原版 Epoch 检查 |

修复后实测：连续进入 3 个宝箱房（Act 1/2/3），无异常；
完整跑到 Act 3 Boss 并击杀，未再出现进度异常。

### 自动测试的能量核对

`CardCmd.AutoPlay` 是**免费打出**，不会扣能量——这不是游戏 bug，而是
AutoSlayer 与本 mod AutoPilot 都走 AutoPlay 的语义。为了让自动测试接近
真实对局，`Debug/AutoPlayEnergyPatch` 在开发开关存在时按卡面当前费用扣费。

实测日志（同一回合）：

```text
autoplay cost 1 ... energy 12
played SIDESTEP_CARD type=Skill energy=12 hand=5 exhaust=0
autoplay cost 1 ... energy 11
played WATER_BLADE_CARD type=Skill energy=11 hand=4 exhaust=1
...
played DEFEND_CARD type=Skill energy=12 hand=4 exhaust=7
played DEFEND_CARD type=Skill energy=11 hand=3 exhaust=8
```

能量逐张下降，凶器化牌进入消耗堆（exhaust 递增），token 与普通攻击
不进入消耗堆。

### 已知表现层问题

| 问题 | 现象 | 影响 |
|---|---|---|
| 地图标记缺图 | `res://images/map/icons/map_marker_ironclad.png` 加载失败 | 仅表现层，地图可正常走 |
| 卡图缺失 | 新卡没有卡图，日志刷 `Missing sprite` | 仅表现层 |
| NCard 池警告 | 偶尔 `NCard already been freed` | 未阻断流程，待 UI/资源阶段处理 |
| 角色资源 | 顶栏头像 / 休息点 / 商店场景借用铁甲战士 | 已加兜底，不再中断流程 |

### 自动化测试设施（重要）

游戏**自带 AutoSlayer**（`MegaCrit.Sts2.Core.AutoSlay`），能自主完成
主菜单 → 选角色 → 地图 → 战斗 → 奖励 → 商店 → 事件的完整一局。
命令行入口 `--autoslay` 被 release 条件挡住，但类是 public 的，
可以从 mod 里直接 `new AutoSlayer().Start(seed, logFile)` 调用。

配合本 mod 的 `Debug/AutoPilot`（自动出牌），测试可以完全无人值守：
`build/play-test.ps1` 一条命令跑完并提供 PASS/FAIL。

注意：直接启动 exe 需要游戏目录下有 `steam_appid.txt`（内容 `2868840`），
否则 Steam 初始化失败。这是开发用文件，发布不包含。

### 探针期间确认的硬约束

| 约束 | 实测结论 | 影响 |
|---|---|---|
| 目标框架 | 游戏 `runtimeconfig.json` 为 **net9.0**；Core 必须 ≤ net9.0 | Core 已降到 net9.0 |
| 清单字段 | 只认 **snake_case**（`has_dll` / `min_game_version` / `dependencies`） | camelCase 会静默不加载 |
| 入口写法 | `[ModInitializer(nameof(Method))]` 打在**类**上 | 打在方法上编译失败 |
| 模型注册 | 游戏自动扫描 mod 程序集，不要 `ModelDb.Inject` | 重复注入抛 `DuplicateModelException` |
| **框架选择** | **必须用 BaseLib**（`Alchyr.Sts2.BaseLib` + 运行时 pck） | 手写 `CardModel` 子类会缺卡池/本地化/材质约定，牌堆在左上角 |
| 卡牌基类 | `CustomCardModel(autoAdd: true)` | `autoAdd: false` 抛 "not in any card pool" |
| 卡池归属 | 模型必须标 `[Pool(typeof(池))]` | 缺失抛 "must be marked with a PoolAttribute" |
| 本地化键 | `{MOD_ID}-{类名大写}`，如 `YAMIMOD-SLASH_CARD.title` | 写成 `SLASH_CARD` 全部文本不显示 |
| 本地化时机 | `LocManager.Initialize()` 在 mod 初始化**之后** | 注入必须挂后置补丁 |
| 角色可见性 | `ModelDb.AllCharacters` 硬编码原版 5 人 | 需 Harmony 追加 |
| 角色解锁 | `UnlockState.Characters` 按 epoch 过滤 | 需追加，否则按钮锁定态 |
| 起始遗物 | 必须非空且已在遗物池中 | 空列表或未挂池 → 选人界面越界/`First()` 异常 |
| 资源路径 | `CharacterSelectBg` / `EnergyCounterPath` / `TrailPath` 等是 **plain**，由 `ModelId.Entry` 拼路径 | 缺资源会导致选人、战斗、出牌全流程中断 |
| 能量图标 | `EnergyColorName` 是**角色名**（`ironclad`），不是颜色 | `red` / `purple` 都不存在 |
| 卡框材质 | 路径由游戏拼 `materials/cards/frames/{name}_mat.tres` | 写全路径会拼两遍 |
| 奖励生成 | 卡池必须同时有 Basic / Common / Uncommon / Rare | 只有 Basic → 战斗结束卡死 |
| **程序集数量** | **Core 源码必须编进 mod 程序集**，不能发布 `YamiMod.Core.dll` | BaseLib 在 `ModelDb.InitIds` 后反射扫描字段，跨程序集会抛 `FileNotFoundException` 导致启动崩溃 |
| Harmony 参数名 | Postfix 的参数名必须与目标方法**完全一致** | 名字不符抛 `Parameter "x" not found in method`，该补丁失效 |
| 生成卡 | 必须 `ICombatState.CreateCard(canonical, owner)` 再 `AddGeneratedCardToCombat` | 只 `ModelDb.Card<T>().ToMutable()` 会因缺 owner/战斗状态 NRE |
| 遗物图标 | `CustomRelicModel` 无图标时设 `IconBaseName` 借用原版图集条目 | 缺图标会让宝箱/遗物展示节点 NRE |
| 出牌去向 | 凶器化消耗应改 `Hook.ModifyCardPlayResultLocation` | OnPlay 里 `CardCmd.Exhaust` 会与出牌后移动冲突，`NCard already freed` |
| `ExhaustOnNextPlay` | 在 `GetResultLocationForCardPlay` 中**先读后清**，发生在 OnPlay 之前 | OnPlay 中设置只会影响下一张牌 |
| `CardCmd.AutoPlay` | **免费**，不扣能量 | 自动测试必须自行扣费，否则能量永不减少 |
| 原版 Epoch | 15 精英 / 15 Boss / 角色解锁检查只认原版角色 | 自定义角色会抛 `ArgumentOutOfRangeException`，需跳过 |
| 构建脚本编码 | `build/*.ps1` 必须**纯 ASCII** | PowerShell 5.1 按 ANSI 读取，中文注释会破坏解析且不报错 |

> 六项全部通过后，把 ADR 0004 的状态改为**已验证**，并更新第 1、3 节。

---

## 5. 兼容性记录

| 日期 | 游戏版本 | Mod 版本 | 规则版本 | 结果 | 备注 |
|---|---|---|---|---|---|
| 2026-12-10 | 0.1.0.0（cc1f9462） | 0.1.0 | v0.4 | 环境探测完成 | 确认内置加载器、mods 目录、三程序集版本；P1–P6 未执行 |

> 规则版本取自技术设计 §16 的日志字段；每次游戏版本变动都要新增一行，不覆盖旧记录。

---

## 6. 已知风险

- **EA 期 API 漂移**：`sts2.dll` 接口已变更过一次，补丁与接入点随时可能失效。
- **官方加载器行为变化**：目录、清单字段、Workshop 校验规则都可能调整。
- **序列化重复**：自定义战斗状态与游戏原生 Power 若同时保存，恢复时会叠加。
- **联机确定性**：自定义内容要求稳定对象 ID 与游戏随机源；本地随机或无序集合遍历会直接导致不同步。
- **原生注册的覆盖面**：角色选择、关键词、本地化、自定义 UI 是否都能靠原生接口注册，尚未验证；这是 ADR 0004 的主要待验证假设。
- **框架库锁定**：若后期改用 BaseLib，需要锁定版本并补 `THIRD_PARTY_NOTICES.md`。

---

## 7. 验证清单

### 加载

- [ ] 加载器能识别项目。
- [ ] 日志含游戏版本、Mod 版本、规则版本。
- [ ] 版本不匹配时拒绝加载并给出提示。

### 内容

- [ ] 占位角色可进入战斗。
- [ ] 测试攻击可正常结算。
- [ ] 测试技能可正常结算。
- [ ] 卡牌、遗物、事件、诅咒均可被原生注册。

### 状态

- [ ] 黑暗值 / 暗堕状态可保存与恢复。
- [ ] 恢复不产生重复结算。

### 联机

- [ ] 联机选择可同步。
- [ ] 两端状态摘要一致。

### 发布

- [ ] 发布包不依赖本机路径。
- [ ] 发布包不含游戏程序集。
- [ ] 清单符合官方打包工具要求。
