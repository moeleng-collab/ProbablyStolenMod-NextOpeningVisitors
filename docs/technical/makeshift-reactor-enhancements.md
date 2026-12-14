# 技术手册：简易反应堆增强

状态：**源码已实现；2026-12-10 修复全局充电时序与 Tooltip**。纯规则 `MakeshiftReactorRules`；适配 `MakeshiftReactorAdapter`；文案 `MakeshiftReactorLocalization`。开关 `ModFeature.MakeshiftReactorEnhancements = 28`。

## 原版锚点（analysis/v046d）

- `StartingPerkList.MakeshiftReactor()`：`cost = 1`
- `ReactorHelper.CreateReactor` → `onCycleEndEarlySlotItemFunc` → `ChargeAdjacent`
- `PlayerStore.EndNight` 顺序：`OnNight` → **early**（含 `ChargeAdjacent`）→ 服务/`HandlePower` → **`onCycleEnd`（熔炉等 `DrawPowerSource`）** → late → …
- `MachineHelper.RechargeMachineBattery` / `GetBatterySlot`（依赖 `contentWindow`）
- `MachineHelper.CanPower` / `TryDrawCyclePower`：电池槽必须有 `childItem`
- `ReactorHelper.CanUpgrade` / `Upgrade` / `GetChargePerNight` / `CreateTooltip` / `MAX_UPGRADES=18`

## 「供电」口径（实现解释）

文档与待办中的「给所有机器供电」实现为：**全局、不要求相邻地给机器电池槽内的电池充电**（以及店内散落 `power_source_item`）。  
**不**实现「无电池也能跑机器」——原版机器运行路径强制要电池；若将来要做无电池供电，需另开需求并改 `CanPower`/`TryDrawCyclePower`。

## 时序修复（根因）

| 模式 | 充电时点 | 满电电池 + 当夜机器耗 8 的净结果 |
| --- | --- | --- |
| 原版 / 功能关 | early，耗电前 | `min(max, E+charge)` 再 −8；E=max 时 charge 被夹掉 → 净 −8 |
| 功能开（修复后） | `EndNight` Postfix，耗电后 | 先 −8 再 +charge → 净 −(8−charge) |

散落电池当晚通常不耗电，故早期实现下「外面能充」与「炉内满电仍 −8」可同时成立，易被误判为「没充到机器内电池」。

## 纯规则 API

| 成员 | 作用 |
| --- | --- |
| `ResolvePerkCost` | 开→2，关→1 |
| `ShouldAllowUpgrade` / `WouldVanillaRejectUpgrade` | 升级许可 |
| `ResolveChargePerNight` | ≤18 原版阶梯；开且 u>18：`4+(u-18)` |
| `ShouldChargeGlobally` / `ShouldDeferGlobalChargeUntilAfterMachineDraw` | 是否全局、是否延后到耗电后 |
| `ChargeModeLabel` / `ChargePhaseLabel` | debug 标签 |
| `ShouldReplaceTooltip` | 是否自绘 Tooltip |

## 适配器（Harmony）

1. **Postfix** `StartingPerkList.MakeshiftReactor`：按开关写 `__result.cost`。
2. **Prefix** `ReactorHelper.ChargeAdjacent`：功能开则 **跳过 early 充电**（`return false`），打 deferred 日志；关则原版邻接。
3. **Postfix** `PlayerStore.EndNight`：功能开则对店内每个反应堆跑 `ChargeAll(..., endnight-after-machine-draw)`。
4. **`ChargeAll`**：`GetAllItems()`；散落 `power_source_item` 直接 `ChargeBattery`；`MACHINE_RECHARGABLE_TAG` 经 `GetBatterySlot`，失败则 `FindAllChildItems` 回退；`HashSet` 去重；逐目标 `[debug]`（kind / host / before / after / skip reason）。
5. **Postfix** `CanUpgrade` / **Prefix+Postfix** `Upgrade` / **Postfix** `GetChargePerNight`：同前。
6. **Prefix** `CreateTooltip`：自绘完整性／衰减／`MakeshiftReactorLocalization.UpgradesLine`／`ChargeLine`。

## 调试日志

- `feature enabled=… chargeMode=… chargePhase=…`
- `charge: mode=global deferred skip-early …`
- `charge: mode=global phase=endnight-after-machine-draw …`
- `charge target: kind=loose-battery|battery-inside-machine|… before=… after=…`
- `charge target skip: … reason=…`
- tooltip / upgrade / CanUpgrade / perk cost 同行前

## 测试

- `tests/MakeshiftReactorRulesTests.cs`：点数、升级、电量阶梯、延后充电开关、Tooltip 文案（无限升级、不要求相邻、无斜杠假上限）。
