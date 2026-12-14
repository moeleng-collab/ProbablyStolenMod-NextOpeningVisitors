# 化学反应加速

记录日期：2026-12-10（t234u 提出，t236u 补充，t259u 开工，t270u 改为 10 倍速）。状态：**已实现、已编译安装到本地 Mods，游戏内未验收**。

## 用户需求（原文）

- 「5. 化学反应速度加快，指的是加入酸碱中和蛋白质，加热板化学反应」
- 补充：「化学反应速度不只是这两个，其它药品所需进行的化学反应也需要加快」

## 玩家可见行为

- 开关开启时，制药需要的液体化学反应为 **10 倍速**（所需时间为原版的 1/10）。开工时（t259u）用户未指定倍数，当时默认 2 倍；用户（t270u）改为 10 倍速。
- 覆盖：加入酸／碱后的中和、蛋白质沉淀，加热板上的萃取与合成，以及其他制药提纯反应（共 15 种，见下表）。
- 条件不变：温度窗口、试剂比例、产率、产物与原版完全一致，只是每秒推进的步数变为原版的 10 倍。
- 关闭开关：下一秒起恢复原版速度。功能不往存档写任何数据，存档在开、关、卸载模组之间互通。

## 原版计时方式（0.46D 反编译核实）

- 所有液体化学反应都没有「时长」字段。液体容器在 `WaterHelper.InitLiquidContainerItem` 里由 `ChemicalHelper.InitContainerTempFunction` 挂上每秒回调 `containerTempTick`：先 `HandleAmbientTempDrop`（降温），再 `HandleTemperatureReaction`（依次跑 22 个反应函数，每个按当前液量和 `CONTAINER_TEMP_TAG` 温度推进一步）。
- 每秒回调来自 `EmporiumEntry.Update`：`oneSecondTimer += Time.deltaTime`，每满 1 秒对店里所有物品调用一次 `onOneSecondItemFunc`。按真实秒（随 `Time.timeScale`），**不看游戏钟点或昼夜**。
- 过夜：`PlayerStore.EndNight` 调 `ChemicalHelper.RunNightlyChemicalSimulation`，对所有非空容器和机器连跑 360 次每秒回调（相当于 6 分钟）。
- 加热板 `MachineHeatingPlate`：每秒 `HandleHeating` 只负责把容器温度拉向目标温度（低档系数 10、高档 30；3 个升级 ×4，4 个 ×16），并打 `HEATING_TAG` 让本秒不降温。**反应本身仍由容器的 `HandleTemperatureReaction` 推进**，所以「加热板化学反应」就是下表中依赖温度的那几种。

## 反应清单与处理

μL 为游戏内部单位（1000 = 1 ml）。「每秒一步」指原版每次回调的推进量。

### 加速（10 倍）——制药生产

| 反应 | 原版函数 | 条件 | 原版每秒一步 | 用于（成品机配方 id） |
| --- | --- | --- | --- | --- |
| 梦帽菌糊酒精萃取 | `HandleDreamCapMushReaction` | ≥40°C，有酒精 | 处理 max(2000, 10%) 菌糊，产率 ≤50% | `dream_dust` |
| 梦魇菌糊酒精萃取 | `HandleNightmareCapMushReaction` | ≥40°C，有酒精 | 同上 | `nightmare_dust` |
| 咖啡渣酒精萃取 | `HandleCoffeeBeanExtractionSolvent` | ≥50°C，有酒精 | 处理 15% 咖啡渣，产率 ≤75% | `caffeine_pill` |
| 咖啡渣热水萃取 | `HandleCoffeeBeanExtractionWater` | ≥80°C，有水 | 处理 5% 咖啡渣，产率 ≤12.5% | `caffeine_pill` |
| Nomore 合成 | `HandleNomoreReaction` | 45–55°C，提取物+还原剂+脂键剂，酒精 ≤10% | 5%（≥50°C 为 10%），至少 100 | `pink_alt_injector` |
| 羟甲基→芬塔合成 | `HandleMethylolHeatReaction` | 110–130°C，有还原剂 | 2.5%（120–130°C 为 15%），至少 1000 | `fanta_pill` |

### 加速（10 倍）——制药提纯

| 反应 | 原版函数 | 条件 | 原版每秒一步 |
| --- | --- | --- | --- |
| 酸碱中和 | `HandleAcidBaseNeutralization` | 酸、碱都有 | max(1000, 10%) |
| 蛋白质沉淀（酸／碱变性） | `HandleProteinPrecipitation` | 有蛋白质且酸碱不平衡 | 20%，至少 1 |
| 稳定剂沉淀 | `HandleStabilizingAgentSedimentation` | 有稳定剂与酸或碱 | max(1000, 20%) |
| 脂键剂沉淀油脂 | `HandleLipobondAgentSedimentation` | 有脂键剂与油脂 | max(1000, 20%) |
| 有机废物矿化（酸碱） | `HandleOrganicWasteMineralization` | 有机废物＋酸或碱 | 受酸碱量限制，一次可完成 |
| 酸碱杀微生物 | `HandleAcidBaseMicrobeKill` | 微生物＋酸或碱 | 受酸碱量限制，一次可完成 |
| 高温灭微生物 | `HandleMicrobeHeat` | ≥70°C（≥100°C 一次清零） | 每秒剩 80% |
| 酒精灭微生物 | `HandleMicrobeAlcohol` | 酒精 ≥40% | 一次完成（加速无实际差别） |
| 有机废物热分解 | `HandleOrganicWasteHeat` | ≥80°C（≥100°C 一次完成） | 15% |

### 不加速（保持原版）

| 反应 | 原版函数 | 原因 |
| --- | --- | --- |
| 梦帽提取物过热分解 | `HandleDreamCapExtractDegradation` | 过热损耗，不是制药所需反应；加速会让损耗变快 |
| 梦帽菌糊过热分解 | `HandleDreamCapMushDegradation` | 同上 |
| 梦魇提取物过热分解 | `HandleNightmareCapExtractDegradation` | 同上 |
| 梦魇菌糊过热分解 | `HandleNightmareCapMushDegradation` | 同上 |
| 芬塔过热分解（≥130°C） | `HandleFantaHeat` | 同上 |
| 沸腾蒸发 | `HandleBoilingReaction` | 物理过程（溶剂沸腾），不是化学反应 |
| 氯消毒 | `HandleChlorine` | 卖水业务的水处理，含氯自身衰减，非制药 |

### 不属于本功能的计时（不改）

- 加热板升温、容器自然降温（温度变化，不是反应）。
- 蒸发器 `MachineEvaporator`：耗电的机器周期（`onCycleEndSlotItemFunc`），物理去溶剂。
- 化学成品机 `MachineChemFinisher`：按按钮立即出成品，无计时。
- 酒瓶发酵 `WineHelper`（含营养果努特加）：按营业日推进，非制药。

## 开关

- 齿轮（官方 Modding 设置面板）「物品与制造」分组：中文「化学反应加速（10倍）」，英文「Faster Chemical Reactions (10x)」，11 种语言齐全。
- 配置键 `feature.ChemicalReactionSpeed`；`ModFeature.ChemicalReactionSpeed = 31`（30 是已删除的对话跳过，不复用）；**默认开启**。
- 关闭：不再多跑反应步，完全原版速度。

## 边界

- 游戏不区分容器用途。同一反应在任何液体容器里都会加速，包括卖水业务的容器（例如酸碱、微生物、有机废物相关的净化反应）。
- 生产反应加速而过热分解不加速。温度区间重叠时（例如梦帽菌糊萃取 ≥40°C，过热分解 ≥50°C），同样时间里产出比原版略多。这偏向玩家。
- 过夜 360 次模拟同样按 10 倍推进。
- 加热升温速度不变，所以「放上加热板到开始反应」这段等待不会缩短。

## 调试日志（`DebugLog.Log`，前缀 `[debug] `，受「调试日志」开关控制）

- 开关应用：enabled、倍数、每秒额外步数、加速／不加速清单。
- 命中：容器、温度、本秒命中的反应集合、倍数、原版／加速每秒步数、所需时间系数 0.1。反应集合变化时才写，不会每秒刷屏。
- 段结束：原因（`no-reaction-left`／`reaction-set-changed`／`empty-container`）、加速后实测秒数、按倍数估算的原版秒数。
- 过夜模拟开始／结束：额外步数与命中次数。
- 跳过原因：`feature-off`、`empty-container`、异常（同时写一次 Warning，本秒原版推进不受影响）。

## 非目标

- 不提供倍数滑条；不改温度、产率、配方、价格；不改 Module Crafter；不升版本、不打包、不上传、不提交。

## 验收要点

- 开关开：酸碱中和、蛋白质沉淀、加热板萃取（梦帽／咖啡）、Nomore、芬塔的完成时间约为原版一半；产物比例不变。
- 开关关：速度恢复原版。
- 调试日志能看到命中反应、实测秒数与估算原版秒数。
- 规则测试通过（已通过）；游戏内未验收。
