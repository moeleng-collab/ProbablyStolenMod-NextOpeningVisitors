# 技术手册：调试日志开关

- 状态：**源码已按本手册实现**（2026-12-10，t246u）。游戏内验收未执行。
- 功能说明：[debug-logging.md](../features/debug-logging.md)
- 游戏：`0.46D`

## 模块划分

| 模块 | 职责 | 文件 |
| --- | --- | --- |
| 纯规则／门控 | 判断是否写入、加 `[debug] ` 前缀、通过注入的输出端写出；不碰 Unity／游戏类型，可测 | `src/DebugLogRules.cs`（新增） |
| 游戏入口 | `DebugLog.Log`：读取开关当前值，输出到 `NextOpeningVisitorsMod.Log` | `src/DebugLog.cs`（新增） |
| 开关 | `ModFeature.DebugLogging = 27`，新分组 `ui.groupDebug`，默认开启 | `FeatureSettingsState.cs`、`FeatureSettings.cs`、`FeatureSettingsLocalization.cs` |
| 接入 | 地下交易所／垃圾桶高亮的 5 处诊断 `Log` 改走 `DebugLog.Log`；简易反应堆增强全程走 `DebugLog.Log` | `UndergroundExchangeAdapter.cs`、`MakeshiftReactorAdapter.cs` |
| 测试 | 门控开／关、前缀、开关默认值与目录 | `tests/DebugLogRulesTests.cs`（新增）、`RulesTests.cs`、`LockForSaleRulesTests.cs` |

## 开关登记

- `ModFeature` 追加 `DebugLogging = 27`；`FeatureCatalog.All` 追加该项（默认开启，`FeatureSettingsState` 构造时 `SetAll(true)`）。
- `FeatureSettings.Groups` 追加 `("ui.groupDebug", new[] { ModFeature.DebugLogging })`，排在 `ui.groupTrade` 之后。登记循环对每项调用 `config.Define(GlobalFeatureSettings.Key(feature), defaultValue: true, section, label)`，所以键为 `feature.DebugLogging`，默认开启，持久化方式与其它开关一致。
- `ApplyFeature` 不为调试日志增加分支：门控每次写日志时直接读取当前值，不需要启停宿主。
- 本地化：`ui.groupDebug` 与 `feature.DebugLogging` 在 11 个语言表中补齐；缺失时回退英文。
- 不用 `FeatureSettings.IsEnabled`（它与 `_active` 相与）：停用模组时也不应把“开关值”和“模组是否启用”混在一起。调试门控读取 `_state.IsEnabled(ModFeature.DebugLogging)`，即开关本身的值（`FeatureSettings.IsDebugLoggingSettingOn()`）。

## 调试日志入口

纯规则 `DebugLogRules`：

```csharp
internal const string Prefix = "[debug] ";
internal static bool ShouldWrite(bool debugLoggingOn) => debugLoggingOn;
internal static string Format(string message) =>
    message != null && message.StartsWith(Prefix, StringComparison.Ordinal) ? message : Prefix + message;
internal static bool TryWrite(bool debugLoggingOn, string message, Action<string>? sink)
// 关闭 → 返回 false，不调用 sink；开启 → sink(Format(message))，返回 true
```

游戏入口 `DebugLog`：

```csharp
internal static void Log(string message) =>
    DebugLogRules.TryWrite(FeatureSettings.IsDebugLoggingSettingOn(), message,
        text => NextOpeningVisitorsMod.Log?.Log(text));
internal static void Log(Func<string> messageFactory) // 关闭时不计算字符串
```

- 前缀只加一次；已带前缀的消息不重复加。
- 新代码一律用 `DebugLog.Log`；失败警告继续用 `NextOpeningVisitorsMod.Log?.Warning`。

## 接入的现有诊断日志（UndergroundExchangeAdapter）

| 位置 | 原文 |
| --- | --- |
| `EvaluateTrashHighlight` | `Trash exchange highlight (<trigger>): pending=True, …` |
| `EvaluateTrashHighlight` | `Trash exchange highlight (<trigger>): pending=False, …` |
| `ClearHighlight(reason)` | `Trash exchange highlight cleared: <reason>.` |
| `RecordTrashAfterTransfer` | `Exchange delivery recorded: …` |
| `TrashExchangeFrameHost.LogVisualState` | `Trash exchange highlight <shown/hidden: …>.` |

这 5 处由 `NextOpeningVisitorsMod.Log?.Log(...)` 改为 `DebugLog.Log(...)`。同文件的 `Warning` 调用（评估失败、快照失败、保存／读取交付记录失败、tick 失败、无限兑换回退等）不改。

`LogVisualState` 在调用前更新 `_lastVisualState`，开关关闭期间也记录状态字符串，因此重新打开开关后不会补写旧状态，只在下一次状态变化时写。

## 开关关闭与禁用模组

- 开关关闭：调试日志不写入；功能行为不变。
- 模组禁用：官方加载器不运行模组代码；不额外处理。

## 验收分层

1. 规则测试：`TryWrite` 开启写入 1 条并带前缀；关闭写入 0 条；前缀不重复；`DebugLogging = 27` 在 `FeatureCatalog.All` 中且默认开启；中英文标签。
2. 编译：`build.py` 成功；安装到 `Mods/NextOpeningVisitors`，构建与安装 DLL 哈希一致。
3. 游戏内（未执行）：完整退出再进；齿轮面板「调试」分组出现「调试日志」；开／关分别检查 F8 日志。
