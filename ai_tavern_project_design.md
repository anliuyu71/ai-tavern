# AI酒馆项目设计文档

## 1. 项目定位

### 1.1 项目名称
中世纪奇幻 AI 酒馆观察模拟

### 1.2 项目目标
使用 Unity 构建一个以“日常观察模拟”为核心的 AI 试验项目。玩家扮演低介入观察者，在酒馆中旁观 NPC 的日常活动、冲突、协作与信息流动，并可在有限次数内通过自然语言介入对话，影响 NPC 在下一日或后续几日的行程与事件发展。

### 1.3 体验目标
- 强调“观察一个会运转的小型社会”。
- 玩家不是传统主角，而是有限度影响酒馆生态的旁观者。
- 不使用“好感度”作为主要驱动，而使用“事实状态”“短期计划”“传闻”“日程变化”来体现影响。
- AI 主要承担自然语言理解与对白生成，游戏逻辑由规则系统控制。

### 1.4 第一版表现形式建议
第一版优先采用 `2D UI叙事 + 酒馆静态场景展示`，而不是完整 `2D俯视角`。

原因如下：
- 当前项目核心难点是时间推进、NPC 排班、事件生成、自然语言介入与跨日后果。
- 若直接做俯视角，会额外引入移动、寻路、动画、交互区域、表现同步等负担。
- 先让逻辑跑通，再升级表现层，更适合第一次将 AI 接入 Unity。

## 2. 核心规则

### 2.1 时间系统
游戏以“天”为单位推进，每天分为六个时间段：
- 凌晨
- 上午
- 中午
- 下午
- 晚上
- 半夜

### 2.2 玩家在每个时间段的可选行为
- 旁观主事件
- 查看次事件
- 与某个在场 NPC 单独对话
- 插入当前主事件或次事件进行发言
- 跳过当前时间段

### 2.3 玩家对话限制
- 玩家每天最多只能进行 `3 次对话`。
- “一次对话”定义为：
  - 主动与某个 NPC 单聊一次，或
  - 主动插入一个事件并完成一轮交流
- 一次对话内部可以允许 `1 到 3 轮` 自然语言来回，但整体只消耗 `1 次对话额度`。
- 旁观不消耗对话额度。
- 跳过当前时间段不消耗对话额度。
- 当日对话额度耗尽后，玩家只能旁观或跳过。

### 2.4 每个时间段的事件规模
- `1 个主事件`
- `0 到 1 个次事件`

主事件优先展示，次事件作为补充氛围或备用互动点。

## 3. NPC 设定

### 3.1 六名 NPC
- 酒馆老板 `玛蕾恩`
- 樵夫 `布伦`
- 铁匠 `哈德`
- 赌徒 `尤里克`
- 落魄冒险者 `塞伦`
- 农民 `托姆`

### 3.2 NPC 设计原则
每个 NPC 应包含以下维度：
- 固定身份
- 性格标签
- 说话风格
- 职业职责
- 基础日程倾向
- 常见问题类型
- 已知事实集合
- 当前短期状态集合

### 3.3 日程倾向表

| NPC | 凌晨 | 上午 | 中午 | 下午 | 晚上 | 半夜 |
|---|---|---|---|---|---|---|
| 玛蕾恩 | 中，在后厨/清点库存 | 高，在前厅营业 | 高，在前厅控场 | 高，在前厅/后厨之间 | 高，最活跃 | 中，查账或去酒窖 |
| 布伦 | 无，在林外或家中休息 | 低，多数不在 | 中，短暂停留吃饭或送柴 | 低，多数在外 | 高，喝酒休息 | 低，喝完就走 |
| 哈德 | 无，在家或铁匠铺 | 无，固定工作 | 低，偶尔来谈活/拿饭 | 低，偶尔交货后离开 | 高，下工后常来 | 无，极少出现 |
| 尤里克 | 低，宿醉或不见人 | 低，偶尔晚起出现 | 中，开始活跃 | 高，常在找人说话 | 高，最活跃 | 中，可能赖着不走 |
| 塞伦 | 中，夜归或失眠独坐 | 低，多半睡着或缺席 | 低，偶尔出现 | 低，不固定 | 高，常在角落观察 | 中，容易触发秘密事件 |
| 托姆 | 无，在家或田里 | 中，办事/抱怨近况 | 中，歇脚吃饭 | 低，多在田里 | 中，偶尔来喝一杯 | 无，几乎不在 |

## 4. 世界状态设计

### 4.1 设计原则
本项目不使用“好感度”作为核心数值，而使用以下信息来驱动剧情与行为：
- 事实
- 短期状态
- 临时计划
- 传闻
- 已发生事件记录

### 4.2 事实示例
- 托姆的锄头坏了
- 酒馆木柴库存不足
- 哈德右手旧伤发作
- 尤里克欠下酒钱
- 塞伦持有旧地图碎片
- 北边树林有怪声

### 4.3 短期状态示例
- `接了委托`
- `工具损坏`
- `喝醉`
- `缺钱`
- `身体不适`
- `想打听消息`
- `回避某人`
- `等待结果`

### 4.4 短期状态对日程的影响
- `接了委托`：优先生成外出或工作型日程
- `工具损坏`：更容易在上午或中午进入酒馆求助
- `喝醉`：次日上午出场率下降
- `缺钱`：更容易主动与他人搭话、接零活或卖消息
- `身体不适`：出场率下降且更容易拒绝请求
- `回避某人`：若目标在场，则降低共同出场概率
- `等待结果`：更容易在特定时段出现并询问进展

## 5. MVP 核心玩法循环

### 5.1 日循环
1. 进入新的一天
2. 根据 NPC 日程倾向与当前世界状态生成当日基础行程
3. 进入某个时间段
4. 决定当前时段出现在酒馆的 NPC
5. 选择 `1 个主事件 + 0 到 1 个次事件`
6. 玩家选择旁观、对话、插入事件或跳过
7. 若玩家介入，则执行自然语言解析与规则判定
8. 更新世界状态、NPC 状态与未来日程
9. 推进到下一个时间段
10. 一天结束后输出“今日记录”

### 5.2 核心乐趣
- 观察符合人设的日常互动
- 在有限次数内通过语言做小幅干预
- 几天后看到自己话语带来的延迟后果
- 通过事实传播而不是数值反馈感知世界变化

## 6. 玩家自然语言介入设计

### 6.1 架构原则
AI 只负责：
- 理解玩家说了什么
- 生成 NPC 的对白表达

规则系统负责：
- 判断这句话是否成立
- 决定是否产生后果
- 决定后果如何影响未来几天的行程与事件

### 6.2 处理流程
1. 玩家输入自然语言
2. 系统收集最小上下文
3. AI 将输入解析为结构化意图
4. 规则系统验证意图是否合法
5. 若匹配后果模板，则应用结果
6. 写回世界状态、短期状态、计划和事件记录

### 6.3 输入时需要提供的上下文
- 当前天数
- 当前时间段
- 当前在场 NPC
- 当前主事件摘要
- 当前次事件摘要
- 最近 1 到 3 天的重要事实
- 目标 NPC 的职业、人设、短期状态

### 6.4 结构化意图格式建议
```json
{
  "speech_act": "suggest",
  "target_npc": "哈德",
  "related_npcs": ["托姆"],
  "topic": "修理农具",
  "referenced_facts": ["托姆_锄头损坏"],
  "requested_effect": "让哈德去帮托姆修锄头",
  "time_scope": "next_day",
  "confidence": 0.89
}
```

### 6.5 speech_act 类型建议
- `inform`
- `suggest`
- `request`
- `warn`
- `ask`
- `mediate`
- `accuse`
- `encourage`
- `redirect`

### 6.6 规则验证项
- 对话额度检查
- 目标是否在场
- 引用事实是否存在
- 行为是否符合角色职责
- 时间是否可行
- 当前状态是否冲突
- 是否匹配后果模板

### 6.7 判定结果类型
- `accepted`：成立并立刻写入后果
- `deferred`：成立但改写为次日或后续计划
- `partial`：部分成立，只影响对白或轻微状态
- `rejected`：不成立，仅返回拒绝或无效对白

## 7. 顶层架构设计

### 7.1 架构目标
项目应采用“规则系统主导，AI 服务于内容生成”的架构，避免把核心逻辑全部交给模型。整体推荐采用以下分层：
- 展示层
- 流程控制层
- 模拟层
- AI 接入层
- 数据层

### 7.2 分层说明

#### 展示层
负责界面、文字、角色立绘、日志展示和玩家输入。

#### 流程控制层
负责游戏日循环、时间段推进、玩家操作入口与各系统调度。

#### 模拟层
负责 NPC 日程规划、事件生成、世界状态维护、规则判定和后果落地。

#### AI 接入层
负责向模型发送上下文，获得结构化意图或对白结果。

#### 数据层
负责配置 NPC 资料、事件模板、规则模板、对白风格以及运行时存档数据。

## 8. 类与功能模块设计

以下设计以“先能做 MVP，再逐步扩展”为原则。

### 8.1 游戏总控

#### `GameApp`
职责：
- 初始化全局系统
- 加载静态配置
- 创建运行时世界
- 启动游戏主循环

关键功能：
- `Initialize()`
- `StartNewGame()`
- `LoadGame()`
- `Shutdown()`

#### `GameLoopController`
职责：
- 管理“天”和“时间段”的主流程
- 在各系统间调度顺序
- 处理玩家操作入口

关键功能：
- `StartDay()`
- `EnterTimeSlot()`
- `ResolveTimeSlot()`
- `EndDay()`
- `SkipCurrentTimeSlot()`

### 8.2 时间系统

#### `TimeSystem`
职责：
- 维护当前天数
- 维护当前时间段
- 提供时间推进接口

关键功能：
- `GetCurrentDay()`
- `GetCurrentSlot()`
- `AdvanceSlot()`
- `IsEndOfDay()`
- `ResetForNewDay()`

#### `PlayerActionQuota`
职责：
- 记录玩家当日剩余对话次数
- 校验是否还能进入对话

关键功能：
- `ResetDailyQuota()`
- `CanTalk()`
- `ConsumeTalkQuota()`
- `GetRemainingTalkCount()`

### 8.3 世界状态系统

#### `WorldState`
职责：
- 存储当前世界中的事实、短期状态、计划、传闻、已完成事件
- 作为核心运行时数据中心

关键功能：
- `AddFact()`
- `RemoveFact()`
- `HasFact()`
- `AddRumor()`
- `AddResolvedEvent()`
- `TickTemporaryStates()`

#### `FactRecord`
职责：
- 表示一个具体事实

字段建议：
- `FactId`
- `Description`
- `RelatedNpcIds`
- `CreatedDay`
- `SourceType`
- `IsPublic`

#### `TemporaryStateRecord`
职责：
- 表示一个持续若干天或若干时段的短期状态

字段建议：
- `StateId`
- `OwnerNpcId`
- `DurationInDays`
- `ExpireDay`
- `Payload`

#### `RumorRecord`
职责：
- 表示一个可被传播、可影响对白的消息

字段建议：
- `RumorId`
- `Content`
- `KnownByNpcIds`
- `Credibility`

### 8.4 NPC 系统

#### `NpcProfileData`
职责：
- 存储 NPC 静态配置

字段建议：
- `NpcId`
- `DisplayName`
- `RoleType`
- `PersonalityTags`
- `SpeechStyle`
- `OccupationTags`
- `SlotPreferences`
- `DefaultIntents`
- `CommonTopics`

建议作为 `ScriptableObject` 或外部 JSON 配置。

#### `NpcRuntimeState`
职责：
- 存储 NPC 运行时状态

字段建议：
- `NpcId`
- `KnownFacts`
- `TemporaryStates`
- `CurrentIntent`
- `CurrentLocation`
- `TodaySchedule`

#### `NpcManager`
职责：
- 管理所有 NPC 的运行时状态
- 提供 NPC 查询和批量更新入口

关键功能：
- `GetNpcProfile()`
- `GetNpcRuntimeState()`
- `ApplyTemporaryState()`
- `UpdateNpcKnowledge()`

### 8.5 日程与出场系统

#### `SchedulePlanner`
职责：
- 根据 NPC 固定倾向、世界状态、短期状态生成每日基础日程

关键功能：
- `BuildDailySchedules()`
- `BuildScheduleForNpc()`
- `ApplyWorldStateModifiers()`

#### `DailySchedule`
职责：
- 表示某个 NPC 一整天六个时段的安排

字段建议：
- `NpcId`
- `SlotPlans`

#### `SlotPlan`
职责：
- 表示某 NPC 在一个时间段中的计划

字段建议：
- `TimeSlot`
- `IntentType`
- `TargetLocation`
- `ReasonTags`

#### `PresenceResolver`
职责：
- 决定某个时间段有哪些 NPC 实际出现在酒馆
- 处理“回避某人”“执行委托”“疲劳”等修正

关键功能：
- `ResolvePresentNpcs()`
- `ShouldNpcAppearInTavern()`

### 8.6 事件系统

#### `EventTemplateData`
职责：
- 存储事件模板的静态配置

字段建议：
- `EventId`
- `Priority`
- `RequiredNpcIds`
- `RequiredFacts`
- `ForbiddenStates`
- `AllowedSlots`
- `EventType`
- `CanPlayerJoin`
- `PossibleConsequences`

#### `EventDirector`
职责：
- 从候选事件中选出主事件和次事件
- 保证事件与当前世界状态一致

关键功能：
- `BuildCandidateEvents()`
- `SelectMainEvent()`
- `SelectSideEvent()`

#### `TavernEventInstance`
职责：
- 表示当前时段实际生成的事件

字段建议：
- `EventId`
- `Participants`
- `Summary`
- `Status`
- `GeneratedDialogSeed`

### 8.7 对话与 AI 输入解释系统

#### `DialogueController`
职责：
- 管理当前事件对白流程
- 接收玩家自然语言输入
- 向 AI 服务发起请求
- 驱动 UI 展示

关键功能：
- `StartNpcConversation()`
- `StartEventIntervention()`
- `SubmitPlayerText()`
- `ShowNpcReply()`

#### `DialogueContextBuilder`
职责：
- 收集 AI 所需最小上下文
- 生成结构化请求载荷

关键功能：
- `BuildIntentParseContext()`
- `BuildNpcReplyContext()`

#### `AiIntentInterpreter`
职责：
- 将玩家输入解析为结构化意图

关键功能：
- `ParsePlayerInputAsync()`

输出对象：
- `PlayerIntentParseResult`

#### `PlayerIntentParseResult`
职责：
- 表示 AI 对玩家输入的结构化解析结果

字段建议：
- `SpeechAct`
- `TargetNpcId`
- `RelatedNpcIds`
- `Topic`
- `ReferencedFacts`
- `RequestedEffect`
- `TimeScope`
- `Confidence`

#### `AiDialogueGenerator`
职责：
- 根据角色人设、当前事件、判定结果生成 NPC 对白

关键功能：
- `GenerateNpcReplyAsync()`
- `GenerateEventDialogueAsync()`

### 8.8 规则判定与后果系统

#### `RuleValidator`
职责：
- 对玩家结构化意图进行合法性检查

关键功能：
- `ValidateIntent()`

子检查建议拆分为：
- `QuotaCheck`
- `PresenceCheck`
- `FactCheck`
- `OccupationCheck`
- `TimeFeasibilityCheck`
- `ConflictStateCheck`
- `ConsequenceTemplateCheck`

#### `ValidationResult`
职责：
- 表示规则验证结果

字段建议：
- `ResultType`
- `Reason`
- `MatchedTemplateId`
- `SuggestedTimeScope`

#### `ConsequenceTemplateData`
职责：
- 存储一个可复用的后果模板

字段建议：
- `TemplateId`
- `TriggerSpeechActs`
- `RequiredTargetRole`
- `RequiredFacts`
- `ResultEffects`
- `ScheduleModifiers`
- `FollowupEventIds`

#### `ConsequenceResolver`
职责：
- 根据判定结果选择并执行后果模板

关键功能：
- `ResolveConsequences()`
- `BuildAppliedEffects()`

#### `EffectApplier`
职责：
- 将后果实际写入世界状态和 NPC 运行时状态

关键功能：
- `ApplyFacts()`
- `ApplyTemporaryStates()`
- `ApplyScheduleChanges()`
- `RegisterFollowupEvents()`

### 8.9 日志与反馈系统

#### `DailyLogSystem`
职责：
- 记录一天内发生的重要事件
- 在一天结束时生成“今日记录”

关键功能：
- `AppendLog()`
- `BuildDailySummary()`

#### `PlayerJournalEntry`
职责：
- 表示一条玩家可回看的酒馆记录

字段建议：
- `Day`
- `TimeSlot`
- `Headline`
- `Body`
- `RelatedNpcIds`

### 8.10 UI 模块

#### `MainHudView`
职责：
- 显示当前天数、时间段、剩余对话次数、当前在场 NPC

#### `EventPanelView`
职责：
- 显示主事件与次事件摘要

#### `DialoguePanelView`
职责：
- 显示当前对话内容
- 提供自然语言输入框

#### `NpcRosterView`
职责：
- 显示当前在场 NPC 与基础身份信息

#### `DailySummaryView`
职责：
- 在每日结束时展示当日记录

## 9. 核心数据流

### 9.1 正常时间段数据流
1. `GameLoopController` 进入某个时间段
2. `PresenceResolver` 计算在场 NPC
3. `EventDirector` 选择主事件和次事件
4. UI 展示当前事件
5. 玩家选择旁观、对话或跳过
6. 若跳过，直接推进时间
7. 若对话，先由 `PlayerActionQuota` 检查额度
8. `DialogueController` 接收玩家输入
9. `DialogueContextBuilder` 组装上下文
10. `AiIntentInterpreter` 解析结构化意图
11. `RuleValidator` 验证是否合法
12. `ConsequenceResolver` 解析可用后果
13. `EffectApplier` 写入世界状态
14. `AiDialogueGenerator` 生成 NPC 回复
15. `DailyLogSystem` 记录结果
16. 结束当前时段并推进

### 9.2 跨日后果数据流
1. 玩家在第 N 天制造一个有效建议
2. `EffectApplier` 写入临时状态与未来计划
3. 第 N+1 天 `SchedulePlanner` 读取这些状态
4. 对目标 NPC 的日程作出修正
5. `EventDirector` 根据新状态生成跟进事件
6. 玩家在第 N+2 天或第 N+3 天看到回响

## 10. 推荐开发顺序

### 第一阶段：纯规则原型
- 完成 `TimeSystem`
- 完成 `PlayerActionQuota`
- 完成 `NpcProfileData`
- 完成 `WorldState`
- 完成 `SchedulePlanner`
- 完成 `PresenceResolver`
- 完成 `EventDirector`
- 完成简单文本 UI

目标：
不接 AI，仅靠假数据验证“六时段 + 六 NPC + 事件生成”是否成立。

### 第二阶段：自然语言介入原型
- 接入 `DialogueController`
- 完成 `DialogueContextBuilder`
- 完成 `AiIntentInterpreter`
- 完成 `RuleValidator`
- 完成 `ConsequenceResolver`
- 完成 `EffectApplier`

目标：
让玩家的话能够稳定转成结构化意图，并影响次日或后续几日安排。

### 第三阶段：对白表现与日志
- 完成 `AiDialogueGenerator`
- 完成 `DailyLogSystem`
- 完成 `DailySummaryView`

目标：
让系统不只是“能判定”，而是“像一个有生命感的酒馆”。

### 第四阶段：扩展与优化
- 丰富后果模板
- 增加传闻传播
- 增加隐藏事件链
- 增加存档
- 评估是否升级为 2D 俯视角表现

## 11. 首版边界建议

为防止项目失控，第一版建议严格限制：
- 仅 1 个酒馆主场景
- 仅 6 个 NPC
- 仅 20 到 30 个事件模板
- 仅 10 到 20 个后果模板
- 玩家每天最多 3 次对话，不开放无限自由交流
- AI 不直接写世界状态，只输出结构化解释和对白文本

## 12. 后续文档建议

在本设计文档基础上，下一步适合继续补充两份内容：
- `后果模板表`：列出每种自然语言介入可触发的规则模板
- `Unity 实施文档`：细化脚本目录、ScriptableObject 配置结构、AI 接口封装方式、存档结构与阶段性开发任务

