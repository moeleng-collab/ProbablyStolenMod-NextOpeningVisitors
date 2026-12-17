# 种子基因编辑 · 技术手册

## 目标与非目标

- 目标：功能开 + 扫描仪开时，**双击种子**打开常显 CustomUI 编辑窗；每条基因的 +／− 与该基因文字在同一行并紧跟其后；最后一条基因下方「添加基因」，点击后才展开列表；默认关。
- 非目标：tooltip 行内 ButtonElement；`BeginRow`/`TextAnchor`（会拖入 TextRenderingModule，Scanner 5 拒绝）；改版本/打包；Module Crafter。

## 原版锚点

| 点 | 用途 |
| --- | --- |
| `ItemMouseDoubleClickHandler.DoubleClickAction` | 双击入口（与上锁物资箱同一方法；该类**声明**了此方法） |
| `CustomUIManager.Window` / `CustomUIBuilder` | 常显窗口、`AddLabel`/`AddButton`/`BeginScroll`（不用 `BeginRow`） |
| `PlantGeneticsHelper.GetTraits` / `SetTraitRank` / `RankLabel` / `DescribeEffect` | 数据与展示 |
| `PlantGeneticsHelper.IsScannerOn` | 扫描仪条件 |
| `ModHook.OnCreateTooltipLate` | 窗口已开但条件失效时自动关闭 |

## 设计

### 交互（2026-12-15 t361u）

- Harmony Prefix `ItemMouseDoubleClickHandler.DoubleClickAction`：`MayEdit` 时 `Open` 并跳过原版双击。
- 窗口 `SetCloseOnEscape(true)`、可拖拽；另有「关闭」按钮；`onClose` 清状态。
- 条件失效关闭：`SetEnabled(false)`、Unregister/Cleanup、每次 +/−/添加前 `EnsureEditable`、以及 `OnCreateTooltipLate` 巡检。

### 样式修复原因（原 tooltip 方案）

- 悬停消失：控件挂在 `ItemTooltipHandler` 详情上，离开种子且未命中控件即 `Hide`；用户无法稳定移到 +/−。
- 青色方块：`new ButtonElement(..., Color.Blue)` 使用图集 `button_up_blue`（青/青色块）。`+/-` 强制宽 18，`SetRenderingParent(tooltip)` + TMP 行 `InverseTransformPoint` 定位错误，按钮重叠基因文字并堆在详情外；字形被裁切或几乎不可读。现已废弃该路径。

### 规则 / 开关

- `SeedGeneEditorRules`；`ModFeature.SeedGeneEditor=33`；`DefaultEnabled=false`。

### 扫描

- 禁止 `BeginRow`/`TextAnchor`、`Input.mousePosition`、`RectTransformUtility`、`AccessTools`/`Traverse` 读私有字段、直接引用 Unity.Localization。
- 允许：`CustomUIBuilder.BeginScroll`/`AddButton`/`AddLabel`（与滴管剂量、打印机芯片回退窗相同）。
- Harmony 目标必须是**声明**该方法的类型（`DeclaredMethod`）。不要再给 `ItemTooltipHandler` 打 `OnEventMouseMove`（该方法在 `EmptyActionHandler`）。本功能已不再需要鼠标移动补丁。

### 加载失败修复（仍有效的教训）

- 曾用 `[HarmonyPatch(typeof(ItemTooltipHandler), "OnEventMouseMove")]` → Init failed / Undefined target method。

### 同一行布局（2026-12-15）

- 问题：CustomUI 内容是 VerticalLayoutGroup。BuildWindow 依次 AddLabel、AddButton("+")、AddButton("-")，所以 +／− 落在基因文字下方，而不是后面。
- 做法：仍用 AddLabel / AddButton 创建控件。字体应用之后，ArrangeGeneRows 为每条基因新建一个带 HorizontalLayoutGroup 的行，把该基因的标签、+、− 按这个顺序移进去。不调用 BeginRow、BeginColumn、BeginPanel，也不设置 childAlignment，因为这些会在调用处写入 TextAnchor。BeginGrid 的格子等宽，基因长文本和小按钮不好共用，所以不用。
- 标签宽度按 TMP preferredWidth 计算并限制上限，flexibleWidth 为 0，因此 + 紧跟文字，− 紧跟 +。文字过长时标签在上限宽度内换行，按钮仍在同一行。
- 「添加基因」仍在滚动区中、最后一条基因之后；基因列表仍只在点击「添加基因」后出现。


### 悬停：原版 paper CustomUI（2026-12-15 t366u 纠正）

- **参考**：`analysis/programmable-chip-v2/ProgrammableChipHelper.decompiled.cs` 的 `OpenWindow`，`CreateWindow(..., "paper")`，不是 `PrinterChipConfigUI` 的 PixelWindow。
- **机制**：
  1. `CustomUIManager.ResolveAnchor("overlay")` 恒为 null，窗口进运行时 Overlay 画布，**不**加 `StoreUI`。
  2. `ResolveAnchor("paper")` 取 paper 锚点；若 `attachStoreUI`，则 `root.AddComponent<StoreUI>().isPaperUI = …`，paper 时再加 `PaperPanelFocusStamp`（见 `CustomUIManager.CreateWindow` 与 `CustomUICanvasAnchor` 注释：hover detection）。
  3. `StoreUIManager.CheckRaycast` / `PerformRaycastOnCanvas`：命中父级含 `StoreUI` 的 Graphic 时 `hoveringStoreUI = true`。
  4. 原版多处据此清空/抑制店内悬停与点选（如 `SelectableElementHandler`、`ItemSelectHandler` 等）。
- **本窗**：`CustomUIManager.Window(id, title, "paper")` + `BeginScrollFlexible` + 位置/滚动内容保存，Show/RebuildLayout 后同步写回（不用 StartCoroutine）。仍不用 `BeginRow`（避免 TextAnchor / TextRenderingModule）。同排 +/− 继续用 `ArrangeGeneRows`。
- **列表过滤**：`ShouldOfferInAddList` 隐藏已有与冲突候选。
- **互斥**：`FindApplyConflict` 拒绝策略保留，不回退。

### 物品详情 tooltip 拦截（t366u 续）

- **依据**：`ItemTooltipHandler.OnEventUpdate` 用 `RenderHandler.RaycastElement<TooltipListener>`，仅排除 `UIDragHandler.isDraggingAnyUI`；反编译中 `hoveringStoreUI` 的调用方有 ItemSelect/Drag/Selectable 等，**不含** `ItemTooltipHandler`。因此 paper/StoreUI 不能单独保证挡住物品详情提示。
- **做法**：`SeedGeneEditorTooltipBlockPatch` Harmony 前缀 `ItemTooltipHandler.OnEventUpdate`。`ShouldSuppressItemTooltips`：编辑窗存活且 `StoreUIManager.hoveringStoreUI`（paper/StoreUI 命中）→ `HideTooltip` 并跳过原方法。不读 `Input.mousePosition`（Scanner 拒 InputLegacyModule），不用 `RectTransformUtility`，不用反射。
- **paper 层仍保留**：继续挂 StoreUI，处理选择/拖拽等悬停约定；详情 tooltip 由本补丁单独处理。

### 双击前缀与原版行为

- SeedGeneEditorDoubleClickPatch 在 MayEdit 时打开窗口并返回 false，从而跳过原版 DoubleClickAction。
- 原版 DoubleClickAction 调用 ClickAction。默认 SingleClickInteract / SingleClickActivate 为 false，因此 interact 与 activate 都为 true。种子初始化（HydroponicHelper.InitSeedItem）不设置 examineWindow、contentWindow 或激活回调。没有这些时，原版双击种子通常没有可见动作，也不会种植；种植是把种子拖到水培槽。
- 同一方法上还有 LockedCrateAutoUnlockDoubleClickPatch 与 LargeChemJarDoubleClickPatch。它们只在上锁箱子或大罐时返回 false，对种子返回 true。Harmony 会执行全部前缀；任一个返回 false 就跳过原版。种子不会被这两个前缀拦截，因此不阻止基因编辑窗口打开。未改此前缀。
