# 联机设计 v0.1

> 配套：技术设计 §14；[结算时序](./rules-timing.md)；[伤害管线](./damage-pipeline.md)
> 状态：静态审计通过，**实测待双账号**（P6）

---

## 1. 实测到的联机模型

反编译 `MegaCrit.Sts2.Core.Multiplayer` 得到：

| 类型 | 作用 |
|---|---|
| `CombatStateSynchronizer` | 战斗开始时同步玩家数据与 RNG（`SyncPlayerDataMessage` / `SyncRngMessage`） |
| `NetHostGameService` | 主机权威：动作由主机确认 |
| `NetClientGameService` | 客户端：执行主机广播的动作 |
| `ModelIdSerializationCache` | 把模型 entry 映射成小整数 netId，压缩网络包 |
| `ContentSorter` | 内容确定性排序 |

结论：**主机同步初始状态 + 随机种子，双方各自确定性模拟。**
不是「主机算完再广播结果」，而是「双方重放同样的动作序列」。

这对自定义内容有硬要求：**两端的内容集合、顺序、ID 必须完全一致**，
否则 `ModelIdSerializationCache` 的 netId 会错位，动作会被解析成另一张牌。

---

## 2. 当前实现是否满足

| 要求 | 我们的做法 | 状态 |
|---|---|---|
| 状态按玩家隔离且用稳定 ID | `YamiCombatStore` 按 `player.NetId` 键控 | 通过 |
| 不使用本地随机 | 全项目无 `new Random` / `DateTime` / `Guid` | 通过 |
| 目标选择可复现 | 一律 `OrderBy(CurrentHp).ThenBy(CombatId)` | 通过 |
| 状态变更走游戏动作系统 | `PowerCmd.Apply` / `CreatureCmd.Damage` / `CardCmd.Exhaust` | 通过 |
| 规则只读权威状态 | 判定只读 `YamiCombatState`，从不读 Power 层数 | 通过 |
| 内容 ID 稳定 | `{MOD_ID}-{类名大写}`，发布后不改 | 通过 |
| Mod 集合一致 | 游戏用 `GetGameplayRelevantModNameList` 比对；不一致会拦截 | 依赖游戏 |
| 调试代码不参与联机 | `AutoPilot` 在 `Players.Count > 1` 时直接跳过 | 通过 |

### 2.1 关键设计：Power 只是镜像

`DarknessPower` / `DarkfallPower` 由 `YamiCombatBridge` 从 Core 状态同步过去，
**规则判定永远读 Core，不读 Power**。

这条设计在联机下很关键：即使某个客户端因为异步续体时机不同导致 Power 显示层
短暂不一致，规则结果仍然一致；Power 会在下一次同步时纠正。

### 2.2 已知风险：fire-and-forget 的异步同步

为了修死锁，补丁里改成 fire-and-forget 启动异步命令（见 `CombatLifecyclePatches`）。
规则状态在 `await` 之前同步更新，所以**判定不受影响**；
但 Power 的应用顺序在两端的微任务调度上理论上可能不同。

缓解：

- 规则不依赖 Power，最坏情况只是图标短暂不一致；
- 若实测发现不同步，改为在 `CardPlay` 动作内部同步应用（不跨帧）。

---

## 3. 必须在联机中同步的选择

以下操作需要玩家选择，必须走游戏的 `PlayerChoiceContext`，不能用本地 UI 结果直接决定：

| 操作 | 说明 |
|---|---|
| 虫洞转移哪些状态 | 白名单内的负面状态，需选择集合 |
| 转移给哪个敌人 | 目标选择 |
| 虫洞大师目标 | 受击转移 |
| 检索拿哪张牌 | 归航 / 星图 |
| 消耗手牌 | 吞噬 / 物质转化 |
| 自我复制目标 | 复制哪张攻击牌 |
| 变形选项 | 力量或格挡 |

> 这些尚未实现（P5 只做了 7 张基础卡）。实现时统一走 `PlayerChoiceContext`，
> 不要新写第二套网络协议。

---

## 4. P6 验证清单（需两个账号）

无法用单机模拟，必须两台机器或同一 Steam 账号切换。步骤：

1. **内容一致**
   - 两端都只装 `BaseLib` + `YamiMod`，版本相同。
   - 一端多装 `YamiMod` → 应被 `GetGameplayRelevantModNameList` 拦截并提示。

2. **状态一致**
   - 主机选小暗，客户端加入。
   - 每回合结束对比：黑暗值、是否暗堕、入场次数、退出次数。
   - 日志里 `[YamiMod] darkness N` 两端应逐条相同。

3. **凶器化一致**
   - 暗堕中打技能：两端都应消耗该牌并造成同样伤害。

4. **目标选择一致**
   - 多敌人时，暗袭/凶器化的目标应相同（`CombatId` 排序保证）。

5. **存档恢复**
   - 中途保存退出再进，黑暗值/暗堕状态恢复且不重复结算。

6. **不一致时的诊断**
   - 开发模式输出双方摘要（当前值 + 触发计数），定位是哪一步开始分叉。

---

## 5. 当前结论

- **静态审计通过**：没有本地随机、没有无序集合选目标、状态用稳定 ID、规则只读权威状态。
- **实测未做**：需要第二个账号，属于环境限制，不是代码问题。
- 已知风险集中在「Power 镜像的异步顺序」，且不影响规则判定。

> 按技术设计 §14 的建议，如果联机模型会影响底层对象 ID，应尽早验证。
> 目前 ID 方案（内容 ID + `player.NetId`）与游戏一致，暂未发现需要提前重构的点。
