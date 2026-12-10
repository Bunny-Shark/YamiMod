# 内容 ID 与命名规范 v0.1

> 配套：技术设计 §11；[内容数据](../content/README.md)
> 状态：**冻结**。发布后修改 ID 需要迁移存档，见 §7。

---

## 1. 语法

```text
yami.<category>.<snake_case>
```

- 全小写 ASCII，只允许 `a-z`、`0-9`、`_`、`.`；
- 不允许中文、空格、连字符、版本号后缀；
- 分段用 `.`，单词用 `_`；
- 显示名与 ID 解耦：**改显示名不改 ID**。

正则（校验器同源）：

```regex
^yami\.(character|card|token|curse|relic|event|power|keyword)\.[a-z][a-z0-9_]*(\.[a-z][a-z0-9_]*)*$
```

---

## 2. 命名空间

| 前缀 | 用途 | 示例 |
|---|---|---|
| `yami.character.*` | 角色 | `yami.character.eve` |
| `yami.card.*` | 全部卡牌（含事件卡） | `yami.card.slash` |
| `yami.token.*` | Token 卡 | `yami.token.water_blade` |
| `yami.curse.*` | 诅咒 | `yami.curse.void` |
| `yami.relic.*` | 遗物 | `yami.relic.limiter_earrings` |
| `yami.event.*` | 事件本体（不是事件卡） | `yami.event.taiyaki_stall` |
| `yami.power.*` | 可见状态 / 能力实体 | `yami.power.darkfall` |
| `yami.keyword.*` | 关键词 | `yami.keyword.darkfall` |

> 事件卡用 `yami.card.*` + `"event": "yami.event.*"` 关联，不占用 `yami.event.*`。

---

## 3. 必须区分的同名内容

| 场景 | 规则 |
|---|---|
| 技能「水刃」 vs Token「水刃」 | `yami.card.water_blade` / `yami.token.water_blade` |
| 卡「黄金之闇」 vs 遗物「金色之闇」 | `yami.card.golden_darkness` / `yami.relic.golden_darkness` |
| 卡「深渊之核」 vs 事件「镜中的金色之闇」 | 各自独立 ID，不复用 |

任何一个显示名重复的内容，ID 必须能区分；ID 重复视为构建失败。

---

## 4. 固定清单

### 4.1 角色

```text
yami.character.eve
```

### 4.2 遗物（14）

```text
yami.relic.limiter_earrings     起始
yami.relic.taiyaki              普通
yami.relic.bookmark             普通
yami.relic.black_cat_charm      普通
yami.relic.nano_fist            普通
yami.relic.nano_repair          罕见
yami.relic.spaceship_key        罕见
yami.relic.weapon_amplifier     罕见
yami.relic.second_persona       罕见
yami.relic.golden_darkness      稀有
yami.relic.limiter_release      稀有
yami.relic.planetary_armor      稀有
yami.relic.lunatique            稀有
yami.relic.darkness_core        Boss
```

### 4.3 事件（5）

```text
yami.event.taiyaki_stall
yami.event.golden_darkness_mirror
yami.event.lunatique_wreck
yami.event.school_festival
yami.event.nano_lab
```

### 4.4 可见 Power

```text
yami.power.darkfall             暗堕
yami.power.flight               飞行
yami.power.exhaustion           虚脱
yami.power.weaponization        凶器化（提示用）
yami.power.self                 自我
yami.power.darkness_core        Darkness 核心
yami.power.summon.clay_doll     土偶
yami.power.summon.giant         巨人
yami.power.summon.giant_king    巨人王
```

### 4.5 关键词

```text
yami.keyword.darkfall           暗堕
yami.keyword.human              人形
yami.keyword.weapon             凶器
yami.keyword.flight             飞行
yami.keyword.wormhole           虫洞
yami.keyword.creation           造物
```

> 卡牌与遗物的完整 ID 列表以 `content/cards.json`、`content/relics.json` 为准，本文档不再重复维护。

---

## 5. 本地化键

由内容 ID 直接派生，禁止手写第二套：

```text
yami.card.slash.name
yami.card.slash.description
yami.card.slash.upgraded_description
yami.card.slash.darkfall_description
yami.card.slash.darkfall_upgraded_description

yami.keyword.darkfall.name
yami.keyword.darkfall.description
```

规则：

- 数值不写进文本，文本用占位符（`{damage}`、`{block}`），由模型填充；
- 暗堕文本只在卡牌有 4 列数值时提供；
- 缺失键由校验器报错，不在运行时回退到空字符串。

---

## 6. 运行时 ID

| 类型 | 用途 | 规则 |
|---|---|---|
| `ContentId` | 内容定义 | 即本文档的 ID |
| `CardInstanceId` | 牌库中的一张具体牌 | 由适配层分配，进入存档，不跨局复用 |
| `CombatEntityId` | 战斗中的实体 | 单场战斗内稳定，联机同步只同步它 |

**禁止**把对象引用、内存地址、UI 节点路径或列表下标当 ID 同步（技术设计 §14.3）。

---

## 7. 迁移

- 发布后修改任何 ID 都需要存档迁移，且旧 ID 保留为别名至少一个大版本；
- 存档里记录 `rulesVersion` 与 `contentVersion`，二者独立；
- 删除内容不删别名，只标记 `deprecated`。

---

## 8. 校验

`build/validate-content.ps1` 检查：

- 正则匹配；
- 全局唯一（跨 cards / relics / events）；
- `event` 字段指向已定义事件；
- 每个 ID 能派生完整的本地化键集合。

ID 不合规时构建失败，不允许"先跑起来再改"。
