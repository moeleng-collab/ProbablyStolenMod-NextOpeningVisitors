# 技术手册：访客调度与第三方供货商发现

状态：**源码已实现**（2026-12-07 起含动态 alias 发现）。

## 模块

| 文件 | 职责 |
| --- | --- |
| `src/VisitorRules.cs` | 内置 ID、`SetExtraExpeditedIds`、去重／延迟／置顶 |
| `src/NextOpeningVisitorsMod.cs` | `HandleFutureClientQueue` Prefix／Postfix；`CollectPhoneAppointmentAliases` |
| `src/ThirdPartyPhoneBookingPullAdapter.cs` | MORNING 同次开门：拉第三方电话次日 ModData |

## 发现顺序

1. Prefix：`CollectSupplierAppointmentAliases` → `VisitorRules.SetExtraExpeditedIds`
2. `RemoveDuplicateAppointments`（始终，含第三方）
3. 若 `VisitorPriority` 开：`NormalizeDelays`
4. 原版 `HandleFutureClientQueue`
5. Postfix：再次设置 extras → `Prioritize` → `ClearExtraExpeditedIds`

## 非目标

- 不扫描未挂到 `PhoneClientDict` 的私有队列。
- 不为单个第三方模组硬编码 ID（2026-12-16 起：对确认不填 alias 且不走未来队列的已知电话预约 ID 有例外列表，见下节）。


## 2026-12-16：别名发现放宽与无 alias 电话预约兼容

### 变更

| 项 | 内容 |
| --- | --- |
| `CollectPhoneAppointmentAliases` | 原 `CollectSupplierAppointmentAliases`；遍历全部 `PhoneClientDict` 条目的非空 `alias`，不再要求 `Supplier` |
| `VisitorRules.ThirdPartyPhoneVisitIds` | 内置四类电话预约访客 ID（合法药厂收购、非法邮票收购、伽百莉本人／送货）供 `IsExpedited` |
| 时序依赖 | `OnShutterOpened`：`GenerateClient`（第三方 `AddClient`）→ `HandleFutureClientQueue`（本 Mod Prefix／Postfix 置顶） |

### 非目标

- 不把第三方私有队列改写成 QueueFuturClient（2026-12-17 起：在 MORNING 且 due==day+1 时仅把已知电话次日标记提前到今天）。
- 不修改其他模组的 `StorePhoneClient` 运行时字段。
- 不为伽百莉剧情线、合法药物非电话顾客做置顶。

## 2026-12-17：GenerateClient Prefix 拉私人次日标记

### 变更

| 项 | 内容 |
| --- | --- |
| `VisitorRules.ShouldPullNextDayBooking` | 纯规则：优先开关 + MORNING + due == day + 1 |
| `VisitorRules.ShouldAlsoPullLinkedNextDay` | 仅当 gabriel.nextDay 与电话的明天值相同才一并提前 |
| `ThirdPartyPhoneBookingPullAdapter` | 读／写上述 ModData；调试日志走 DebugLog |
| `ThirdPartyPhoneBookingPullPatch` | HarmonyPatch StoreClientManager.GenerateClient Prefix |

### 时序

OnShutterOpened → GenerateClient（本 Prefix 先拉标记 → 方法体／ModHook Early 里第三方按到期日 AddClient）→ HandleFutureClientQueue（既有去重／归一化／置顶）。

### 非目标

- 不把第三方私有队列改写成 QueueFuturClient。
- 不拉 intro／剧情／非电话到期键。
- 不在游戏仍运行时覆盖安装 Mods 目录中的 DLL（本轮用 build.py --no-install）。
