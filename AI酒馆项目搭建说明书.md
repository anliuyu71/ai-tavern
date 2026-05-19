# AI酒馆项目搭建说明书

## 0. 这份说明书怎么用

这不是概念文档，也不是功能清单，而是一份可以直接照着执行的项目搭建说明书。使用方式要像拼装说明书一样：从前往后做，不跳步，不抢做，不把后面的工作提前。

执行原则只有四条：

1. 一次只做当前步骤
2. 当前步骤没完成，不进入下一步
3. 每一步都要确认“完成结果”
4. 第一版只做能跑通的最小版本，不做额外发挥

这份说明书默认项目目标是：

- 使用 Unity 制作 `2D UI 叙事 + 酒馆静态场景`
- 先跑通“时间推进 -> NPC 出场 -> 事件生成 -> 玩家介入 -> 后果生效 -> 次日变化”
- 类先创建骨架，不在本说明书中要求你一次性写完全部内部逻辑

---

## 1. 总体拼装顺序

整个项目按下面顺序搭建：

1. 创建 Unity 项目
2. 创建目录结构
3. 创建主场景和主界面骨架
4. 创建时间系统骨架
5. 创建 NPC 数据骨架
6. 创建世界状态骨架
7. 创建日程和出场骨架
8. 创建事件系统骨架
9. 创建玩家交互和对话骨架
10. 创建规则判定和后果骨架
11. 创建 AI 接入骨架
12. 创建日志和每日总结骨架

你后面就严格按这个顺序推进。

---

## 2. 阶段一：创建项目底盘

这一阶段目标只有一个：把 Unity 工程搭起来。

## 步骤 1：新建 Unity 项目

你现在要做的事：

- 打开 Unity Hub
- 创建一个新的 2D 项目
- 项目名称可以直接使用 `AITavern` 或 `AI酒馆`
- 选择一个固定的项目位置

你现在不要做的事：

- 不要先导入复杂插件
- 不要先做 AI 接口
- 不要先找角色动画

做完后的结果：

- Unity 项目能够正常打开
- 可以进入一个默认空场景

如果这一步没成功：

- 不要进入后续任何步骤
- 先解决 Unity 版本、项目创建和打开问题

## 步骤 2：创建基础目录

你现在要做的事：

在 `Assets` 下创建以下目录：

```text
Assets/
  Scenes/
  Scripts/
    Core/
    Flow/
    Time/
    World/
    Npc/
    Schedule/
    Event/
    Dialogue/
    Rule/
    Log/
    UI/
    Data/
      World/
      Npc/
      Schedule/
      Event/
      Dialogue/
      Rule/
      Log/
  Resources/
    Configs/
      NPC/
      Events/
      Consequences/
      Facts/
  Prefabs/
    UI/
  Art/
    Backgrounds/
    Portraits/
    UI/
```

做完后的结果：

- 项目目录结构已经固定
- 后续所有脚本和资源都有明确落位

检查标准：

- 不要把脚本直接扔在 `Scripts` 根目录里
- 不要把配置和运行时代码混在一起

## 步骤 3：创建主场景

你现在要做的事：

- 在 `Assets/Scenes/` 下创建场景
- 场景名称建议使用 `MainScene`
- 打开这个场景
- 保存场景

做完后的结果：

- 项目里已经有一个明确的主场景
- 后续所有 UI 和总控对象都放在这个场景里

---

## 3. 阶段二：搭主界面骨架

这一阶段先不管玩法，只把酒馆主界面摆出来。

## 步骤 4：创建 Canvas 和基础 UI 结构

你现在要做的事：

- 在场景里创建 `Canvas`
- 创建 `EventSystem`
- 在 Canvas 下先搭出主界面区域和两个弹窗区域

建议层级结构：

```text
Canvas
  TopBar
  TavernDisplayArea
  EventArea
  NpcArea
  ActionArea
  DialogueArea
  DailySummaryArea
```

这些区域的中文含义如下：

- `TopBar`：顶部状态栏，用来显示日期、时间段、剩余对话次数
- `TavernDisplayArea`：酒馆展示区，用来放酒馆背景和当前在场 NPC 的头像或立绘
- `EventArea`：事件信息区，用来显示主事件、次事件和参与者
- `NpcArea`：NPC 信息区，用来显示当前在场 NPC 列表和 NPC 基础信息
- `ActionArea`：底部操作区，用来放玩家当前时段可选操作按钮
- `DialogueArea`：对话弹窗区，用来进行单聊或插入事件时的对话
- `DailySummaryArea`：每日总结区，用来在一天结束后展示“今日记录”

这些区域的摆放位置如下：

- `TopBar` 放在最上方，横向铺满屏幕
- `ActionArea` 放在最下方，横向铺满屏幕
- `TavernDisplayArea` 放在中间偏左，占最大面积，是主视觉区
- `EventArea` 放在中间偏右的上半部分
- `NpcArea` 放在中间偏右的下半部分
- `DialogueArea` 做成屏幕中央弹窗，默认隐藏
- `DailySummaryArea` 做成全屏遮罩弹窗，默认隐藏

你可以先按下面的版式理解：

```text
---------------------------------------------------------
| TopBar                                                |
---------------------------------------------------------
| TavernDisplayArea          | EventArea                |
|                            |                          |
|                            |--------------------------|
|                            | NpcArea                  |
|                            |                          |
---------------------------------------------------------
| ActionArea                                            |
---------------------------------------------------------

DialogueArea: 居中弹窗，默认隐藏
DailySummaryArea: 全屏遮罩，默认隐藏
```

创建方式建议：

- 先创建 `Canvas`
- 将 `Canvas` 的 `Render Mode` 设为 `Screen Space - Overlay`
- 给 `Canvas` 添加或确认 `Canvas Scaler`
- `UI Scale Mode` 设为 `Scale With Screen Size`
- `Reference Resolution` 设为 `1920 x 1080`
- `Match` 先设为 `0.5`
- 然后在 `Canvas` 下使用 `UI > Panel` 依次创建上面七个区域

说明：

- `DialogueArea` 和 `DailySummaryArea` 前期先隐藏
- 当前阶段只要求把位置和结构搭出来，不要求美化

做完后的结果：

- 你在 Game 视图里已经能看到一个有布局的界面
- 整个场景不是空白页了

## 步骤 5：放入酒馆背景

你现在要做的事：

- 准备一张酒馆背景图，或者先用占位图
- 放到 `Assets/Art/Backgrounds/`
- 在 `TavernDisplayArea` 中显示出来

`TavernDisplayArea` 的职责是：

- 作为酒馆主画面区域
- 承载酒馆背景图
- 后续承载在场 NPC 的头像、立绘或简单站位图

这个区域里第一批先放这些内容：

- `BackgroundImage`
- `NpcVisualRoot`

中文理解：

- `BackgroundImage`：酒馆背景图片
- `NpcVisualRoot`：在场 NPC 视觉节点的父物体，后续 NPC 头像或立绘都挂在这里

创建方式建议：

- 右键 `TavernDisplayArea`
- 创建一个 `UI > Image`，命名为 `BackgroundImage`
- 让它铺满 `TavernDisplayArea`
- 再创建一个空物体或空的 UI 节点，命名为 `NpcVisualRoot`

做完后的结果：

- 画面中间已经有静态酒馆背景
- 项目第一版的主要表现基础已经出现

## 步骤 6：搭顶部状态栏

你现在要做的事：

- 在 `TopBar` 中创建三个文本区域

`TopBar` 的职责是：

- 始终显示当前是第几天
- 始终显示当前时间段
- 始终显示今天还剩几次对话机会

建议 `TopBar` 放在屏幕最上方，横向铺满，作为固定信息栏。

建议内容：

- `DayText`
- `TimeSlotText`
- `TalkQuotaText`

中文对应：

- `DayText`：天数文本，例如“第1天”
- `TimeSlotText`：时间段文本，例如“上午”
- `TalkQuotaText`：剩余对话次数文本，例如“剩余对话 3/3”

创建方式建议：

- 在 `TopBar` 下创建三个文本对象
- 从左到右依次摆放，避免全部挤在一起
- 前期先用普通 Text 或 TextMeshPro 都可以，但项目里最好统一一种文本方案

做完后的结果：

- 顶部已经有“第几天、当前时间段、剩余对话次数”的显示位置

## 步骤 7：搭事件区

你现在要做的事：

- 在 `EventArea` 中创建主事件标题
- 创建主事件摘要文本
- 创建次事件摘要文本
- 创建参与者显示区域

`EventArea` 的职责是：

- 告诉玩家当前酒馆里正在发生什么
- 优先展示主事件
- 补充展示次事件
- 让玩家知道事件涉及哪些 NPC

这个区域建议放在界面右上部分，因为它是主要信息区，但不是主视觉区。

建议命名：

- `MainEventTitleText`
- `MainEventSummaryText`
- `SideEventSummaryText`
- `ParticipantListText`

中文对应：

- `MainEventTitleText`：主事件标题
- `MainEventSummaryText`：主事件摘要
- `SideEventSummaryText`：次事件摘要
- `ParticipantListText`：参与者列表

这个区域里第一批先放这些内容：

- 一个小标题文本，例如“当前事件”
- `MainEventTitleText`
- `MainEventSummaryText`
- `SideEventSummaryText`
- `ParticipantListText`

创建方式建议：

- 先创建事件区标题
- 再从上到下摆放主事件标题、主事件摘要、次事件摘要、参与者列表
- 前期文字区可以先留得宽一些，避免后面频繁改版

做完后的结果：

- 界面中已经有主事件和次事件的展示位置

## 步骤 8：搭 NPC 区

你现在要做的事：

- 在 `NpcArea` 中创建当前在场 NPC 列表区
- 预留 NPC 头像或名字的显示位置

`NpcArea` 的职责是：

- 显示当前酒馆里有哪些 NPC 在场
- 让玩家快速判断可以和谁互动
- 后续在这里展示 NPC 身份、基础标签或简短介绍

这个区域建议放在 `EventArea` 下方，形成“上面看事件，下面看人物”的结构。

建议命名：

- `NpcListContainer`
- `NpcInfoPanel`

中文对应：

- `NpcListContainer`：NPC 列表容器
- `NpcInfoPanel`：NPC 信息面板

这个区域里第一批先放这些内容：

- 一个标题文本，例如“在场人物”
- `NpcListContainer`
- `NpcInfoPanel`

`NpcInfoPanel` 前期可以先只显示：

- NPC 名称
- NPC 身份
- 一句简短标签

创建方式建议：

- `NpcListContainer` 放在左边或上边，用于列出当前在场 NPC 名称
- `NpcInfoPanel` 放在右边或下边，用于显示被选中的 NPC 简介
- 第一版可以先只做名字列表，不必急着做复杂头像卡片

做完后的结果：

- 界面上已经有显示“当前谁在酒馆里”的区域

## 步骤 9：搭底部操作区

你现在要做的事：

- 在 `ActionArea` 中创建五个按钮

`ActionArea` 的职责是：

- 给玩家提供当前时段的主要操作入口
- 让玩家在“观察”“介入”“跳过”之间做选择

这个区域建议放在最下方，横向铺满，按钮从左到右排列。

按钮建议：

- `ObserveMainEventButton`
- `ViewSideEventButton`
- `TalkToNpcButton`
- `JoinEventButton`
- `SkipSlotButton`

中文对应：

- `ObserveMainEventButton`：旁观主事件
- `ViewSideEventButton`：查看次事件
- `TalkToNpcButton`：与某个 NPC 单聊
- `JoinEventButton`：插入当前事件发言
- `SkipSlotButton`：跳过当前时间段

这个区域里第一批先放这些内容：

- 五个操作按钮

创建方式建议：

- 先创建一个横向布局容器，或者手动横向排五个按钮
- 每个按钮文字先直接用中文，避免后面你自己对照半天
- 第一版按钮只要求能看清和能点击，不要求复杂动效

做完后的结果：

- 玩家已经有基本操作入口

## 步骤 10：搭对话区

你现在要做的事：

- 在 `DialogueArea` 中创建对话面板
- 创建文本显示区
- 创建输入框
- 创建提交按钮
- 创建关闭按钮

建议命名：

- `DialogueScrollView`
- `PlayerInputField`
- `SubmitButton`
- `CloseDialogueButton`
- `CurrentTargetNameText`

`DialogueArea` 的职责是：

- 在玩家单聊或插入事件时弹出
- 显示本轮对话内容
- 提供自然语言输入入口

这个区域不要固定在边角，而要做成居中弹窗。原因是它一旦打开，当前操作焦点就转到对话上了。

中文对应：

- `DialogueScrollView`：对话内容滚动区
- `PlayerInputField`：玩家输入框
- `SubmitButton`：提交按钮
- `CloseDialogueButton`：关闭对话按钮
- `CurrentTargetNameText`：当前对话目标名称

这个区域里第一批先放这些内容：

- 面板标题，例如“对话”
- `CurrentTargetNameText`
- `DialogueScrollView`
- `PlayerInputField`
- `SubmitButton`
- `CloseDialogueButton`

创建方式建议：

- `DialogueArea` 先作为半透明遮罩层
- 在它内部再创建一个居中的对话面板
- 所有对话相关控件都放在这个面板内
- 前期先把 `DialogueArea` 设为隐藏，后续点击按钮再打开

## 步骤 10.5：搭每日总结区

你现在要做的事：

- 在 `DailySummaryArea` 中创建每日总结面板
- 创建标题文本
- 创建总结内容显示区
- 创建关闭按钮

`DailySummaryArea` 的职责是：

- 在一天结束时覆盖主界面
- 展示当天发生的重要事件和玩家介入结果
- 帮助玩家理解跨日变化

这个区域要做成全屏遮罩，因为它本质上是“日结算面板”。

建议命名：

- `SummaryTitleText`
- `SummaryContentText`
- `CloseSummaryButton`

中文对应：

- `SummaryTitleText`：总结标题
- `SummaryContentText`：总结内容
- `CloseSummaryButton`：关闭总结按钮

这个区域里第一批先放这些内容：

- 一个居中的总结面板
- `SummaryTitleText`
- `SummaryContentText`
- `CloseSummaryButton`

创建方式建议：

- `DailySummaryArea` 先铺满全屏
- 背景做半透明遮罩
- 中间再创建一个总结框
- 前期先隐藏，等后面一天结束时再打开

做完后的结果：

- 项目里已经有一个可用于后续接入对话的 UI 容器

先不要做的事：

- 不要现在就连 AI
- 不要现在就写复杂对话样式

---

## 4. 阶段三：创建主流程脚本骨架

这一阶段开始创建第一批必须存在的类。

## 步骤 11：创建主流程类

按下面路径创建脚本：

- `Assets/Scripts/Core`：`GameApp`
- `Assets/Scripts/Flow`：`GameLoopController`
- `Assets/Scripts/Time`：`TimeSystem`、`PlayerActionQuota`

这一步只要求：

- 脚本创建出来
- 类名正确
- 文件名和类名一致

这一步先不要做的事：

- 不要急着把全部逻辑写满
- 不要在一个类里把所有功能都塞进去

做完后的结果：

- 项目主流程的四个入口类已经存在

## 步骤 12：创建场景总控对象

你现在要做的事：

- 在 Hierarchy 中创建一个空对象
- 命名为 `GameRoot`
- 将 `GameApp` 挂到 `GameRoot`

做完后的结果：

- 场景里已经有一个明确的总入口对象

说明：

- 后续大部分系统初始化都从这里开始

## 步骤 13：让 GameApp 只负责一件事

你现在要做的事：

先让 `GameApp` 只承担三个职责：

- 初始化系统引用
- 启动新游戏
- 调用主循环入口

此时不要让 `GameApp`：

- 直接控制所有 UI
- 直接处理所有业务
- 自己承担全部系统逻辑

做完后的结果：

- 你已经有一个清晰的启动入口

---

## 5. 阶段四：先打通时间推进

这一步是整个项目的第一条核心主线。

## 步骤 14：定义六个时间段

你现在要做的事：

- 在 `TimeSystem` 中明确六个时间段

顺序固定为：

1. 凌晨
2. 上午
3. 中午
4. 下午
5. 晚上
6. 半夜

做完后的结果：

- 项目里已经有统一的时间段定义

## 步骤 15：让 TimeSystem 能推进时间

你现在要做的事：

先让 `TimeSystem` 具备这些最基础能力：

- 记录当前第几天
- 记录当前时间段
- 推进到下一个时间段
- 判断一天是否结束
- 新一天重置

做完后的结果：

- 时间已经可以从“第 1 天凌晨”一路推进到“第 2 天凌晨”

## 步骤 16：让 PlayerActionQuota 管理每日对话次数

你现在要做的事：

先让 `PlayerActionQuota` 只管理一件事：

- 玩家每天最多 `3` 次对话

它必须能做到：

- 每天开始时重置
- 对话后扣除
- UI 可以读取剩余次数

做完后的结果：

- 对话次数已经有独立系统管理，不会和 UI 写死耦合

## 步骤 17：让 GameLoopController 先跑一个空流程

你现在要做的事：

先在 `GameLoopController` 中建立最小流程骨架：

1. 开始新的一天
2. 进入一个时间段
3. 等待玩家操作或直接跳过
4. 推进到下一个时间段
5. 六个时间段结束后进入下一天

这一步先不需要：

- NPC
- 事件
- 对话

做完后的结果：

- 即使酒馆里什么都没有，时间流程也能自己运转

## 步骤 18：让顶部状态栏接上时间系统

按下面路径创建脚本：

- `Assets/Scripts/UI`：`MainHudView`

你现在要做的事：

- 让 `MainHudView` 显示当前天数
- 显示当前时间段
- 显示剩余对话次数

做完后的结果：

- 点击运行后，你能在界面上看到时间变化

检查标准：

- 时间变化和 UI 变化必须同步
- 新的一天开始时对话次数必须重置

---

## 6. 阶段五：创建 NPC 数据系统

现在才开始碰 NPC，不要提前。

## 步骤 19：创建 NPC 相关类

按下面路径创建脚本：

- `Assets/Scripts/Data/Npc`：`NpcProfileData`
- `Assets/Scripts/Npc`：`NpcRuntimeState`、`NpcManager`

做完后的结果：

- NPC 静态数据类和运行时数据类都已经存在

## 步骤 20：先写六名 NPC 的配置草稿

你现在要做的事：

先整理六名 NPC 的最小配置：

- `NpcId`
- 名称
- 身份
- 性格标签
- 说话风格
- 六时段倾向
- 常见话题

这一步先不要求：

- 长篇人物小传
- 完整对白库
- 复杂数值

做完后的结果：

- 六名 NPC 至少已经有最基本的静态定义

## 步骤 21：把 NPC 配置落成资源

你现在要做的事：

- 将 NPC 配置作为资源保存到 `Assets/Resources/Configs/NPC/`

做完后的结果：

- 项目里已经有可以被加载的 NPC 配置资产

## 步骤 22：让 NpcManager 能拿到六名 NPC

你现在要做的事：

先让 `NpcManager` 完成最小职责：

- 加载 NPC 静态配置
- 为每个 NPC 创建运行时状态
- 提供查询入口

做完后的结果：

- 游戏运行后，可以稳定拿到全部六名 NPC 的数据

---

## 7. 阶段六：创建世界状态系统

这一步决定这个项目是不是“状态驱动”，所以必须认真做。

## 步骤 23：创建世界状态相关类

按下面路径创建脚本：

- `Assets/Scripts/World`：`WorldState`
- `Assets/Scripts/Data/World`：`FactRecord`、`TemporaryStateRecord`、`RumorRecord`

做完后的结果：

- 世界状态容器和三种基础记录类已经存在

## 步骤 24：先只支持三类数据

你现在要做的事：

第一版只先管理：

- 事实
- 短期状态
- 传闻

这一步先不要扩展：

- 好感度
- 复杂数值关系网
- 情绪模拟

做完后的结果：

- 世界状态系统足够支撑当前设计，不会过度膨胀

## 步骤 25：写入初始事实

你现在要做的事：

先录入第一批初始事实，例如：

- 托姆的锄头坏了
- 酒馆木柴库存不足
- 哈德右手旧伤发作
- 尤里克欠下酒钱
- 塞伦持有旧地图碎片
- 北边树林有怪声

做完后的结果：

- 项目开局时，世界不再是空白状态

---

## 8. 阶段七：创建日程和出场系统

从这一步开始，NPC 才真正“活起来”。

## 步骤 26：创建日程相关类

按下面路径创建脚本：

- `Assets/Scripts/Data/Schedule`：`DailySchedule`、`SlotPlan`
- `Assets/Scripts/Schedule`：`SchedulePlanner`、`PresenceResolver`

做完后的结果：

- 每日计划数据结构和出场判定系统骨架已经存在

## 步骤 27：先让 SchedulePlanner 生成基础日程

你现在要做的事：

先不考虑复杂事件，只根据：

- NPC 六时段倾向
- 当前事实
- 当前短期状态

给每个 NPC 生成一天六个时段的基础计划。

做完后的结果：

- 每天开始时，六名 NPC 都有自己的当日安排

## 步骤 28：让 PresenceResolver 计算当前在场 NPC

你现在要做的事：

进入一个时间段时，让系统判断：

- 哪些 NPC 会出现在酒馆
- 哪些 NPC 此时不在

做完后的结果：

- 当前时段的“在场 NPC 名单”已经可以稳定得出

## 步骤 29：让 NPC 区接上出场数据

按下面路径创建脚本：

- `Assets/Scripts/UI`：`NpcRosterView`

你现在要做的事：

- 将当前在场 NPC 显示在右侧名单区

做完后的结果：

- 玩家已经能看到当前酒馆里有哪些人

检查标准：

- 不同时段，名单应该会变化

---

## 9. 阶段八：创建事件系统

当“谁在场”能算出来后，才能做“他们正在发生什么事”。

## 步骤 30：创建事件相关类

按下面路径创建脚本：

- `Assets/Scripts/Data/Event`：`EventTemplateData`、`TavernEventInstance`
- `Assets/Scripts/Event`：`EventDirector`

做完后的结果：

- 事件模板类、事件实例类、事件调度类已经存在

## 步骤 31：先做少量测试事件模板

你现在要做的事：

第一轮只做少量事件模板，不要贪多。建议先做：

- 托姆抱怨农具坏了
- 哈德下工后来喝酒
- 尤里克找人借钱
- 玛蕾恩抱怨库存不足
- 塞伦在角落观察并打听消息

做完后的结果：

- 你已经有最小测试事件集合

## 步骤 32：让 EventDirector 选出主事件和次事件

你现在要做的事：

进入一个时间段时，让 `EventDirector` 按以下信息工作：

- 当前时间段
- 当前在场 NPC
- 当前世界状态
- 事件模板条件

然后输出：

- `1 个主事件`
- `0 到 1 个次事件`

做完后的结果：

- 每个时段都有可展示事件

## 步骤 33：让事件区接上事件数据

按下面路径创建脚本：

- `Assets/Scripts/UI`：`EventPanelView`

你现在要做的事：

- 将主事件摘要显示在界面上
- 将次事件摘要显示在界面上
- 显示当前事件参与者

做完后的结果：

- 项目已经从“有人在场”升级到“有人在做事”

---

## 10. 阶段九：创建交互和对话骨架

现在开始接玩家操作，但先不用真实 AI。

## 步骤 34：创建对话相关类

按下面路径创建脚本：

- `Assets/Scripts/Dialogue`：`DialogueController`
- `Assets/Scripts/Data/Dialogue`：`PlayerIntentParseResult`
- `Assets/Scripts/UI`：`DialoguePanelView`

做完后的结果：

- 对话控制器、解析结果数据类、对话面板脚本已经存在

## 步骤 35：先把按钮点击流程连起来

你现在要做的事：

先让这些按钮能产生正确入口行为：

- `TalkToNpcButton`
- `JoinEventButton`
- `SkipSlotButton`

当前目标：

- 点单聊按钮可以打开对话面板
- 点插入事件按钮可以打开对话面板
- 点跳过按钮可以推进到下一时段

做完后的结果：

- 玩家操作开始真正影响流程

## 步骤 36：先做假输入、假解析、假回复

你现在要做的事：

在没有接 AI 前，先让流程这样跑：

1. 玩家输入一句话
2. 系统生成一个假 `PlayerIntentParseResult`
3. 系统给出一条占位 NPC 回复
4. 消耗一次对话次数

做完后的结果：

- 对话链路已经打通

说明：

- 这一步成功比“模型已经接上”更重要

---

## 11. 阶段十：创建规则判定和后果系统

这一步决定玩家的话是不是能真正改变世界。

## 步骤 37：创建规则相关类

按下面路径创建脚本：

- `Assets/Scripts/Data/Rule`：`ValidationResult`、`ConsequenceTemplateData`
- `Assets/Scripts/Rule`：`RuleValidator`、`ConsequenceResolver`、`EffectApplier`

做完后的结果：

- 判定结果、后果模板、规则系统脚本都已经存在

## 步骤 38：先只支持少量判定项

你现在要做的事：

第一轮先只判断这些内容：

- 对话次数是否足够
- 目标 NPC 是否在场
- 引用事实是否存在
- 请求是否大致符合 NPC 身份

做完后的结果：

- 规则系统先具备最核心的“能拦、能放”的能力

## 步骤 39：先做 2 到 3 条完整后果链

你现在要做的事：

先不要铺很多模板，只先做最小闭环。例如：

- 玩家提醒哈德托姆农具坏了
- 系统判定成立
- 给目标写入一个短期状态或临时计划
- 次日更容易生成修理相关事件

做完后的结果：

- 玩家的输入已经不只是文本，而是会改动世界

---

## 12. 阶段十一：创建 AI 接入骨架

现在才开始接 AI。

## 步骤 40：创建 AI 接入类

按下面路径创建脚本：

- `Assets/Scripts/Dialogue`：`DialogueContextBuilder`、`AiIntentInterpreter`、`AiDialogueGenerator`

做完后的结果：

- AI 上下文构建、意图解析、对白生成的脚本位置已经固定

## 步骤 41：先接结构化意图解析

你现在要做的事：

先只接这一条链：

1. 组装上下文
2. 发送玩家输入
3. 要求 AI 返回结构化结果
4. 转成 `PlayerIntentParseResult`
5. 交给 `RuleValidator`

做完后的结果：

- 模型的第一职责已经明确为“解析”，不是自由发挥

## 步骤 42：再接 NPC 对白生成

你现在要做的事：

只有在意图解析稳定之后，再让 `AiDialogueGenerator` 接管 NPC 回复文本。

做完后的结果：

- NPC 开始具备角色化对白

注意：

- AI 只生成解析结果和对白文本
- AI 不直接修改世界状态

---

## 13. 阶段十二：创建日志和每日总结

最后补反馈层，让玩家能看懂自己的影响。

## 步骤 43：创建日志相关类

按下面路径创建脚本：

- `Assets/Scripts/Log`：`DailyLogSystem`
- `Assets/Scripts/Data/Log`：`PlayerJournalEntry`
- `Assets/Scripts/UI`：`DailySummaryView`

做完后的结果：

- 日志系统、日志记录结构、每日总结界面脚本已经存在

## 步骤 44：先记录最重要的事

你现在要做的事：

日志第一版至少记录：

- 第几天
- 哪个时间段
- 发生了什么主事件
- 玩家是否介入
- 介入是否成功
- 产生了什么新状态或新计划

做完后的结果：

- 每日结束时，玩家可以回看当天变化

## 步骤 45：做每日总结面板

你现在要做的事：

- 在一天结束时弹出 `DailySummaryView`
- 展示当天记录

做完后的结果：

- 跨日反馈终于对玩家可见

---

## 14. 你每做完一阶段都要检查什么

## 阶段一检查

- Unity 项目正常打开
- 目录结构完整
- 主场景已保存

## 阶段二检查

- 主界面骨架完整
- 顶部栏、事件区、NPC 区、操作区、对话区都已存在

## 阶段三检查

- `GameApp`、`GameLoopController`、`TimeSystem`、`PlayerActionQuota` 已创建

## 阶段四检查

- 六时段推进已经能跑
- UI 能显示当前时间和剩余对话次数

## 阶段五检查

- 六名 NPC 数据已存在
- `NpcManager` 能加载和查询 NPC

## 阶段六检查

- 世界状态容器已存在
- 初始事实已录入

## 阶段七检查

- 每天能生成日程
- 每个时段能得出在场 NPC

## 阶段八检查

- 每个时段有主事件
- 事件区能显示内容

## 阶段九检查

- 玩家可以打开对话面板
- 输入一句话后能收到占位回复

## 阶段十检查

- 玩家输入可以触发状态变化
- 次日变化能够体现

## 阶段十一检查

- AI 能稳定输出结构化意图
- NPC 回复可以由 AI 生成

## 阶段十二检查

- 每天结束时有总结面板
- 玩家能看见自己的影响

---

## 15. 这份说明书的执行要求

你后面实际做项目时，建议严格照下面的执行方式：

1. 每天开始前，只看当前要做的 1 到 3 步
2. 当前步骤完成后，在说明书里自己打勾
3. 如果某一步卡住，不要跳去做后面的事
4. 如果要扩展功能，先把当前阶段最小闭环做完

这个项目最容易失败的原因不是技术点太难，而是顺序错了。只要你按这份说明书的顺序，从“底盘 -> 时间 -> NPC -> 世界状态 -> 事件 -> 对话 -> 规则 -> AI -> 日志”往下搭，项目就不会乱。
