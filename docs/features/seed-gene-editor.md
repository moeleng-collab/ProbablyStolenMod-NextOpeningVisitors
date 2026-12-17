# 种子基因编辑

记录日期：2026-12-15（t358u–t366u）。状态：**已实现并编译安装，游戏内悬停未验收**。

## 用户需求（原文要点）

- 扫描仪开启时可编辑种子基因；开关默认关闭。
- 双击种子打开常显窗口。
- t363u：悬停不穿透；滚动不回顶；窗口不回中心；相反基因互斥（t365u）。
- t366u：添加列表隐藏已有/互斥基因；悬停参考原版可编程芯片 paper CustomUI，不是 PrinterChipConfigUI 的 PixelWindow。

## 玩家可见行为

### 开关
- Modding 齿轮：**种子基因编辑**（`SeedGeneEditor`），**默认关闭**。

### 打开 / 常显 / 关闭
- 双击可编辑种子打开 **种子基因编辑** 窗口（常显）。
- 每条基因同一行：文字 + **+** / **-**；下方 **添加基因**；点击后展开可选列表。
- 关闭：窗口关闭、Esc、窗口内「关闭」；功能/扫描仪关掉后悬停触发 tooltip 时也会关。

### 悬停穿透（t366u paper + tooltip 拦截）
- 窗口建在 CustomUI **`paper`** 层（与原版 `ProgrammableChipHelper.OpenWindow(..., "paper")` 相同），不是 `overlay`，也不是 PixelWindow。
- `paper` 锚点 `attachStoreUI` + `isPaperUI`：创建时自动加 `StoreUI` 与 `PaperPanelFocusStamp`。
- `StoreUIManager.CheckRaycast` 在指针落在带 `StoreUI` 的控件上时置 `hoveringStoreUI`，原版用它抑制选择/拖拽等路径。`overlay` 不会挂 `StoreUI`。
- **物品详情 tooltip**：`ItemTooltipHandler.OnEventUpdate` **不读** `hoveringStoreUI`，只排除 `UIDragHandler.isDraggingAnyUI`。因此仅 paper/StoreUI **不能**保证挡住下面物品的详情提示。
- 另加 Harmony 前缀：编辑窗打开且 `StoreUIManager.hoveringStoreUI` 为真时（paper 窗指针在 StoreUI 上），跳过 `ItemTooltipHandler.OnEventUpdate` 并 `HideTooltip`。不用 `Input.mousePosition`（会触发 InputLegacyModule HardFlag）。
- 曾误参考 `PrinterChipConfigUI` 的 machinery `PixelWindow`；那不是用户截图里的可编程芯片窗。

### 滚动与窗口位置
- 列表使用 `BeginScrollFlexible`（可滚动）。
- 重建时保存 `window.Rect.anchoredPosition` 与滚动内容 `listContent.anchoredPosition`；`Show` 后用协程在帧末恢复（对齐原版芯片 `RestoreScrollPosition`）。
- 首次打开默认位置 `(0, 60)`。

### +／−／添加 / 互斥
- +／−／添加规则同前；− 不跑互斥。
- 添加／+ 提高等级时：exclusive / incompatible **拒绝**并提示；打开窗口不清理已有相反对。
- **添加列表（t366u）**：已有基因、以及与已有基因互斥/不相容的基因**直接不显示**。

### 存档与调试
- 基因写在 `PLANT_TRAIT_*` Tag。
- 调试日志走「调试日志」开关。
