# 技术手册：双击上锁物资箱自动开锁

状态：**源码已实现**（2026-12-07）。纯规则在 `LockedCrateAutoUnlockRules`；适配与 Harmony 在 `LockedCrateAutoUnlockAdapter`。开关 `ModFeature.LockedCrateAutoUnlock`。

## 原版对照

见功能手册同日章节。实现不得自造锁种或卡 ID；配对表必须与 `MiscItemDirectory` / `LockHelper` 一致。

## 纯规则 API

| 成员 | 作用 |
| --- | --- |
| `MatchingKeycardId(lockId)` | 锁种 → 对应钥匙卡 directory id；未知返回 null |
| `CommandKeycardId` | 常量 `cmd_keycard` |
| `IsMatchingKeycard(cardId, lockId)` | 是否对应卡 |
| `IsCommandKeycard(cardId)` | 是否指挥卡 |
| `CardHeat(stolenTagged, heatValue)` | 无赃物标签则 0，否则用 `STOLEN_VALUE_INT` |
| `CompareCommandCandidates(heatA, indexA, heatB, indexB)` | 热度降序，其次 index 升序 |
| `SelectUnlockPlan(hasMatching, hasCommand)` | Matching / CommandConfirm / None |
| `ShouldHandleDoubleClick(featureEnabled, isCurrentlyLocked)` | 是否由本功能拦截双击 |

## 适配器流程

1. Harmony Prefix：`ItemMouseDoubleClickHandler.DoubleClickAction(GameItem newItem, Vector2 mousePosition)`。
2. 若 `!ShouldHandleDoubleClick(IsEnabled, LockHelper.IsCurrentlyLocked(newItem))` → `return true`（放行；大罐 Prefix 等可继续）。
3. `lockId = LockHelper.GetLock(crate)`；在 `GetAllOwnedItems()` 中收集可用卡（跳过 behind-lock、跳过 crate 自身）。
4. 先找对应卡；找到则 `LockHelper.TryOpenLock(card, crate, lockId)`，成功则尝试 `OpenContentAction`，`return false`。
5. 否则收集指挥卡，按热度／index 排序取第一张；`GenericConfirmationUIManager.Instance.OpenPanel(...)`；确认回调里再 `TryOpenLock(..., LOCK_ID_COMMAND)` 并开窗；`return false`（已拦截双击，避免未确认就开容窗）。
6. 无卡 → `return true`。

- 开窗：`OpenContentAction(crate, Vector2.zero)`，避免引用 `UnityEngine.Input`／`InputLegacyModule`（官方扫描 HardFlag）。

与大罐：`LargeChemJarDoubleClickPatch` 只认大罐 ID；本 Prefix 只认 `IsCurrentlyLocked`。两者目标集合不相交。

## 配置与本地化

- `FeatureSettings` 分组 `ui.groupItems`；`FeatureCatalog.All` 追加。
- 标签键 `feature.LockedCrateAutoUnlock`；弹窗正文键 `ui.lockedCrate.commandConfirm`（11 语）。
- 确认／取消按钮用官方 `LocHelper.GetLocalizedMainMenu("yes")` / `"no"`。

## 测试

- `tests/LockedCrateAutoUnlockRulesTests.cs`：映射、优先级、热度排序、开关门闩。
- 不启动游戏；不把编译／扫描写成游戏内通过。

## 已知限制：CustomUIItemSpawner 空壳

| 路径 | 是否灌货 | 是否 LockUpContainer | 无卡双击开窗 |
| --- | --- | --- | --- |
| `CustomUIItemSpawner` → `DirectoryMaster.Item(sec_box/…)` | 否（仅 InitLocked） | 否 → `isLocked==false` | 原版可开空窗 |
| `ItemSpawner.Spawn` / 战利品 → `PreBuiltItemHelper.CreateLootCrate` | 是 | 是 → `isLocked==true`，Show 被挡 | 原版不开窗 |
| 本功能无卡 | 不改生成 | 不改 | Prefix `return true`，等同原版 |
| 本功能开锁成功后 | 不伪造 loot | 走官方 UnlockContainer | 才调用 `OpenContentAction` |

证据文件（分析树 `analysis/v046d/Assembly-CSharp`）：`CustomUIItemSpawner.Spawn`、`ContainerItemDirectory.*LootBox`、`PreBuiltItemHelper.CreateLootCrate`、`PixelWindow.Show`（`isLocked` 早退）、`ItemMouseDoubleClickHandler.OpenContentAction`、`LockedCrateAutoUnlockAdapter`（仅 `UnlockPlan != None` 且开锁成功后开窗）。

