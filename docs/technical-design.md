# 小暗（伊芙）· 杀戮尖塔2 Mod 技术说明与项目目录设计 v0.1

> 配套设计：角色设计文档 v0.4
> 技术状态：架构设计，可开始搭建原型
> 实现范围：自定义角色、卡牌、资源、状态、遗物、事件、召唤物与测试工具
> 首要目标：先运行起始牌组和暗堕闭环，再实现完整内容

---

## 1. 技术目标与原则

### 1.1 项目目标

实现以下内容：

- 小暗角色注册与角色选择；
- 75 张角色卡牌；
- 1 种水刃 token；
- 10 张事件卡；
- 2 张诅咒；
- 14 件遗物；
- 黑暗值与暗堕状态；
- 凶器化；
- 飞行与虚脱；
- 召唤物；
- 动态卡牌预览；
- 可复现的机制测试；
- 联机所需状态同步。

### 1.2 核心原则

1. **规则不直接散落在各张卡里。**
2. **游戏 API 依赖集中放在适配层。**
3. **表现层不修改战斗状态。**
4. **状态只有一份权威来源。**
5. **伤害、抽牌、弃牌、消耗等操作尽量走游戏现有战斗动作系统。**
6. **先验证真实结算，再补动画和特效。**
7. **先完成 10–15 张测试卡，再扩到完整卡池。**

---

## 2. 接入前必须确认的信息

在创建正式项目文件前，先记录下列信息。

| 项目 | 需要确认的内容 |
|---|---|
| 游戏版本 | 精确版本号或构建号 |
| Mod 加载方式 | 使用哪个加载器、入口约定 |
| Mod SDK | 版本、依赖、示例项目 |
| 运行环境 | 游戏使用的 .NET 运行时与目标框架 |
| 游戏引擎接入 | UI、资源、动画采用什么接口 |
| 程序集引用 | 哪些程序集允许或需要引用 |
| 内容注册 | 角色、卡牌、状态、遗物、事件如何注册 |
| 战斗动作 | 伤害、抽牌、消耗等如何入队 |
| 存档 | 自定义数据如何保存 |
| 联机 | 自定义动作、选择和状态如何同步 |
| 本地化 | 文本文件格式与命名规则 |
| 打包 | 输出目录、清单格式和安装方式 |

建议建立：

```text
docs/compatibility.md
```

内容示例：

```md
# 兼容信息

- 游戏版本：待确认
- Mod 加载器：待确认
- SDK 版本：待确认
- 目标框架：待确认
- 联机测试：未完成
- 最后验证日期：待填写

## 已确认的接入点

- 卡牌注册：
- 打牌合法性：
- 费用计算：
- 伤害修改：
- 回合结束：
- 存档：
- 联机选择：
```

**不要在未确认前把目标框架、程序集路径、挂钩方法名写死进架构。**

---

## 3. 总体架构

建议分成五个部分：

```text
内容定义 Content
      │
      ▼
规则核心 Core
      │
      ▼
游戏适配 Integration ───► 游戏战斗系统
      │
      ▼
表现 Presentation

测试 Tests ───► Core / Integration
```

### 3.1 规则核心

负责：

- 黑暗状态转换；
- 入场和退出条件；
- 暗堕覆盖区间；
- 武装加成；
- 凶器化判定；
- 飞行计算；
- 首次触发和次数限制；
- 召唤物持续时间。

不负责：

- 创建游戏 UI；
- 播放音效；
- 直接引用敌人节点；
- 调用具体加载器；
- 读取资源文件。

### 3.2 游戏适配层

负责将规则映射到游戏：

- 注册内容；
- 获取角色与战斗信息；
- 修改打牌计划；
- 执行伤害、抽牌、消耗；
- 接入回合顺序；
- 调用玩家选择界面；
- 存档和同步。

### 3.3 内容层

负责各张卡、遗物和事件的具体定义。

内容层可以调用统一规则服务，但不能自行维护第二份黑暗状态。

### 3.4 表现层

负责：

- 黑暗槽；
- 暗堕提示；
- 卡牌预览；
- 飞行与虚脱图标；
- 召唤物显示；
- 动画、音效和特效。

---

## 4. 推荐项目目录

```text
YamiMod/
├─ README.md
├─ CHANGELOG.md
├─ LICENSE
├─ THIRD_PARTY_NOTICES.md
├─ .gitignore
├─ .editorconfig
├─ Directory.Build.props
├─ YamiMod.sln
│
├─ build/
│  ├─ README.md
│  ├─ package.ps1
│  ├─ package.sh
│  └─ validate-content.ps1
│
├─ config/
│  ├─ development.example.json
│  └─ test-presets.json
│
├─ content/
│  ├─ cards.json
│  ├─ relics.json
│  └─ README.md
│
├─ docs/
│  ├─ character-design-v0.4.md
│  ├─ design-log.md
│  ├─ technical-design.md
│  ├─ compatibility.md
│  ├─ rules-timing.md
│  ├─ damage-pipeline.md
│  ├─ content-ids.md
│  ├─ multiplayer.md
│  ├─ asset-pipeline.md
│  ├─ testing-guide.md
│  └─ decisions/
│     ├─ 0001-core-integration-separation.md
│     ├─ 0002-darkfall-state-machine.md
│     ├─ 0003-weapon-bonus-per-target.md
│     └─ 0004-loader-and-entry.md
│
├─ src/
│  ├─ YamiMod.Core/
│  │  ├─ YamiMod.Core.csproj
│  │  ├─ Identifiers/
│  │  ├─ State/
│  │  ├─ Rules/
│  │  ├─ Commands/
│  │  ├─ Events/
│  │  ├─ Models/
│  │  └─ Diagnostics/
│  │
│  └─ YamiMod.Game/
│     ├─ YamiMod.Game.csproj
│     ├─ Bootstrap/
│     │  ├─ ModEntry.cs
│     │  ├─ ContentRegistration.cs
│     │  ├─ PatchLoader.cs
│     │  └─ GameVersionGuard.cs
│     ├─ Integration/
│     │  └─ Hooks/
│     │     └─ ModelDbAllCharactersPatch.cs
│     ├─ Content/
│     │  ├─ Characters/
│     │  ├─ Cards/
│     │  ├─ Pools/
│     │  ├─ Epochs/
│     │  └─ Relics/
│     ├─ Localization/
│     │  └─ LocManagerInitializePatch.cs
│     ├─ Presentation/
│     ├─ Persistence/
│     ├─ Multiplayer/
│     └─ Debug/
│
├─ assets/
│  ├─ source/
│  └─ runtime/
│     ├─ characters/
│     ├─ cards/
│     ├─ relics/
│     ├─ powers/
│     ├─ keywords/
│     ├─ effects/
│     └─ audio/
│
├─ tests/
│  ├─ YamiMod.Core.Tests/
│  ├─ YamiMod.Content.Tests/
│  └─ scenarios/
│
├─ tools/
│  ├─ YamiMod.ContentMapper/
│  └─ YamiMod.ContentValidator/
│
├─ packaging/
│  ├─ README.md
│  └─ manifest.template
│
└─ artifacts/
   ├─ packages/
   ├─ logs/
   └─ test-results/
```

说明：

- `manifest.template` 只是占位名，最终按加载器要求替换。
- `artifacts/` 不提交 Git。
- `assets/source/` 存原始工程文件，`runtime/` 存游戏实际加载资源。
- 游戏安装路径放本地配置或环境变量，不提交仓库。
- 不在仓库或发布包中附带游戏程序集。

---

## 5. 规则核心目录

```text
YamiMod.Core/
├─ Identifiers/
│  ├─ ContentId.cs
│  ├─ CardInstanceId.cs
│  └─ CombatEntityId.cs
│
├─ State/
│  ├─ YamiCombatState.cs
│  ├─ TurnTriggerState.cs
│  ├─ CombatTriggerState.cs
│  └─ SummonState.cs
│
├─ Rules/
│  ├─ DarknessRules.cs
│  ├─ DarkfallRules.cs
│  ├─ WeaponizationRules.cs
│  ├─ WeaponBonusRules.cs
│  ├─ FlightRules.cs
│  ├─ ExhaustionRules.cs
│  ├─ DebuffTransferRules.cs
│  ├─ SummonRules.cs
│  ├─ DamageRules.cs
│  ├─ CardEffectRunner.cs
│  ├─ TargetSelection.cs
│  ├─ EntryAmbushRules.cs
│  └─ SummonDamageRules.cs
│
├─ Commands/
│  ├─ ChangeDarknessCommand.cs
│  ├─ EnterDarkfallCommand.cs
│  ├─ ExitDarkfallCommand.cs
│  ├─ BeginTurnCommand.cs
│  └─ AdvanceTurnEndCommand.cs
│
├─ Events/
│  ├─ DarknessChangedEvent.cs
│  ├─ DarkfallEnteredEvent.cs
│  ├─ DarkfallExitedEvent.cs
│  └─ FlightConsumedEvent.cs
│
├─ Models/
│  ├─ CardDefinition.cs
│  ├─ CardEffect.cs
│  ├─ CardPlayContext.cs
│  ├─ CardPlayPlan.cs
│  ├─ CardPlayEnvironment.cs
│  ├─ DamageContext.cs
│  ├─ DamageDecision.cs
│  └─ RuleSource.cs
│
└─ Diagnostics/
   ├─ CombatTraceEntry.cs
   └─ RuleInvariantChecker.cs
```

### 5.1 状态模型

下面是**内部模型示例，不是游戏 SDK 类型**：

```csharp
public sealed class YamiCombatState
{
    public int Darkness { get; internal set; }
    public bool IsDarkfall { get; internal set; }

    public int EntryCount { get; internal set; }
    public int ExitCount { get; internal set; }

    public bool ExhaustionPending { get; internal set; }
    public int FlightStacks { get; internal set; }

    public TurnTriggerState Turn { get; } = new();
    public CombatTriggerState Combat { get; } = new();
}
```

注意：

- `Darkness` 不能随意由卡牌赋值。
- `IsDarkfall` 不能简单写成 `Darkness == 10`。
- 暗堕期间黑暗 7、4、1 仍处于暗堕。
- 状态变更必须经过统一规则入口。

### 5.2 不变量

开发模式下自动检查：

```text
0 ≤ Darkness ≤ 10
0 ≤ FlightStacks ≤ 2
同一次入场只能结算一次暗袭
同一次退出只能结算一次退出能力
暗堕中黑暗增长不得生效
退出完成后 Darkness 必须为 0
```

遇到异常时：

- 测试环境直接失败；
- 游戏环境记录详细日志，避免无提示地修正后继续运行。

---

## 6. 游戏适配目录

```text
YamiMod.Game/Integration/
├─ Registration/
│  ├─ CharacterRegistration.cs
│  ├─ CardRegistration.cs
│  ├─ RelicRegistration.cs
│  └─ EventRegistration.cs
│
├─ Combat/
│  ├─ GameCombatAdapter.cs
│  ├─ GameActionAdapter.cs
│  ├─ CardPlayAdapter.cs
│  ├─ DamageAdapter.cs
│  ├─ TurnTimingAdapter.cs
│  └─ SelectionAdapter.cs
│
├─ Hooks/
│  ├─ CardPlayHooks.cs
│  ├─ DamageHooks.cs
│  ├─ TurnHooks.cs
│  └─ CombatLifecycleHooks.cs
│
└─ Compatibility/
   ├─ GameVersionGuard.cs
   └─ DependencyChecks.cs
```

这些是项目自己的文件名，**不是已确认存在的游戏接口**。

### 6.1 接入方式优先级

按以下顺序选择：

1. SDK 明确提供的扩展接口；
2. 游戏本身可继承或注册的模型；
3. 加载器提供的事件；
4. 必要的运行时补丁。

不要一开始就通过补丁接管整个打牌流程。

如果必须使用补丁：

- 集中放在 `Integration/Hooks/`；
- 每个补丁说明目标版本；
- 记录原方法行为假设；
- 配套最小回归测试；
- 防止重复安装和重复触发。

---

## 7. 内容目录

```text
YamiMod.Game/Content/
├─ Characters/
│  └─ YamiCharacter.cs
│
├─ Cards/
│  ├─ Basic/
│  │  ├─ SlashCard.cs
│  │  ├─ DefendCard.cs
│  │  ├─ TransformCard.cs
│  │  └─ RestraintCard.cs
│  ├─ Common/
│  ├─ Uncommon/
│  ├─ Rare/
│  ├─ Tokens/
│  │  └─ WaterBladeTokenCard.cs
│  ├─ Event/
│  └─ Curses/
│
├─ Powers/
│  ├─ DarkfallPower.cs
│  ├─ FlightPower.cs
│  ├─ ExhaustionPower.cs
│  ├─ WeaponizationPower.cs
│  ├─ SelfPower.cs
│  └─ Summons/
│     ├─ ClayDollPower.cs
│     ├─ GiantPower.cs
│     └─ GiantKingPower.cs
│
├─ Relics/
│  ├─ Starter/
│  ├─ Common/
│  ├─ Uncommon/
│  ├─ Rare/
│  └─ Boss/
│
├─ Events/
│  ├─ TaiyakiStallEvent.cs
│  ├─ GoldenDarknessMirrorEvent.cs
│  ├─ LunatiqueWreckEvent.cs
│  ├─ SchoolFestivalEvent.cs
│  └─ NanoLaboratoryEvent.cs
│
└─ Keywords/
   └─ YamiKeywordDefinitions.cs
```

### 7.1 不建议每个机制都建立 Power

有些机制适合用游戏状态显示，有些只需要内部记录。

| 内容 | 推荐方式 |
|---|---|
| 暗堕 | 可见 Power |
| 飞行 | 可见 Power |
| 虚脱 | 可见 Power |
| 已部署能力 | Power 或游戏对应持久效果模型 |
| 黑暗值 | 角色战斗状态＋专用 UI |
| 每回合首次触发标记 | 内部状态 |
| 已应用武装加成的目标记录 | 单次出牌上下文 |
| 入场、退出序号 | 战斗状态 |

**不要同时让 Power 和 `YamiCombatState` 各自维护一份黑暗值。**

---

## 8. 打牌处理设计

凶器化最容易出现“原效果和替换效果一起执行”的问题。

建议先构建打牌计划，再执行。

### 8.1 内部打牌计划

```csharp
public enum CardExecutionMode
{
    Normal,
    Weaponized,
    DarkfallRestraint
}

public sealed record CardPlayPlan(
    CardExecutionMode Mode,
    int CurrentCostSnapshot,
    int? ReplacementDamage,
    bool ExhaustAfterResolution);
```

### 8.2 处理顺序

```text
玩家准备打牌
    ↓
读取当前暗堕状态与卡牌类型
    ↓
判断是否自制例外
    ↓
决定正常 / 凶器化 / 暗堕自制
    ↓
按最终计划进行条件与目标检查
    ↓
确定费用快照
    ↓
确认打出并支付费用
    ↓
建立本次出牌上下文
    ↓
触发原牌类型的打出事件
    ↓
执行正常或替换效果
    ↓
处理消耗 / 弃牌 / 能力部署
    ↓
处理结算后的入场检查
```

实际游戏可能已有固定步骤，适配层需要映射到对应时点，不能直接另起一套不兼容的打牌系统。

### 8.3 自制处理

```text
非暗堕：
    降低黑暗
    获得格挡

暗堕：
    降低黑暗
    不获得格挡
    不触发凶器化
    不自动消耗
```

即使自制在结算中使角色退出，也不能继续补发这张自制原本被抑制的格挡。

---

## 9. 伤害处理设计

### 9.1 伤害必须携带来源

建议至少区分：

```csharp
public enum YamiDamageKind
{
    AttackCard,
    Weaponized,
    EntryAmbush,
    Summon,
    Relic,
    Transferred
}
```

用途：

- 防止凶器化错误吃力量；
- 防止召唤物触发攻击遗物；
- 防止转移伤害形成循环；
- 日志按来源分类统计。

### 9.2 武装加成追踪

每次实际打出攻击牌时创建独立上下文：

```csharp
public sealed class AttackPlayContext
{
    public HashSet<CombatEntityId> WeaponBonusAppliedTargets
        { get; } = new();
}
```

不能使用全局的“本回合已经加过伤害”布尔值。

需要考虑：

- 一张牌多段；
- 一张牌群攻；
- 随机多段；
- 自动重复结算；
- 复制后再次打出。

其中：

> “重复结算算不算新的打出”应遵守游戏原有语义，不能只因为执行了一次伤害函数就新建出牌上下文。

### 9.3 特殊伤害适配风险

以下机制应单独做原型：

| 机制 | 风险 |
|---|---|
| 无视格挡 | 不能误实现成绕过全部减伤 |
| 发槌破挡 | 涉及格挡消耗与生命溢出 |
| 虫洞大师 | 涉及最终生命损失和转移 |
| 空间群攻 | 涉及目标扩展、附带效果与自身收益 |
| 飞行 | 涉及减伤顺序与格挡前检查 |

不要通过“直接修改敌人生命”实现这些效果，否则可能绕过死亡、受击、战斗统计和联机同步。

---

## 10. 回合调度设计

角色规则中的固定阶段，建议由一个调度器负责。

```text
TurnTimingAdapter
    ├─ 回合开始
    ├─ 卡牌完整结算后
    ├─ 回合结束召唤物
    ├─ 回合结束黑暗增长
    ├─ 入场检查
    ├─ 暗堕衰减
    └─ 退出检查
```

### 10.1 不依赖订阅顺序

不要让以下结果取决于遗物获得顺序：

- 先衰减还是先 Darkness 核心；
- 先进入暗堕还是先结算沉沦抽牌；
- 黑暗归零后是否还能吃暗堕加成。

### 10.2 与其他 Mod 的边界

角色内部可以保证自己的效果顺序，但不应假设能控制所有外部 Mod。

需要明确：

- 哪些阶段使用游戏原生优先级；
- 哪些阶段由小暗调度器内部管理；
- 外部效果插入时的兼容策略；
- 不支持的交互是否记录警告。

---

## 11. 内容 ID 与命名

### 11.1 稳定 ID

建议使用命名空间：

```text
yami.character.eve
yami.card.slash
yami.card.defend
yami.card.water_blade
yami.token.water_blade
yami.power.darkfall
yami.power.flight
yami.relic.limiter_earrings
yami.event.taiyaki_stall
```

重点：

- ID 不用中文；
- ID 不使用本地化显示名；
- 改显示名不改 ID；
- 技能水刃与 token 水刃使用不同 ID；
- 发布后修改 ID 需要迁移存档。

### 11.2 本地化

逻辑键示例：

```text
yami.card.slash.name
yami.card.slash.description
yami.card.slash.darkfall_description
yami.keyword.darkfall.name
yami.keyword.darkfall.description
```

具体文件格式采用 SDK 要求。

卡牌数值从模型提供，不在本地化文本中重复维护。

---

## 12. UI 与资源目录

```text
Presentation/
├─ Hud/
│  ├─ DarknessHud.cs
│  └─ DarknessHudViewModel.cs
├─ Cards/
│  ├─ CardPreviewBuilder.cs
│  └─ DarkfallPreviewFormatter.cs
├─ Tooltips/
└─ Effects/
```

### 12.1 黑暗槽

显示：

- 当前黑暗 / 10；
- 当前模式；
- 距离入场；
- 当前暗堕衰减；
- 暗堕中黑暗不能增长提示。

### 12.2 卡牌预览

需要支持：

- 普通效果；
- 暗堕效果；
- 升级前后；
- 凶器化当前伤害；
- 自制例外；
- 已部署能力的暗堕条件变化。

预览计算不得修改真实状态。

建议提供纯查询函数：

```text
PreviewCardEffect(...)
PreviewWeaponizedDamage(...)
PreviewDarknessAfterPlay(...)
```

复杂牌不必预测所有后续触发，但必须避免展示与实际结算相反的核心效果。

### 12.3 资源命名

```text
assets/runtime/cards/slash.png
assets/runtime/cards/water_blade_skill.png
assets/runtime/cards/water_blade_token.png
assets/runtime/powers/darkfall.png
assets/runtime/powers/flight.png
assets/runtime/relics/limiter_earrings.png
```

不要先假设图片尺寸和音频格式，确认 SDK 资源要求后再批量导出。

---

## 13. 存档设计

### 13.1 区分数据生命周期

| 数据 | 生命周期 |
|---|---|
| 角色解锁、设置 | 全局 |
| 牌组、遗物、事件结果 | 一局 |
| 黑暗、暗堕、触发次数 | 一场战斗 |
| 武装目标记录、费用快照 | 一次出牌 |

优先使用游戏原有存档机制，不重复保存引擎已经管理的数据。

### 13.2 自定义存档字段

如游戏支持中途战斗恢复，需要考虑：

```text
schemaVersion
darkness
isDarkfall
entryCount
exitCount
exhaustionPending
turnTriggerState
combatTriggerState
summonStates
```

是否保存飞行等可见状态，取决于游戏是否已自动序列化对应 Power。

**不能既由游戏保存 Power，又由自定义字段恢复一次，造成叠加。**

### 13.3 迁移

预留：

```text
Persistence/
├─ YamiSaveData.cs
├─ YamiSaveAdapter.cs
└─ Migrations/
```

每次结构变更增加版本，不直接猜测旧字段含义。

---

## 14. 联机设计

### 14.1 基本原则

沿用游戏或 SDK 的权威执行模型。

如果游戏使用确定性同步：

- 所有随机数走游戏提供的随机源；
- 不使用本地时间；
- 不使用无序集合遍历决定目标；
- 不让 UI 动画完成时间影响规则。

如果使用权威节点模型：

- 由权威端确认状态变更和选择；
- 其他客户端只展示结果；
- 不自行发明第二套网络协议绕过游戏。

### 14.2 必须同步的选择

- 虫洞转移哪些状态；
- 转移给哪个敌人；
- 虫洞大师目标；
- 检索卡牌；
- 消耗手牌；
- 自我复制目标；
- 变形选项。

### 14.3 稳定对象标识

使用游戏或适配层分配的稳定实例 ID。

不要同步：

- 本地对象引用；
- 内存地址；
- UI 节点路径；
- 本地列表临时索引。

### 14.4 联机校验

开发模式可以比较：

```text
当前回合
黑暗值
暗堕标记
入场次数
退出次数
剩余召唤次数
关键首次触发标记
```

发生不一致时输出双方摘要，便于定位。

---

## 15. 自动化测试

### 15.1 纯规则测试

不启动游戏即可运行：

```text
DarknessRulesTests
DarkfallEntryTests
DarkfallExitTests
WeaponizationTests
WeaponBonusTests
FlightTests
SummonDurationTests
TriggerLimitTests
```

关键用例：

| 用例 | 预期 |
|---|---|
| 黑暗 9，斩击命中后 +1 | 当前牌完成后入场 |
| 暗堕黑暗 7，获得黑暗 +3 | 仍为 7 |
| 暗堕黑暗 2，自制 -2 | 退出，黑暗 0，无自制格挡 |
| 暗堕黑暗 1 | 不获得人形格挡加成 |
| 1 费技能被免费打出，但当前费用仍为 1 | 按约定费用快照计算 5 伤 |
| 同一攻击两次命中同一敌人 | 武装只加第一次 |
| 群攻两个敌人 | 各加一次武装 |
| 10 攻击、6 格挡、1 飞行 | 消耗飞行，剩余 1 格挡 |
| 回合结束黑暗 9→10 | 入场后当次衰减 |
| 第一次退出有两个免虚脱来源 | 只免本次，不储存第二次 |

### 15.2 内容验证

自动检查：

- 基础 4；
- 普通 26；
- 罕见 28；
- 稀有 17；
- 合计 75；
- token 1；
- 事件卡 10；
- 诅咒 2；
- 遗物 14；
- ID 唯一；
- 文本键完整；
- 图片存在；
- 费用合法；
- 升级定义完整。

### 15.3 游戏内集成测试

必须实际运行：

- 原牌效果是否被凶器化完全抑制；
- 能力是否错误部署；
- 卡牌是否正确消耗；
- 伤害是否触发正确遗物；
- 游戏死亡与战斗结束流程；
- 群攻及多段表现；
- 存档恢复；
- 联机一致性。

纯规则测试通过不代表游戏接入已经正确。

---

## 16. 调试工具

```text
Debug/
├─ DebugCommands.cs
├─ TestDeckLoader.cs
├─ CombatTraceRecorder.cs
└─ StateInspector.cs
```

建议提供仅开发模式可用的操作：

```text
设置黑暗值
进入 / 退出暗堕
生成指定卡牌
加载四闭环测试牌组
生成指定遗物
查看触发标记
导出战斗记录
```

调试命令通过开发适配器执行，发布版本默认关闭。

### 16.1 日志格式

推荐 JSON Lines，每行一条事件：

```json
{
  "event": "DarknessChanged",
  "turn": 3,
  "before": 9,
  "after": 10,
  "source": "yami.card.slash",
  "cardPlayId": "play-17"
}
```

建议记录：

- 游戏版本；
- Mod 版本；
- 规则版本；
- 随机种子；
- 卡牌实例；
- 出牌序号；
- 伤害来源；
- 状态前后值。

---

## 17. 构建与发布

### 17.1 本地配置

不提交真实路径：

```json
{
  "gameInstallPath": "YOUR_LOCAL_GAME_PATH",
  "modOutputPath": "YOUR_LOCAL_MOD_PATH"
}
```

加载方式由构建脚本实现，避免机器路径写进源码。

### 17.2 构建流程

```text
恢复依赖
    ↓
编译 Core
    ↓
编译游戏适配项目
    ↓
运行规则测试
    ↓
运行内容验证
    ↓
收集运行资源
    ↓
生成加载器要求的清单
    ↓
输出发布包
```

### 17.3 发布包

实际结构服从加载器，逻辑上应包含：

```text
必要程序集
运行资源
本地化文本
清单
版本说明
依赖说明
许可证与素材声明
```

不得包含：

- 游戏程序集；
- 本地配置；
- 原始美术工程；
- 调试存档；
- 完整开发日志；
- 未授权素材。

角色、立绘、音频与原作素材的发布授权需要单独确认。

---

## 18. 推荐开发顺序

### 阶段一：接入验证

完成：

- 加载器识别项目；
- 日志可用；
- 注册一个占位角色；
- 注册一张测试攻击；
- 注册一张测试技能；
- 可进入战斗。

**验收：可以稳定启动、打牌、结束战斗。**

### 阶段二：核心机制

完成：

- 黑暗值；
- 暗堕；
- 自制；
- 凶器化；
- 虚脱；
- 统一退出；
- 基础黑暗 UI。

**验收：起始 10 张牌可以完整运行。**

### 阶段三：四闭环内容

完成四套测试牌组涉及的卡：

- 突进；
- 解放；
- 爪刃；
- 连斩；
- 闪身；
- 滑翔；
- 屏息；
- 自我；
- 深渊之核；
- 黄金之闇；
- 水刃；
- 水幕；
- 土枪；
- 造物主。

**验收：可以输出四闭环战斗记录。**

### 阶段四：高风险机制原型

完成：

- 飞行；
- 无视格挡；
- 发槌；
- 虫洞；
- 虫洞大师；
- 空间群攻；
- 召唤物；
- 复制与检索。

**验收：特殊结算不会绕过或破坏基础战斗流程。**

### 阶段五：扩充完整卡池

逐批加入卡牌，每批执行：

- 内容数量检查；
- 升级检查；
- 凶器化检查；
- 文本检查；
- 战斗回归。

### 阶段六：存档、联机与表现

- 存档恢复；
- 联机选择同步；
- 状态一致性；
- 动画与音效；
- 性能与兼容性；
- 发布打包。

如果联机接入会影响底层对象 ID 和动作模型，应在阶段二就做最小联机验证，不能一直拖到最后。

---

## 19. 第一版建议提交的文件

第一轮不要创建 75 个空卡牌类。

先完成以下最小集合：

```text
YamiMod.Core/
├─ State/YamiCombatState.cs
├─ Rules/DarknessRules.cs
├─ Rules/DarkfallRules.cs
├─ Rules/WeaponizationRules.cs
├─ Rules/WeaponBonusRules.cs
└─ Models/CardPlayPlan.cs

YamiMod.Game/
├─ Bootstrap/ModEntry.cs
├─ Integration/Combat/GameCombatAdapter.cs
├─ Integration/Combat/CardPlayAdapter.cs
├─ Content/Characters/YamiCharacter.cs
├─ Content/Cards/Basic/SlashCard.cs
├─ Content/Cards/Basic/DefendCard.cs
├─ Content/Cards/Basic/TransformCard.cs
├─ Content/Cards/Basic/RestraintCard.cs
├─ Content/Powers/DarkfallPower.cs
└─ Content/Relics/Starter/LimiterEarringsRelic.cs
```

其中 `ModEntry.cs` 的继承、特性或入口函数，以实际加载器要求为准。

---

## 20. 技术验收清单

### 核心规则

- [ ] 黑暗始终在 0–10。
- [ ] 入场只在正确结算边界发生。
- [ ] 暗堕低黑暗阶段不会获得人形加成。
- [ ] 暗堕不能增长黑暗。
- [ ] 自制没有错误获得格挡。
- [ ] 凶器化没有执行原效果。
- [ ] 能力凶器化不会部署。
- [ ] 退出后剩余技能恢复正常。
- [ ] 虚脱只影响下一次基础抽牌。

### 伤害

- [ ] 武装不重复加到同一目标后续段数。
- [ ] 群攻每个目标各应用一次。
- [ ] 凶器化、召唤物和暗袭不吃力量。
- [ ] 特殊伤害走正确的战斗动作。
- [ ] 虫洞大师不会递归转移。
- [ ] 飞行的消耗与格挡顺序符合文档。

### 内容

- [ ] 75 张角色卡牌数量正确。
- [ ] 所有 ID 唯一。
- [ ] 技能水刃与 token 水刃不冲突。
- [ ] 升级与暗堕预览一致。
- [ ] 事件卡不进入普通奖励池。
- [ ] 资源与本地化键完整。

### 工程

- [ ] 游戏依赖路径不进入仓库。
- [ ] 构建可重复。
- [ ] 日志包含版本和种子。
- [ ] 关键规则可在无游戏环境下测试。
- [ ] 存档无重复恢复。
- [ ] 联机无本地随机和无序目标选择。
- [ ] 发布包不附带游戏程序集或未授权素材。

---

## 21. 最终建议

这个项目最应该先做好的，不是 75 张卡牌类，而是四个基础设施：

1. **统一的黑暗与暗堕状态机；**
2. **可以替换效果而不破坏原游戏流程的打牌适配器；**
3. **能够区分来源、段数和目标的伤害处理；**
4. **可复现、可导出的战斗测试记录。**

这四项稳定以后，大部分卡牌只是组合已有动作。

反过来，如果先逐张写卡、后面再补规则，最容易出现的结果就是：**每张卡都能单独运行，但一进入暗堕、群攻、复制或联机，整套结算开始互相冲突。**