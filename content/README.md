# 内容数据（content/）

本目录是**卡牌、遗物数值的唯一来源**。Markdown 文档只解释规则，不重复维护数字；代码通过生成器读取这里的 JSON，预留在 `tools/YamiMod.ContentValidator`。

---

## 1. 文件

| 文件 | 内容 |
|---|---|
| `cards.json` | 75 张角色卡 + 1 token + 10 事件卡 + 2 诅咒 |
| `relics.json` | 14 件遗物 |
| `README.md` | 本文件：字段与约定 |

---

## 2. 四列数值

所有 `values` 与 `cost` 都是数组，顺序固定：

```text
[ 普通, 强化, 暗堕, 暗堕+ ]
```

| 长度 | 含义 | 适用 |
|---|---|---|
| 2 | 没有独立暗堕版 | 技能、能力、无「暗堕：」词条的攻击 |
| 4 | 有「暗堕：」词条，暗堕值独立 | 带词条的攻击牌 |
| 1 | 不可升级 | 由 `upgradeable: false` 标记 |

长度的区别不是偷懒，而是**编码设计规则**：

- 长度 2 的技能 / 能力 → 暗堕中走凶器化，伤害 = `3 + 当前费用 × 2`，不需要写死；
- 长度 2 的攻击 → 暗堕中吃通用 `+4`，不需要写死；
- 长度 4 的攻击 → 暗堕值替换原值，**不再吃通用 +4**（角色设计 §1.5）。

> 判定顺序：凶器化 > 暗堕词条 > 通用 +4。写数据的人不需要记，校验器会按类型检查。

---

## 3. 字段

### 3.1 顶层

| 字段 | 取值 | 说明 |
|---|---|---|
| `id` | `yami.card.*` / `yami.token.*` / `yami.curse.*` / `yami.relic.*` | 稳定 ID，发布后不可改 |
| `name` | 中文显示名 | 改显示名不改 ID |
| `rarity` | `basic` / `common` / `uncommon` / `rare` / `token` / `event` / `curse` / `starter` / `boss` | 决定卡池与奖励池 |
| `type` | `attack` / `skill` / `power` / `curse` | 凶器化只看这里 |
| `school` | `general` / `blade` / `space` / `creation` / `dark` / `curse` | 只用于分析，不影响结算 |
| `cost` | 数组 | 费用修正写进数组，如「归航」`[1, 0]` |
| `target` | `enemy` / `all` / `self` / `random` / `none` | |
| `mechanics` | 字符串数组 | 行为标签，见 3.3 |
| `hasDarkfallEntry` | `true` / `false` | 暗堕版是否为独立词条；`true` 时暗堕不吃通用 +4 |
| `event` | `yami.event.*` | 仅事件卡，指向所属事件 |
| `upgradeable` | `false` | 不可升级时，数组长度写 1 |
| `notes` | 字符串 | 推导值、待测项 |

### 3.2 数值键

| 键 | 含义 |
|---|---|
| `damage` | 单段伤害 |
| `damagePerDarkness` | 每点黑暗的伤害，字符串如 `"3×黑暗"` |
| `hits` / `hitsPerDarkness` | 段数 / 段数等于黑暗值 |
| `block` | 格挡 |
| `darkness` | 黑暗变化量，负数为降低 |
| `draw` / `discard` | 抽牌 / 弃牌 |
| `flight` / `flightCost` | 飞行获得 / 消耗 |
| `vulnerable` / `weak` / `strength` | 状态层数 / 力量 |
| `heal` / `energy` | 回复 / 能量 |
| `token` | 生成「水刃」token 数 |
| `threshold` / `executeDamage` | 处决阈值 / 达阈值后的伤害 |
| `summonDamage` / `summonTurns` / `turnEndAoe` | 召唤物 |
| `weaponBonus` / `weaponBonusInDarkfall` | 武装加成（普通 / 暗堕） |
| `decay` | 暗堕每回合衰减量 |

> 新增键必须同时补进本文件 §3.2 的词表，否则其他工具无法解释该字段。

### 3.3 机制标签

| 标签 | 含义 |
|---|---|
| `exhaust` | 消耗 |
| `unplayable` | 不可打出（诅咒） |
| `human` | 有「人形：」词条 |
| `ignoreBlock` | 无视格挡 |
| `doubleVsBlock` | 对格挡伤害翻倍 |
| `noStrength` | 不吃力量 |
| `needsDarkfall` / `exitsDarkfall` | 仅暗堕可打 / 打出后退出 |
| `deployedOnly` | 仅已部署时生效 |
| `zeroDarkness` | 结算后黑暗清零 |
| `transferOnHit` / `transferDebuffs` | 转移受击 / 转移负面状态 |
| `aoeThisTurn` / `aoeFirstAttack` | 本回合群攻 / 每回合首次群攻 |

标签只表达**行为**，数值仍从 `values` 读取。

---

## 4. 为什么公式写成字符串

`千刃`、`髪刃乱舞`、`战力质变`、`暗堕·终` 的伤害与黑暗值挂钩，不是固定数。写 `"3×黑暗"` 而不是拆成 `perDarkness: 3`，是为了让非程序员核对设计文档时能一眼看懂。校验器只检查存在性与四列长度，不解析公式。

---

## 5. 加一张卡的流程

1. 在 `cards.json` 追加条目，`id` 按 `docs/content-ids.md` 生成；
2. 数值四列照抄角色设计文档；若有推导值，在 `notes` 写明；
3. 跑 `build/validate-content.ps1`；
4. 数值改动同步设计日志与四列测试表；
5. 不新增第二个数据文件——文本走本地化键，不重复写在这里。

---

## 6. 校验

```powershell
pwsh -File build/validate-content.ps1
```

检查项：

- ID 唯一、格式合法；
- 稀有度数量（4 / 26 / 28 / 17 / 1 / 10 / 2，遗物 1 / 4 / 4 / 4 / 1）；
- 费用在 0–3；
- 四列长度合法，四列只出现在攻击牌上；
- 8.6 测试表的 12 张牌数值与 JSON 一致；
- 事件卡必须挂到合法事件 ID。

任一失败退出码为 1，可直接接进构建流程。
