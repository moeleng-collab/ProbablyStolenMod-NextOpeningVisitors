# 打包工具满包自动移出 — 技术手册

## 原版存储与满包判定（证据）

来源：`analysis/material-compactor-live/MaterialCompactorHelper.decompiled.cs`

| 点 | 证据 |
| --- | --- |
| 工具 ID | `TOOL_IDS = scrap_compactor, parts_organizer, wire_spooler` |
| 内部库存 | `GetGrid(tool)` → 子节点首个 `GameGridInventory`；`CreateTool` 新建 `GameGridInventory(6, 3)` |
| 包列表 | `GetCompactedItems(grid, kind)` 按 `kind.compactedId` 找子物品 |
| 上限 | `MAX_STACK = 20`；`GetCount` 读 `COMPACTED_MATERIAL_COUNT_INT` 并 Clamp(1,20) |
| 写入 | `TryPackUnitInto`：已有未满包则 `SetCount(count+1)`；否则新建包 `SetCount(1)` |
| 使用 | `OnToolTarget`：散料打包 / `TakeIn` 合并 / 拆解用途 |

「满 20」= 包物品上的 count 已达 20，不是散料件数。

## 柜台 / 仓库对象（证据）

| 玩家用语 | 原版字段 | 依据 |
| --- | --- | --- |
| 柜台 | `EmporiumEntry.Instance.backInvinvElement` | 一键上货 `OneClickStockingAdapter.Counter()`；中文文档称后柜台／柜台 |
| 仓库 | `EmporiumEntry.Instance.invElement` | 主库存；芯片退款注释为 `invElement/storage`；一键上货从这里取货上柜 |

另有 `backInvinvElementCounter`（同为 18×4），本功能**不使用**，以免与现有「柜台」约定冲突。

## 设计选择

1. **Harmony Postfix** `MaterialCompactorHelper.OnToolTarget`：紧贴「使用后」，不钩 UI 打开。
2. **纯规则**在 `CompactorFullPackAutoMoveRules`：工具 ID、满包阈值、目的地优先级、功能门闩；适配器只碰库存 API。
3. **移动**：先 `GraphUtils.CanAccept`，再 `TryAcceptAll`；返回 leftover==0 且 `parentInventory` 已是目标才算成功。失败则不继续尝试破坏性操作，物品应仍在工具内。
4. **多满包**：先快照再逐件移；一件失败（两处都满）留在工具，继续尝试下一件。
5. **非打包用途**（如废料压块机拆板）也会在 Postfix 扫描：若工具内已有满包，同样移出。与「使用后检查」字面一致；写入功能文档。

## 文件

| 文件 | 职责 |
| --- | --- |
| `src/CompactorFullPackAutoMoveRules.cs` | 纯规则 |
| `src/CompactorFullPackAutoMoveAdapter.cs` | 扫描、移动、Harmony Postfix |
| `tests/CompactorFullPackAutoMoveRulesTests.cs` | 规则与功能 ID／文案 |
| `FeatureSettingsState.cs` / `FeatureSettings.cs` / `FeatureSettingsLocalization.cs` | 枚举 34、分组、11 语标签 |
| `run_tests.py` | 编入规则与测试 |

## 调试日志

挂 `DebugLog`／调试日志开关。建议行：工具 id、满包 id 与 count、尝试柜台／仓库、成功或跳过原因。

## 扫描与能力

不新增 Capabilities；不使用 `Unity.Localization`、Traverse／反射外部、dynamic-code、native、threads。

## 验证

- `python Modding/NextOpeningVisitors/run_tests.py`
- `python Modding/NextOpeningVisitors/build.py --no-install`（游戏运行中勿覆盖 Mods DLL）
- `python Modding/NextOpeningVisitors/run_scan.py`
- 不把编译／扫描写成游戏内通过。
