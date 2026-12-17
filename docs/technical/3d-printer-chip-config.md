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
