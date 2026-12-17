# 电话冷却清除技术手册

- 对应功能文档：[电话冷却清除与预约保护](../features/phone-cooldown.md)
- 本次变更：珈百莉兼容（2026-12-17）
- 状态：源码已实现；游戏内验收未执行

## 现有实现

| 文件 | 职责 |
| --- | --- |
| `src/CooldownResetRules.cs` | 目标判定、预约保护、冷却重置纯规则 |
| `src/PhoneCooldownResetButton.cs` | 按钮、读取游戏状态、写入 `currentCooldown` 与 `phoneState` |

`PhoneCooldownResetButton.ResetCooldowns` 调用 `CooldownResetRules.ResetCooldowns`，传入 `PlayerStore.Instance.PhoneClientDict` 和 `PlayerStore.Instance.futurStoreClientIdQueue`。

对每个联系人：

1. `IsResetTarget(isSupplier, validAliasCount)` 为 `isSupplier || validAliasCount > 0`，不满足则 `continue`，不计入任何数。
2. `pending = HasPendingAppointment(...)`：按 alias 和原版五人的旧 ID 映射匹配未来队列。
3. `unverified = futureAppointments.Count > 0 && HasUnknownAppointmentMapping(...)`：号码不在旧 ID 映射且 alias 为空时为真。
4. `pending || unverified` 时跳过并计入跳过数。
5. 否则冷却中才执行 reset：`currentCooldown = 0`，`phoneState = Regular`。

## 珈百莉现状

- 号码 81625，`dialogFuncId = chip_slot_expansion.gabrielle_phone`。
- `GabriellePhone.Make()` 不设置 `phoneClientType`，默认 `None`；`Ensure()` 只在 alias 为 null 时新建空列表。
- 冷却：`Ensure()` 按 `currentCooldown > 0` 设置 `phoneState` 为 5 或 4；`Call` 在 `phoneState == 5` 时提示冷却；选择上门时调用 `BookPhone()` 和 `phone.UseService()`。
- 预约：`BookPhone()` 写入 `gabriel.phoneDay` 和 `gabriel.nextDay` 为明天。`Gabriel.PhonePending` 在 `phoneDay` 解析为大于 0 时为真；到访完成后 `phoneDay` 写为 `"0"`。`Call` 在 `PhonePending` 或她已在当日队列时返回「已有安排」。
- `WorkshopPhoneState.Restore` 只在 `dialedBefore` 为 false 时恢复冷却，已拨打过的珈百莉不会被写回冷却。

## 珈百莉例外实现

1. `CooldownResetRules.IsGabrielleContact(number, dialogFuncId)`：对话 id 非空时只比较 `chip_slot_expansion.gabrielle_phone`；对话 id 为空时号码等于 81625 才算珈百莉。
2. `ResetCooldowns` 新增重载，增加 `getDialogFuncId`、`gabrielleBookingPending`、`trace`。旧重载传入 null，行为与修改前一致。
3. 目标判定改为 `IsResetTarget(...) || gabrielle`。只有传入 `getDialogFuncId` 时才识别珈百莉。
4. 珈百莉：`unverified = false`。未来队列非空不再因为她没有 alias 而跳过她。`gabrielleBookingPending` 只用于调试日志，不阻止清除。预约期间也清除她的冷却，不改 `gabriel.phoneDay`。
5. `IsGabrielleBookingPending(phoneDay)`：字符串能解析为大于 0 的整数时为真；`null`、空串、`"0"` 为假。
6. 按钮调用新重载，`getDialogFuncId` 读取 `client.dialogFuncId`，`gabrielleBookingPending` 由 `ReadGabrielleBookingPending()` 提供，`trace` 调用 `DebugLog.Log`。
7. `ReadGabrielleBookingPending()` 用 `ModHelper.HasModData` / `GetModData` / `GetModDataInt` 读取 `chip_slot_expansion` / `gabriel.phoneDay`，与优先到店读取方式一致，兼容字符串和整数存储。只读，不写。读取异常时写警告并返回 false。

不使用反射、Harmony Traverse 或 Unity.Localization。不修改任何联系人的 alias。不新增功能开关，沿用清除冷却开关。

## 调试日志

调试日志开关打开时，每次点击输出：珈百莉的号码、是否供货商、alias 数、是否冷却、是否有预约、未来队列长度；以及跳过、未冷却、已清除三种结果之一。找不到珈百莉联系人时输出一行。号码为 81625 但对话 id 不是珈百莉时输出一行。

## 测试

`tests/RulesTests.cs` 的 `TestCooldownReset` 增加：

- 珈百莉识别：对话 id 匹配、号码兜底、号码相同但对话 id 不同不算。
- 预约解析：`"73"` 为真，`"0"`、空、null、非数字为假。
- 珈百莉冷却中、无预约、未来队列非空：清除。
- 珈百莉冷却中、有预约：仍然清除冷却。
- 其他非供货商、无 alias 联系人仍不处理。
- 无 alias 供货商在未来队列非空时仍被保守跳过。
- 旧重载不识别珈百莉。
