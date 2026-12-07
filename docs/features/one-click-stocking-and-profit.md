# 一键上货与交易利润栏

- 当前状态：2026-12-03 诊断日志已证实：储藏区内议价不含柜台上的交易加成（本例规划单价 61，上柜后官方单价 76），规划按 5×61=305≤316 一次放入 5 件后官方总计 380，原逻辑把 5 件整批撤回，所以纤维只在储藏区移位、柜台上留不住。修复（不升版、不加开关）：上柜后以官方平板同一口径的总计为上限真相源；某一步会超上限时，只撤回装不下的件数，留下仍能装下的（本例保留 4 件，4×76=304，退回 1 件，储藏区留 4 件），不得把规划的 5 件全部撤回。优先每次少放（最好 1 件），每步后重读官方总计，并用差额学习官方单价、收紧剩余规划。临时诊断日志保留，并修正实际已撤回时仍写 reverted=False 的误报。此前：2026-12-03 为排查「一点一键上货后，大型韧棉纤维在储藏区里移位但没上到柜台」增加临时诊断日志（不升版、不加齿轮开关，确认修好后删除）。上货移动逻辑该轮不改。日志写到官方模组数据目录，每次点击追加一整段会话。此前：2026-12-03 修复「带食物标签的韧棉织物无法一键上货」（不升版、不新增开关）：只要官方收购顾客仍会买该件（与出售按钮同一套 `IsClientBuyingThisItem`），可食用植物基因追加的 FOOD / 热量 / 提示行「议价（餐饮）」不得让一键上货跳过它；不得把堆叠提示总价当成单价以致 `PlannedTakeCount` 为 0。不得把食物上给官方拒收食物的顾客。锁定出售、机器排除、价值上限，以及同日 14:08 的拆堆循环与 `RefreshNow` 按钮修复均保留。此前：2026-12-03 13:54 实机验收拆堆上货后修复两处回归（不升版）：一次点击必须上够规划件数，不能只拆 1 件；满额后从柜台取回物品时，一键上货按钮必须在官方售卖 UI 刷新时重新计算可点状态。此前：2026-12-03 按用户要求补充堆叠拆分上货（不升版）。一键上货按现有空位与价值上限计算所需件数；若来源是堆叠且所需件数小于堆叠数，用原版 `GraphUtils.TryAcceptAll(..., amount)` / `SlotMarker.TryAcceptOnce` / `GameItem.GetSplitItem` 拆出对应数量放到柜台，余数留在原堆；整堆恰好符合规划则整堆搬上、不多拆。不新增齿轮开关。锁定出售、机器库排除与价值上限规则不变。此前：已随 1.7.6 打包。新增 `STORAGE` 类型储物箱兼容：扩建后即使窗口变为 `MachineryPanelRow`，其中日用品仍可一键上货；真正机器及机器内部件仍排除。用户于 2026-11-28 20:44 实机反馈“没问题了”。此前：2026-11-27 用户实机试玩后发现两处布局问题（「一键上货」比出售按钮更窄且按钮组偏左；增加利润行后「顾客预算」与议价块下分隔线重叠），已在现有功能内修正布局规则与实现，清单版本仍为 `1.7.3`。已覆盖安装到 `Mods/NextOpeningVisitors/`（2026-11-27 15:10 CST Asia/Shanghai，含总价值上限）。修正后的平板布局以及此前未测的游戏内上货/开关场景仍待复验。2026-11-27 已为现有「一键上货」增加齿轮可调总价值上限（四档，默认仍为不高于顾客预算）；此为现有功能的补充，不是独立新功能、不新开文档周期、不升版本。该上限已按下文「预算所用价值」与「功能开关」实现，并通过纯规则测试；齿轮下拉与高于预算档的游戏内行为仍待复验。2026-11-27 15:46 用户反馈利润应对已购买物品使用实际买入价（即使低于或高于基础价）；自制等没有买入价的物品才用基础价。此为现有利润行公式的修正，不是新功能、不加新开关、不升版本。规格已锁定于下文「公式」，并已按该公式实现（2026-11-27 15:52 CST Asia/Shanghai 已构建并通过测试与扫描）。当时游戏正在运行，故未覆盖安装 `Mods/`。2026-11-27 16:08 用户锁定「买空瓶再自己灌水」的混合成本：空瓶按买入价，自灌的水按基础价值；此为现有利润行公式的补充修正，不是新功能、不加新开关、不升版本。已按该规格实现（2026-11-27 16:14 CST Asia/Shanghai 已构建并通过测试与扫描；DLL 351,232 字节，SHA-256 `8db8d59dc1d48c245bd5d852e539bee2ded2fe84e05f7aa6e102932e61c4cb29`）。当时游戏仍在运行（PID 20692），故未覆盖安装 `Mods/`（Mods 仍为 15:10 的上限构建，349,184 字节，SHA-256 `7f0cd114318ed4efdd9b420404774a3e9c1dd3cbd18624ef4d5925e6968c08e0`）。15:52 尚未含本条的构建（350,720 字节，`de86e45f…`）不得再安装。关闭游戏后应安装 16:14 这份 DLL。未升版本、未打发布包、未更新工坊介绍。
- 目标游戏：《Probably Stolen》`0.46D`
- 相关技术手册：[一键上货与利润栏技术手册](../technical/one-click-stocking-and-profit.md)
- 附加能力：[锁定出售](lock-for-sale.md)（2026-11-27 16:31 锁定为上货附加，不新增开关；16:40 已实现，见该文档当前状态。游戏仍在运行，尚未安装到 Mods）

## 动机与用户故事

玩家在收购顾客到店后，需要手动从库存挑选并摆放到后柜台，再对照平板上的「顾客预算」与「总计」判断会不会超预算、这一单能赚多少。希望：

1. 作为店主，当客人来**购买**东西时，能在交易平板「出售」按钮左边按「一键上货」，自动把合适商品摆上柜台，总售价默认不超过顾客预算，也可在齿轮里把上限调到高于预算 1%/5%/10%；我确认摆放无误后再自己按出售，系统不得自动成交。
2. 作为店主，能在同一块交易平板里、「顾客预算」与「总计」下方直接看到这一单的利润。
3. 作为店主，这两个功能各有独立开关，默认开启；关掉后界面和原版一样。鉴定客人与枪械改装客人不出现一键上货。

## 范围与非目标

范围：

- 仅在官方交易平板的**收购（Buying）**页注入「一键上货」按钮和「利润」行。
- 两个独立的模组管理齿轮开关，全局、对所有存档生效，默认开启。
- 上货只把玩家可亲手移动的商品摆到后柜台，不改售价、不改顾客预算、不成交、不改存档结构。

非目标：

- 不自动出售、不自动确认超预算成交、不打开或代替官方超预算确认框。
- 不为鉴定（`APPRAISAL_SERVICE`）或枪械改装（`GUNSMITH`）提供上货。
- 不从展柜、隐藏库存、垃圾桶、已售、雇佣、夜间、售货机、前柜台、集市或**任何官方机器库存**自动取货。机器包括生产机、打印机、制造机、回收机、工作台、循环水养殖系统等：不得拆下已安装部件（例如养殖系统水箱 `ras_water_tank`），也不得取出机内正在加工、输入、输出、电池、滤芯、饲料或鱼缸格子里的物品。
- 不移动或重排玩家已经放在后柜台上的物品。
- 不把 F8 设置窗口加回来，不在 `OnEnable` 中调用 `LocHelper.GetCurrentLocaleCode()` 或触碰 `LocalizationSettings.SelectedLocale`。
- 不修改模组制造机，不升 `manifest.xml` / 程序集版本，不打包、不上传工坊，不提交 Git。
- 不新增必须等待的自定义按钮贴图；使用官方平板按钮与页脚行样式。

## 原版机制（已核对，游戏 0.46D）

下列为查阅 `analysis/v046d/Assembly-CSharp` 后的**已确认**事实，不是推断。

| 主题 | 已确认事实 | 证据位置 |
| --- | --- | --- |
| 收购页构建 | `NegociationUIManager.BuildBuying` 只在 `Mode.Buying` 下调用 | `NegociationUIManager.Rebuild`、`ResolveMode` |
| Mode.Buying 来源 | `ClientIntent.BUY` 一定进入 Buying；`SELLNBUY` 仅在 `ResolveMode` 选中 Buying 时进入（后柜已有玩家持有且顾客愿意买的物品，或尚无非持有物品等） | `NegociationUIManager.ResolveMode` |
| 鉴定 / 改装 | `APPRAISAL_SERVICE` 走 `default` → `Mode.None`；`GUNSMITH` → `Mode.GunOrder`。二者都不会调用 `BuildBuying` | `StoreClient.ClientIntent`、`ResolveMode` |
| 官方「顾客来买东西」 | `StoreClient.IsClientBuying()` 为 `BUY` 或 `SELLNBUY` | `StoreClient.IsClientBuying` |
| 可出售物品 | 后柜台 `EmporiumEntry.GetBackInvItems()`（即 `backInvinvElement.childItems`）中，`GeneralHelper.IsItemOwned(item) && storeClient.IsClientBuyingThisItem(item)` 的物品 | `GetSellableBackInvItems` |
| 接受规则 | `IsClientBuyingThisItem(item)` 默认 `ignoreContents: false`，会先走 `IsClientRefusingItem`（不可转售、黑名单、拒收违禁品、品种重复、纯度、危险废物、奢侈品、未上锁容器内不被接受的子物品等），再按购买标签 / ID / 偏好判断 | `StoreClient.IsClientBuyingThisItem`、`IsClientRefusingItem` |
| 总计与预算 | 总计 = Σ `(int)item.GetNegociatedValue()`；当 `useClientBudget` 时与 `storeClient.GetBudget()` 比较，超过则总计标红，按出售会先打开确认框而不是直接成交 | `SumNegociatedValue`、`IsClientHaveEnoughToBuy`、`BuildBuying`、`OnSellAllClick` |
| 页脚与按钮 | 有预算时「顾客预算」在 footer y=0，「总计」在 y=35；无预算时总计在 y=17.5。出售按钮为 `TabletUI.BigButton(frame, frame.buttonHost, 153f, 0f, label, OnSellAllClick)`，默认宽 256、高 42。文案键 `ui_nego_sell_items`，参数为可出售件数 | `BuildBuying`、`TabletUI.FooterLine`、`TabletUI.BigButton` |
| 双按钮先例 | 顾客出售+批发时，左按钮 x=`51-32=19`，右按钮 x=287，各宽 256，间隙 12 | `BuildSelling` |
| 成交修饰何时挂上 | 物品进入后柜台加权区时，`OnAddedToWeightedArea` 会按顾客/声望/香水等挂上零售加价、小费（`tips`，市场阶段 +15%）、成瘾/谈判惩罚等；`onSlotAddItemFunc` 还会按 `clientItemFeatureBuying` 挂上顾客购买特征（截图中的议价即此类/议价面板写入的 `bargainMarkup` 等）。因此**在主库存里读取的 `GetNegociatedValue()` 可能低于上柜后的官方总计** | `GameItem.OnAddedToWeightedArea`、`ItemFeatureList.Pourboire`、`BargainUIManager` |
| 基础价值 | `GameItem.GetBaseValue()` = `CheckValueSafe(unitValue + GetComplexeItemValue() + GetItemMiscValue(useMarkup:false, withChild:true, includeEvents:false, forceMarkup:false, inheritClientMods:false) + WaterHelper.GetContainerPrice(this))`。不含小费/议价/市场倍率等特征倍率，负值或缺失按 0 | `GameItem.GetBaseValue`、`CheckValueSafe` |
| 实际买入价 | 玩家从顾客处买入时，`PlayerStore.OnItemBought` 调用 `GeneralHelper.TrackBuyPrice(item, cost)`，在物品标签 `BOUGHT_PRICE_TAG`（`PlayerStore.BOUGHT_PRICE_TAG`）上 `EnableTag` + `SetInt(实付信用点)`。普通 `BuyItem` / `BuyMultipleItem` 的 cost 为当时 `(int)GetNegociatedValue()`；批发 `OnWholesaleClick` 先按 `RNG.CalculatePercentageOff(..., wholesaleDiscount)` 得到折后实付再写入。卖出时官方用同一标签做 RunStats 翻售统计，开发/提示里「购于」也读该值。标签在 `SaveItemNode.itemState` 中随存档读写，克隆物品时一并复制；移入容器或摆上柜台不会清掉。官方**不会**在以物易物 `AcceptBarter`、小卖部兑换、3D 打印/自制、开局库存、拾取或偷取时写入该标签。已无调用方的 `BuyAllItemFromTable` 也不写。堆叠合并时官方不重算该标签，沿用物品上已有值。 | `GeneralHelper.TrackBuyPrice`、`PlayerStore.OnItemBought`、`NegociationUIManager.OnWholesaleClick`、`SaveManager` |
| 液体容器 | 可灌装瓶是**同一件** `GameItem`（如 `large_bottled_water` / 瓶装水（大），容量 2000 ml），不是水和瓶子两个子物。液体量记在各 `Liquid.currentPart` 标签上；空瓶官方基础价记在 `LIQUID_CONTAINER_BASE_PRICE_TAG`（该瓶初始化为 9），由 `WaterHelper.GetContainerPrice()` 读取。灌装后 `WaterFeatureHelper` 把 `unitValue` 写成 `GetWaterPrice(体积)`（官方基础水价 40/升，2000 ml 为 80）。`GetBaseValue()` = `unitValue + … + GetContainerPrice()`，截图中的基础价值 89 = 水 80 + 空瓶 9。灌空时 `EmptyContainer` 把各液体标签清零，并设 `unitValue = GetWaterPrice(0)`。`BOUGHT_PRICE_TAG` 仍留在该件上，倒水 `TransferLiquid` 只搬液体标签、不搬买入价。上述标签均在 `itemState` 中存读。 | `WaterHelper.InitLiquidContainerItem`、`GetContainerPrice`、`IsEmpty`、`WaterFeatureHelper.GetWaterPrice`、`FoodItemDirectory.LargeBottledWater` |
| 官方移动 | `ModHelper.MoveItemToBackCounter(item)` → `GraphUtils.TryAcceptAll(backInvinvElement, item)`；`MoveItemToInventory` 同理对 `invElement`。`TryAcceptAll` 返回**未能放入的数量**，0 表示全部放入 | `ModHelper`、`GraphUtils.TryAcceptAll` |
| 后柜台尺寸 | `backInvinvElement` 为 18×4 网格 | `EmporiumEntry` |
| 刷新 | 平板打开时每 0.2 秒 `RefreshUI`；签名变化则 `Rebuild`，其中会 `ClearChildren` footer 与 buttonHost 再重建 | `Update`、`Rebuild` |
| 齿轮设置 | 现有 14 项可开关功能经 `ModHelper.GetConfig("nextopeningvisitors")` + `ModConfig.Define` 登记，缺键默认开启；「全部关闭」/恢复默认并应用覆盖 `FeatureCatalog.All`；`OnEnable` 只用 `LocHelper.ResolveStartupLocale()` | 现有[功能开关](feature-settings.md) |

已确认的页脚与按钮几何（`TabletStyle`，0.46D；section / buttonHost 坐标）：

- `BODY_BOTTOM = 432`，`SEPARATOR_BOTTOM_Y = 448`（高 `SEPARATOR_H = 2`），`FOOTER_Y = 466`，`FOOTER_H = 70`（恰好两行 `FOOTER_ROW_H = 35`）。滚动区底到分隔线 16px，分隔线到页脚 18px。
- 按钮宿主坐标相对 `TabletStyle.BUTTON_*_X` 左移 32：单枚出售在 x=`185-32=153`、宽 `BUTTON_W=256`、高 `BUTTON_H=42`；官方批发双按钮为左 x=`51-32=19`、右 x=`319-32=287`，各 256×42，间隙 12，整体在约 562 宽的宿主上居中。

2026-11-27 实机试玩：仅上移/加高 footer、未移动 `separatorBottom` 时，分隔线停在 y=448，切入已上移到 y=431 的页脚第一行，「顾客预算」与议价块下的横线重叠。修正见下方「布局」。

推断（实现时以运行时再确认，不当作已测游戏内行为）：

- 从容器取出后若超预算撤回到原容器，官方 `TryAcceptAll` 一般能放回；若原容器已满，回退到主库存。

## 功能 1：一键上货

### 触发

- 当前顾客存在，交易平板处于官方 `Mode.Buying`（收购页，截图中的「买卖」在收购语境下）。
- 顾客意图**不是** `APPRAISAL_SERVICE`（鉴定）或 `GUNSMITH`（枪械改装）。即使未来原版改了 `ResolveMode`，也要有这道显式守卫。
- `SELLNBUY` 仅在官方已经把本页解析为 Buying 时显示按钮；切到 Selling（玩家向顾客买东西）时不显示。
- 功能开关 `OneClickStocking` 开启。
- 不要求柜台上已经有商品。

### 输入

- 当前 `StoreClient`、是否 `useClientBudget`、`GetBudget()`。
- 后柜台上已有物品（保留不动）。
- 候选来源：玩家主库存 `EmporiumEntry.invElement` 的根物品，以及其中**未上锁普通容器**内、未被 `ITEM_BEHIND_LOCK_TAG` / 锁挡住的子物品。
- **明确排除官方机器**（2026-11-27 16:56 / 16:57 / 16:58 锁定）。实机：收购客人买水时，一键上货把「循环水养殖系统」里已安装的「循环水养殖系统水箱」（`ras_water_tank`，官方 12000 ml，标签 `RAS_WATER_TANK_TAG`）拽到了后柜台。根因是收集会从主库存递归进入任何带 `contentWindow` 的物品，而官方机器（`MachineryHelper.InitMachinery` 写入类型 `MACHINE` 与标签 `machinery`，窗口子件为 `MachineryPanelRow`）也有内容窗。官方该水箱槽的 `mayInventoryRemoveItemFunc` 为 false（不允许手拆），但上货走 `TryAcceptAll` 仍能把它挪走。修正：遇到机器宿主则**不再向其内部递归**；父级链上有机器的物品（已安装水箱、鱼、滤芯、饲料机、电池、屠宰槽、加工中的输入输出等）不得作为候选。不得把机器库存加进来源。若顾客要买的是整台机器本身，可以把整机作为一件上柜（不拆内部件）。2026-11-28 补充：`STORAGE` 类型官方储物箱不属于机器，扩建后即使窗口变为 `MachineryPanelRow` 也必须递归其中物品；不能仅凭窗口类型把日用品整箱跳过。
- 每个候选是否被 `IsItemOwned` 且 `IsClientBuyingThisItem(item)`（与官方可出售判定同一重载）接受。
- 品种顾客：若 `isRequireVariety && IsItemInVarietyList(item)`，官方会拒绝，不选入。
- **多样性去重（2026-12-07）**：有 `isRequireVariety` 时，一键上货在官方拒绝「已售出 ID」之外，还保证本轮候选与后柜台已有已拥有物品之间，每个 `identifier` 最多上一件（堆叠可多件）。详见文末专节。

### 合适商品（锁定）

「合适的商品」= 当前收购顾客按官方规则**真正会买**的玩家持有物品，不是随便拿库存填充。判定复用官方 `IsClientBuyingThisItem(item)`（`ignoreContents: false`），与 `GetSellableBackInvItems` 一致，而不是只看需求高亮（高亮用 `ignoreContents: true`，会把外层容器也框出来，并不等于整箱可售）。

官方 `GameItem.SetGameItemType("FOOD")`（可食用植物基因 `PlantTraitList.MakeEdible` / `LoadEdibleProduce` 走这条路径，并调用 `FoodItemHelper.InitFoodItem` 写入 100 kcal）是**追加**类型，不会去掉已有的 `MATERIAL` / `FILTER`。发明家等只买材料的顾客，构造函数也不会把 FOOD 加入 `clientBlackTagList`。因此一件标签为 `[材料][过滤器][食物]` 的韧棉织物（`kotton_fabric`），官方出售按钮会买，一键上货也必须能上柜。不得因为物品同时带 FOOD、热量或提示里出现「议价（餐饮）」就跳过。提示行「议价（餐饮）」来自同局可能装载的熟练度模组对餐饮分类的议价特征（`prof_feat_markup`，按等级加售价百分比），不是原版把 178 件总价当成单价的证据。若官方顾客本来就拒收该件（例如黑名单含 FOOD，或购买标签对不上），一键上货仍不得上货。

容器策略：若整箱（含未上锁内容）可被接受，则把箱子作为一件上柜，不拆子物；若箱子本身不被接受、但箱内有可被接受的子物，则只取出这些子物。 该容器策略**不适用于机器**：机器不是普通箱子，不得为了卖内部的水或产物而拆机。

### 预算所用价值（锁定）

一键上货比较的售价口径仍与官方「总计」完全相同：上柜后可出售物品的官方平板同一口径 Σ（已包含平板上可见的小费、议价、交易加成等成交修饰）。放上柜台之后，这份官方总计才是价值上限的真相源。不得只用储藏区或主库存里尚未挂上柜台成交修饰的 `GetNegociatedValue()` 当作上柜后的封顶：2026-12-03 实机日志中，储藏区内规划单价 61，上柜后因交易加成 +25% 变成 76。

0.46D 官方 `GetNegociatedValue()` **不乘** `unitCount`（`GameItem.cs` 约 1690–1704 行）；背包提示「单价 / 总价」走的是 `GetValue(..., singleValue)`，总价才会 × 件数（`GameItemElement.cs` 约 1009–1017 行）。因此规划拆堆时，必须用**单价**（官方议价）× 拟上柜件数来计算占用额度，而不能把整堆 34 件的提示总价当成一件、因超帽而整堆跳过，也不能把整堆一次性搬上柜台。放上后必须立刻用官方平板同一口径的总计复核上限，不得继续用储藏区内的规划单价去判断「已经超了就要整批撤回」。若某一步放入后官方总计超过所选上限，只撤回装不下的件数，留下仍能装下的（预算 316、上柜后官方单价 76 时，保留 4 件共 304，退回 1 件；4×76=304 允许，5×76=380 不允许）。若官方总计仍不随件数放大，规划侧已按单价×件数截取所需数量，避免把余数也搬上去。

若运行时读到的议价数字恰好等于提示总价（例如 178×65=11570），或等于「提示单价加适度议价加成后再乘件数」，规划必须先还原成单价再算 `PlannedTakeCount`。否则剩余额度只够几件时（例如还剩约 171），会把整堆当成一件 11570 而 take=0，表现为「只有带食物标签的韧棉上不去、不带食物标签的可以」。规则函数为 `UnitSaleForPlanning`；适配器收集候选时用它写入单价。真单价 65 对 178 件堆不是 178 的倍数，保持 65 不变。

默认规则不变：当 `useClientBudget` 时，上货后的官方总计不得超过 `GetBudget()`。作为现有功能的补充（不是新的独立功能、也不是第二个开关），模组管理齿轮「交易与柜台」分组增加一项**可调节上限**，仅在「一键上货」开启时生效。四档互斥选项：

| 选项（zh） | 允许的上货后官方总计上限 |
| --- | --- |
| 不高于顾客预算（默认） | `floor(GetBudget() × 1.00)`，即 `GetBudget()` |
| 高于 1% | `floor(GetBudget() × 1.01)` |
| 高于 5% | `floor(GetBudget() × 1.05)` |
| 高于 10% | `floor(GetBudget() × 1.10)` |

取整锁定为对允许上限做**向下取整**（非负整数预算下等价于 `(GetBudget() × (100 + p)) / 100` 的整数除法，`p ∈ {0,1,5,10}`），保证放上去的官方总计不会超过玩家所选允差。等于上限的总计允许；比上限多 1 信用点则该步超限：只撤回装不下的件数，留下仍能装下的，不得把该步已放入且仍未超限的件数一并撤回。

当 `useClientBudget == false`（官方不使用顾客预算）时，无论该选项选哪一档，本功能都不另加价值上限，只受柜台空位限制。

已在柜台上的可出售物品计入当前官方总计；剩余可放额度 = `allowedCap - 当前官方总计`（小于 0 时按 0）。若玩家已摆放的商品已经超过所选上限，一键上货**不再增放**，也**不擅自拿走**玩家已摆的物品。

选择 1%/5%/10% 时，上货后的官方总计可以高于 `GetBudget()`（但仍不超过向下取整后的上限）。官方「总计」超预算标红，以及按下「出售」时的官方超预算确认框，仍按原版 `GetBudget()` 判断，本功能不改、不绕过。默认档「不高于顾客预算」时，一键上货仍保证总计不超过 `GetBudget()`，因此不应仅因自动上货而弹出该确认框。

利润公式见下方「公式」：有买入价用实付，没有买入价才用 `GetBaseValue()`。

### 摆放行为（锁定）

- 只向后柜台添加，不清理、不重排、不旋转已有柜台物品。
- 移动方式必须与玩家手工拖放同类：调用官方 `ModHelper.MoveItemToBackCounter` / `GraphUtils.TryAcceptAll`。占用与堆叠完全交给官方 `TryFindOneValidInventorySlot`（含旋转尝试与可堆叠合并）。对堆叠，先按空位与价值上限算出**所需件数** `take`。若 `take` 等于当前 `unitCount`，整堆搬上、不额外拆。若 `1 ≤ take < unitCount`，调用官方 `GraphUtils.TryAcceptAll(counter, item, take)`——与玩家拖放部分数量相同：`SlotMarker.TryAcceptOnce` 在数量不足整堆时走 `GameItem.GetSplitItem(take)`，合并进柜台已有堆则走 `StackItemUnchecked`。余数留在原堆（原库存、原耐久/标签/权属对象）。不得自写一套另建物品、拷标签的拆堆逻辑。`GetSplitItem` 内部用 `DirectoryMaster.Item(identifier)` 生成官方分出件（默认 `isOwned: true`），与玩家手动拆堆是同一条 API；不在其外再复制或重置标签、耐久。
- 组合选择分两级：先以剩余额度和柜台空格数为约束查找**恰好等于所选上限**的物品组合，存在精确组合时优先采用；找不到精确组合时，才按①占用格数降序、②预估价值降序、③ `identifier` 升序、④稳定唯一 ID 升序进行大格优先贪心。齿轮「交易与柜台」新增两个使用官方数字输入框的整数配置（直接显示当前数值；非整数输入在应用时恢复当前值，超出范围自动钳制，不再使用无数值滑条）：`stockingExactCandidateLimit`（精确搜索候选上限，默认 `96`，允许 `0–100000`）和 `stockingExactStateLimit`（精确搜索状态上限，默认 `5000`，允许 `0–10000000`）。默认组合最坏约 48 万次状态检查；达到任一上限时立即回退大格优先贪心。任一值设为 `0` 都直接关闭精确搜索，只按大格优先执行；调低可减少主线程计算，调高可能找到更多精确组合但也更耗时。两项与其他齿轮设置一样全局保存、对所有存档生效，「应用」后立即生效，不需要重启，也不进入 `FeatureCatalog.All`；恢复默认会回到 `96 / 5000`，「全部关闭」只控制布尔开关、不改这两个数值。超预算 1%/5%/10% 档位的精确目标是对应向下取整后的上限，而不一定恰好等于原始顾客预算。
- 一次点击必须把规划件数一次上完：从同一堆（以及其它合适来源）继续拆放到柜台，直到剩余额度、空位或可用库存用尽。例如 34 件韧棉织物单价 65、额度 200 时，一次应上 3 件、原堆留 31 件，不得让玩家连点三次才一件件上柜。规划（`PlannedTakeCount` / 贪心 / 精确搜索）在该例中已是 3 件；不得把一次官方 `TryAcceptAll` 的 leftover>0 当成整次点击失败。0.46D 后柜台 `backInvinvElement` 只设置了 `slotPriorityFunc`，未设 `maxSlotAmountItemFunc`，官方 `GameItem.MaxNumAdd` 在库存与物品都没有该委托时默认每槽最多 1 件，因此单次 `TryAcceptAll(..., take=3)` 往往只落实 1 件并返回 leftover=2。适配器必须保留这次已上柜且未超上限的件数，按单价×已上件数记账，并对同一来源继续调用官方 `TryAcceptAll`（必要时先 `Validate` 来源与柜台），直到规划件数、额度、库存或空位用尽。不得因为 leftover≠0 就把刚拆上的 1 件撤回（撤回失败时会只留下 1 件并提前结束本轮，正是「点一次只上一件」的根因）。每次官方接受后立刻重读官方总计。优先把下一步的 `TryAcceptAll` 请求量收小（最好每次 1 件）；第一步成功后可用官方总计差额学习上柜后单价，并据此收紧剩余规划件数。仅当某一步使官方总计超过所选上限时，才撤回**这一步里装不下的件数**，已经能装下的必须留在官方后柜台（例如规划 5 件、上柜后单价 76、预算 316，应留 4 件、退 1 件，不得把 5 件全部撤回）。不得只用储藏区内的 `GetNegociatedValue()` 当作上柜后的官方总计。官方总计复核不得误伤已经按单价×件数规划好、且上柜后仍未超上限的多件方案，也不得在官方总计偏低时把余数搬光。
- 单次官方 `TryAcceptAll` 对当前请求返回 leftover>0 时，若已有未超上限的件数落到柜台，保留这些件数并继续补足规划，而不是撤回后改试下一件。只有本次请求一件都没放上、或该次转入超上限被撤回后，才跳过该来源、继续下一件。不崩溃、不打错误框。这与「按规划只上 3 件、原堆留下其余」不是一回事：后者是一次点击内累计放入 3 件后停止，余数留原堆。
- 不调用 `OnSellAllClick` / `SellMultiple` / `OpenConfirmPanel`。
- 再次按下：不重排已有柜台布局；只尝试继续填入当时还能放的候选。若已无法再放，则为空操作。
- 玩家在出售前仍可手工挪动或拿回。

### 可见结果与状态变化

- 合适物品出现在后柜台上，官方列表、出售按钮件数、「总计」随之更新。
- 库存中被取走的对应物品消失（或从容器中取出）。
- 不改现金、不改变顾客预算数值本身、不写新的存档键。上柜会触发原版加权区特征挂载，这与手工摆放相同。

### 失败与空状态 UX（锁定）

- 开关关闭，或当前不是 Buying，或意图为鉴定/改装：不创建按钮，不自动上货。
- 交易锁定（逮捕/枪战等，`IsTradeLocked`）或生意已完成：有按钮则不可点击。
- 没有任何一件能够在不超过所选上限的前提下放入剩余空位：按钮禁用（`SetInteractable(false)`），点击被官方按钮组件吞掉，无额外提示、无原版破坏。上货把柜台总价送到额度顶后，按钮可以变灰。但玩家从柜台取回任何物品、使实际总价低于额度且还有可上货品和空位时，按钮必须立刻重新可点。可点状态要挂在柜台物品增减和官方售卖 UI 刷新上（`RefreshNow`），不能只在点上货结束或换顾客、或官方 `Rebuild` 时刷一次。官方 `BuildSignature` 不含 `unitCount`，且 `GetNegociatedValue()` 不乘件数，取回部分堆叠时签名可能不变、Rebuild 被跳过，此时仍须重算共享按钮的 `SetInteractable`。若取回后仍满额，或没有可上货品/空位，才保持禁用。
- 部分成功（放进一部分）：保留已放入的，不弹窗。一次点击若官方每次只收下 1 件，也要把规划件数在同一次点击里补足，而不是算作需要玩家再点。
- 任何异常：记录警告，已经发生的移动若无法安全回滚则保持现状并停止继续移动；不得让原版出售流程坏掉。


### 临时诊断日志（排查用，确认修好后删除）

临时诊断日志保留，仍写到同一官方模组数据文件（路径与字段见技术手册），不新增齿轮开关。本次修复后，一次点击应能在日志里看到：有件数留在官方后柜台、官方总计不超过所选上限，且大型韧棉纤维不会再被整批超额撤回。若某一步确实撤回了件数，`reverted` 必须为真，不得在来源件数已经还原或超额件已离开柜台时仍写 `reverted=False`。若同一帧重复进入 `StockOnce`，只执行一次并记下被忽略的重入。确认修好后应删除该日志。

### 锁定出售（附加，不加新开关）

2026-11-27 16:27 / 16:31：在官方物品右键菜单增加「锁定出售／解锁出售」，按 `GameItem.identifier` 排除后续一键上货。此为「一键上货」的附加能力，**不新增**齿轮开关或 `FeatureCatalog` id，只跟现有 `OneClickStocking`。关闭一键上货时菜单不加该行、也不排除。锁定名单用官方 `ModHelper.SetModData` 随当前存档保存。已在柜台上的该种类不自动撤下，仍可手摆并原版出售。不得与官方「固定」混淆。完整规格见[锁定出售](lock-for-sale.md)。

## 功能 2：利润栏

### 触发

- 同一收购页 `BuildBuying` 已画出「顾客预算」（若有）和「总计」。
- 开关 `TradeProfitRow` 开启。
- 与一键上货开关独立：关掉上货仍可显示利润，反之亦然。
- 鉴定/改装页没有这两行官方页脚时，不单独插入利润行。

### 公式（锁定）

对当前官方可出售集合 `S = GetSellableBackInvItems(client)`：

```
总计销售 = Σ (int)item.GetNegociatedValue()     // 与官方「总计」同一口径，含小费/议价等
成本合计 = Σ Cost(item)
利润     = 总计销售 - 成本合计
```

单件 `Cost(item)`（2026-11-27 15:44 / 15:46 锁定）：

1. 普通已购买物品（有 `BOUGHT_PRICE_TAG`，且不是「买了空容器后再自己加入无买入价内容」）：成本 = 标签中的实付 `GetTagReadonly("BOUGHT_PRICE_TAG").GetInt()`，**不论**该实付低于、等于还是高于 `GetBaseValue()`（实付 0 也视为已记录的买入价，成本为 0）。整箱买下时该标签已含当时箱内价值，不再加计子物。买的是已经装满的液体容器时，该标签是瓶+水的整件实付，成本只用实付，不得再加水的基础价（否则会重复计算）。
2. 若该件没有买入价（自制，以及开局、拾取、偷取、打印、小卖部兑换、以物易物等官方未写买入价的物品）：成本 = `item.GetBaseValue()`。
3. 若售出件自身没有买入价，但其未上锁子物（官方 `ITEM_BEHIND_LOCK_TAG` 除外）中有带买入价的物品：成本 = 该件「不含子物」的官方基础价（`GetBaseValue` 的口径但 `GetItemMiscValue(..., withChild:false)`）+ 对每个直接未上锁子物递归应用同一 `Cost` 规则。若整棵子树都没有买入价，则直接使用第 2 条的 `GetBaseValue()`。
4. **买空容器再自己灌入无买入价的内容**（2026-11-27 16:08 锁定，用户原句：空瓶按买入价，自己灌的水按基础价值计成本）。液体在同一件物品上，不是子物。此时：

```
emptyBase = WaterHelper.GetContainerPrice(item)     // LIQUID_CONTAINER_BASE_PRICE_TAG，瓶装水（大）为 9
filledBase = item.GetBaseValue()                    // 含空瓶官方基础 + 当前液体官方基础
waterBase  = max(0, filledBase - emptyBase)         // 截图 89 - 9 = 80，不是 89（89 已含空瓶 9）
Cost       = 空瓶实付 + waterBase
```

不得用「售价 − 9」（把自灌的水几乎当成纯利润），也不得只用「售价 − 89」（用官方空瓶基础价而不是实付，等于忽略买得更便宜的瓶子）。截图中实付正好等于官方空瓶价 9，故 9+80=89，与当时基础价值相同；若空瓶买得比 9 更便宜，成本会低于 89。

判定「标签是空瓶实付、液体是后来自灌的」：容器当前非空，且实付 ≤ `emptyBase`，或实付严格更接近 `emptyBase` 而不是当前 `filledBase`（距离相等时按已灌装买下处理，只用实付，避免把已计入标签的水再加一遍）。官方不在买入时另存当时容积，这是能落到官方字段上的判定。若后来灌入的水本身有买入价（买的是已经装着水的容器），走第 1 条，成本只用该件实付。从另一只已买的瓶子把水倒进来时，官方 `TransferLiquid` 不转移 `BOUGHT_PRICE_TAG`，倒入侧的水按 `waterBase` 计；源瓶仍保留自己的买入标签。本规则适用于所有 `LIQUID_CONTAINER_TAG` 容器，不限这一种 2000 ml 瓶。

说明：

- 单位与官方页脚相同，使用 `TabletUI.Credits`（游戏内货币符号 ₱）。
- `GetNegociatedValue` 内部已对 staged value 做 `Math.Round`，再按官方方式转为 `int` 后求和。售价侧仍是官方总计，不改。
- 所有成本分支经与 `CheckValueSafe` 相同的钳位，小于等于 0 记为 0。某件没有有效价值时，该件成本按 0，不抛异常。
- 允许利润为负（买入贵于本单售价、或自制件折损/惩罚大于加成）；负利润用官方 `TabletStyle.RED`，非负用默认页脚颜色。
- 柜台无可出售物品时，总计为 0、成本为 0、利润为 0。
- **只读显示**。计算利润不得改库存、现金、特征、标签或存档。
- 本公式不是新功能，也不新增齿轮开关。

### 可见结果与刷新

- 在「总计」下一行增加页脚行，标签为本地化「利润」，右侧为 `Credits(利润)`，点线、字体、左右对齐与官方 `FooterLine` 相同（标签 Noto Sans 20 左齐，数值 Noto Sans 24 右齐，宽高与 y 步进 35 一致）。
- 官方每 0.2 秒刷新或签名变化重建时，利润随总计一起重算。一键上货结束后必须立刻刷新，使利润和「出唠 N 物品」同步。
- 玩家之后再手工加减柜台物品，利润同样跟随官方重建更新。

### 布局

出售与一键上货按钮都在最底部的 `buttonHost`，使用官方 `TabletUI.BigButton`（官方平板字体与材质）。利润行不得挡住按钮。

按钮：

- 显示一键上货时，两个按钮必须同宽同高、同一套官方排印：宽 `TabletStyle.BUTTON_W`（256）、高 `TabletStyle.BUTTON_H`（42）。位置沿用官方批发双按钮：一键上货在 x=`BUTTON_LEFT_X-32=19`，出售按钮移到 x=`BUTTON_RIGHT_X-32=287`，间隙 12。两钮作为一组在宿主上居中（左右外边距各 19）。
- 隐藏一键上货时（鉴定、枪械改装，或「一键上货」开关关闭）：不创建左侧按钮，也不移动官方出售按钮，使其保持官方单按钮位置 x=`BUTTON_SINGLE_X-32=153`（在约 562 宽的宿主上居中）。不得留下左侧空洞，也不得把出售挤到一侧。

页脚：

- 显示利润行时：`LayoutSection` 的 `bodyBottom` 从 `BODY_BOTTOM` 432 上收到 397；同时把官方 `separatorBottom` 从 `SEPARATOR_BOTTOM_Y` 448 上移 35 到 413，把 footer 从 `FOOTER_Y` 466 上移 35 到 431，高度从 70 加到 105。分隔线与页脚一起上移，保留官方 16px / 18px 间距，使「顾客预算」「总计」「利润」三行完整可读、行距均匀，且不与议价块下的分隔线重叠。`buttonHost` 位置不变。
- 关闭利润栏时：把 footer 与 `separatorBottom` 恢复为首次记录的官方矩形，且不再改写 `bodyBottom`（保持官方 432）。官方两行（预算 + 总计）不得留下空隙，也不得重叠。
- 实现先记住 prefab 中 footer 与 `separatorBottom` 的原始 `anchoredPosition` / `sizeDelta`，每次重建先还原再按需平移，避免重复叠加上移。

## 功能开关

| 项 | 一键上货 | 利润栏 |
| --- | --- | --- |
| `ModFeature`（计划） | `OneClickStocking = 16` | `TradeProfitRow = 17` |
| 配置键 | `feature.OneClickStocking` | `feature.TradeProfitRow` |
| 默认 | 开启 | 开启 |
| 缺键 | 与现有模式相同，默认开启 | 同左 |
| 分组（计划） | 新分组 `ui.groupTrade`（交易与柜台） | 同一分组 |

- 两个独立开关，不是一个合并开关。
- 只出现在官方模组管理齿轮 `ModConfig`，全局生效，可在进档前关闭。
- 「恢复默认设置」后「应用」、以及「全部关闭」必须包含这两个新 ID，与现有 14 项一致。`FeatureCatalog.All` 变为 16 项。`AppointmentDeduplication` 与 `PhoneDialogueText` 仍固定开启，不进目录。
- 关掉一键上货：不创建/移除按钮，不自动摆放；已摆在柜台上的物品保留（与玩家手工摆放无区别）。可调上限选项仍显示在同一分组，但不会执行上货。
- 关掉利润栏：不创建利润行，页脚恢复官方两行；上货开关可仍开启。
- 禁用整个模组时，总开关使两项都失效并清理注入的 UI；已登记的 `ModConfig` 条目保留。
- 进档后若在模组管理里「应用」：`OnModConfigApplied` 后，已打开的交易平板在下一次 `Rebuild`/`RefreshUI` 按新开关显隐。关上货或改上限都不撤已摆商品。
- F8 仍不打开本模组设置，也不注册该键。
- 登记与标签回调只用 `LocHelper.ResolveStartupLocale()`。**禁止**在 `OnEnable` 里调用 `GetCurrentLocaleCode()` 或读取 `LocalizationSettings.SelectedLocale`。

### 一键上货总价值上限（现有功能的可调节项，不是第二个开关）

- 配置键：`stockingBudgetAllowance`（不是 `ModFeature`，不进入 `FeatureCatalog.All`，不计入 16 项开关）。
- 放在同一「交易与柜台」分组、两个开关下方。只在「一键上货」开启时参与选择/撤回；上货关闭时该选项无效果。
- 「全部关闭」只关闭 16 项布尔开关，不改此上限。「恢复默认设置」并「应用」时，官方会把它一并恢复为默认档「不高于顾客预算」。
- 缺键或无法识别的已存值：回退到默认档。
- 官方 `ModConfig`（0.46D）除布尔外还支持 `Define(int)`/`Define(float)`（可带范围滑条）、`Define(string, choices)`（下拉）和 `DefineEnum<TEnum>`（下拉，选项文本为枚举名）。要在下拉中展示恰好这四个**已本地化**的选项名称，应使用官方 `Define(string key, string defaultValue, section, label, string[] choices)`。`DefineEnum` 会把原始枚举名显示给玩家，无法按 11 语翻译选项；整数滑条也无法给出这四个具名档位。
- 下拉的 `choices` 与写入配置文件的值使用当前启动语言下的四个选项文案（登记时用 `ResolveStartupLocale()` 生成）。解析必须同时接受：稳定内部 ID（`atOrBelowBudget`、`above1Percent`、`above5Percent`、`above10Percent`）、枚举名、`0`/`1`/`5`/`10`，以及全部 11 语的选项文案。登记时若官方已经载入的值能被识别，就把它规范成当前启动语言的对应选项。为保持官方扫描干净，不自行读取配置文件。若已存文案不在当前语言的四档 `choices` 中，官方 `ModConfig` 会先回退默认档「不高于顾客预算」（例如更换游戏语言后可能发生）。

### 11 语标签计划

与 `FeatureSettingsLocalization` 现有 11 个表一致：`en`、`zh`、`ja`、`de`、`ru`、`fr`、`es`、`pl`、`ptBR`、`ko`、`it`。未知语言回退英文。平板按钮与利润行使用同一套本地化风格，不直接引用 `Unity.Localization`。

| 键 | zh | en |
| --- | --- | --- |
| `ui.groupTrade` | 交易与柜台 | Trade and counter |
| `feature.OneClickStocking` | 一键上货 | One-click stocking |
| `feature.TradeProfitRow` | 交易利润栏 | Trade profit row |
| `ui.stockOnce`（按钮） | 一键上货 | Stock |
| `ui.profit`（页脚） | 利润 | Profit |
| `ui.stockingBudgetAllowance`（齿轮选项名） | 一键上货总价值上限 | One-click stocking value limit |
| `ui.stockingCap.atOrBelowBudget` | 不高于顾客预算 | At or below customer budget |
| `ui.stockingCap.above1Percent` | 高于 1% | Up to 1% above |
| `ui.stockingCap.above5Percent` | 高于 5% | Up to 5% above |
| `ui.stockingCap.above10Percent` | 高于 10% | Up to 10% above |

其余 9 语在实现时按现有开关标签的语气补全，并纳入纯规则「非空 + 未知语言回退英文」测试。



## 实现位置

| 文件 | 职责 |
| --- | --- |
| `src/OneClickStockingRules.cs` | 意图守卫、可选价值上限、剩余额度、候选排序与贪心选择的纯规则 |
| `src/TradeDealValueRules.cs` | 利润公式、成本钳位与正负判断 |
| `src/OneClickStockingAdapter.cs` | 扫描主库存与未上锁容器、官方移动/撤回、读取上柜后官方总计与基础价值 |
| `src/TradeTabletUI.cs` | Harmony 注入按钮与利润行、页脚加高、开关变化刷新与清理；在官方 `RefreshNow` 上重算一键上货按钮可点状态 |
| `src/TradeTabletLocalization.cs` | 按钮与利润行 11 语文本 |
| `FeatureSettings*` | `OneClickStocking = 16`、`TradeProfitRow = 17`，新分组「交易与柜台」 |

- `NegociationUIManager.BuildBuying` Postfix 注入利润行与「一键上货」按钮；显示上货按钮时把官方出售按钮移到 x=287，并以宽 256 在 x=19 创建上货按钮。`Rebuild` Prefix 复位标志，Postfix 在显示利润行时把 `bodyBottom` 收到 397，并把 `separatorBottom` 与 footer 同步上移 35、footer 加高 35；关闭利润栏时还原官方页脚与分隔线。
- 上柜调用与 `ModHelper.MoveItemToBackCounter` 相同的 `GraphUtils.TryAcceptAll(backInvinvElement, item)`；超过所选上限则撤回到原父库存。
- 不拆可改装枪（`ADV_GUN_TAG`）内的配件。

## 验收标准

可执行的边界与否定用例（实现后先跑纯规则；游戏内项在未实测前保持未勾选）：

1. Buying 收购顾客、开关皆开：出售按钮左边出现一键上货；页脚在预算与总计下出现利润。
2. 鉴定、枪械改装、盘查、对话、以物易物、情报商、以及 SELLNBUY 的 Selling 页：不出现一键上货按钮，不自动摆放。
3. 默认档下，上货后官方总计 ≤ `GetBudget()`（启用预算时）；可见修饰（小费、议价）计入后再比较，按下出售不应仅因自动上货而弹出超预算确认。选择高于 1%/5%/10% 时，总计可以高于 `GetBudget()`，但不得超过该档向下取整后的上限；此时官方出售仍可能弹出原版超预算确认。
4. 已有柜台物品被保留；只在剩余空间与剩余可放额度（按所选上限计算）内追加。
5. 不从展柜、隐藏库存、垃圾桶、已售、前柜台、集市或官方机器库存取货；不上锁箱内的物品；不得拆下循环水养殖系统水箱等已安装机器部件。一键上货开启时，已「锁定出售」的种类也不自动上货（见锁定出售文档）。
6. 无匹配物品、柜台已满、剩余额度低于任何**一件单价**：按钮禁用或点击空操作，游戏不崩。不得因为整堆提示总价超过剩余额度就把该堆从候选里丢掉（只要至少 1 件单价仍装得下）。
7. 按钮绝不自动出售。
8. 利润 = 官方总计 − Σ Cost；已购买物品用 `BOUGHT_PRICE_TAG` 实付（可低于或高于基础价）；无买入价（自制等）用 `GetBaseValue()`；买空瓶再自灌时成本 = 空瓶实付 + `(GetBaseValue() - GetContainerPrice())`；空柜台为 0；负利润为红色；计算不改存档与现金。
9. 上货后以及之后手工加减物品，利润与「出唠 N 物品」都更新。
10. 只关上货：无按钮、不自动摆放，利润行仍在（若利润开关开）。只关利润：无利润行，按钮仍在（若上货开关开）。
11. 「全部关闭」/恢复默认并应用含 16 个可选项；缺键默认开。
12. 进档前可在齿轮面板关掉这两项。F8 仍不打开本模组设置。
13. 背包里有堆叠（例如 34 件 `kotton_fabric`，单价 65）：当剩余额度只能再上 3 件时，**点一次**「一键上货」柜台上就应出现拆出的 3 件（或与柜台已有同种堆合并增加 3），原堆留下 31 件，不得需要连点三次才一件件上柜；当剩余额度与空位足够放下整堆时，整堆上柜、不额外拆。不销毁、不把原堆耐久/标签改乱。一键上货关闭时行为与原版完全相同。
17. 一键上货把柜台总价上到额度顶后按钮可以变灰；玩家从柜台取回物品、使实际总价低于额度且还有可上货品和空位时，不必再点一次上货或换顾客，按钮应立即重新可点。仍满额或没有可上货品/空位时保持禁用。
18. 发明家等只买材料的顾客在店时：储藏区（含扩建页）里一件同时带 `[材料][过滤器][食物]`、热量与「议价（餐饮）」提示、堆数为 178、提示单价 65 / 总价 11570 的韧棉织物，只要官方出售也会接受，一点「一键上货」就必须按额度拆上柜，不得整堆跳过。同一韧棉不带食物标签时行为与现在一样。官方拒收食物的顾客，不得因此开始把食物上给他们。
19. 储藏区内规划单价低于上柜后官方单价时（例如规划 61、上柜后因交易加成变成 76，预算 316，规划 5 件）：一点「一键上货」必须把仍能装下的 4 件留在官方后柜台（4×76=304），只把装不下的 1 件退回来源，来源堆留 4 件。不得把 5 件全部撤回以致柜台一件不留、只在储藏区里换格子。5×76=380 不允许留在柜台上。
14. 官方扫描无 Capabilities / HardFlags / Findings。不使用 `Texture2D.LoadImage`，不直接引用 `Unity.Localization`。
14. 显示一键上货时，该按钮与出售按钮同为 256×42，成组居中（x=19 与 x=287，间隙 12）。隐藏上货按钮时，出售按钮保持官方居中位置 x=153，左侧无空洞。
15. 显示利润行时，「顾客预算」「总计」「利润」三行完整可读、不与上方分隔线重叠、彼此不重叠。关闭利润栏后恢复官方两行布局，无多余空隙、无重叠。
16. 齿轮「交易与柜台」中有四档总价值上限，默认「不高于顾客预算」；缺键回退默认。四档的向下取整边界（含 `floor(budget×1.01)` 仍等于预算的小数情况）纯规则覆盖。官方不使用预算时，任一档都不另加价值上限。上货关闭时该选项不执行上货。利润公式见「公式」，本上限项不改售价或利润计算。

## 开关与文档流程（本需求起成为常态）

之后每个新功能需求都先写设计文档与技术手册并保存到本仓库，再按手册开发；每个新功能都要有自己的齿轮开关。本条同时写入[文档总索引](../README.md)，不回写已发布的 1.7.3 历史说明。


## 多样性需求顾客：不上一键重复物品（2026-12-07）

状态：**源码已实现**（本轮优化，无新齿轮开关）。完整游戏内验收待用户重启并试玩。

### 原版机制（0.46D，已核对）

| 事实 | 证据 |
| --- | --- |
| 多样性标签由 `StoreClient.SetVariety()` 打开，`isRequireVariety = true`，平板显示 `ui_nego_tag_variety` | `analysis/v046d/Assembly-CSharp/StoreClient.cs`、`NegociationUIManager.cs` |
| 「重复」按物品目录 ID：`gameItem.identifier` 字符串相等，与 `uniqueId`、纯度/品级、堆叠件数无关 | `IsItemInVarietyList` 对 `varietyTrackingList` 做 `Equals(gameItem.identifier)` |
| 售出时才记入名单：`PlayerStore.SellItem` 在 `isRequireVariety` 时调用 `TrackItemVariety` | `PlayerStore.cs` |
| `IsClientRefusingItem` / `IsClientBuyingThisItem` 会拒绝**已经在** `varietyTrackingList` 里的 ID；尚未售出、仅摆在后柜台上的同 ID 第二件，官方购买判定仍可能通过 | `StoreClient.IsClientRefusingItem` |
| 一次「全部出售」时 `SellMultiple` 逐件 `CanSellThisItem` → `SellItem`；第一件售出后同 ID 第二件会因名单更新而失败 | `NegociationUIManager.SellMultiple` |
| 把已售出过的同 ID 再摆上柜台会触发「已经买过」对话，但不在摆放瞬间写入名单 | `PlayerStore.PlacedItemForSelling` |

因此：一键上货若给多样性顾客摆上多件相同 `identifier`，官方出售只会吃掉第一件（或先前已售过的 ID 会直接拒绝），其余白占柜台，也违背「多样性」标签含义。

### 本功能行为（挂在现有「一键上货」开关下）

- **不新增**模组管理齿轮开关；关闭「一键上货」后，本优化与一键上货一并消失，原版不变。与「锁定出售」同属上货附加。
- 仅当当前购买客户 `isRequireVariety == true` 时生效。无该标签的顾客：选择、拆分、预算上限、灰态逻辑与改前完全一致。
- 重复判定键：官方目录 ID `GameItem.identifier`。不同纯度/品级只要 `identifier` 相同，视为重复；同一堆叠拆出的多件数量仍是**一件**候选（一个 `GameItem`），允许按预算拆件数。
- 禁止再上的 ID 集合（本轮点击开始时）：
  1. `storeClient.varietyTrackingList`（本访已售出记入的 ID）；
  2. 后柜台上所有**已拥有**物品的 `identifier`（无论当前是否可售，避免柜上已有同 ID 再补一件）。
- 候选列表排序后、进入精确组合 / 大格贪心之前：对多样性顾客按排序保留每个 `identifier` 的**第一个**候选，丢弃同 ID 后续候选；已在禁止集合中的 ID 全部丢弃。
- 实际搬上柜台时再做一次安全网：若该 ID 已在禁止集合或本轮已成功摆放过，跳过；成功摆放后把该 ID 记入本轮集合。
- 若唯一可用种类不足以吃满预算或空位：只上不重复的种类，**不**用重复件凑满。按钮灰态与 `CanStockMore` 同步考虑上述唯一性；无新的唯一候选可上时按钮不可点。
- 预算上限、柜台空位、机器排除、锁定出售、堆叠拆分、精确搜索回退等既有规则不变。

### 验收要点

1. 多样性标签顾客：一键上货后柜上任意 `identifier` 至多一件（堆叠件数可以大于 1）。
2. 柜上已有某 ID 时，再点一键上货不会再补同 ID。
3. 本访已卖过某 ID 后，一键上货不会再上该 ID。
4. 无多样性标签顾客：行为与优化前一致，仍可上多件同 ID。
5. 关闭「一键上货」后按钮与本逻辑均不出现。
