# 化学反应加速 · 技术手册

## 目标与非目标

- 目标：制药所需的液体化学反应（生产 6 种＋提纯 9 种）默认 10 倍速（用户 t270u 从 2 倍改为 10 倍）；有独立齿轮开关，关闭即原版。
- 非目标：过热分解、沸腾、氯消毒、升温／降温、蒸发器、化学成品机、酒瓶发酵；倍数滑条；存档数据；版本号。

## 原版锚点（0.46D）

- `ChemicalHelper.containerTempTick` = `HandleAmbientTempDrop` + `HandleTemperatureReaction(container)`；由 `InitContainerTempFunction` 设为液体容器的 `onOneSecondItemFunc`（`WaterHelper.InitLiquidContainerItem` 第 166 行）。
- `HandleTemperatureReaction`（公有静态）按固定顺序调用 22 个 `Handle*`（每个返回 >0 表示有变化），任一 >0 时 `WaterFeatureHelper.OnLiquidChanged(container, feature.IsExposed())`。全游戏只有 `containerTempTick` 调用它。
- 调用来源：`EmporiumEntry.Update` 每真实秒一次；`ChemicalHelper.RunNightlyChemicalSimulation`（由 `PlayerStore.EndNight` 调用）连跑 360 次。
- 每个 `Handle*` 都是「当前状态 → 推进一步」的纯步进函数，没有时长字段。所以同一秒内对同一容器多跑 k 步，就等价于这些反应的时间流速 ×(k+1)（温度在本秒内不变）。

## 设计

### 纯规则 `src/ChemicalReactionSpeedRules.cs`

- `ChemReaction`：22 个枚举值，顺序与原版一致（`VanillaOrder`）。
- `Classify` → `DrugProduction`／`Purification`／`Degradation`／`Physical`／`WaterDisinfection`；`ShouldAccelerate` 只对前两类为真；`AcceleratedOrder` 是加速子集，保持原版顺序（15 个）。
- `DefaultMultiplier = 10`（用户 t270u 改为 10 倍；此前 t259u 默认 2 倍）；`ClampMultiplier` 限制在 1..16；`ExtraPasses(enabled, m)` = 关闭为 0，否则为 m−1。10 倍时每秒额外 9 步，加上原版 1 步共 10 步。
- `AcceleratedSeconds`、`EstimatedVanillaSeconds`：时间换算（日志与测试用）。
- `SkipReason`：`feature-off`／`multiplier<=1`／`no-container`／`empty-container`。
- `Signature`：命中反应集合按原版顺序去重拼接，作为日志去重键。

### 适配 `src/ChemicalReactionSpeedAdapter.cs`

1. Harmony Postfix `ChemicalHelper.HandleTemperatureReaction(GameItem container)`：
   - 开关关 → 直接返回（原版）。
   - `SkipReason` 非空 → 结束该容器的日志段并返回。
   - 否则做 `ExtraPasses` 轮；每轮按 `AcceleratedOrder` 直接调用对应的原版 `ChemicalHelper.Handle*`；一轮全为 0 就提前停止。
   - 有变化时，按原版方式调一次 `WaterFeatureHelper.OnLiquidChanged`，刷新显示名、纯度、价格和贴图。
   - 异常：捕获后写一次 Warning 和 `[debug]`，原版这一步不受影响。
2. Harmony Prefix／Finalizer `ChemicalHelper.RunNightlyChemicalSimulation`：标记过夜，统计额外步数，写开始和结束日志。用 Finalizer 保证原版抛异常时也会清掉标记。
3. 日志段跟踪：`ConditionalWeakTable<GameItem, Track>`，不阻止容器被回收；只在命中集合变化或结束时写日志。
4. `FeatureSettings.ApplyFeature` → `ChemicalReactionSpeedAdapter.Apply(enabled)`：只写日志，没有要注册或撤销的状态。

### 开关与文案

- `ModFeature.ChemicalReactionSpeed = 31`（跳过已删除的 30），加入 `FeatureCatalog.All` 和 `Groups` 的 `ui.groupItems`。
- `FeatureSettingsLocalization` 的 11 个语言表都有 `feature.ChemicalReactionSpeed`。

### 存档兼容

- 不写任何 Tag 或存档字段，只改每秒推进的步数。开、关、卸载都不影响存档。
- 开关值按官方配置全局保存（`feature.ChemicalReactionSpeed`）。旧序列化格式按 int id 记录，31 是新 id，不会与 30 混淆。

### 性能

- 每个非空液体容器每秒多跑一轮（最多 15 次读 Tag）。一轮没有任何变化就立即停止。过夜 360 次模拟同理。

## 测试

- `tests/ChemicalReactionSpeedRulesTests.cs`：默认倍数、id 31 且 30 未用、默认开启、额外步数与钳制、时间换算、跳过原因、分类（用户点名的酸碱中和、蛋白质、加热板反应都加速；分解、沸腾、氯不加速）、22／15 数量、加速子集保持原版顺序、Signature 去重和排序。
- `RulesTests.cs`／`LockForSaleRulesTests.cs`：功能总数 28 → 29，全关时的序列化包含 31。
- 运行 `python run_tests.py`：PASS 5679 assertions（2026-12-10）。

## 改倍数

改 `ChemicalReactionSpeedRules.DefaultMultiplier`，并同步 11 种语言标签里的倍数和本文档。当前为 10 倍（t270u）。
