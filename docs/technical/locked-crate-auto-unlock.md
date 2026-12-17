# 技术手册：双击上锁物资箱自动开锁

状态：**源码已实现**（2026-12-07）；**已破解空白钥匙卡扣次扩展：源码已实现，游戏内未验证（未验证）**（2026-12-15）。纯规则在 `LockedCrateAutoUnlockRules`；适配与 Harmony 在 `LockedCrateAutoUnlockAdapter`。开关 `ModFeature.LockedCrateAutoUnlock`（不另增开关）。**2026-12-16 修复：已破解卡存的指挥次数可开其他锁，源码已实现，游戏内未验证。**

## 原版对照

见功能手册同日章节。实现不得自造锁种或卡 ID；配对表必须与 `MiscItemDirectory` / `LockHelper` / `HackedKeycardHelper.KeycardLockIds` 一致。

### 已破解空白钥匙卡（0.46D IL）

| API | 用途 |
| --- | --- |
| `HackedKeycardHelper.IsHackedKeycard(item)` | `HACKED_KEYCARD_TAG` |
| `GetCharges(item, lockId)` / `GetAllCharges` | 读 `HACKED_KEYCARD_CHARGES_STRING`（`LOCK_ID_*=N;...`） |
| `AddCharges(item, lockId, delta)` | 改次数；`delta=-1` 扣次；≤0 删除该键，**不** Destroy 整卡 |
| `PickCharge(hacked, crate)` | 先箱子 `GetLock` 次数，否则指挥锁次数 |
| `UseOnLock(hacked, crate)` | 音效 → `AddCharges(picked,-1)` → `UnlockContainer` → `Validate` |
| `MayUseOn` / `UseOn` | 拖放：可对上锁箱或可吸收钥匙卡 |

本功能开箱路径调用 `UseOnLock`，不手写扣次串，以免与原版 `Validate`／描述刷新不一致。

## 纯规则 API

| 成员 | 作用 |
| --- | --- |
| `MatchingKeycardId(lockId)` | 锁种 → 对应钥匙卡 directory id；未知返回 null |
| `CommandKeycardId` / `HackedBlankKeycardId` | `cmd_keycard` / `hacked_blank_keycard` |
| `IsMatchingKeycard` / `IsCommandKeycard` / `IsHackedBlankKeycard` | id 判定 |
| `HasMatchingStoredCharge(chargesForLockId)` | `chargesForLockId > 0` 视为存有该箱所需锁种次数 |
| CanUseStoredCommandCharge(crateLockId, commandCharges) | （2026-12-16 新增）箱子锁种非空且不是 LOCK_ID_COMMAND，并且指挥次数 > 0 |
| `CardHeat` / `CompareCommandCandidates` | 指挥卡热度排序（不变） |
| `SelectUnlockPlan(hasMatching, hasHackedMatchingCharge, hasCommand)` | 旧三参重载，保留给旧测试；等同四参且 hasHackedCommandCharge=false |
| SelectUnlockPlan(hasMatching, hasHackedMatchingCharge, hasHackedCommandCharge, hasCommand) | （2026-12-16）Matching → HackedBlankCharge → HackedCommandCharge → CommandConfirm → None |
| UnlockPlan.HackedCommandCharge | （2026-12-16 新增）用已破解卡上存的指挥次数开其他锁 |
| `ShouldHandleDoubleClick` | 功能开且当前上锁 |

**优先级决策**：实体对应卡 > 已破解卡上**该箱锁种**次数（无确认）> 实体指挥卡（确认）。已破解卡上的指挥锁次数 alone 不在自动路径静默消耗（除非箱子本身是 `LOCK_ID_COMMAND`，此时该次数即「对应」）。

**优先级决策（修复后，2026-12-16，当前）**：

1. 对应实体钥匙卡（无确认）；
2. 已破解卡上**该箱锁种**次数（无确认）；
3. 已破解卡上存的 LOCK_ID_COMMAND 次数，用于非指挥锁（无确认，原版拖卡 UseOnLock 也不确认）；
4. 实体指挥卡（确认，赃物热度高的优先）；
5. 原版双击。

上面「修复前」一段描述的是 2026-12-15 的决策，已被本次修复取代。

原版依据（tools/item-atlas-work/acs-decomp/HackedKeycardHelper.cs，对应当前 Assembly-CSharp.dll 2026-12-13）：PickCharge 先取箱子 GetLock 的次数，没有时若 GetCharges(card, "LOCK_ID_COMMAND") > 0 且 CanOpenLock(box, "LOCK_ID_COMMAND")（恒 true）则返回 LOCK_ID_COMMAND；UseOnLock 对选中锁种 AddCharges(-1) 后 UnlockContainer，全程无确认框。不会选中其他锁种。

## 适配器流程

1. Harmony Prefix：`ItemMouseDoubleClickHandler.DoubleClickAction`。
2. 若 `!ShouldHandleDoubleClick(...)` → `return true`。
3. `lockId = LockHelper.GetLock(crate)`；在 `GetAllOwnedItems()` 中收集：
   - 对应实体卡；
   - `IsHackedKeycard` 且 `GetCharges(item, lockId) > 0`；
   - （2026-12-16）IsHackedKeycard、该箱锁种次数为 0，且 CanUseStoredCommandCharge(lockId, GetCharges(item, LOCK_ID_COMMAND))；
   - 实体指挥卡（箱子本身已是指挥锁时，指挥卡已计入对应卡，不再进后备列表）。
4. SelectUnlockPlan（2026-12-16 起为四参）：
   - Matching → `TryOpenLock` + 开窗；
   - HackedBlankCharge → `HackedKeycardHelper.UseOnLock` + 开窗；
   - HackedCommandCharge（2026-12-16）→ 先 HackedKeycardHelper.PickCharge 确认选中 LOCK_ID_COMMAND，再 UseOnLock + 开窗，不弹窗；
   - CommandConfirm → 确认框后再 `TryOpenLock(..., LOCK_ID_COMMAND)`；
   - None → `return true`。
5. 调试日志（`DebugLog`／调试开关）：计划、锁种、四类候选数量（含 hackedCommand）、PickCharge 选中锁种、已破解扣次前后次数（指挥次数路径统计 LOCK_ID_COMMAND）、开锁是否成功。

开窗：`OpenContentAction(crate, Vector2.zero)`，避免 `UnityEngine.Input` HardFlag。

## 配置与本地化

- 仍用 `ModFeature.LockedCrateAutoUnlock` 与既有 11 语标签／指挥卡确认文案；本扩展不改文案键。

## 测试

- `tests/LockedCrateAutoUnlockRulesTests.cs`：映射、三路优先级、热度排序、开关门闩、HasMatchingStoredCharge；（2026-12-16）CanUseStoredCommandCharge 与四参优先级（存的指挥次数在该锁种次数之后、实体指挥卡之前）。
- 不启动游戏；不把编译／扫描写成游戏内通过。

## 已知限制：CustomUIItemSpawner 空壳

见功能手册；本扩展不改变该限制。


## 验证状态

- 已破解空白钥匙卡扣次扩展：**未验证**（用户 2026-12-15 要求先标记；尚未游戏内实测扣次与优先级）。
- 本扩展代码本轮不改。
- 2026-12-16 指挥次数修复：**未验证**（游戏内双击治安箱等非指挥锁、指挥次数 -1、其他锁种不变、无弹窗均待实测）。
