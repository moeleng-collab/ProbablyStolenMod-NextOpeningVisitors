# 技术手册：访客调度与第三方供货商发现

状态：**源码已实现**（2026-12-07 起含动态 alias 发现）。

## 模块

| 文件 | 职责 |
| --- | --- |
| `src/VisitorRules.cs` | 内置 ID、`SetExtraExpeditedIds`、去重／延迟／置顶 |
| `src/NextOpeningVisitorsMod.cs` | `HandleFutureClientQueue` Prefix／Postfix；`CollectSupplierAppointmentAliases` |

## 发现顺序

1. Prefix：`CollectSupplierAppointmentAliases` → `VisitorRules.SetExtraExpeditedIds`
2. `RemoveDuplicateAppointments`（始终，含第三方）
3. 若 `VisitorPriority` 开：`NormalizeDelays`
4. 原版 `HandleFutureClientQueue`
5. Postfix：再次设置 extras → `Prioritize` → `ClearExtraExpeditedIds`

## 非目标

- 不扫描未挂到 `PhoneClientDict` 的私有队列。
- 不为单个第三方模组硬编码 ID。
