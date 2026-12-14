# 技术手册：地下交易所增强

- 状态：**源码已实现**（2026-12-09）；下列模块文件已存在。游戏内验收未执行。2026-12-10 凌晨：第 3 条增加清晨／清晨读档判定、按“打开”边沿清除、边框精灵与诊断日志。2026-12-10 早上（t245u）：第 3 条视觉改为按精灵 alpha 生成的贴边轮廓线＋外发光＋彩虹循环（8 秒）。
- 功能说明：[underground-exchange-enhancements.md](../features/underground-exchange-enhancements.md)
- 游戏：`0.46D`

## 模块划分

| 模块 | 职责 | 计划文件 |
| --- | --- | --- |
| 纯规则 | 是否循环兑换、是否高亮、是否允许桶上开清单；可测、不碰 Unity | `src/UndergroundExchangeRules.cs` **implemented** |
| 轮廓蒙版纯逻辑 | 由 alpha 生成贴边轮廓线＋外发光蒙版；彩虹色相周期；可测、不碰 Unity | `src/TrashSilhouetteOutlineRules.cs` **implemented** |
| 适配器 | Harmony `HandleExchange`；卷帘／内容窗轮询；轮廓发光宿主（读精灵 alpha、生成蒙版、对齐、彩虹着色）；打开／关闭 `ExchangeUIManager` | `src/UndergroundExchangeAdapter.cs` **implemented** |
| 开关 | `ModFeature.UndergroundExchangeEnhancements = 26`，归入 `ui.groupTrade` | `FeatureSettingsState` / `FeatureSettings` / 11 语本地化 **implemented** |
| 测试 | 规则层用例 | `tests/UndergroundExchangeRulesTests.cs` **implemented** |

## 原版调用链（确认）

1. 夜间保洁 `PlayerStore.HandleJanitorial` →（解锁且非 BM_DISTRUSTED）`exchangeManager.Reset()` → `HandleExchange()` → `ClearTrash()` → `TransferBuffer()`。
2. `HandleExchange`：合并常驻 + 当日促销 → priority 降序 → `CanAccept`（齐套且 `currentBarterCounter > 0`）→ 单次 `Accept`。
3. `Accept`：再次确认齐套 → `currentBarterCounter--` → `onAccept` → `Destroy` 输入物。**不**再检查 counter，故循环调用 `Accept` 即可多兑；本功能以 `IsRequiredItemPresent` 为循环条件，绕过每晚 counter。
4. 开店：`StoreShutterButton.OpenShutter` → `ModHook.OnShutterOpenedLate`。
5. 清单 UI：`ExchangeUIManager.OpenPanel`／`ClosePanel`（与 `exchange_directive` 相同）。

## 补丁与宿主

### HandleExchange（功能开）

- Harmony Prefix：功能关闭 → `return true`（原版）。
- 功能开启：自建与原版相同的 barter 列表与排序；对每条 `while (IsRequiredItemPresent() && guard < 256) { Accept(); ModProgressReputation(75); }`；`return false`。
- 异常：记日志；尽可能不破坏后续 `ClearTrash`（Prefix 内吞掉异常并 `return false` 若已部分执行——实现时优先保证单次调用原子性：异常则停止继续 Accept，仍 `return false` 以免原版再兑一次）。

### 高亮

- `SetEnabled(true)` 订阅 `ModHook.OnShutterOpenedLate`、`ModHook.OnWakingUpLate`、`ModHook.OnGameLoadedLate`、`ModHook.OnNewGameStarted`，并确保轻量 `MonoBehaviour` 宿主。
- 判定入口统一为 `EvaluateTrashHighlight(trigger, newMorning)`：
  - `HandleMorningStarted`（`OnWakingUpLate`，`newMorning = true`）；
  - `HandleGameLoaded`（`OnGameLoadedLate`）：先 `ReloadDeliveredFromSave`，清 `_highlightPending` 与 `_acknowledgedThisMorning`，仅当 `storeState == MORNING`（`ShouldEvaluateTrashHighlightOnLoad`）时以 `newMorning = true` 判定；
  - `HandleShutterOpened`（`OnShutterOpenedLate`，`newMorning = false`）。
- 条件：`FeatureSettings` 开且 `isExchangeUnlocked` 且（桶内有可兑投入物 **或** 桶内仍有记录的交易所交付物）且本清晨未被“打开垃圾桶”确认（`ShouldActivateTrashHighlight`）→ `_highlightPending = true`。
- 日志：`Trash exchange highlight (<trigger>): pending=…, inputs=…, exchangeDeliveries=….`，trigger 为 `morning started` / `save loaded in morning` / `shutter opened`。
- 旧日志字符串 `Trash exchange highlight at opening: …` 已改为上述格式。

#### 清晨判定缺失（第 3 条第二次修正，t244u）

- 现象：23:17:02 `Exchange delivery recorded: 14 …; 14 delivered item(s) tracked in trash.`，23:17:03 醒来第 6 天；存档 `storeState = 2`（MORNING），桶内 14 件 `uniqueId` 与 `underground_exchange.delivered_unique_ids` 完全一致；但之后没有判定日志。
- 原因：`_highlightPending` 只在 `OnShutterOpenedLate` 置位。玩家在清晨、拉卷帘之前查看垃圾桶，此时从未判定。
- 修正：清晨醒来与清晨读档时判定；保留卷帘判定。

#### 交付物记录（第 3 条修正，2026-12-09）

- 原因：原实现只把垃圾桶内容和配方**投入条件**（`BarterCondition.IsItemValid`）比对。夜间顺序是 `HandleExchange`（投入物被消耗，回报进 `itemsBuffer`）→ `ClearTrash`（销毁剩余非保留垃圾）→ `TransferBuffer`（回报放入垃圾桶）。第二天开店时桶里是回报（工程箱等），不是投入物，所以不亮。
- Harmony `ExchangeManager.TransferBuffer` Prefix：快照垃圾桶内所有子物品 `uniqueId -> unitCount`（`GetUniqueID()` 会给 0 的物品分配 id；忽略 ≤ 0 的固定设施 id）。
- Postfix：再快照一次；`DetectDeliveredUniqueIds` 取新出现或数量增加（堆叠合并）的 id；`MergeDeliveredRecords` 保留之前仍在桶内的交付 id，加入本次交付 id。日志：`Exchange delivery recorded: …`。
- 不改物品标签、不加组件；只记录 `uniqueId`。
- 持久化：`ModHelper.SetModData("nextopeningvisitors", "underground_exchange.delivered_unique_ids", "id,id,…")`，存于 `PlayerStore.modData`（`[ES3Serializable]`，随存档）。`OnGameLoadedLate` 与开关重新启用时 `ReloadDeliveredFromSave`；`OnNewGameStarted` 清空内存记录。
- 宿主 `Tick`：先检查 `PlayerStore.HasInstance`，避免在菜单／场景重置时 `PlayerStore.Instance` 新建 PlayerStore 并抛 NRE（日志中 22:26、22:35 的 “Trash exchange highlight tick failed” 与 “Scene menu reset” 同时出现）。
- 宿主每帧：若 pending 且垃圾桶 `GameItemElement` 可用 → 显示轮廓发光（节点名 `NextOpeningVisitors.TrashExchangeSilhouetteGlow`，彩虹色，与需求高亮区分）。
- **已移除**（t245u）：按占格用 `DemandHighlightShapeRules.ExternalEdges` 逐格画矩形边段（`PlaceEdge`，左右边内缩成虚线）。`DemandHighlightShapeRules` 本身保留给需求高亮。

#### 贴边轮廓发光（第 3 条第三次修正，t245u）

- 旧问题：占格 6×9 是 96×144 的矩形，比可见画面大（精灵四周透明留白：左 6、上 7、右 7、下 6 像素）；左右竖边每格内缩 → 虚线、离画面有间隙；颜色固定 `RGBA(110,190,255,245)`。
- 精灵核对：`items_furniture` 图集中的 `trashcan0/25/50/75/100` 均为 96×144，`textureRect` 等于 `rect`，`textureRectOffset = 0`，轴心 (0.5, 0.5)，pixels-per-unit 100，贴图可读；alpha 只有 3（留白）和 255（画面）。外轮廓：左上从 (20, 7) 斜下到 (6, 43)，右下从 (88, 119) 斜下到 (79, 137)。无内部透明洞。
- 纯逻辑 `TrashSilhouetteOutlineRules.BuildOutlineMask(width, height, spriteAlpha, outputRgba)`：
  - `spriteAlpha[i] > 16` 为画面。
  - 透明像素到最近画面像素的欧氏距离 d（只在半径 6 像素邻域内搜索）：d ≤ 1.5 → 轮廓线 alpha 255（包含斜对角相邻，阶梯斜边连续）；1.5 < d ≤ 5.5 → 光晕 alpha = 0.75 × (1 − (d − 1) / 4.5) ^ 1.2；其余 0。
  - 输出白色 RGB＋alpha 蒙版；着色由 `Image.color` 完成。
  - `RainbowHue(timeSeconds)`：`time / 8` 的小数部分，返回 [0, 1)。
- 适配器读取 alpha：`background.image.sprite` → 贴图可读则 `GetPixels32()`，否则 `RenderTexture.GetTemporary` ＋ `Graphics.Blit` ＋ `ReadPixels`；按 `sprite.textureRect` 拷入按 `sprite.rect` 尺寸排列的 alpha（加 `textureRectOffset`）。Unity `GetPixels32` 为左下原点，写回同一顺序，不翻转。
- 生成 `Texture2D(RGBA32)`，`filterMode = Point`，`wrapMode = Clamp`；`Sprite.Create(tex, rect, sprite.pivot, sprite.pixelsPerUnit, 0, SpriteMeshType.FullRect)`。精灵引用变化时重新生成并释放旧贴图；生成失败则本精灵不再重试并记日志。
- 对齐：发光节点父级为 `element.rotator`；每帧复制 `element.background` 的 `anchorMin/Max`、`pivot`、`sizeDelta`、`anchoredPosition`、`localScale`、`localRotation`。垃圾桶旋转／翻转由 `rotator` 施加，发光节点在其下随之变换。
- 层级：发光节点放在 `background` 前一个同级位置（画在精灵后面），垃圾桶画面不被染色，轮廓外的线和光晕可见。`raycastTarget = false`。
- 彩虹：每帧 `Color.HSVToRGB(RainbowHue(Time.unscaledTime), 0.72, 1)`，参考图轮廓线饱和度约 0.71–0.74、明度约 0.92–0.97。
- 出现／消失条件不变：清晨醒来、清晨读档、拉起卷帘判定；打开垃圾桶内容窗清除；开关关闭或未解锁不显示。
- 清除：只在垃圾桶内容窗**关闭→打开**的变化时（`TrashJustOpened(_trashWasOpen, trashOpen)`，且已有上一次采样 `_trashVisibilityKnown`）→ pending=false、`_acknowledgedThisMorning = true`、隐藏发光，日志 `Trash exchange highlight cleared: trash content window opened.`。原先按“当前可见”判断，若窗口在未打开时报可见会每帧清除。
- 发光节点：`EnsureGlowNode` 在节点缺失或已销毁时重建，父级不是当前 `rotator` 时重新挂上。
- 显示日志：`Trash exchange highlight shown: silhouette glow, sprite=…, rect=…, alpha=readable/rendertexture, opaque=…, line=…, glow=…, spriteNodeSize=…, behindSprite=yes/no, rotator=active/inactive, cycle=8s.` 与 `Trash exchange highlight hidden: <原因>.`，仅在状态字符串变化时写一次。
- 调试日志开关（t246u，2026-12-10）：`EvaluateTrashHighlight` 的 pending 日志、`ClearHighlight` 的 cleared 日志、`RecordTrashAfterTransfer` 的 `Exchange delivery recorded`、`LogVisualState` 的 shown／hidden 日志改走 `DebugLog.Log`；开关为 `ModFeature.DebugLogging = 27`。见 [调试日志开关技术手册](debug-logging.md)。
- **不**向 `DemandHighlightUI` 注入逻辑。

### 清单直显

- 宿主检测垃圾桶内容窗可见性边沿：false→true 且允许显示 → `OpenPanel(trashcan)`，`_openedByMod = true`。
- true→false 且 `_openedByMod` → `ClosePanel()`，清标记。
- 允许显示 = 功能开 ∧ `isExchangeUnlocked`。

## 纯规则 API（planned）

```
ShouldBypassDailyBarterLimit(featureEnabled) -> bool
ShouldEvaluateTrashHighlight(featureEnabled, exchangeUnlocked) -> bool
TrashContainsTradable(items, conditionMatchers) -> bool  // 测试用抽象
ShouldShowTradeListOnTrash(featureEnabled, exchangeUnlocked) -> bool
ShouldClearHighlightOnTrashOpen(highlightActive, trashContentVisible) -> bool
ShouldEvaluateTrashHighlightOnLoad(isMorning) -> bool
ShouldActivateTrashHighlight(conditionMet, acknowledgedThisMorning) -> bool
TrashJustOpened(wasOpen, isOpen) -> bool
MaxAcceptsPerBarter -> 256
```

条件匹配在适配器内调用真实 `BarterCondition.IsItemValid`；规则测试用委托／假谓词。

## 开关关闭与禁用模组

- `ApplyFeature` → `UndergroundExchangeAdapter.SetEnabled(IsEnabled(...))`。
- 关闭：退订卷帘、销毁宿主／发光节点与蒙版贴图、若 `_openedByMod` 则 ClosePanel、不再 Prefix 改兑换。
- `OnDisable` 整模组：同上。

## 验收分层

- 纯规则：开关门闩、未解锁不亮／不显清单、齐套多套逻辑用假数据。
- 编译 + 安装到 `Mods/NextOpeningVisitors`。
- 官方扫描。
- 游戏内：完整退出重启后由用户验收（本轮不声称已验收）。