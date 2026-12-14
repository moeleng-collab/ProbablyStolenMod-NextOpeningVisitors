# 弹药制造下线 · 技术手册

状态：**已实现（未升版本）**（2026-12-13）。规则测试与官方扫描已在本机通过；游戏内验收未测。对应功能设计：`docs/features/ammo-gunpowder.md` 与 `docs/ammo-manufacturing-retire.md`。

## 原版证据（本机 DLL）

路径：`D:\steam\steamapps\common\Probably Stolen\Probably Stolen_Data\Managed\Assembly-CSharp.dll`。

已观察到的字符串 / 符号（节选）：

- `Ammo Reloading Press` / `item_ammo_press_name` / `ammo_press`
- `network_AMMO_RELOADING_title` / `AMMO_RELOADING`
- `GetGunpowderUses`、`GetReloadingChipIds`
- 原版弹药 ID 列表片段含 `shotgun_ammo` / `shotgun_ammo_p` / `shotgun_ammo_nl`
- 本模组专用 ID `ammo_case`、`revolver_ammo*`、`printer_chip_*_ammo*`、`gunpowder` 未在该 DLL 的 UTF-16 字面量中以同名出现（`gunpowder` 计数为 0）；`shotgun_ammo*` 已存在，登记时若冲突则跳过。

结论：原版已提供装填制造；经营有方应停止默认提供打印制造与货表注入，同时避免注销导致旧存档物品失定义。

## 模块职责

| 模块 | 变更 |
| --- | --- |
| `AmmoManufacturingRules` | 区分「兼容登记」与「制造钩子」；`ApplyRegistration` 在模组启用路径下**先注销再登记**以刷新芯片配方，但登记不再依赖开关为 true |
| `AmmoItemRegistration` | `AddItems` 仍登记 20 个 ID；芯片工厂按开关决定是否挂打印机配方 |
| `AmmoItemFactory.CreateChip` | 仅当 `FeatureSettings.IsEnabled(AmmoManufacturing)` 时调用 `SetDualAdditionalRequiredItem` / `InitProgressSourceItem` / `PRINTER_CHIP_TAG`；关闭时只保留可加载的普通物品定义 |
| `AmmoStockPatches` / `AmmoChipFinishedItemPatch` | 继续用 `IsEnabled(AmmoManufacturing)` 早退；不改补丁目标 |
| `GlobalFeatureSettings` | `Key(AmmoManufacturing)` → `feature.AmmoManufacturing.v2`；`DefaultEnabled` 对该功能为 false |
| `FeatureSettings.RegisterConfig` | `defaultValue` 改为 `DefaultEnabled(feature)` |
| `FeatureSettingsLocalization` | 11 语言标签加上「已下线 / retired」含义 |
| `src/printer/*` | **不修改** |

## 开关与生命周期

1. `OnEnable` → `EnsureDirectoryHook` + `ApplyAll` → 对弹药走 `ApplyRegistration` → 始终 `Register`（内部先 Unregister 再 Register）。
2. 制造钩子是否执行只看 `ShouldRunPrinterAndStockHooks(IsEnabled)`。
3. `OnDisable` → `AmmoItemRegistration.Release` 仍移除钩子并注销物品。

## 调试日志

制造钩子早退不刷屏。若调试日志开关打开，登记时可打一条说明「兼容登记 / 是否带打印配方」。沿用现有 `DebugLog` / `ModFeature.DebugLogging`，不新增能力声明。

## 测试

更新 `tests/RulesTests.cs` 中 `TestAmmoManufacturingToggle` / `TestGlobalFeatureSettings`：

- 缺省配置下弹药制造为 false。
- 关闭时仍 `ShouldRegisterCompatibilityItems` 为 true，且 `ApplyRegistration` 会登记。
- 关闭时 `ShouldRunPrinterAndStockHooks` / `ShouldAttachPrinterRecipes` 为 false。
- 配置键为 `feature.AmmoManufacturing.v2`。
- 标签含 retired / 已下线（中英至少）。

`AmmoItemRulesTests` 仍覆盖目录常量与本地化；不要求「关开关则 AllIds 不登记」。

## 构建与安装

- 工作目录：游戏根目录。
- `python Modding/NextOpeningVisitors/run_tests.py`
- `python Modding/NextOpeningVisitors/build.py`（若脚本会写入 `Mods\`，先确认游戏进程未占用 DLL）。
- 不升 `ModVersion`（保持 1.8.4）。
