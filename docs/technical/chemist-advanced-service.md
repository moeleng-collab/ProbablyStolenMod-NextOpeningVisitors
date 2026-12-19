# 进阶化学家 · 技术手册

- 状态：**已实现（开发中，未升版本）**。实现于 2026-12-19 t411u；代码已接入，待游戏内验收。
- 功能设计：[进阶化学家（化学家进阶服务）](../features/chemist-advanced-service.md)
- 前置条件（t406u 已确认）：进阶化学家必须在退休化学家解锁后才能解锁。退休化学家 id = `RETIRED_CHEMIST`。

## 1. 相关类型、方法与文件

| 内容 | 位置 |
| --- | --- |
| 人脉条目定义、注册、前置、价格、解锁状态 | `NetworkUpgrade`（`analysis/v046d/Assembly-CSharp/NetworkUpgrade.cs`） |
| 原版条目创建 | `NetworkUpgradeList`（`CreateRetiredChemistUnlock` 第 916 行） |
| 卡片与格子布局 | `NetworkUpgradeLayout.Build` / `PlaceCard` |
| 人脉界面、购买、前置提示 | `WildNetworkUI`（`RefreshSlot` 394、`ShowInfo` 469、`OnUseClicked` 560） |
| 官方模组接口 | `ModHelper.AddNetworkUpgrade(..., string[] prerequisites = null, ..., bool recommended = false)`（第 258 行）、`ModHelper.IsNetworkUpgradeUnlocked` |
| 化学用品拆开 | `MaterialDirectory.CommonChemicalSupplies` / `RestrictedChemicalSupplies` / `UnpackOrWarn` |
| 瓶装化学品与杂质 | `PreBuildChemHelper`（`SetImpurity`、各 `Create*Bottle`） |
| 反应推进 | `ChemicalHelper.HandleTemperatureReaction`（第 242 行）、`RunNightlyChemicalSimulation`（第 1200 行） |
| 经营有方已有拆包挂钩 | `src/SelectiveAdsorbentAdapter.cs`（`CommonChemicalAdsorbentUnpackPatch`、`ChemicalUnpackOrWarnAdsorbentPatch`） |
| 经营有方已有反应加速 | `src/ChemicalReactionSpeedAdapter.cs`、`src/ChemicalReactionSpeedRules.cs`（`AcceleratedOrder` 15 种） |
| 经营有方已有人脉条目 | `src/AutoEvidenceCallController.cs` 第 121–139 行，`NetworkUpgrade.RegisterModUpgrade` |
| 功能开关 | `src/FeatureSettingsState.cs`（`ModFeature`，已用到 34）、`FeatureSettings.cs`、`FeatureSettingsLocalization.cs` |

## 2. 界面归属

- 截图是原版人脉界面。「推荐」= `network_subtitle_Referral`（`NetworkUpgrade_zh`）。
- 日志 `Player.log`：`Registered (disabled, Workshop): 王尔德人脉拓展 Wilde Network Expansion v1.4.26`；`audit: perk_plus ... running=False`。
- 「模组制造」页签来自模组制造机，不在本功能范围内。

## 3. 接入方案（计划，未实现）

### 3.1 注册格子

- 新 id 建议 `NEXTOPENING_ADVANCED_CHEMIST`（最终名称实现时确定，避免与原版或其他模组冲突）。
- 使用 `ModHelper.AddNetworkUpgrade` 或与 `AutoEvidenceCallController` 相同的 `NetworkUpgrade.RegisterModUpgrade`：
  - `cost = 3000`
  - `subtitle = "Referral"`，`tab = ""`（基础页）
  - `prerequisites = ["RETIRED_CHEMIST"]`（t406u 已确认）
  - `iconKey = "RETIRED_CHEMIST"`（t410u 已确认复用退休化学家图标）
  - `titleProvider` / `descriptionProvider` 提供多语言文本
- 注册时机：模组启用时注册；存档加载后由 `NetworkUpgrade.AddMissingAfterLoad` 补进 `PlayerStore.networkUpgrade`。禁用时调用 `NetworkUpgrade.RemoveModUpgrades("nextopeningvisitors")`，自动证据清理条目 `NEXT_OPENING_VISITORS_AUTO_EVIDENCE` 的 `source` 也是 `nextopeningvisitors`（`AutoEvidenceCallController.cs` 第 36 行），按 source 移除会把它一起删掉。因此关闭本功能时，应按 id 单独移除，或移除后立即重新注册自动证据清理条目。
- 功能开关关闭时不注册或移除该条目，使格子不出现。

### 3.2 前置条件

- `NetworkUpgrade.IsHavePrerequisite()`：`prerequisite` 中任一项在运行时字典里不存在或未解锁（`state != 2`），即返回 false。
- 界面表现（原版逻辑，不需要额外补丁）：
  - `RefreshSlot`：前置未满足时图标透明度 0.5，价格标签使用 `priceTagUnavailable`。
  - `ShowInfo`：显示 `network_ui_prerequisite`（中文「此升级需要{0}。」），并隐藏解锁按钮。
  - `OnUseClicked`：`!value.IsReady()` 时直接返回，`IsReady()` 要求前置满足。
- 位置影响：见功能设计第 1 节。设前置后，`PlaceCard` 会把进阶化学家接到 `RETIRED_CHEMIST` 所在的链后面，推算位置为第 2 行第 2 列，而不是蓝框的第 3 行第 1 列。已确认：保留前置，接受这个位置，不做额外布局调整。

### 3.3 去杂质

- 候选方案 A：Harmony Prefix `PreBuildChemHelper.SetImpurity(GameItem, int, int)`。当「本功能开关开启 && 进阶化学家已购买」时跳过原方法。`SetImpurity` 目前只被 `PreBuildChemHelper` 的五个瓶子生成函数调用，因此影响范围就是拆开化学用品（以及调试面板生成的同类瓶子）。
- 候选方案 B：挂钩拆包流程，在拆开后清理新生成瓶子中的四种杂质组分。需要区分新旧瓶子，复杂度更高。
- 建议方案 A，但要确认 `SetImpurity` 没有其他调用者（已检索，只有 `PreBuildChemHelper` 内部调用）。
- 效果是否生效每次实时判断，不写入瓶子。

### 3.4 反应直接完成

- 在 `ChemicalHelper.HandleTemperatureReaction` 的 Harmony Postfix 中，当「本功能开关开启 && 进阶化学家已购买」时，循环推进 `ChemicalReactionSpeedRules.AcceleratedOrder` 中的 15 种反应（范围已由用户确认：只做这 15 种，过热分解、沸腾、氯消毒保持原版），直到某一轮没有变化或达到上限（例如 10000 步，防止死循环）。
- 与现有 10 倍加速的 Postfix 共存：直接完成生效时，10 倍加速多跑的步数不再影响结果；直接完成不生效时，10 倍加速保持现状。两个 Postfix 的执行顺序不影响最终结果，因为直接完成会推进到不再变化为止。
- 有变化时按原版方式调用 `WaterFeatureHelper.OnLiquidChanged` 刷新显示。
- 过夜模拟同样经过 `HandleTemperatureReaction`，因此也会直接完成。

- 小瓶酒精（已确认去掉 30% 水）：在 PreBuildChemHelper.CreateMiniAlcoholBottle 返回后，当本功能开关开启且进阶化学家已购买时，去掉该瓶中的 water，再把 alcohol 补到 250000 µL（t408u：每瓶酒精补满250毫升）。该方法只由拆开普通化学用品调用。补满后瓶内为 250 ml 酒精。

## 4. 数据保存位置

- 购买状态：原版 `PlayerStore.networkUpgrade[新 id].state`，随 `playerStore` 存档保存（`[ES3Serializable]`）。不另建存档字段。
- 功能开关：官方模组设置，沿用 `FeatureSettings` 的保存方式。新增 `ModFeature` 值建议 35。

## 5. 日志

- 调试日志使用 `DebugLog`，受「调试日志」开关控制，前缀 `[debug]`，建议标签 `[advanced-chemist]`。
- 记录内容：
  - 注册或移除格子：id、开关状态、前置。
  - 打开人脉界面或购买时：退休化学家是否解锁、进阶化学家状态、价格（基础价与 `GetCost()`）。
  - `SetImpurity` 跳过：瓶子、原本会加入的杂质量（如可取得）。
  - 反应直接完成：容器、推进轮数、命中的反应、是否达到上限。
  - 异常：另写一次 Warning。

## 6. 测试计划

- 纯规则测试：
  - 生效条件 = 功能开关 && 已购买。
  - 前置未满足时不可购买。
  - 反应循环在无变化时停止，达到上限时停止。
  - 新开关默认开启，id 不与已有值冲突。
- `python run_tests.py`、`python run_scan.py`（确认没有 reflection-external、native、dynamic-code、threads）。
- 游戏内验收：按功能设计第 12 节逐项检查，重点看前置未满足时的界面表现和格子位置。
- Hook/UI 相关 DLL 改动后需要完全退出游戏再启动。

## 7. 风险

- 前置导致位置偏离蓝框（见 3.2）。
- `GetCost()` 的难度和特质修正使显示价格不等于 3000。
- 直接完成循环的性能：每个容器每秒可能多跑多轮，需要上限保护。
- 反应之间相互影响（例如产物又参与另一反应）时，循环次数可能增加，但仍应收敛；需要测试。
- 与其他修改人脉布局或 `SetImpurity` 的模组共存时的顺序问题。当前这两个相关模组未启用。
- 移除条目时，如果按 source `nextopeningvisitors` 移除，会连带删掉自动证据清理条目。

## 8. 已确认的其余决定（t410u）

- 3000 是基础价。
- 包括管制化学用品。
- 解锁前已拆开的瓶子不清理。
- 服务生效时，即使 10 倍加速开关关闭，15 种制药生产和提纯反应仍然直接完成。
- 图标复用退休化学家图标。
- 说明文字中文：解锁后，拆开化学用品得到的物品不再含杂质。制药生产和提纯反应直接完成。

## 9. 实现记录

- id：`NEXTOPENING_ADVANCED_CHEMIST`
- source：`nextopeningvisitors.advanced_chemist`（关闭功能时按该 source 移除，避免删掉自动证据清理）
- `ModFeature.AdvancedChemist = 35`，默认开启
- 文件：`src/AdvancedChemistRules.cs`、`AdvancedChemistLocalization.cs`、`AdvancedChemistAdapter.cs`；测试 `tests/AdvancedChemistRulesTests.cs`
- 挂钩：`PreBuildChemHelper.SetImpurity` Prefix、`CreateMiniAlcoholBottle` Postfix、`ChemicalHelper.HandleTemperatureReaction` Postfix
- `ChemicalReactionSpeedAdapter.RunStep` 改为 internal，供进阶化学家复用；进阶生效时 10 倍加速提前返回

## 10. 解锁后卡顿修复（2026-12-19 t412u / t413u）

### 10.1 现象与原因

- 现象（t412u）：解锁进阶化学家之后游戏一直很卡。
- 日志：购买后 `Player.log` 出现 529 条 `[advanced-chemist] instant-complete`，全部是 `passes=10000 hitLimit=True`；涉及 23 个容器（脂合剂瓶、催化菌种瓶、储水罐、标准水瓶、水罐等），每个约每秒重复一次；命中的反应只有 `MicrobeHeat` 和 `OrganicWasteHeat`。
- 原因：`AfterVanillaTick` 原来用 `ChemicalReactionSpeedAdapter.RunStep(...) > 0` 判断这一轮有变化。原版 `ChemicalHelper.HandleMicrobeHeat`（第 1030 行）只要 microbe > 0 就返回 1，温度低于 70°C 时把原数量原样写回；`HandleOrganicWasteHeat`（第 1083 行）只要 organic_waste > 0 就返回 1，温度低于 80°C 时不改数量，末尾仍 `return 1`。于是循环一直认为有进展，每个液体容器每秒都跑满 `MaxInstantPasses = 10000` 轮，每轮 15 种反应，造成持续卡顿。
- 另外核对：`HandleMethylolHeatReaction` 在温度窗口内但还原剂为 0 时，`amountToReact = 0`，仍写回原值并返回 1，也属于「返回值大于 0 但分量不变」。

### 10.2 修复

- `src/AdvancedChemistAdapter.cs` 的 `AfterVanillaTick`：
  - 每个反应前后各取一次 `WaterHelper.GetLiquidParts(container)`（每次返回新数组），分量有变化才把该反应记入 hits。
  - 每轮开始时的分量和该轮最后一个反应之后的分量比较；该轮所有液体分量都没变，就停止循环（停止原因 `unchanged`）。
  - 真正在进行的反应仍会在当秒内反复推进，直到分量不再变化；`MaxInstantPasses = 10000` 保留作为保险（停止原因 `limit`）。
  - 只有液体真的变过才调用 `WaterFeatureHelper.OnLiquidChanged`。
  - 液体从未变化时不打 `instant-complete` 日志，避免空闲容器每秒刷屏；有实际变化时日志增加 `stop=unchanged|limit|empty`。日志仍走 `DebugLog`，受调试日志开关控制。
- `src/AdvancedChemistRules.cs`：新增 `LiquidPartsChanged(before, after)` 和 `StepChangedLiquid(reportedResult, before, after)`，后者忽略返回值，只看分量。`ShouldStopInstantLoop` 不变，传入的 `passChanged` 改为分量比较结果。
- 范围不变：仍只处理原来 10 倍加速的 15 种制药生产和提纯反应；过热分解、沸腾、氯消毒保持原版；温度条件仍由原版函数决定。说明文字、价格、前置、开关默认值、小瓶酒精去水并补满 250 ml 的行为不变。
- 测试：`tests/AdvancedChemistRulesTests.cs` 增加「返回值大于 0 但分量不变时停止」（MicrobeHeat、OrganicWasteHeat 两种情形）、「分量变化时继续」、长度不同、模拟循环（空闲容器 1 轮即停；真实反应推进到分量不变后停止）。
- 备份：`backup-before-advanced-chemist-lagfix-20261219-203152`。
- 未升版本、未打包、未提交。游戏内是否还卡，待用户验收。

## 11. 「直接完成」改为只在成分光谱仪扫描时触发（2026-12-19 t414u）

- 用户追加限制（t414u）：「直接完成」只有在使用化学成分扫描仪对具体某一个溶液进行扫描时，才单独对这个溶液触发，不要一次性对每个装着液体的容器都进行。
- 对应物品：`chem_scanner`，中文名「成分光谱仪」。不是水质扫描仪 `aquascan`。
- 入口：`MedsItemDirectory.ChemScanner` 的 `onItemTargetItemFunc` 调用 `ChemScannerUIManager.Instance.Open(s, t)`（`MedsItemDirectory.cs` 第 480 行）。`Open` 目前只被这一处调用。`Open` 打开面板后启动协程，面板打开期间每秒调用 `RefreshUI`。
- 实现：
  - 删除挂在 `ChemicalHelper.HandleTemperatureReaction` 上的 `AdvancedChemistInstantReactionPatch`。普通每秒反应和夜间模拟（同样经过 `HandleTemperatureReaction`）不再触发直接完成。
  - 新增 `AdvancedChemistChemScannerOpenPatch`：Harmony Postfix 挂在 `ChemScannerUIManager.Open(GameItem scanner, GameItem water)`，调用 `AdvancedChemistAdapter.AfterChemScannerOpen(water)`，只对这一个被扫描目标执行一次直接完成。
  - 不挂 `RefreshUI`，所以面板打开期间每秒刷新不会重复触发。
  - 服务未生效（开关关或未购买）时直接返回，扫描保持原版。目标不是液体容器或为空时，沿用原来的 `WaterHelper.IsEmpty` 判断跳过。
  - 直接完成仍只处理 15 种制药生产和提纯；温度条件不变；停止判断仍按第 10 节的液体分量比较，扫描低温且含微生物或有机废物的容器不会跑满 10000 轮。
  - 调试日志：触发时 `[advanced-chemist] chem-scan trigger target=...`；服务未生效时 `chem-scan skip=service-inactive`。
- 与 10 倍加速的关系：原来进阶生效时 `ChemicalReactionSpeedAdapter.AfterVanillaTick` 直接返回，跳过 10 倍额外轮次，因为当时每秒都会直接完成。改为扫描触发后，如果继续跳过，解锁后未扫描的容器会退回原版速度。因此去掉这处提前返回：未扫描时按 10 倍加速开关决定速度；扫描时只对被扫描溶液直接完成。这一点是本次实现的判断，待用户确认。
- 新增规则 `AdvancedChemistRules.ShouldInstantCompleteOnTrigger(serviceActive, chemScannerScanAction)` 及测试。
- 备份中另存了 `src/ChemicalReactionSpeedAdapter.cs`。
- 游戏内效果待用户验收。
## 12. 「直接完成」改为扫描界面打开期间持续生效（2026-12-19 t416u）

- 用户要求：扫描界面打开期间，当前被扫描的那一个溶液里，15 种制药生产和提纯反应持续直接完成，包括界面打开之后才开始、或随后加入试剂才开始的反应；关闭扫描仪或改扫另一个溶液后，上一个溶液的直接完成消失。
- 第 11 节的实现只在 `ChemScannerUIManager.Open` 的 Postfix 里执行一次直接完成。t415u 日志：第 2838 行水罐#6803 出现 `chem-scan trigger`，当时是 26°C 的 `MicrobeHeat`，分量不变，没有 `instant-complete`；第 2841–2844 行蛋白质沉淀在扫描之后才开始，按 10 倍加速进行。

### 12.1 原版关闭与切换路径（`analysis/v046d/Assembly-CSharp`）

- `ChemScannerUIManager.Open(scanner, water)`：`water != null` 时 `panel.SetActive(true)`，`currentScannedItem = water`，启动协程每秒 `RefreshUI`。唯一调用者是 `MedsItemDirectory.ChemScanner` 的 `onItemTargetItemFunc`（第 480 行）。改扫另一个溶液会再次调用 `Open`，覆盖 `currentScannedItem`；已在运行的旧协程不会停止，但新旧协程都只在 `panel.activeSelf` 时刷新。
- `ChemScannerUIManager.Close()`：`panel.SetActive(false)`，`StopCoroutine(coroutine)`，`currentScannedItem = null`。
- `Close()` 的调用者：`StoreUIManager.CloseUI("chem_scanner")`（第 996–998 行，面板关闭按钮经 `StoreUI.cs` 第 95 行转入）；`EmporiumEntry.OnLeaveStore` 中 `CloseIfOpen(ChemScannerUIManager.Instance?.panel, ... Close())`（第 708–711 行）。
- `EmporiumEntry.OnLeaveStore` 之后对所有 `StoreUI` 和挂在 Canvas 或 DockRoot 下的 `UIDragHandler` 调用 `SweepClose`（第 756–768、795–807 行）：除个别例外外直接 `panel.SetActive(false)`，不调用 `Close()`。若扫描面板属于这两类，离开商店时可能面板已隐藏而 `currentScannedItem` 仍是上一个溶液。
- 结论：打开状态以 `panel != null && panel.activeSelf` 为准，面板被隐藏但没调用 `Close()` 时也视为关闭；当前溶液以 `currentScannedItem` 为准，用引用相等比较。

### 12.2 实现

- `src/AdvancedChemistAdapter.cs`：
  - 新增 `IsCurrentChemScanTarget(GameItem container)`：取 `ChemScannerUIManager.Instance`，要求 `panel != null && panel.activeSelf`，并且 `ReferenceEquals(currentScannedItem, container)`。不保存任何「扫描过」的状态。
  - 新增 `AfterContainerTick(GameItem container)`：容器不是当前扫描目标时立即返回；是当前目标且服务生效时，调用原有 `AfterVanillaTick(container)`。服务未生效时不直接完成。
  - `AfterChemScannerOpen(water)` 保留：打开界面时立即对这个溶液执行一次直接完成，这样打开时已经在进行的反应不必等到下一秒。日志由 `chem-scan trigger` 改为 `chem-scan open target=...`。
  - 新增 `AdvancedChemistScanHoldTickPatch`：Harmony Postfix 挂在 `ChemicalHelper.HandleTemperatureReaction(GameItem container)`，调用 `AfterContainerTick(container)`。该函数由容器的每秒回调 `containerTempTick` 调用，夜间模拟 `RunNightlyChemicalSimulation` 也经过它。每秒检查一次当前扫描目标，因此界面打开后才开始的反应会在开始后的那一秒内直接完成。
  - 对非当前目标的容器，这个 Postfix 只做一次面板状态和引用比较，不执行反应，不写日志，不会恢复成对所有容器每秒直接完成。
  - `AfterVanillaTick` 的循环和停止判断不变：用 `WaterHelper.GetLiquidParts` 前后分量判断，分量不变即停，不用反应返回值；上限 10000 轮保留。液体没有变化时不写 `instant-complete`，所以界面打开期间没有变化的秒不会刷日志。
  - 温度条件仍由原版反应函数决定。10 倍加速：`ChemicalReactionSpeedAdapter.AfterVanillaTick` 不跳过；两个 Postfix 的先后顺序不影响结果，扫描界面打开的当前溶液会被推进到分量不再变化。其他容器按 10 倍加速开关走。
- `src/AdvancedChemistRules.cs`：新增 `ShouldInstantCompleteWhileScanned(serviceActive, panelOpen, isCurrentTarget)`，三者都为真才直接完成。`ShouldInstantCompleteOnTrigger` 保留给打开界面时的那一次。
- `tests/AdvancedChemistRulesTests.cs`：新增持续生效条件的组合测试（服务未生效、面板关闭、不是当前目标时都不直接完成）。
- 范围、拆包去杂质、小瓶酒精去水并补到 250 ml、说明文字不变。不使用 Harmony Traverse 或其他反射，不引用 Unity.Localization。
- 备份：`backup-before-advanced-chemist-scan-hold-20261219-211943`。
- 未升版本、未打包、未提交。游戏内效果待用户验收。
