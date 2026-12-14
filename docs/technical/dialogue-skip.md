# 对话跳过 · 技术手册

> **已移除（用户要求，t257u，2026-12-10）。** 下文所述的 `DialogueSkipRules`、`DialogueSkipAdapter`（`DialogUIManager.OnAdvancePressed`／`DialoguePhoneUIManager.OnAdvancePressed` 的 Harmony Postfix，以及 `StoreUIManager.Update` Postfix 的回车快进）、开关 `ModFeature.DialogueSkip = 30` 与 `DialogueSkipRulesTests` 均已从源码和测试中删除。原版空格推进对话不变。本文仅作历史记录，不是当前实现。


## 目标与非目标

- 目标：商店／电话对话下，空格一次进下一句；回车快进结束线性对话；独立开关。
- 非目标：改键位配置、突袭对话、代选选项。

## 原版锚点

- `StoreUIManager.Update` → `advance_dialogue` → `DialogUIManager`／`DialoguePhoneUIManager.OnAdvancePressed`。
- `OnAdvancePressed`：打字中 Skip；否则 `ContinueConversation` 或 `FinishConversationNow`（private）。
- `OnCurrentTextDisplayed`：`isSkipCurrentDialog` 时若未开自动下一条，只设 `isWaitingForManualAdvance`。

## 设计

### 纯规则（`DialogueSkipRules`）

- `ShouldHandleSpace(featureEnabled, hasDialog, isChoice)`。
- `ShouldHandleEnter(featureEnabled, hasDialog, isChoice, isTyping)`。
- `ShouldImmediateAdvanceAfterSkip(featureEnabled, isChoice)`：功能开且非选项时，跳过打字后应立刻下一句。

### 适配（`DialogueSkipAdapter`）

1. Harmony `DialogUIManager.OnAdvancePressed`／`DialoguePhoneUIManager.OnAdvancePressed` Postfix：功能开且非选项、当前无打字、`isWaitingForManualAdvance`（Traverse 读私有字段）→ 再调一次公开的 `ContinueConversation`（或末句公开收尾：`EndConversation` + `ExecuteEndAction` + `CheckOwned`）。
2. Harmony `StoreUIManager.Update` Postfix：功能开、`!IsTyping()`、`GetKeyDown(Return|KeypadEnter)` → `CompleteLinearDialogue`：
   - 对 `DialogUIManager` 与 `DialoguePhoneUIManager` 分别处理；
   - 跳过打字机；循环 `ContinueConversation`（上限 64）直到选项或结束；结束时用公开 API 模拟 `FinishConversationNow`；
   - 选项：停止并打日志 `skipped because choice pending`。
3. `FeatureSettings` 接入 `DialogueSkip`；分组 `ui.groupVisitors`。

### 测试

- `DialogueSkipRulesTests`：开关／选项／输入中的布尔矩阵。

### 调试日志

见功能文档。
