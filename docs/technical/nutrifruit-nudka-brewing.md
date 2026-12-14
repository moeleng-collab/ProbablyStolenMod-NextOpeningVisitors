# 营养果酿造努特加 · 技术手册

## 目标与非目标

- 目标：在 `WineHelper` 酒瓶发酵链路上，用 `nutrifruit` 产出原版 `nudka`；时间跟随原版酵母力量；独立齿轮开关。
- 非目标：新建物品、改荧光莓酒分、改 Module Crafter、升版本。

## 原版锚点

- `WineHelper.BASE_FERMENTATION_PERIOD = 4`；`StartFermentation` 设 `FERMENTATION_TIME_REMAINING_INT=4`；`onCycleEndSlotItemFunc` 每天减 `WINE_YEAST_POWER_INT`，≤0 调 `FinishFermentation`。
- 酒瓶原料格：`AllowOnlyTaggedItemsOr(..., WINE_INGREDIENT_TAG, WINE_YEAST_TAG)`。
- `nudka`：`FoodItemDirectory.Nudka()`，已存在。

## 设计

### 纯规则（`NutrifruitNudkaRules`）

- 常量：`NutrifruitId`、`NudkaId`、`WineBottleId`、`NudkaBrewTag`、`IngredientTag=WINE_INGREDIENT_TAG`。
- （t289u）`EmptyBottleId = "wine_bottle"`：成功后保留的空瓶即复原后的原版酒瓶；`ShouldKeepEmptyBottleAfterNudka(hasNudkaBrewTag)` 与 `ShouldFinishAsNudka` 一致。
- `ShouldTagNutrifruit(featureEnabled)`。
- `ShouldMarkNudkaBrew(featureEnabled, hasNutrifruitChild)`：仅功能开启且有营养果子物时，在 `StartFermentation` 前打标。
- `ShouldFinishAsNudka(hasNudkaBrewTag)`：有标记则完成时走努特加替换（忽略当前开关，见功能文档）。
- `ResolveDaysRemaining(remaining, yeastPower)`：与原版 tooltip 相同的 ceil 除法，供测试。

### 适配（`NutrifruitNudkaAdapter`）

1. `Apply(enabled)`：同步日志；扫描已加载营养果打／撕标签（尽力而为）。
2. Harmony：
   - `GameItemElement.Validate` 或等价加载点：若 `identifier==nutrifruit` 且功能开 → `EnableTag(WINE_INGREDIENT_TAG)`；关则 `DisableTag`。
   - `WineHelper.StartFermentation` Prefix：若功能开且子物含 `nutrifruit` → `EnableTag(NudkaBrewTag)` 并打日志。
   - `WineHelper.FinishFermentation` Prefix：若 `ShouldFinishAsNudka` → `DirectoryMaster.Item("nudka")` + `GraphUtils.TryAcceptAll`（失败则 `EmporiumTryAdd`），`return false`。
     - **t289u 变更**：不再 `Destroy` 酒瓶。先创建 `nudka`；再对原酒瓶调用原版 `WineHelper.ResetToEmptyBottle(bottle)` 复原为空酒瓶，并 `DisableTag(NudkaBrewTag)`；然后放置努特加。复原失败时记录警告并保留酒瓶原状（宁可不复位也不销毁），仍然继续放置努特加。调试日志记录 `emptyBottleKept`。
3. `FeatureSettings.ApplyFeature` 接入 `NutrifruitNudkaBrewing`。

### 开关与文案

- `ModFeature.NutrifruitNudkaBrewing = 29`，入 `FeatureCatalog.All` 与 `Groups` 的 `ui.groupItems`。
- `FeatureSettingsLocalization` 11 语种 `feature.NutrifruitNudkaBrewing`。

### 测试

- `NutrifruitNudkaRulesTests`：开关与打标／完成判定、天数公式；t289u 增加空瓶 id 与保留判定。

### 调试日志

见功能文档；一律 `DebugLog.Log`。


## t289u（2026-12-11）空瓶保留

- 原版依据（`analysis/v046d/Assembly-CSharp/WineHelper.cs`）：
  - `InitDrinkableWine`：喝完 → `ResetToEmptyBottle(bottle)`。
  - `SetupBottleLiquidTransfer`：成品酒倒入容器后 → `ResetToEmptyBottle(s)`；发酵中／成品拖到排水口 → `ResetToEmptyBottle(s)`。
  - `ResetToEmptyBottle`：清品质／酒类标签，`name = item_wine_bottle_name`，贴图 `wine_bottle`，`InitWineBottle(item)`（状态 0、液体容器）。同一物品，identifier 仍为 `wine_bottle`。
  - `FoodItemDirectory.RedBeer`：喝完留下的是 `empty_beer_bottle`，仅啤酒使用，本功能不用。
- 顺序：创建 nudka → 复原酒瓶为空瓶并清标记 → 放置 nudka（父库存优先，否则商店储藏）。
- 开关：不变；关闭时不打标记，不进入本路径，原版行为不变。

## t311u（2026-12-13）酿成不留空瓶，使用努特加后返还酒瓶

- 原版依据（当前游戏 DLL 反编译核对）：
  - `FoodItemDirectory.Nudka()`：`ConsumableHelper.InitAlcohol(gameItem, 4)`；`onItemTargetItemFunc` 在 `WaterHelper.CanPourNudka(t)` 时 `PourNudka(t)` 后 `s.Destroy()`。
  - `ConsumableHelper.InitAlcohol`：`onActivateSlotItemFunc` 调用 `ConsumeAlcohol(...)` 后 `item.Destroy()`。
  - `GameItem.ActivateSlotItem()` 调用 `onActivateSlotItemFunc`；`GameItem.Target(targetItem)` 调用双方的 `onItemTargetItemFunc`。
  - `SaveItemNode.itemState` 保存 `TagSystem`，自定义标签随存档保留。
- 纯规则（`NutrifruitNudkaRules`）：
  - 新增 `BrewedNudkaTag = "NEXTOPENING_BREWED_NUDKA_TAG"`。
  - 删除 t289u 的 `ShouldKeepEmptyBottleAfterNudka`；新增 `ShouldRemoveBottleAfterNudkaFinish(hasNudkaBrewTag, nudkaPlaced)`：努特加成功放置后才移除原酒瓶。
  - 新增 `ShouldReturnBottleAfterNudkaUse(isNudka, hasBrewedNudkaTag, nudkaDestroyedByUse)`：三者都成立才返还。
- 适配（`NutrifruitNudkaAdapter`）：
  1. `TryFinishAsNudka`：创建 `nudka` 后 `EnableTag(BrewedNudkaTag)`；**不再**调用 `ResetToEmptyBottle`。放置努特加成功后，若 `ShouldRemoveBottleAfterNudkaFinish` 则 `bottle.Destroy()`；放置失败则保留酒瓶原状。日志记录 `bottleRemoved` 与来源标记。
  2. 使用挂钩：在带 `BrewedNudkaTag` 的努特加实例上包装它自己的 `onActivateSlotItemFunc`（喝掉）与 `onItemTargetItemFunc`（倒入容器）：先调用原回调，再检查努特加是否已被销毁，是则返还酒瓶。包装时机：酿成时、`GameItemElement.Validate` 后缀、以及 `GameItem.ActivateSlotItem` / `GameItem.Target` 的 Prefix（保证读档后、Validate 未触发时也能挂上）。每个实例只包装一次（`ConditionalWeakTable`）。
  3. `TryReturnBottleAfterUse`：满足规则后先 `DisableTag(BrewedNudkaTag)`（防重复），再 `DirectoryMaster.Item("wine_bottle")`、设为已拥有，优先放入使用前的父库存，失败则 `EmporiumTryAdd`。
- 不挂钩通用 `Destroy`，因此卖出、丢弃等非使用移除不会返还酒瓶。
- 测试：`NutrifruitNudkaRulesTests` 改为断言酿成移除酒瓶的条件与使用后返还的条件。

### t312u 补充（2026-12-13）：使用事件的认定

- 用户澄清 t312u：「酒精成瘾的时候努特加可被使用」。
- `ConsumableHelper.InitAlcohol` 的 `canActivateSlotItemFunc`／`mayActivateSlotItemFunc` 要求 `GeneralHelper.IsItemOwned(item) && HealthData.CanUseAlcohol()`；`HealthData.CanUseAlcohol()` 即 `IsAlcoholAddicted()`。因此喝掉努特加只在酒精成瘾时可用，是主要的使用路径，对应包装的 `onActivateSlotItemFunc`（日志 `path=drink`）。
- 倒入容器对应包装的 `onItemTargetItemFunc`（日志 `path=pour`），同样在努特加被销毁后返还酒瓶。
- 不挂钩通用 `Destroy`，卖出、出售给顾客、丢弃不触发返还。

## t314u

- 新增 `src/NullMachineModulesGuardPatch.cs`，Harmony Prefix `MachineHelper.GetModules`。`machine == null` 时 `__result` 为空列表并跳过原方法。
- 酿成后 `RememberBrewedNudka` 把 `GetUniqueID()` 写入 `ModHelper` 数据 `nutrifruit.brewed_nudka_ids.v1`。
- `EnsureNudkaUseHooks` 与 `TryReturnBottleAfterUse` 在标签缺失时，若编号仍被记录，则视为本功能酿造的努特加，并尝试恢复标签。
- `GameItem.ActivateSlotItem` Prefix 记录这次饮用，Postfix 再调用 `TryReturnBottleAfterUse(..., "drink")`。返还前会清掉标签和编号，避免回调包装和 Postfix 各返还一次。
- 备份：`analysis/nutrifruit-use-return-t314u-backup/`。

## t315u（2026-12-13）使用后只返还一个酒瓶，并包含原版努特加

- 用户反馈：倒入水瓶仍失败；原版努特加使用后没有酒瓶；营养果酿造的努特加使用后给了两个酒瓶。
- 22:16:01 日志：新酿的 `努特加#1036` 被喝掉后，连续两次 `Nudka use: path=drink returned=True`，得到 `酒瓶#1037` 和 `酒瓶#1038`。原因是喝掉时，实例上的饮用回调包装和 `ActivateSlotItem` 的后置检查都会返还酒瓶。第一次返还后清除来源标记并忘记编号，没能挡住第二次。
- 修正：喝掉只由 `ActivateSlotItem` 后置检查返还一次。饮用回调不再返还。返还前按实例和 `uniqueId` 记下已经返还，第二次触发不再给酒瓶。
- 原版努特加：按这次反馈，功能开启时，喝掉或倒掉任意努特加都返还 1 个酒瓶，包括商店或开局的原版努特加。功能关闭时，原版努特加不额外返还；已经由本功能酿出的努特加仍返还，因为酿成时已经拿走了酒瓶。
- 倒酒：22:16:16、22:16:20、22:16:21 三次都记录了 `GetModules called with no machine`，说明已经进入 `AddLiquid`，随后 `ArgumentNullException: Null key`，堆栈只有 `ItemMouseDragHandler.EndDrag_Patch6`。上次的空引用已经不再出现，但倒酒仍被这个新异常打断。没有改模组制造机。
- 针对空键：`ReadTagInt` 或 `ModifyTag` 遇到空标签名时跳过，并写调试日志。同时在 `PourNudka`、`AddLiquid`、`AddWater`、`EndDrag` 失败时记录完整异常，便于下次核对抛出位置。
- 游戏当时仍在运行，新 DLL 已编译到 `build\NextOpeningVisitors.dll`，复制到 `Mods\NextOpeningVisitors` 时被游戏占用。需要完全退出游戏后再安装。

## 2026-12-14 启动失败：ModifyTag 补丁歧义

重新进入游戏时经营有方没有加载。Player.log 记录 Harmony 无法区分 GameItem.ModifyTag，因为存在字符串重载和泛型枚举重载，补丁特性没有写参数类型。ModLoader 记录 Init failed，本地副本 running=False。

修复：NullTagModifyGuardPatch 改为指定字符串重载的参数类型 string、Action<TagState>、bool。倒入水瓶和酒瓶返还逻辑没有改。版本保持 1.8.4。

## 2026-12-14 倒入水瓶仍失败：GetModules 的 postfix

09:41 的倒入日志显示，倒液已经进入 PourNudka 和 AddLiquid。经营有方的空机器前缀已经返回空模块列表，但伽百莉工坊的 GetModules postfix 仍用 null 机器查询 ConditionalWeakTable，抛出 ArgumentNullException Null key。空标签防护没有触发。

修复：在同一个 GetModules 补丁上增加 finalizer。仅当 machine 为 null，且异常是 Null key 时吞掉异常，并保证返回空列表。其他异常继续抛出。不修改模组制造机和伽百莉工坊。
