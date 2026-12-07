# 一键上货与交易利润栏技术手册

- 当前状态：2026-12-03 按已证实的诊断日志修复超额整批撤回（不升版、不加开关）：上柜后官方平板总计是上限真相源；某一步超限时只撤回装不下的件数，留下仍能装下的（预算 316、官方单价 76，保留 4 件共 304，退 1 件）。优先每次请求 1 件，每步后重读官方总计，并用差额学习官方单价、收紧剩余规划。不得用储藏区内 `GetNegociatedValue` 单独当作上柜后总计。临时诊断日志保留，并修正误报的 `reverted=False`；调查同一点击多次 `StockOnce` 会话，能确定的重入予以挡住并写日志。锁定出售独立窗口、机器排除、价值上限、14:08 拆堆循环与 `RefreshNow`、15:16 `UnitSaleForPlanning` / 可食用材料上货均保留。此前：2026-12-03 增加一键上货临时诊断日志（不升版、不加开关、不改移动逻辑），用于实机排查「储藏区内移位但未上柜台」。确认修好后删除。此前：2026-12-03 修复带 FOOD 标签的韧棉织物被一键上货跳过（不升版、不新增开关）：收集候选仍只用官方 `IsClientBuyingThisItem`（不另写更松规则）；规划单价走 `UnitSaleForPlanning`，避免把提示总价（178×65=11570）当成单价导致 take=0。可食用基因追加 FOOD 不得使材料买家的合格商品被跳过；官方黑名单含 FOOD 时仍不上货。锁定出售独立窗口、机器排除、价值上限，以及同日拆堆循环与 `RefreshNow` 按钮修复均保留。此前：2026-12-03 修复拆堆上货两次实机回归（不升版）：搬运循环必须落实规划件数（官方每槽 `MaxNumAdd` 默认 1 时不得因 leftover>0 撤回并早退）；`RefreshNow` 后缀在柜台变化后重算按钮可点状态（官方 `BuildSignature` 不含 `unitCount`）。锁定出售钩子本轮不改。此前：2026-12-03 补充堆叠按所需件数拆分上货。规划用官方单价 `GetNegociatedValue()` × 拟上柜件数；移动走原版 `GraphUtils.TryAcceptAll(counter, item, take)` / `GetSplitItem`。此前：已随 1.7.6 打包。`IsMachineHost` 增加 `STORAGE` 类型豁免，扩建储物箱内商品可递归；机器标签、MACHINE 与 RAS 仍优先。用户于 2026-11-28 20:44 实机确认修复生效。此前：下列文件与钩子已存在于工作区。用户实机试玩后已修正交易平板布局（等宽居中双按钮；利润行显示时同步上移 `separatorBottom` 与 footer），清单版本仍为 `1.7.3`。已覆盖安装到 `Mods/NextOpeningVisitors/`（2026-11-27 15:10 CST Asia/Shanghai，含总价值上限）。修正后的布局及此前未测的游戏内行为仍待复验。一键上货总价值上限（四档可调节项）已按设计文档与本手册第 3.2、第 6 节实现，清单版本仍为 `1.7.3`。齿轮下拉与高于预算档的游戏内行为仍待复验。利润行公式已按用户 2026-11-27 15:44 / 15:46 反馈实现（有 `BOUGHT_PRICE_TAG` 用实付，否则用 `GetBaseValue()`）。2026-11-27 16:08 用户进一步锁定买空瓶再自灌的混合成本（空瓶实付 + 自灌液体的官方基础价）；此为现有利润行补充修正，不是新功能、不加新开关、不升版本。已按该规格实现（2026-11-27 16:14 CST Asia/Shanghai 已构建并通过测试与扫描；DLL 351,232 字节，SHA-256 `8db8d59dc1d48c245bd5d852e539bee2ded2fe84e05f7aa6e102932e61c4cb29`）。当时游戏仍在运行（PID 20692），故未覆盖安装 `Mods/`（Mods 仍为 15:10 的上限构建，349,184 字节，SHA-256 `7f0cd114318ed4efdd9b420404774a3e9c1dd3cbd18624ef4d5925e6968c08e0`）。15:52 尚未含本条的构建（350,720 字节，`de86e45f…`）不得再安装。关闭游戏后应安装 16:14 这份 DLL。
- 目标游戏：《Probably Stolen》`0.46D`
- 对应需求规格：[一键上货与交易利润栏](../features/one-click-stocking-and-profit.md)
- 附加能力：[锁定出售技术手册](lock-for-sale.md)（不新增开关；收集候选时排除已锁定 `identifier`）

实现必须按该规格的锁定规则进行，不得在文档落盘前开始功能编码（本手册与设计文档先于代码写入仓库）。

## 1. 原版机制与证据

已确认事实见设计文档中的证据表。技术实现直接依赖以下调用约定（游戏 0.46D，`analysis/v046d/Assembly-CSharp`）：

- 注入点是私有方法 `NegociationUIManager.BuildBuying(StoreClient, bool)`：它在画完信息块、物品行、预算/总计后，于 `frame.buttonHost` 创建出售按钮。`Rebuild` 每次会 `TabletUI.ClearChildren` footer 与 buttonHost，因此注入必须发生在每次 `BuildBuying` 之后（以及必要时调整 `LayoutSection`）。
- 官方可出售集合与总计必须调用（或等价复现）`GetSellableBackInvItems` + `SumNegociatedValue` / `(int)GetNegociatedValue()` 与 `GetBudget()`，不可另写一套售价。
- 上柜使用 `ModHelper.MoveItemToBackCounter`；撤回优先 `GraphUtils.TryAcceptAll(originalParent, item)`，再退 `ModHelper.MoveItemToInventory`。`TryAcceptAll` 返回未放入数量，0 为成功。不要自己实现格子搜索，交给 `GameGridInventory.TryFindOneValidInventorySlot`。
- 成交修饰在物品进入后柜台后才挂上。选择算法必须在**每次成功移动之后**读取官方总计，超过所选上限则撤回该件。不得在移动前用库存价当作最终售价封顶。
- 不得在 `OnEnable` / `ModLoader` 启动阶段调用 `LocHelper.GetCurrentLocaleCode()` 或读取 `LocalizationSettings.SelectedLocale`；配置标签使用 `LocHelper.ResolveStartupLocale()`。
- 不得在模组代码中使用 `Texture2D.LoadImage`，不得直接引用 `Unity.Localization`（官方扫描会拒绝）。

## 2. 分层（已实现）

保持本项目既有的三层：纯规则可在无 Unity、不启动游戏的情况下测试；适配器只搬动物品与读官方 API；UI 钩子只负责注入与清理。

| 文件 | 层 | 职责 |
| --- | --- | --- |
| `src/OneClickStockingRules.cs` | 纯规则 | 意图是否允许上货、四档价值上限与向下取整、剩余额度、候选排序键、价值密度、上柜后是否超过所选上限、空结果判定，以及是否为官方机器宿主 / 是否位于机器内部（不得取货）。另含 `UnitSaleForPlanning`（把堆叠提示总价还原为规划单价）与 `OfficialBuyerAcceptsItemTypes` / `IsEdibleProduceStockableForMaterialBuyer`（材料买家对 MATERIAL+FILTER+FOOD 的合格性，纯规则回归用；运行时适配器仍调用官方购买判定）。输入为普通数据，不引用 UnityEngine 行为。 |
| `src/TradeDealValueRules.cs` | 纯规则 | `Profit(saleTotal, costTotal)`、单件 `ItemCost`（有买入价用实付，否则用基础价）、容器合成成本、安全钳位、负利润标记。 |
| `src/OneClickStockingAdapter.cs` | 适配器 | 扫描主库存与未上锁普通容器（不进入官方机器库存）、过滤 `IsItemOwned` / `IsClientBuyingThisItem`、排除已「锁定出售」的种类（关闭一键上货时不排除）、排除机器内部与已安装部件、记录原父库存、调用官方移动与撤回、读取上柜后官方总计，以及按 `BOUGHT_PRICE_TAG` / `GetBaseValue()` 计算成本。 |
| `src/StockingDebugLog.cs` | 临时诊断 | 一键上货会话日志（官方 ModData 文件 + 一行 ModLog 路径）。确认修好后删除。 |
| `src/TradeTabletUI.cs` | UI 钩子 | Harmony 注入按钮与利润行、调整 footer/body、禁用态、开关变化时刷新或清理、`OnDisable` 清理。保存上货按钮引用，并在官方 `RefreshNow` 后缀按 `CanStockMore()` 重算 `SetInteractable`，不依赖本次是否 `Rebuild`。 |
| `src/TradeTabletLocalization.cs` | 本地化 | 按钮「一键上货」与页脚「利润」的 11 语文本；未知语言回退英文。开关标签仍放在 `FeatureSettingsLocalization`。 |
| `tests/OneClickStockingRulesTests.cs` | 测试 | 预算封顶、鉴定/改装排除、排序确定性、利润公式与舍入、开关关闭语义、包装/价值不变量。 |

现有文件的已落地改动：

- `FeatureSettingsState.cs`：`ModFeature.OneClickStocking = 16`、`TradeProfitRow = 17`，加入 `FeatureCatalog.All`。
- `FeatureSettings.cs`：新分组 `ui.groupTrade`；`ApplyFeature` 在两项变化时通知 `TradeTabletUI` 刷新或清理；同一分组登记 `stockingBudgetAllowance` 四档下拉。
- `FeatureSettingsLocalization.cs`：11 语分组名、两个开关标签，以及上限选项名与四档文案。
- `FeatureSettingsStore` 无需改键格式；`WriteAll` / `ToState` 已遍历 `FeatureCatalog.All`。
- `tests/RulesTests.cs`：将「14 项」断言改为 16 项，并覆盖新 ID 的缺键默认开启、全部关闭序列化（在现有 `1|0,2,4,...15` 上追加 `16,17`）。
- 不改 `manifest.xml` 版本，不改 Workshop 描述。

## 3. 纯规则：输入 / 输出（已实现）

### 3.1 意图守卫

```
MayShowStockButton(intent, modeIsBuying, stockingEnabled) -> bool
```

- `stockingEnabled == false` → false。
- `intent` 为 `APPRAISAL_SERVICE` 或 `GUNSMITH` → false（显式排除）。
- `modeIsBuying == false` → false。
- 其他（`BUY`，以及已被官方解析为 Buying 的 `SELLNBUY`）→ true。

纯测试用整数或测试枚举镜像意图，不加载游戏程序集中的私有逻辑。

### 3.2 预算与可调上限

```
StockingBudgetAllowance = AtOrBelowBudget | Above1Percent | Above5Percent | Above10Percent
AllowedSaleCap(useClientBudget, budget, allowance) -> long?
RemainingBudget(useClientBudget, budget, currentOfficialSaleTotal, allowance) -> long?
WouldExceedBudget(useClientBudget, budget, saleTotalAfterPlacement, allowance) -> bool
```

- `useClientBudget == false` → `AllowedSaleCap` 与 `RemainingBudget` 为 `null`（无价值上限），`WouldExceedBudget` 为 false。与所选档位无关。
- 否则允许上限 `allowedCap = floor(budget × (1 + p / 100))`，非负预算下用整数运算 `(budget × (100 + p)) / 100`，其中 `p` 为 0、1、5、10。等于 `allowedCap` 允许，`saleTotalAfterPlacement > allowedCap` 则该步超限。
- 上柜后官方平板同一口径的总计是上限真相源。储藏区内 `GetNegociatedValue()` 可能不含柜台上的成交修饰（实机：交易加成 +25%，规划 61，上柜后 76），不得单独用它当上柜后总计。
- `RemainingBudget = max(0, allowedCap - currentOfficialSaleTotal)`。若当前官方总计已经超过所选上限，剩余为 0，禁止再放，但不撤已有柜台物品。
- 超限处理：`OfficialUnitSaleFromDelta(saleBefore, saleAfter, unitsPlaced)` 用官方总计差额学习上柜后单价；`UnitsKeptUnderOfficialCap(placedThisStep, officialUnitSale, saleBefore, allowedCap)` 给出仍能装下的件数；`OverflowUnitsToRevert` 为该步应退回的件数。预算 316、上柜后单价 76、本步放入 5 件时，保留 4（304 允许）、退回 1（380 不允许），不得保留 0。
- `PreferredAcceptRequest(remainingTake)` 在仍有规划余量时返回 1，避免一次官方接受放入多件后再整批撤回。`TightenPlannedTake` 在学到官方单价后收紧剩余规划。`EffectiveSaleForCap(officialSale, accountedSale)` 取二者较大值，防止官方总计暂时少计件数时继续超放。
- `SimulateStockingWithLearnedOfficialSale`：先按储藏区规划单价算拟取件数，每步按优惠请求量接受，并用上柜后官方单价记账；超限只计保留件数。规划 61、官方 76、预算 316、来源 8 件时结果必须是 4，而不是 0 或 5。
- 缺省 `allowance` 为 `AtOrBelowBudget`，与原规则（不得超过 `GetBudget()`）相同。
- 解析：`TryParseAllowance(text)` 识别稳定 ID、枚举名、`0`/`1`/`5`/`10` 以及 11 语选项文案；无法识别时返回默认档。
- 本上限只约束一键上货。官方出售是否弹出超预算确认，仍比较官方总计与 `GetBudget()`。
- 利润公式不在本小节，仍见 3.4，不得因本上限改动。

### 3.3 排序

候选记录至少包含：预估售价（上柜前 `GetNegociatedValue` 的 long/int）、占用格数、`identifier`、稳定 ID。

比较器（确定性、可单测）：

1. 密度 `value / cells` 降序（格数必须 ≥ 1 才进入排序；0 格不作为候选）。
2. 预估售价降序。
3. `identifier` 序数比较升序。
4. 稳定 ID 升序。

同一输入列表必须得到同一输出顺序。

### 3.4 利润（已实现）

```
saleTotal = sum(salePrices)          // 与官方总计相同的整数和
costTotal = sum(Cost(item))
profit    = saleTotal - costTotal
isLoss    = profit < 0

ItemCost(hasPurchasePrice, purchasePrice, fallbackBaseValue)
  = SafeCost(hasPurchasePrice ? purchasePrice : fallbackBaseValue)

ComposedCost(selfBaseWithoutChildren, childCosts)
  = SafeCost(selfBaseWithoutChildren) + sum(SafeCost(childCost))

WaterPortionBase(filledBase, emptyBase)
  = max(0, filledBase - emptyBase)

IsPurchaseOfEmptyContainer(paid, emptyBase, filledBase)
  = paid <= emptyBase
    或 |paid - emptyBase| < |paid - filledBase|
    （距离相等则视为买的是已有液体的容器）

LiquidContainerItemCost(hasPurchasePrice, paid, emptyBase, filledBase, isEmpty)
  = 无买入价 → SafeCost(filledBase)          // 即当前 GetBaseValue()
  = 有买入价且当前为空 → SafeCost(paid)
  = 有买入价、当前有液体、且判定为买的空瓶再自灌
        → SafeCost(paid) + SafeCost(WaterPortionBase(filledBase, emptyBase))
  = 有买入价、当前有液体、且判定为买的是已装液体的容器
        → SafeCost(paid)                     // 实付已含当时的水，不再加 waterBase
```

官方字段（液体是同一件上的标签，不是子 `GameItem`）：

- `emptyBase = WaterHelper.GetContainerPrice(item)` ← `LIQUID_CONTAINER_BASE_PRICE_TAG`（`large_bottled_water` 初始化为 9）。
- `filledBase = item.GetBaseValue()` ← 已含 `GetContainerPrice()`，截图 89 = 水 80 + 空瓶 9。水的基础价必须是 `89 - 9 = 80`，不能把 89 再加到实付 9 上。
- `isEmpty = WaterHelper.IsEmpty(item)`。
- 实付仍读 `BOUGHT_PRICE_TAG`。倒水不转移该标签。

适配器对每个官方可出售件：

- 若 `item.IsTag("LIQUID_CONTAINER_TAG")`：走 `LiquidContainerItemCost`（优先于普通买入/子物合成，因为水不是子物）。
- 否则若 `item.IsTag(PlayerStore.BOUGHT_PRICE_TAG)`：`ItemCost(true, GetTagReadonly(...).GetInt(), _)`，不再加子物。实付可低于、等于或高于 `GetBaseValue()`，包括 0。
- 否则若整棵未上锁子树都没有该标签：`ItemCost(false, _, item.GetBaseValue())`。
- 否则：`ComposedCost(SelfBaseWithoutChildren(item), Cost(directUnlockedChildren))`。上锁子物跳过。

空集合时三者皆 0。测试覆盖：截图同类（实付 9、空瓶基础 9、灌满基础 89，成本 9+80=89）；空瓶买得更便宜（实付 5，成本 85）；未灌的空瓶只用实付；买的是已灌装容器只用实付（不得再加水基价）；无买入价回退 `GetBaseValue()`；买入价低于/等于/高于基础价；空柜台；负利润；容器合成；缺成本按 0。不得改动布局或上货上限既有测试。利润计算只读。15:52 未含本条的 DLL（350,720 字节，`de86e45f…`）不得再安装。

### 3.5 包装不变量（纯规则）

在模拟的一维预算 + 容量（格数总和 ≤ 18×4 的剩余格）下：

- 非堆叠单件仍不得拆开。堆叠（`unitCount > 1`）可按所需件数取 `1..N` 件；所需件数 = `min(unitCount, floor(剩余额度 / 单价), 空间允许)`。空间按堆占用格数计算（34 件与 1 件占同一足迹）；若并入柜台已有同种堆，格数按 0 计。
- 所选集合的模拟售价和为 Σ（单价 × 该候选的 `TakeCount`），不超过当前所选上限（默认即预算）。不得把整堆提示总价当成一件而整堆跳过，也不得在额度只够部分件数时把整堆算进去。
- 所选集合中每个「新堆足迹」的格数和不超过剩余格。
- 贪心顺序由 3.3 决定，重复运行结果相同。`TakeCount` 在选定后写入候选。
- 已占用的「现有柜台」项不得出现在「新放入」集合中。
- 当 `TakeCount == unitCount` 时整堆移动，不多拆。

真实二维装箱交给官方 API，不在纯规则里复刻旋转搜索。测试只锁预算/格数/顺序不变量。

## 4. 计算与移动顺序（已实现）

一次「一键上货」点击，必须在主线程、交易未锁定时执行：

1. 再检查开关、`Mode.Buying`、显式意图排除、`IsTradeLocked`、`isBusinessComplete`。任一失败则直接返回（按钮本应禁用）。
2. 读取当前官方可出售集合与 `currentSale = SumOfficialNegotiated(S)`、`budget`，以及齿轮中的 `StockingBudgetAllowance`（上货关闭时本流程不会执行）。
3. 若启用预算且 `currentSale >= AllowedSaleCap(...)`，停止。
4. 扫描主库存根物品；对未上锁、非盘查阻拦的**普通容器**递归子物品（引用去重，深度上限 32）。跳过后柜台已有物品。**不得**递归进入官方机器（宿主判定：`IsTag("machinery")`，或 `STANDARD_MACHINE_TAG`，或 `IsGameItemType("MACHINE")`，或 `RAS_TAG`，以及非 `STORAGE` 类型物品的 `contentWindow.childElement` 为 `MachineryPanelRow`）。`STORAGE` 类型是官方储物箱，不是机器：扩建后虽然窗口也变为 `MachineryPanelRow`，仍必须递归其中的日用品。父级链上有真正机器宿主的物品一律跳过，包括循环水养殖系统已安装水箱 `ras_water_tank`（`RAS_WATER_TANK_TAG`，官方槽位禁止手拆）、鱼缸格子、滤芯、饲料、电池、屠宰槽及加工中的输入/输出。不得把机器库存加为来源。若整机本身可被顾客购买，可将整机作为一件上柜后返回，仍不拆内部件。
5. 过滤：必须 `IsItemOwned` 且 `IsClientBuyingThisItem(item)`。官方 `SetGameItemType("FOOD")` 只追加类型，不删除 MATERIAL；发明家等材料买家对带食物标签的韧棉织物应为 true，与出售按钮同一 API。不得在适配器里另加「有 FOOD 就跳过」的过滤器，也不得为了上货而放宽官方拒收。整箱可售则把箱子作为一件，不再单独取出其子物。收集候选时写入的预估售价必须是规划单价：`UnitSaleForPlanning((int)GetNegociatedValue(), unitCount, GetValue(..., singleValue: true))`。若运行时议价数字等于提示总价（178×65=11570）或「提示单价加适度加成后再乘件数」，还原成单价；真单价 65 保持不变。上柜后的官方总计复核仍直接 Σ `(int)GetNegociatedValue()`，不再做堆总价还原。
6. 按 3.3 排序。`SelectGreedy` / 精确子集对堆叠按单价 × 件数做有界背包：可取 1..N 件，结果写入 `TakeCount`。
7. 对每个候选：用 `PlannedTakeCount`（并入已有堆时格数计 0）与 `TakeCount` 得到本次规划 `take`（例如 34×65、额度 200 时为 3）。一次点击必须在同一来源上循环落实这 `take` 件，直到额度、空位或库存用尽，不能把单次官方转移的 1 件当成整次点击的结果。每次循环记下 `originalParent`、操作前官方总计、柜台根物品快照、`TryFindOneValidInventorySlot` 的预期堆叠目标和原 `unitCount`，必要时先 `Validate` 来源库存与柜台，再调用官方 `GraphUtils.TryAcceptAll(counter, item, remainingTake)`。这是玩家拖放部分数量的同一路径：`SlotMarker.TryAcceptOnce` 在请求量小于 `unitCount` 且目标为空槽时调用 `GameItem.GetSplitItem`（内部 `DirectoryMaster.Item(identifier)`，余数留在原堆），并入已有堆时走 `StackItemUnchecked`；请求量等于当前 `unitCount` 时整堆移动、不额外拆。不得自写拆堆。`GetSplitItem` 与玩家手动拆堆一样不在模组侧拷贝标签；原堆对象保留原耐久/标签/权属。0.46D 证据：`GameItem.MaxNumAdd` 在 `inventory.maxSlotAmountItemFunc` 与 `item.maxSlotAmountItemFunc` 都为 null 时把上限写成 1；`EmporiumEntry` 创建 `backInvinvElement = new GameGridInventory(18, 4)` 时只赋了 `slotPriorityFunc`。因此 `TryAcceptAll(..., 3)` 常常只放入 1 并返回 leftover=2。`OfficialUnitsPlaced(requested, leftover) = requested - leftover` 才是本次落实件数。
8. leftover==0 表示这一次官方请求已全部放入；leftover>0 但已放入件数>0 且未超上限时，**保留**已上柜部分（`ShouldKeepStockingTransfer`），把 `accountedAdded` 加上单价×本次件数，并对同一来源继续请求剩余 `take`。不要把 leftover>0 当成失败而撤回——撤回 `GetSplitItem` 新件时，若新件无法并回带原标签的来源堆且背包没有空格，撤回会失败，适配器会因官方总计已高于操作前而提前 `return`，玩家就会看到「点一次只上一件」。每次官方接受后立刻重读官方平板总计。优先把下一步请求量收小（`PreferredAcceptRequest`，最好为 1）；第一步成功后用 `OfficialUnitSaleFromDelta` 学习上柜后单价，并以 `TightenPlannedTake` 收紧剩余规划。仅当某一步使官方总计超过所选上限时，才按 `UnitsKeptUnderOfficialCap` / `OverflowUnitsToRevert` 撤回**这一步里装不下的件数**（用官方 `TryAcceptAll` / `StackItemUnchecked` / `GetSplitItem` 退回 `originalParent`，失败退回主库存），已经能装下的必须留在官方后柜台。预算 316、上柜后单价 76、本步放入 5 件时，保留 4、退 1，不得把 5 件全部撤回。不得撤走柜台原有堆叠，也不得毁掉原堆余数。若装不下的件数撤不干净且官方总计仍超上限，再回退整步并记录警告、停止本回合后续自动移动。用官方总计复核上限，同时用已学到的官方单价×已上柜件数（与官方总计取较大值）记账，作为本轮是否还能继续取余数或其它候选的额度。不得用储藏区内议价单独当作上柜后总计，也不得在官方总计偏低时把余数搬光。原堆若仍在原库存且还有余数，不要把它标成「已在柜台」。`StockOnce` 在整次点击（含结束时的 `RefreshUI`）期间保持重入守卫，同一 Unity 帧的第二次进入只记日志、不再跑一遍搬运。
9. 循环结束。调用 `NegociationUIManager.Instance.RefreshUI()`（或等价的官方刷新），让总计、利润、出售件数更新。
10. 全程不调用出售/确认成交 API。利润计算只读。不改锁定出售钩子。

预览（按钮是否可点）只做只读扫描：存在至少一个「通过过滤、`PlannedTakeCount` ≥ 1（单价能装进剩余额度；整堆提示总价超帽但单价可以时仍算能放）、且后柜台 `TryFindOneValidInventorySlot` 非空」的候选时，按钮可点击。该可点状态是交易平板上的**共享状态**：必须在官方售卖 UI 每次刷新时重算，而不是只在 `BuildBuying` / 点完上货 / 换顾客时写一次。官方 `NegociationUIManager.Update` 约每 0.2 秒排队 `RefreshUI`，`LateUpdate` 调用私有 `RefreshNow`；但 `RefreshNow` 仅当 `BuildSignature` 变化时才 `Rebuild`。`BuildSignature` 在 Buying 模式下拼接柜台物品的 `GetHashCode()`、`GetNegociatedValue()`、权属与拒收标记，**不含** `unitCount`。因此从柜台取回整件通常会改签名并 Rebuild，取回堆叠中的部分件数则可能跳过 Rebuild，按钮会一直保持满额时写入的灰色。实现上由 `TradeTabletUI` 保存按钮引用，Harmony 后缀挂在 `RefreshNow`：即使官方本次未 Rebuild，也对已有按钮调用 `SetInteractable(StockButtonInteractable(..., CanStockMore()))`。满额后取走柜台物品、剩余额度>0 且仍有可上货品和空位时，按钮必须重新可点；仍满额或没有可上货品/空位时保持禁用。`MustRebuildOfficialTabletToSyncStockButton()` 为 false。若最终没有净放入，视为一次空操作，不崩溃。百分比加成导致的边界件仍靠第 8 步处理：只撤回装不下的件数，留下仍能装下的。

## 5. Harmony / UI 注入（已实现）

计划目标：

- `NegociationUIManager.BuildBuying` **Postfix**（私有方法，用 `AccessTools.Method` + 字面 `typeof(NegociationUIManager)`，便于扫描识别）。在官方页脚与出售按钮已经创建后：
  - 若利润开关开：在总计行 y + 35 处再画一行 `TabletUI.FooterLine(..., profitLabel, TabletUI.Credits(profit), loss ? TabletStyle.RED : null)`。
  - 若上货开关开且通过意图守卫：先把官方 `primaryButton` 用 `WildNetworkUI.SetRect` 移到 x=`BUTTON_RIGHT_X-32`（287）、宽高 `BUTTON_W`×`BUTTON_H`（256×42），再用 `TabletUI.BigButton(frame, frame.buttonHost, BUTTON_LEFT_X-32, 0f, stockLabel, OnStockClick, BUTTON_W)` 创建同尺寸的「一键上货」。两钮间隙 12，作为一组在 `buttonHost` 上居中（左右外边距各 19）。鉴定、枪械改装或上货开关关闭时不创建左侧按钮、不移动出售按钮，保留官方单按钮 x=153（居中）。按 `IsTradeLocked` 与只读「能否再放」设置 `SetInteractable`，并把该按钮引用保存下来。
- `NegociationUIManager.Rebuild` **Postfix**：每次先把记住的官方 footer 与 `separatorBottom` 矩形还原。当本页显示了利润行时，将 `LayoutSection` 的 `bodyBottom` 从 `TabletStyle.BODY_BOTTOM`（432）改为 397，并把 `separatorBottom` 上移一行（448→413）、footer 上移一行并加高一行（466→431，高度 70→105），以保持官方滚动区到分隔线 16px、分隔线到页脚 18px 的间距，避免「顾客预算」与议价块下横线重叠。利润开关关闭或本页未画利润行时，不得改官方 432 / 448 / 466 / 70 布局。`buttonHost` 位置不变。
- `NegociationUIManager.RefreshNow` **Postfix**（私有方法）：官方售卖 UI 每次刷新都重算已注入上货按钮的 `SetInteractable`。不得只在 `BuildBuying` 里写一次可点状态。不在此钩子里改锁定出售窗口。
- 不 Hook `OnSellAllClick`。不注册 F8。不新增独立窗口。不把锁定出售改回 `PlanLockRow`。

`TradeTabletUI` 保存注入的上货按钮引用，供 `RefreshNow` 在官方未 Rebuild 时改可点状态；下一次 `Rebuild` 会清掉 buttonHost/footer 子物体，`BuildBuying` Postfix 再重建并更新引用，避免泄漏。模组 `OnDisable` 或开关关闭时：清空引用；若平板仍打开，触发一次官方 `RefreshUI`/`Rebuild`（此时 Postfix 不再注入）；销毁意外残留的子物体（按稳定名字，例如 `NOV_StockButton` / `NOV_ProfitRow`，若官方 `ClearChildren` 已清掉则不必再删）。

中途「应用」配置：现有 `HandleModConfigApplied` → `ApplyAll`。计划在 `ApplyFeature` 为这两项调用 `TradeTabletUI.NotifySettingsChanged()`，仅刷新 UI，不撤已上柜商品。

## 6. 功能开关接入（已实现）

与弹药制造同一模式：

- `config.Define(GlobalFeatureSettings.Key(feature), defaultValue: true, section, () => FeatureCatalog.Label(..., SafeLocaleCode()))`。
- `SafeLocaleCode()` 只调用 `LocHelper.ResolveStartupLocale()`。
- 新分组文案键 `ui.groupTrade`。
- `FeatureCatalog.All` 长度 16；`SetAll` / `WriteAll` 只覆盖 16 项布尔开关，不改 `stockingBudgetAllowance`。官方「恢复默认」会把该下拉一并恢复为「不高于顾客预算」。
- 布尔缺键读取返回 true。上限缺键或无法识别时回退 `AtOrBelowBudget`。
- 同一 `ui.groupTrade` 分组、在两个开关之后，用官方 `config.Define(key, defaultValue, section, label, choices)` 登记四档字符串下拉。`key` 为 `stockingBudgetAllowance`。`choices` 为当前启动语言的四个选项文案；`label`（及可选 tooltip）回调使用 `ResolveStartupLocale()`。不用 `DefineEnum`（下拉会显示枚举名，无法本地化），也不用整数滑条（无法给出四个具名档位）。不为读取已存值去访问配置文件或 `JsonUtility`（官方扫描会记为 files / 未列出的 JSON 程序集）。若已存文案不在当前 `choices` 中，官方会回退默认档；若载入值仍能被解析，再规范成当前语言文案。
- 变更上限时调用 `TradeTabletUI.NotifySettingsChanged()` 刷新按钮禁用态，不撤已上柜商品。

## 7. 本地化（已实现）

- 开关、分组与总价值上限四档：`FeatureSettingsLocalization` 11 表全键。
- 运行时按钮与页脚：`TradeTabletLocalization`，按 `LocHelper.ResolveStartupLocale()` 或当前已安全可用的游戏语言辅助（**禁止**在 `OnEnable` 里取 `SelectedLocale`）。平板打开时再解析语言是安全的，但为免再踩主菜单锁语言问题，优先继续用 `ResolveStartupLocale()`，并在注释中写明原因。
- 不引用 `Unity.Localization` 程序集。

## 8. 测试计划（已实现）

`tests/OneClickStockingRulesTests.cs`（以及扩展现有功能开关测试）至少覆盖：

- 预算封顶：默认档下选择结果的售价和 ≤ 预算；无官方预算时只受容量约束。四档上限（0/1/5/10%）均覆盖，含向下取整边界（例如预算 99 的 1% 上限仍为 99）以及「等于上限允许、上限+1 拒绝」。
- 已超过所选上限的现有柜台：新放入集合为空。
- 意图排除：鉴定、枪械改装不显示/不执行；`BUY` 与 Buying 模式下的 `SELLNBUY` 允许。
- 排序确定性：同一组候选两次排序序列相等；密度优先于原始价值。
- 利润：正、零、负、缺成本按 0、多件求和；买入价低于/等于/高于基础价时用实付；无买入价回退 `GetBaseValue()`；容器中混有买入子物时走合成成本；买空瓶再自灌为实付 + `(GetBaseValue - GetContainerPrice)`；买的是已灌装瓶则只用实付。 机器宿主不得向内递归；位于机器内的物品（含 `ras_water_tank`）不得作为候选；主库存普通容器路径与锁定出售排除不回归。
- 开关关闭：`MayShowStockButton(..., stockingEnabled:false)` 为 false；利润行显隐是 UI 层，规则层用纯布尔覆盖「关闭则不计算也不要求显示」。
- 包装不变量：格数和、预算和、不选择已在柜台的项。
- 堆叠拆分：单价 65 的 34 件在剩余 200 时 `PlannedTakeCount` / 贪心 / 精确搜索都只取 3 件（记账 195），不得整堆跳过或取 34；剩余足够时取整堆且 `TakeCount == unitCount`；剩余小于单价时取 0；并入已有堆（cells=0）在无空格时仍可取件数。
- 一次点击的规划+模拟搬运：34×65、额度 200，即使官方每次 `TryAcceptAll` 只收下 1 件（leftover=2），累计也必须落实 3 件而不是 1 件；官方一次能收下全部规划件数时同样是 3 件。未超上限的部分转入要保留，不得按 leftover≠0 整笔撤回。
- 可食用韧棉回归：MATERIAL+FILTER+FOOD、178 件、提示单价 65 / 总价 11570、材料买家、剩余额度 171 时，`IsEdibleProduceStockableForMaterialBuyer` 必须为真（修复前若用 11570 当单价则 `PlannedTakeCount` 为 0）。真单价 65 不得被误除。官方黑名单含 FOOD，或剩余额度不够一件单价时，仍不可上货。
- 上柜后官方单价高于规划单价：规划单价 61、上柜后官方单价 76、预算 316、规划 5 件时，`UnitsKeptUnderOfficialCap` 必须保留 4、退回 1，而不是保留 0；`WouldExceedBudget` 对 4×76=304 为假、对 5×76=380 为真。`SimulateStockingWithLearnedOfficialSale` 在官方一次能收 5 件或每次只收 1 件时，结果都必须是 4。`PreferredAcceptRequest(5)==1`；学到 76 后 `TightenPlannedTake` 不再请求第 5 件。该用例在「超限则撤回整步 5 件」的旧规则下会失败。
- 满额后移走柜台物品：剩余额度回到正数且仍有可上货品和空位时，按钮可点状态重新为真；该重算不得要求先官方 `Rebuild`。仍满额或没有可上货品/空位时保持不可点。

游戏内专项（实现后列入功能手册验收，未跑之前保持未测）：廉价买入后再出售时利润须用实付而非基础价；自制/无买入价物品仍用基础价；齿轮面板两项开关与「全部关闭」/恢复默认；四档总价值上限下拉与默认档；高于 1%/5%/10% 后官方总计可超预算并出现原版确认框；真实收购顾客上货与出售；鉴定/改装无按钮且出售按钮保持原版居中；小费与议价后的利润与上限比较；柜台已有物品与拥挤柜台；从容器取货并在超过上限时放回；与模组制造机同开；11 语标签、四档文案与按钮字号；修正后的双按钮等宽居中与三行页脚间距；关闭利润栏后官方两行是否无空隙、无重叠；堆叠拆分上货已于 2026-12-03 实机试玩：用户验收 13:43 安装的 DLL（418,304 字节，SHA-256 `a9473e837247621738b858b9fd9b625cb066b5124523b36331458e523dfe91b1`）后，于 13:54 反馈「点一次只会拆一件上去」以及「价格到顶后从柜台收回物品，按钮一直灰色」。该两项已在同日 14:08 构建中修复，用户于 14:28 完全退出后安装并试玩，随后反馈只有带食物标签的韧棉无法一键上货。FOOD / 规划单价规则已于同日 15:16 构建；用户安装后复验带食物标签的韧棉，并发现大型韧棉纤维在储藏区移位但未留在柜台。16:15 诊断日志已证实根因是上柜后官方单价被交易加成抬高后整批撤回。本轮按上列「保留能装下的件数」规则修复；修复后须完全退出、安装新 DLL，再点一次一键上货，确认大型韧棉纤维有 4 件留在官方后柜台、官方总计 ≤ 316、储藏区留 4 件，且诊断日志不再出现整批超额撤回。同时复验带食物标签的韧棉、拆堆件数、满额取回后按钮、锁定出售与机器排除仍正常。


## 11. 临时诊断日志（确认修好后删除）

2026-12-03 用户实机：杰克逊博士收购页一点「一键上货」后，储藏区（扩建）里的「大型韧棉纤维」（官方 identifier 仍为 `kotton_fiber`，由 `PreBuiltItemHelper.CreateLargeKotton` 把显示名设为 `item_size_large_of` + `item_kotton_fiber_name`，`unitValue` 60，仅 MATERIAL）在窗口内换了格子，但没有出现在交易柜台上。总价 240，即 4 件堆。

该轮诊断构建**当时不改**上货移动逻辑（保留锁定出售独立窗口、机器排除、价值上限、14:08 拆堆循环与 `RefreshNow`、15:16 `UnitSaleForPlanning` / 可食用材料上货），先用日志钉死失败点。

用户发回的 `stocking-debug.log`（16:15 诊断 DLL）已证实根因，不是目的地指错：

- 目的地 `Counter()` 确为官方 `backInv`；前柜台有 19 件，未使用。候选在「储藏区（扩建）」：`kotton_fiber` / 大型韧棉纤维，8 件，规划单价 61（`UnitSaleForPlanning` 把 488/8 还原为 61），`plannedTake=5`（5×61=305≤316）。
- 一次 `TryAcceptAll` leftover=0，官方后柜台上出现新的 5 件堆（`parentIsOfficialBack=True`），来源剩 3 件。随后 `saleBefore=0 saleAfter=380 exceedsBudget=True`，整批被撤回，来源回到 8 件，`placedUnits=0`。日志却写 `reverted=False`（记录错误）。
- 380÷5=76，与交易加成 +25%（61×1.25≈76.25，取整为 76）相符。储藏区内议价不含该柜台加成，规划偏低，超额路径把已放入的 5 件全部撤回，所以玩家只看到储藏区换格。
- 同一次点击（或同一秒）写了约 7 段几乎相同的会话（16:26:02 起，另有 16:26:03）。`StockOnce` 只有按钮点击一处入口，结束时在 `_running` 已清掉之后才 `RefreshUI()`，同一帧有可能被重入；本轮在整次点击（含刷新）期间保持守卫，并忽略同一 Unity 帧的第二次进入，写入 ignored re-entry 日志。若仍出现多段完整会话，以新日志为准，不在未证实前再改别的钩子。

本轮**保留**该临时日志，并按第 4 节实现「只撤回装不下的件数」。下次实机一次点击应看到：有件数留在官方后柜台、官方总计 ≤ 上限，而不是纤维整批超额撤回。`reverted` 必须反映实际是否撤回。

此前静态核对、现已由日志证实或排除的要点：

1. `Counter()` 取的是 `EmporiumEntry.Instance.backInvinvElement`（官方 18×4 后柜台，挂在 `backInvWindow` 上，`identifier` 为 `backInv`）。`GetBackInvItems()` / 官方「总计」也读这个格子。源码里没有把它改指向当前焦点窗口或「储藏区（扩建）」。另有一个未挂窗口的 `backInvinvElementCounter`（同样 18×4），官方出售集合不用它。若实机目的地其实是储藏区格子，日志里的「目的地是否等于官方后柜台 / 是否等于来源父库存」会直接显示。
2. 移动前会对来源父库存和柜台 `Validate()`，然后 `GraphUtils.TryAcceptAll(counter, item, remainingTake)`。`MaxNumAdd` 默认 1 时会走 `GetSplitItem`。官方 `GetSplitItem` 用 `DirectoryMaster.Item(identifier)` 新建件：大型与中型韧棉纤维 identifier 都是 `kotton_fiber`，目录默认是中型（`unitValue` 46，精灵 `kotton_plant`），大型才是 60 / `kotton_plant_l`。若拆出件与来源外形不一致，可能放不上柜台，余数或回滚会在储藏区另一个格子出现。日志会记下校验前后、拆分前后的位置、件数、价值和格数。
3. `UnitSaleForPlanning` 对真单价 60、堆数 4 不会把 240 误当单价（60 不是 4 的倍数）。仍记下 raw `GetNegociatedValue` 与规划单价，便于排除。

### 日志文件

不使用裸 `System.IO` 写 `Mods\`（以免官方扫描要求 `files` 能力）。写入官方 `ModHelper.WriteModDataFileText` / `GetModDataFolder`：

`C:\Users\lkk\AppData\LocalLow\Questing Goose Studio\Probably Stolen\ModData\nextopeningvisitors\stocking-debug.log`

每次成功写入后，也会在 `NextOpeningVisitorsMod.Log`（Unity / `Player.log`，F8）打一行，重复该绝对路径。这是临时诊断日志，确认修好后删除。

### 一次点击写入的内容

每段以 `========== stocking-debug session` 分隔，追加不覆盖（文件过大时保留尾部）。包括：

- 顾客 identifier / 名称、意图、预算、官方总计、剩余额度、上限档、柜台空格，以及柜台上每件的 id、件数、议价。
- `Counter()` 解析：类型、identifier、宽高、子物数量、窗口标题；是否就是官方 `backInvinvElement`（`backInv`）；是否等于 `backInvinvElementCounter`、主库存 `invElement`、前柜台，或某个候选的来源父库存（储藏区格子）。
- 每个候选：identifier、显示名、类型/标签、`unitCount`、`unitValue`、raw `GetNegociatedValue`、`UnitSaleForPlanning`、占格、父库存与窗口标题、格子坐标、`IsClientBuyingThisItem`、`ShouldExclude`、规划件数，以及跳过原因。
- 会话头带 Unity 帧号，便于核对一次点击是否写了多段会话。
- 每次移动/拆分：规划与请求件数、`Validate` 前后坐标、是否推断发生了 `GetSplitItem`、来源件数与父库存/坐标的前后变化、`TryFindOneValidInventorySlot`（合并或空槽）、目的地库存身份、`TryAcceptAll` leftover/是否成功、是否落在官方后柜台上、接受前后官方总计、保留件数与退回件数、回滚是否实际发生（不得在已经撤回时写 `reverted=False`）、异常。
- 结束摘要：落实件数，以及被碰过但最终不在官方后柜台的物品。
- 若 `StockOnce` 在已运行中或同一帧被再次进入，追加一段 ignored re-entry（原因与帧号），不再跑第二遍搬运。

不记录密钥或存档内容。

## 9. 构建与扫描

沿用项目 `build.py` / `run_tests.py` / `run_scan.py`（无 `.sln`/`.csproj`，使用游戏根目录 `.port-tools/`）。官方扫描必须保持干净。仅当游戏未运行时，才把构建结果安装到 `Mods\NextOpeningVisitors\`。本次不打包 release zip、不上传工坊、不提交 Git、不改版本号。

## 10. 计划与实现的对账

本文和设计文档在编码完成后必须改回「已实现」或保留仍未落地的「计划」标记，并更新 `docs/behavior-spec.md` 导航、`docs/features/feature-settings.md`（14→16）、`docs/README.md` 功能手册索引、架构/测试导航与 `docs/validation/current.md`。不得把未执行的游戏内验收写成通过。


## 多样性需求：一键上货去重（2026-12-07）

状态：**源码已实现**。纯规则在 `OneClickStockingRules`；读客户标志与柜台/追踪名单在 `OneClickStockingAdapter`。无新 `ModFeature` / `ModConfig` 键。

### 原版对照

见功能手册同日章节。实现不得发明第二套「种类」定义：键必须是 `GameItem.identifier`。

### 规则 API（纯，可单测）

| 成员 | 作用 |
| --- | --- |
| `ShouldEnforceVarietyUniqueness(bool isRequireVariety)` | 仅多样性顾客为 true |
| `IsBlockedVarietyIdentity(string? identifier, ISet<string>? blocked)` | ID 是否已禁止 |
| `ApplyVarietyUniqueness(sortedCandidates, blocked, enforce)` | 排序后的候选上去重：跳过 blocked，每个 ID 只留第一次出现，并把留下的 ID 加入本地 blocked 副本 |
| `MayStockVarietyCandidate` / `RememberVarietyIdentity` | 搬货安全网 |

非多样性或 `enforce == false` 时，`ApplyVarietyUniqueness` 原样返回候选，选择结果与改前一致。

### 适配器流程

1. `CollectCandidates` 仍用官方 `IsClientBuyingThisItem`（会排除已在 `varietyTrackingList` 中的 ID）。
2. `BuildVarietyBlockedIdentities(client)`：复制 `varietyTrackingList`，并加入后柜台已拥有物品的 `identifier`。
3. 候选 `Sort` 之后、`SelectGreedy` / 回退用的 `allCandidates` 赋值之前：若需强制唯一，对 `StockableItem` 列表应用与规则相同的按 ID 去重（按当前排序保留第一条）。
4. `CanStockMore`：在试算 `PlannedTakeCount` 前，跳过 blocked 中的 ID；试算成功视为还可上。
5. `TryMoveCandidates`：成功接受前若 ID 已被 blocked 或本轮已记入则跳过；成功摆放后 `RememberVarietyIdentity`。

### 非目标

- 不改官方出售、议价、`TrackItemVariety` 时机。
- 不按纯度/品级/显示名拆成不同种类。
- 不新增齿轮开关。
