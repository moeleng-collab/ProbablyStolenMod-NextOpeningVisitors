# 调试日志开关

- 需求来源：用户 t246u（2026-12-10）：「现在模组设置界面新增一个调试开关，以后新需求开发阶段，加满调试日志，打开调试日志开关方便 debug，到 release 阶段就可以把调试日志关闭，不输出日志」。同一条消息确认垃圾桶贴边彩虹发光「可以，没问题了」，本需求**不改**该视觉效果。
- 当前状态：**源码已实现**（2026-12-10）。游戏内验收未执行。
- 目标游戏：《Probably Stolen》`0.46D`
- 技术手册：[debug-logging.md](../technical/debug-logging.md)

## 动机

开发新需求时需要尽量多的诊断日志来定位问题；发布（release）后这些日志对玩家没有用，只会让 F8 日志变长。需要一个玩家可见的开关，统一控制这些诊断日志是否写入。

## 行为规格

### 开关

- 位置：官方模组管理齿轮面板，新增分组 **「调试」**（英文 `Debug`），位于现有分组（访客与电话、预测与物品高亮、鉴定与身份提醒、物品与制造、交易与柜台）之后。
- 标签：中文 **「调试日志」**，英文 **「Debug Logging」**；其余语言按既有本地化表补齐。
- 配置键：`feature.DebugLogging`（`ModFeature.DebugLogging = 27`）。
- 默认：**开启**。这是新的设置项，开发阶段需要调试日志可用；玩家可在载入存档前于齿轮面板关闭。
- 保存：与其它功能开关相同，通过官方 `ModHelper.GetConfig` 全局保存，对所有存档生效。官方「恢复默认设置」恢复为开启。
- 生效时机：开关改变后，下一条调试日志即按新值判断；无需重启（DLL 本身更换仍需完整重启游戏）。

### 调试日志与普通日志的区分

| 类别 | 写法 | 受「调试日志」开关控制 |
| --- | --- | --- |
| 调试日志（诊断用） | `DebugLog.Log(...)` | 是：关闭时不写入 |
| 初始化／停用生命周期日志（如 `Initialized: … v1.8.3`、`Disabled: …`） | `Log?.Log(...)` | 否 |
| 失败警告／错误（`Could not …`、`… failed`） | `Log?.Warning(...)` | 否 |
| 历史功能的普通信息日志 | 原样 | 否，不批量改造 |

- 调试日志写入时带前缀 **`[debug] `**，例如 `[debug] Trash exchange highlight cleared: trash content window opened.`，在 F8 日志里可直接辨认。
- 本模组现有日志并非全部是调试日志：警告日志表示失败，生命周期日志用于确认初始化。所以开关只控制走调试入口的日志。

### 已接入调试入口的现有日志（地下交易所／垃圾桶高亮诊断；简易反应堆增强）

1. `Trash exchange highlight (<trigger>): pending=True, inputs=…, exchangeDeliveries=….`
2. `Trash exchange highlight (<trigger>): pending=False, inputs=…, exchangeDeliveries=….`
3. `Trash exchange highlight cleared: <原因>.`
4. `Exchange delivery recorded: … new/stacked item(s); … delivered item(s) tracked in trash.`
5. `Trash exchange highlight shown: silhouette glow, …` 与 `Trash exchange highlight hidden: <原因>.`（含 `hidden: silhouette mask failed (…)`、`hidden: glow node could not be created`）

其它历史日志（访客调度、自动清除来电、鉴定窗口、登记物品等）保持原样。

### 开发与发布流程（面向以后的新需求）

- **开发阶段**：新需求加满调试日志（入口、判定条件、关键状态变化、失败原因），全部通过 `DebugLog.Log` 写入；测试时可打开「调试日志」开关。
- **发布阶段**：发布说明提醒可关闭「调试日志」；关闭后调试日志不输出。默认值保持开启，除非用户另行要求改为关闭。
- 失败警告不走调试入口，保证关闭调试日志后仍能看到真正的错误。

### 非目标

- 不改垃圾桶贴边彩虹发光的视觉效果。
- 不批量改造历史日志。
- 不新增自绘设置窗口；只用官方齿轮面板。
- 不升版本、不打包、不上传、不提交。

## 验收要点

- 规则测试：开关开启时写入一条带 `[debug] ` 前缀的日志；开关关闭时不写入。
- 齿轮面板出现「调试」分组与「调试日志」开关，默认开启，重新启动游戏后保持上次选择。
- 游戏内（未执行）：F8 日志在开关开启时出现 `[debug] Trash exchange highlight …`；关闭并「应用」后不再出现；警告和 `Initialized` 日志仍出现。
