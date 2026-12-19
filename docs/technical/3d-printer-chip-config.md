# 3D打印机芯片配置技术手册

- 当前状态：**t307u 已修 UI 不同步 + openChip 探测（2026-12-13）；规则测试/扫描待本轮重跑；游戏内需用户复测**
- 目标游戏：《Probably Stolen》（Managed Assembly-CSharp.dll 2026-12-13）
- 玩家行为合同：[3D打印机芯片配置](../features/3d-printer-chip-config.md)
- 版本纪律：未升版本、不打包、不上传、不提交。游戏运行中不覆盖 Mods。不引用 Unity.Localization，不用反射读本地化，不声明 scanner 会拒绝的能力。不改模组制造机。不改弹药制作功能。

## 1. 原版可编程芯片（新核对）

类型 ProgrammableChipHelper（公开 API，模组可直接调用，无需反射）：

- IDENTIFIER = programmable_printer_chip
- IsProgrammableChip / GetMemory / ScanAllOwned / Activate / …
- 内存：ReadTagString(PROGRAMMABLE_CHIP_MEMORY_STRING)，分号分隔
- 拥有枚举：EmporiumEntry.Instance.GetAllOwnedItemsByTag(PROGRAMMABLE_CHIP_TAG)

「已扫描」**没有**独立存档位；以内存非空为判定（见功能手册）。

3D 打印机周期仍读 chipInv.childItem 的 PROGRESS_ITEM_TAG（MachinePrinter）。免放置模式继续用隐藏槽 + NOI_PRINTER_CHIP_PROXY_TAG 代理芯片驱动官方 StartProgressTypeMachine / FinishPrinting（既有实现）。

## 2. 模块划分

| 模块 | 职责 |
| --- | --- |
| PrinterChipConfigRules | 纯规则：访问模式、内存解析、可见行并集、登记/退还/序列化（可单测） |
| PrinterChipConfigStore | 店铺 printer_chip_config.v1 解锁/待退还（兼容旧档）；**不**持久化扫描态 |
| PrinterChipConfigAdapter | 拥有/扫描探测、模式切换、UI 附着、周期代理、调试日志 |
| PrinterChipConfigUI / Localization | 仅在 FreeSelect 打开；沿用原列表 |

### 2.1 访问模式

```
ResolveAccessMode(featureEnabled, ownsProgrammable, scannedRecipeCount)
  feature off                    -> VanillaPhysical
  owns && scannedRecipeCount>0   -> FreeSelect
  otherwise                      -> VanillaPhysical
```

ShouldUseFeatureUi(...) 当且仅当 FreeSelect。

旧签名 ShouldUseFeatureUi(bool featureEnabled) 改为需要拥有/扫描参数；所有调用点改走 Adapter 汇总后的 IsFreeSelectActive()。

### 2.2 可见行

VisibleRows(unlockedKeys, scannedMemoryKeys, isDefinitionAvailable)（规则层仍支持双源；**FreeSelect UI 传入 unlockedKeys=null**）：

- 去重，稳定排序；配置界面只传入 scannedMemoryKeys
- 排除 programmable_printer_chip
- isDefinitionAvailable 为假的跳过（弹药关等）

### 2.3 Adapter 行为

- CollectProgrammableScanState：遍历拥有的可编程芯片，GetMemory 并集；DebugLog 记录 owns / count / mode。
- ApplyCurrent：功能关 → 全员 ApplyVanillaUi + 退还；功能开且 FreeSelect → ApplyFeatureUi；功能开且非 FreeSelect → ApplyVanillaUi（**不**排队退还解锁表）。
- 登记消耗：运行时不再因拖入销毁芯片；旧 UnlockedKeys **不再**进入 FreeSelect 列表（t308u），仍保留供关闭功能退还。
- IsChip：排除可编程芯片，避免误当配方芯片。
- EnsureUiModeSynced（MayAdd*/Cycle/Scan 后）重评模式并 ApplyCurrent；仅依赖 Cycle 会漏切 UI（t307u 根因）。

### 2.4 调试日志

经 DebugLog.Log（受「调试日志」开关）。至少记录：模式判定、ApplyFeature/Vanilla、打开配置、选择配方、因失去可编程/清空内存而降级。

## 3. 开关与存档

开关不变（枚举 20）。存档 schema 2 不变。扫描态在物品标签上，随官方存档。

## 4. 测试

纯规则补：

- 三态 ResolveAccessMode / ShouldUseFeatureUi
- ParseMemoryString（空、单、多、去重）
- VisibleRows 并集、排除可编程 ID、过滤不可用定义
- 既有退还/序列化断言保持

编译：python build.py（游戏未运行时安装）。python run_tests.py。python run_scan.py。

## 5. 与第三方打印机周期包装的兼容（2026-12-17）

问题：第三方检查 onCycleEndSlotItemFunc 列表中的原版 MachinePrinter 回调时，旧 Attach 整段替换会导致找不到。

修复（不改芯片配置玩法；不依赖第三方是否安装）：

1. Attach **不再替换** onCycleEndSlotItemFunc。
2. Harmony 前缀挂原版闭包周期方法（字面 MachinePrinter+<>c__DisplayClass27_0 / <Printer>b__4）：免放置接管时跳过原版，否则放行。
3. 不引用第三方类型/程序集/ID。

详见 docs/2026-12-17-printer-cycle-discoverability-compat.md。

## 6. 非目标


同功能手册。另：本轮不升版本、不正式包、不上传、不 commit/push。


## 6. t307u 修复说明（2026-12-13）

### 证据

Player.log：scan-state 曾为 freeSelect=True，但无 mode upgrade 日志，说明 ApplyCurrent 未在翻转时执行，打印机仍为 Vanilla 芯片槽。

### 代码

| 点 | 行为 |
| --- | --- |
| EnsureUiModeSynced | 比较期望 FreeSelect 与 _lastFreeSelect / _lastEnabled，变化则 ApplyCurrent（带 _applyingMode 防重入） |
| 调用点 | MayAddChip、MayAddInput、OnWrappedCycle；ProgrammableChipHelper.ScanAllOwned / Scan / Delete Postfix -> NotifyProgrammableMemoryMaybeChanged |
| 探测 | GetAllOwnedItems + openChip 字段（AccessTools）；日志 LogScanStateOnce 去重 |

### 回归关注

- 扫描后无需开关打印机即可出现配置按钮。
- 关闭/删除全部内存后应回到芯片槽（若仍拥有可编程芯片但内存为空）。
- 无可编程芯片时始终芯片槽。
- 弹药下线键 feature.AmmoManufacturing.v2 仍默认关。

## t308u（2026-12-13）

| 项 | 内容 |
| --- | --- |
| 多行 bug | VisibleRowInfo / GetAvailableChipKeys 改为只使用扫描 memory |
| 解放者 ID | 芯片 printer_chip_pistol → 目标 printed_gun |
| 换行 | ApplyTmpWrap；WrapConfigLabel 暴露 WrapToWidth |
| 未改 | 弹药 feature.AmmoManufacturing.v2；不扩大反射 |

## t309u 配置卡片换行与高度（2026-12-13）

| 项 | 内容 |
| --- | --- |
| 界面路径 | 官方面板克隆 TryOpenOfficialPanel → FillOfficialRows → CreateOfficialRow；失败才退到 Machinery / Fallback |
| 预制体 | 卡片 ChemFinisherElement 600×100；displayTMP 288.1×31.8、volumeTMP 233.6×26.8、dryTMP 233.6×26.8，锚点左上、轴心居中；Select 120×40，锚右中，右边距 12.4，左边缘约 467.6；文字换行关、自动字号开 |
| 调用时机 | clone.SetActive(true) 之后调用 LayoutOfficialRows(layout)，再设置标题 |
| 宽度 | 对每块文字：targetRight = 按钮在卡片局部坐标的 xMin − 20；newWidth = targetRight − 文字左边缘；SetWidthKeepingLeft 保持左边缘不动 |
| 高度 | 关闭 auto-size，开启换行；GetPreferredValues(text, newWidth, 0).y 向上取整，与原高度取较大值；前面文字多出的高度累加为 shift，后面的文字下移 shift |
| 卡片 | required = max(基准高度, ceil(卡片顶 − 最后文字底 + 基准底部留白))；基准值按卡片实例记录在 RowBaselines，重复布局结果不变；关闭面板时清空 |
| 列表布局 | LayoutGroup 的 ContentSizeFitter 纵向 PreferredSize，卡片变高后内容随之变高，可滚动 |
| Machinery | textWidth = ListWidth − 75 − 4 − 20，WrapConfigLabel 插入换行，堆叠高度随行数增长 |
| Fallback | 文字高度取 max(原首选高度, 换行首选高度) |
| 日志 | [printer-chip] card-wrap …、[printer-chip] machinery-wrap …，走 DebugLog |
| 未改 | 列表来源仍只为扫描内存；弹药 v2 默认关；版本 1.8.4 |


## 按产出物类型分 tab（2026-12-19）

| 项 | 内容 |
| --- | --- |
| 规则 | 新文件 `src/printer/PrinterChipConfigTabRules.cs`（纯规则，无 Unity 依赖，加入 `run_tests.py`）：`DecorativeTypes` 修饰性标签集合；`RetainedTypes(types)` 去空、去重、去掉修饰标签；`BuildTabs(rows)` 生成 tab 列表：「全部」在最前，类型按首次出现顺序，有无类型行时末尾加「其他」；`RowMatches(tabId, retainedTypes)`；`ResolveSelected(selected, tabs)` 选中 tab 不存在时回到「全部」 |
| tab 标识 | 「全部」= `__all__`，「其他」= `__other__`，类型 tab = 类型常量本身 |
| 行数据 | `PrinterChipRowInfo` 新增 `OutputTypes`（产出物的原始类型列表）；`TryDescribe` 读芯片 `PROGRESS_ITEM_TARGET_ITEM_ID_TAG`，用 `DirectoryMaster.Item(targetId)` 临时生成产出物，复制 `GetGameItemType()`，随后 `Destroy()`；失败时为空数组并写调试日志 |
| 显示名 | `PrinterChipConfigAdapter.TabLabel(tabId, locale)`：「全部」「其他」取 `PrinterChipConfigLocalization.TabAll/TabOther`，类型取 `TypeHelper.GetTypeDisplayName`，异常或空时退回类型常量 |
| 文字 | `PrinterChipConfigLocalization` 新增 `printer.config.tab.all`、`printer.config.tab.other`，11 种语言 |
| 选中状态 | `PrinterChipConfigUI._selectedTab`，打开界面（`Open`）时重置为「全部」；`RefreshIfOpen` 重建面板时保留，若已不存在由 `ResolveSelected` 回到「全部」 |
| 官方路径 | `TryOpenOfficialPanel` 保存克隆的 `LayoutGroup` 与卡片预制体；`FillOfficialRows` 取全部行 → 生成 tab → 只创建属于当前 tab 的卡片 → `LayoutOfficialTabBar`。tab 栏 `NOI_PrinterChipTabBar` 挂在克隆面板下、位于 `Scroll` 之上，不随列表滚动 |
| 官方布局 | 预制体：面板 720×759.8；`Scroll` 锚点居中、位置 (0,−21.3)、大小 666.6×675.7，顶边距面板顶约 63.4；`HeaderTMP` 底边距面板顶约 29.8；`LayoutGroup` 顶部 padding 0、间距 2。tab 栏锚定面板顶部、左右拉伸，顶边 = 标题栏底边 + 4；tab 栏做好布局后测量高度 H，滚动区顶边下移到 tab 栏底边 + 6：缩短量 = 新顶边 − 原顶边，`Scroll` 高度减少该量、anchoredPosition.y 再减一半（保持底边不动）。原顶边按面板记录，重复布局结果不变 |
| tab 按钮 | 克隆卡片预制体的 `Select` 按钮（120×40，SpriteSwap），去掉持久化回调，点击切换 tab；文字按首选宽度 + 28 定宽，最小 64；当前 tab 文字加 `<u>` 下划线并设 `interactable=false`。不用 Button 的颜色过渡表示选中，因为 SpriteSwap 模式下颜色过渡不生效 |
| 换行 | 手动按行摆放：从左到右，放不下换行；单个 tab 宽于整行时占满一行并允许文字换行。所有行都显示，tab 栏高度随行数增加，列表相应继续下移。实现中不使用 RectMask2D、Canvas 等会引入 UnityEngine.UIModule 引用的类型，否则扫描会以 unlisted-reference 拒绝 |
| 关闭按钮 | `WireChromeButtons` 在建 tab 之前执行，tab 按钮不会被绑成关闭 |
| 备用路径 | 机械风窗口：内容栈顶部加竖向分组，每行一个横向 `MachineryStack` 放 `MachineryButton`，按估算宽度换行；自定义窗口：列表滚动区之前逐个 `AddButton`，依赖其布局自动换行 |
| 日志 | `[printer-chip] tabs rows=… selected=… tabs=[id:标签=数量, …] path=official/machinery/fallback`、`[printer-chip] tab-bar …`（行数、高度、滚动区缩短量）、`[printer-chip] tab-types key=… target=… types=…`（读不到时），均走 `DebugLog` |
| 开关 | 沿用 `ModFeature.PrinterChipConfig`，不新增开关 |
| 未改 | 列表来源、排序、选择逻辑、存档；版本 1.8.9 |


## 性能优化：打开界面与切换 tab 卡顿（2026-12-19）

| 项 | 内容 |
| --- | --- |
| 原因 | 点击 tab 经 `HandleTabClick` → `RefreshIfOpen` 关闭并重新打开整个面板；每次重建对每个配方生成约 3 个临时物品（`IsDefinitionAvailable` 生成芯片、`TryDescribe` 再生成芯片、`ReadOutputTypes` 生成产出物）；状态文字也读取产出物类型 |
| 单次生成 | `TryDescribe(key, locale, includeTypes, out info, requireAvailable)`：只调用一次 `CreateBlueprint`；`requireAvailable` 为真时在该实例上执行与原 `IsDefinitionAvailable` 相同的判断 `IsChip(item) || item.IsTag(ChipTag)`，不通过则返回 false；`includeTypes` 为假时不调用 `ReadOutputTypes`。`VisibleRowInfo` 不再把 `IsDefinitionAvailable` 传给 `VisibleRows`，改为由 `TryDescribe` 判断。`IsDefinitionAvailable` 保留给 `TrySelect` |
| 状态文字 | `RefreshPrinterStatus`、`CopyStatusToExtra` 调用 `TryDescribe(key, locale, includeTypes: false, ...)` |
| 缓存 | `PrinterChipConfigAdapter`：`_rowCache`、`_rowCacheLocale`、`_rowCacheMemory`（扫描记忆键按顺序用 \u001f 连接）、`_rowCacheValid`。`VisibleRowInfo` 在缓存有效、语言相同、扫描记忆相同、且没有收到失效通知时返回缓存副本；否则重算。`InvalidateRowCache(reason)` 由 `Open`（非保留 tab 的重新打开）、`ResetSession`、`SetEnabled(false)`、`NotifyProgrammableMemoryMaybeChanged` 调用。`CloseWindow` 结束时清缓存。日志 `[printer-chip] row-cache hit/rebuild ...`、`row-cache invalidated reason=...` |
| 官方路径切换 | `HandleTabClick` → `TrySwitchTabInPlace`。记录 `_openTabContext`；tab 栏保留不动，只更新已有 tab 按钮的下划线与 `interactable`，tab 栏位置和滚动区缩短量不变；把 `LayoutGroup` 中属于本面板的旧卡片先 `SetActive(false)` 再移出父节点并 `Destroy`（避免延迟销毁的旧卡片参与本帧布局），再 `FillOfficialRowCards` 创建新 tab 的卡片，`LayoutOfficialRows`、`ResetOfficialScroll`。保留 `_officialRowPrefab`，不重新克隆面板 |
| 机械风路径切换 | 保存 `_machineryList`（内容栈）和 `_machineryTabButtons`（tab id → 按钮与标签）。切换时 `Detach` 列表中 tab 分组之后的行并销毁其对象，再用缓存行创建新 tab 的行并 `Add`；更新 tab 按钮 `SetText`；`_machineryWindow.Validate()` |
| 自定义路径切换 | 打开时为「全部」行创建所有卡片，记录每行的元素（`row{i}.*`）及所属行；切换时按 `RowMatches` 对每行元素 `SetVisible`，更新 tab 按钮文字与可点击状态，`RebuildLayout` |
| 失败回退 | 局部切换抛异常或当前路径引用已失效时，调用原来的 `RefreshIfOpen` 整窗重建，并写警告日志 |
| 日志 | 切换 tab 写一条 `[printer-chip] tab-switch tab=... path=... visible=... mode=in-place/rebuild ms=...`；`tab-types` 只在缓存重算时写；卡片布局 `card-wrap` 日志保留 |
| 未改 | 分类规则、列表来源与排序、选择逻辑、存档、开关；版本 1.8.9 |

### 实现记录（2026-12-19 19:23）

- 已按上表实现。与计划的一处差异：官方路径切换 tab 时不重建 tab 按钮，tab 栏保留不动，只更新已有按钮的下划线和可点击状态。
- 关闭面板时 `CloseWindow` 会清缓存，因此 `RefreshIfOpen`（收回芯片等外部刷新）引起的重建会重新计算行，结果仍是最新内容。
- 切换 tab 时若语言、扫描记忆或缓存状态与打开时记录的不一致，或局部替换失败，退回原来的整窗重建。
- `python build.py --no-install` 编译通过；`python run_tests.py` PASS 6124；`python run_scan.py` Refused False，Findings 0。
- 游戏未运行，`python build.py` 已安装。build 与安装 DLL SHA-256 均为 `FCC72BD6C294B24F32FD3911F128AE643A1942BF2F8C2F45C5C689AB9A949106`。
- 备份：`backup-before-chip-tab-perf-20261219-192044`。版本仍为 1.8.9，未打包、提交、推送。游戏内表现待验证。
