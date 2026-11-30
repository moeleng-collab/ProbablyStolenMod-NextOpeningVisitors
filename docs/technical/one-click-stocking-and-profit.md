# 一键上货与交易利润栏技术手册

- 当前状态：已随 1.7.6 打包。`IsMachineHost` 增加 `STORAGE` 类型豁免，扩建储物箱内商品可递归；机器标签、MACHINE 与 RAS 仍优先。用户于 2026-11-28 20:44 实机确认修复生效。此前：下列文件与钩子已存在于工作区。用户实机试玩后已修正交易平板布局（等宽居中双按钮；利润行显示时同步上移 `separatorBottom` 与 footer），清单版本仍为 `1.7.3`。已覆盖安装到 `Mods/NextOpeningVisitors/`（2026-11-27 15:10 CST Asia/Shanghai，含总价值上限）。修正后的布局及此前未测的游戏内行为仍待复验。一键上货总价值上限（四档可调节项）已按设计文档与本手册第 3.2、第 6 节实现，清单版本仍为 `1.7.3`。齿轮下拉与高于预算档的游戏内行为仍待复验。利润行公式已按用户 2026-11-27 15:44 / 15:46 反馈实现（有 `BOUGHT_PRICE_TAG` 用实付，否则用 `GetBaseValue()`）。2026-11-27 16:08 用户进一步锁定买空瓶再自灌的混合成本（空瓶实付 + 自灌液体的官方基础价）；此为现有利润行补充修正，不是新功能、不加新开关、不升版本。已按该规格实现（2026-11-27 16:14 CST Asia/Shanghai 已构建并通过测试与扫描；DLL 351,232 字节，SHA-256 `8db8d59dc1d48c245bd5d852e539bee2ded2fe84e05f7aa6e102932e61c4cb29`）。当时游戏仍在运行（PID 20692），故未覆盖安装 `Mods/`（Mods 仍为 15:10 的上限构建，349,184 字节，SHA-256 `7f0cd114318ed4efdd9b420404774a3e9c1dd3cbd18624ef4d5925e6968c08e0`）。15:52 尚未含本条的构建（350,720 字节，`de86e45f…`）不得再安装。关闭游戏后应安装 16:14 这份 DLL。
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
| `src/OneClickStockingRules.cs` | 纯规则 | 意图是否允许上货、四档价值上限与向下取整、剩余额度、候选排序键、价值密度、上柜后是否超过所选上限、空结果判定，以及是否为官方机器宿主 / 是否位于机器内部（不得取货）。输入为普通数据，不引用 UnityEngine 行为。 |
| `src/TradeDealValueRules.cs` | 纯规则 | `Profit(saleTotal, costTotal)`、单件 `ItemCost`（有买入价用实付，否则用基础价）、容器合成成本、安全钳位、负利润标记。 |
| `src/OneClickStockingAdapter.cs` | 适配器 | 扫描主库存与未上锁普通容器（不进入官方机器库存）、过滤 `IsItemOwned` / `IsClientBuyingThisItem`、排除已「锁定出售」的种类（关闭一键上货时不排除）、排除机器内部与已安装部件、记录原父库存、调用官方移动与撤回、读取上柜后官方总计，以及按 `BOUGHT_PRICE_TAG` / `GetBaseValue()` 计算成本。 |
| `src/TradeTabletUI.cs` | UI 钩子 | Harmony 注入按钮与利润行、调整 footer/body、禁用态、开关变化时刷新或清理、`OnDisable` 清理。 |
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
- 否则允许上限 `allowedCap = floor(budget × (1 + p / 100))`，非负预算下用整数运算 `(budget × (100 + p)) / 100`，其中 `p` 为 0、1、5、10。等于 `allowedCap` 允许，`saleTotalAfterPlacement > allowedCap` 则撤回。
- `RemainingBudget = max(0, allowedCap - currentOfficialSaleTotal)`。若当前官方总计已经超过所选上限，剩余为 0，禁止再放，但不撤已有柜台物品。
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

在模拟的一维预算 + 容量（格数总和 ≤ 18×4 的剩余格，且不得拆开单件）下：

- 所选集合的模拟售价和不超过当前所选上限（默认即预算）。
- 所选集合的格数和不超过剩余格。
- 贪心顺序由 3.3 决定，重复运行结果相同。
- 已占用的「现有柜台」项不得出现在「新放入」集合中。

真实二维装箱交给官方 API，不在纯规则里复刻旋转搜索。测试只锁预算/格数/顺序不变量。

## 4. 计算与移动顺序（已实现）

一次「一键上货」点击，必须在主线程、交易未锁定时执行：

1. 再检查开关、`Mode.Buying`、显式意图排除、`IsTradeLocked`、`isBusinessComplete`。任一失败则直接返回（按钮本应禁用）。
2. 读取当前官方可出售集合与 `currentSale = SumOfficialNegotiated(S)`、`budget`，以及齿轮中的 `StockingBudgetAllowance`（上货关闭时本流程不会执行）。
3. 若启用预算且 `currentSale >= AllowedSaleCap(...)`，停止。
4. 扫描主库存根物品；对未上锁、非盘查阻拦的**普通容器**递归子物品（引用去重，深度上限 32）。跳过后柜台已有物品。**不得**递归进入官方机器（宿主判定：`IsTag("machinery")`，或 `STANDARD_MACHINE_TAG`，或 `IsGameItemType("MACHINE")`，或 `RAS_TAG`，以及非 `STORAGE` 类型物品的 `contentWindow.childElement` 为 `MachineryPanelRow`）。`STORAGE` 类型是官方储物箱，不是机器：扩建后虽然窗口也变为 `MachineryPanelRow`，仍必须递归其中的日用品。父级链上有真正机器宿主的物品一律跳过，包括循环水养殖系统已安装水箱 `ras_water_tank`（`RAS_WATER_TANK_TAG`，官方槽位禁止手拆）、鱼缸格子、滤芯、饲料、电池、屠宰槽及加工中的输入/输出。不得把机器库存加为来源。若整机本身可被顾客购买，可将整机作为一件上柜后返回，仍不拆内部件。
5. 过滤：必须 `IsItemOwned` 且 `IsClientBuyingThisItem(item)`。整箱可售则把箱子作为一件，不再单独取出其子物。
6. 按 3.3 排序。
7. 对每个候选：记下 `originalParent`、操作前官方总计、柜台根物品快照、`TryFindOneValidInventorySlot` 的预期堆叠目标和原 `unitCount`，再调用 `GraphUtils.TryAcceptAll`。官方 `SlotMarker.StackItemUnchecked` 在全部合并时会把来源 `unitCount` 降为 0 并从原库存 Expel，因此来源不再直接位于柜台并不代表没有放入；部分放入还可能产生分裂克隆。直接根物品、堆叠新增量或两者任一存在，均按实际结果判断。
8. 无论直接放入还是堆叠合并，都重新计算官方总计。若超过所选上限或未完整放入，先按差额用官方 `StackItemUnchecked` 将堆叠新增量退回来源，再撤回本次新增的根物品／分裂克隆到 `originalParent`，失败退回主库存。不得撤走柜台原有堆叠。复核总额回到该件操作前数值后继续下一件；撤回不完整则记录警告并停止本回合后续自动移动。
9. 循环结束。调用 `NegociationUIManager.Instance.RefreshUI()`（或等价的官方刷新），让总计、利润、出售件数更新。
10. 全程不调用出售/确认成交 API。利润计算只读。

预览（按钮是否可点）只做只读扫描：存在至少一个「通过过滤、预估售价不超过剩余额度（无官方预算则忽略此项）、且后柜台 `TryFindOneValidInventorySlot` 非空」的候选时，按钮可点击。预估售价偏低导致「以为能放、放了又撤回」时，若最终没有净放入，视为一次空操作，不崩溃。为减少这种情况，可在只读检查里对「预估售价已大于剩余额度」的件直接判不可放；百分比加成导致的边界件仍靠第 8 步撤回。

## 5. Harmony / UI 注入（已实现）

计划目标：

- `NegociationUIManager.BuildBuying` **Postfix**（私有方法，用 `AccessTools.Method` + 字面 `typeof(NegociationUIManager)`，便于扫描识别）。在官方页脚与出售按钮已经创建后：
  - 若利润开关开：在总计行 y + 35 处再画一行 `TabletUI.FooterLine(..., profitLabel, TabletUI.Credits(profit), loss ? TabletStyle.RED : null)`。
  - 若上货开关开且通过意图守卫：先把官方 `primaryButton` 用 `WildNetworkUI.SetRect` 移到 x=`BUTTON_RIGHT_X-32`（287）、宽高 `BUTTON_W`×`BUTTON_H`（256×42），再用 `TabletUI.BigButton(frame, frame.buttonHost, BUTTON_LEFT_X-32, 0f, stockLabel, OnStockClick, BUTTON_W)` 创建同尺寸的「一键上货」。两钮间隙 12，作为一组在 `buttonHost` 上居中（左右外边距各 19）。鉴定、枪械改装或上货开关关闭时不创建左侧按钮、不移动出售按钮，保留官方单按钮 x=153（居中）。按 `IsTradeLocked` 与只读「能否再放」设置 `SetInteractable`。
- `NegociationUIManager.Rebuild` **Postfix**：每次先把记住的官方 footer 与 `separatorBottom` 矩形还原。当本页显示了利润行时，将 `LayoutSection` 的 `bodyBottom` 从 `TabletStyle.BODY_BOTTOM`（432）改为 397，并把 `separatorBottom` 上移一行（448→413）、footer 上移一行并加高一行（466→431，高度 70→105），以保持官方滚动区到分隔线 16px、分隔线到页脚 18px 的间距，避免「顾客预算」与议价块下横线重叠。利润开关关闭或本页未画利润行时，不得改官方 432 / 448 / 466 / 70 布局。`buttonHost` 位置不变。
- 不 Hook `OnSellAllClick`。不注册 F8。不新增独立窗口。

`TradeTabletUI` 持有注入按钮的引用仅用于当前帧交互；下一次 `Rebuild` 会清掉 buttonHost/footer 子物体，Postfix 再重建，避免泄漏。模组 `OnDisable` 或开关关闭时：若平板仍打开，触发一次官方 `RefreshUI`/`Rebuild`（此时 Postfix 不再注入）；销毁意外残留的子物体（按稳定名字，例如 `NOV_StockButton` / `NOV_ProfitRow`，若官方 `ClearChildren` 已清掉则不必再删）。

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

游戏内专项（实现后列入功能手册验收，未跑之前保持未测）：廉价买入后再出售时利润须用实付而非基础价；自制/无买入价物品仍用基础价；齿轮面板两项开关与「全部关闭」/恢复默认；四档总价值上限下拉与默认档；高于 1%/5%/10% 后官方总计可超预算并出现原版确认框；真实收购顾客上货与出售；鉴定/改装无按钮且出售按钮保持原版居中；小费与议价后的利润与上限比较；柜台已有物品与拥挤柜台；从容器取货并在超过上限时放回；与模组制造机同开；11 语标签、四档文案与按钮字号；修正后的双按钮等宽居中与三行页脚间距；关闭利润栏后官方两行是否无空隙、无重叠。

## 9. 构建与扫描

沿用项目 `build.py` / `run_tests.py` / `run_scan.py`（无 `.sln`/`.csproj`，使用游戏根目录 `.port-tools/`）。官方扫描必须保持干净。仅当游戏未运行时，才把构建结果安装到 `Mods\NextOpeningVisitors\`。本次不打包 release zip、不上传工坊、不提交 Git、不改版本号。

## 10. 计划与实现的对账

本文和设计文档在编码完成后必须改回「已实现」或保留仍未落地的「计划」标记，并更新 `docs/behavior-spec.md` 导航、`docs/features/feature-settings.md`（14→16）、`docs/README.md` 功能手册索引、架构/测试导航与 `docs/validation/current.md`。不得把未执行的游戏内验收写成通过。
